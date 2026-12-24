using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace EXAAchievementManager;

internal sealed record UnlockStep(string Api,string Name,int Seconds,string? Icon=null);
internal sealed record FinishedStep(string Api,string Name,string? Icon,DateTimeOffset CheckedAt,bool AlreadyUnlocked);
internal sealed record Interruption(DateTimeOffset At,string Reason);
internal sealed record AutomaticPreview(string Ticket, DateTimeOffset Expires, UnlockStep[] Steps,int GameTotal=0,
    uint BehindApp=0,int Position=1,string? GameName=null);
internal sealed record WaitingGame(uint App,string Name,UnlockStep[] Steps,int Total);
internal sealed record WaitingSummary(uint App,string Name,int Count,long Seconds);
internal sealed record AutomaticNotice(string Id,DateTimeOffset Utc,uint App,string Kind,string? Detail);
internal sealed record AutomaticStatus(uint App=0, bool Running=false, int Done=0, int Total=0,
    string Message="Kein automatischer Auftrag.", DateTimeOffset? Next=null, bool Paused=false,
    DateTimeOffset? PausedAt=null, DateTimeOffset? ResumedAt=null, string? PauseReason=null,
    DateTimeOffset? EndedAt=null, QueueEntry[]? Queue=null,bool ManualPause=false,
    FinishedStep[]? Completed=null,Interruption[]? Interruptions=null,int GameTotal=0,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] bool Resuming=false,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] WaitingSummary[]? Waiting=null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] AutomaticNotice[]? Notices=null);
internal sealed record QueueEntry(int Position,string Api,string Name,int DelaySeconds,DateTimeOffset? Earliest,string? Icon=null,int IntervalSeconds=0);
internal sealed record SavedSchedule(int Version,Owner Owner,AutomaticStatus Status,UnlockStep[] Pending,int RemainingSeconds, bool AwaitingReadback=false,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] WaitingGame[]? Following=null);

internal sealed partial class Library {
    private readonly object autoGate = new();
    private (ulong Account,uint App,AutomaticPreview Preview)? automaticPreview;
    private CancellationTokenSource? active;
    private SavedSchedule? job;
    private bool loaded;
    internal bool ScheduleReadFailed { get; private set; }
    private TimeProvider Timer => clock ?? TimeProvider.System;
    internal Func<TimeSpan,CancellationToken,Task> WaitStep { get; init; } = Task.Delay;
    internal TimeSpan CheckpointInterval { get; init; } = TimeSpan.FromSeconds(30);
    internal Func<TimeSpan,CancellationToken,Task> RetryDelay { get; init; } = Task.Delay;
    internal Action<string>? AutomaticLog { get; init; }
    private JsonStorage ScheduleStorage => new(Path.Combine(storageRoot!,"automatic"));
    private string ScheduleFile => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(botName!)))+".json";

    private SavedSchedule Notify(SavedSchedule saved,string kind,string? detail=null,uint? app=null) {
        var entry=new AutomaticNotice(Guid.NewGuid().ToString("N"),Timer.GetUtcNow(),app??saved.Status.App,kind,detail);
        return saved with {Status=saved.Status with {Notices=[.. (saved.Status.Notices??[]).TakeLast(49),entry]}};
    }

    // Queue edits may have added events while Steam was being queried.
    private SavedSchedule ProgressNotices(SavedSchedule updated,bool resumed=false) {
        var prior=job!.Status;
        updated=updated with {Status=updated.Status with {Notices=prior.Notices}};
        if(resumed) updated=Notify(updated,prior.PauseReason==null?"started":"resumed");
        foreach(var step in (updated.Status.Completed??[]).TakeLast(Math.Min(50,updated.Status.Done-prior.Done)))
            updated=Notify(updated,step.AlreadyUnlocked?"earned":"unlock",step.Name);
        return updated;
    }

    private void Save(SavedSchedule checkpoint) {
        ScheduleStorage.SaveCheckpoint(ScheduleFile,checkpoint);
        job=checkpoint;
    }

    private void LoadAutomatic() {
        if (loaded) return;
        var saved=ScheduleStorage.LoadCheckpoint<SavedSchedule>(ScheduleFile);
        if (saved!=null) {
            var s=saved.Status;
            var apps=new HashSet<uint>{s.App};
            if (saved.Following?.Any(g=>g==null || g.App==0 || !apps.Add(g.App) || string.IsNullOrWhiteSpace(g.Name) ||
                g.Steps.Length==0 || g.Total<g.Steps.Length ||
                g.Steps.Any(x=>x==null || !LocalData.ValidId(x.Api) || x.Seconds is <120 or >6300) ||
                g.Steps.DistinctBy(x=>x.Api).Count()!=g.Steps.Length)==true)
                throw new ReadError("Ungültige Spielewarteschlange.");
            if (saved.Version!=1 || saved.Owner.Bot!=botName || saved.Owner.SteamId==0 ||
                s.App==0 || s.Total<=0 || s.Done<0 || s.Total-s.Done!=saved.Pending.Length ||
                saved.Pending.Any(x=>x==null || !LocalData.ValidId(x.Api) || x.Seconds is <120 or >6300) ||
                saved.Pending.DistinctBy(x=>x.Api).Count()!=saved.Pending.Length ||
                saved.RemainingSeconds is <0 or >6300 || (s.Running && s.Paused) ||
                ((s.Running || s.Paused) && (s.EndedAt!=null || saved.Pending.Length==0 || saved.RemainingSeconds<1 || saved.RemainingSeconds>saved.Pending[0].Seconds)))
                throw new ReadError("Inkompatibler Zeitplan. Kein automatischer Start.");
            if (s.Running) {
                // Time spent offline never advances the schedule.
                const string reason="ASF-Neustart · gespeicherte Restzeit";
                Save(Notify(saved with {
                    Status=s with {Running=false,Paused=true,Message=reason,Next=null,
                        Interruptions=Interrupted(s,reason),PauseReason=reason,PausedAt=null,ResumedAt=null} },"paused",reason));
            } else job=saved;
        }
        ScheduleReadFailed=false;
        loaded=true;
    }

    internal (ulong Account,AutomaticStatus Status)? SavedStatus() {
        lock(autoGate) {
            try { LoadAutomatic(); }
            catch(Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or ReadError) {
                if(!ScheduleReadFailed) AutomaticLog?.Invoke($"{botName}: Zeitplan nicht lesbar ({e.GetType().Name}).");
                ScheduleReadFailed=true;
                return null;
            }
            return job==null?null:(job.Owner.SteamId,job.Status);
        }
    }

    internal AutomaticStatus StatusFor(ulong account) {
        lock(autoGate) {
            if (SavedStatus() is not {} state || state.Account!=account || job==null) return new();
            var status=state.Status with {Waiting=job.Following?.Select(g=>new WaitingSummary(g.App,g.Name,
                g.Steps.Length,g.Steps.Sum(x=>(long)x.Seconds))).ToArray()};
            if (!status.Running && !status.Paused) return status with {Queue=[]};
            var next=status.Next;
            var queue=new QueueEntry[job.Pending.Length];
            for(int i=0;i<queue.Length;i++) {
                var step=job.Pending[i];
                if(i>0) next=next?.AddSeconds(step.Seconds);
                int delay=i>0?step.Seconds:next is {} due
                    ? Math.Max(0,(int)Math.Ceiling((due-Timer.GetUtcNow()).TotalSeconds))
                    : job.RemainingSeconds;
                queue[i]=new(status.Done+i+1,step.Api,step.Name,delay,next,step.Icon,step.Seconds);
            }
            return status with {Queue=queue,Resuming=status.Paused && active!=null};
        }
    }

    internal Task<AutomaticPreview> PrepareAutomatic(ulong account,uint app,Comparison comparison,CancellationToken ct) =>
        coordinator.Run(account,async () => {
            if (reader.Account != account || !UsesSession(app)) throw new ReadError("Aktive SteamKit-Sitzung erforderlich.");
            var game=(await Read(account,0,t=>reader.Games(account,t),ct)).FirstOrDefault(g=>g.Id==app)
                ?? throw new ReadError("Spiel fehlt in der Bibliothek.");
            var schema = await session!.Read(account,app,ct);
            if (schema.InitialRows != null) throw new ReadError("Automatik erfordert gespeicherte Bitfelder ohne Nullinitialisierung.");
            var grant = schema.Permissions(new(botName!,account));
            var rows = await reader.Achievements(account,app,ct);
            var map = rows.ToDictionary(a=>a.Api);
            if (reader.Account != account || rows.Any(a=>a.Unlocked==null) ||
                !map.Keys.ToHashSet().SetEquals(comparison.Order.Select(x=>x.Api)))
                throw new ReadError("Zustände oder Vergleichsprofil unvollständig.");
            List<UnlockStep> steps = [];
            for(int i=0;i<comparison.Order.Length;i++) {
                var a = map[comparison.Order[i].Api];
                if (a.Unlocked==true) continue;
                if (!grant.Achievements.Contains(a.Api)) throw new ReadError($"Keine Freigabe für {a.Name}.");
                steps.Add(new(a.Api,a.Name,comparison.Seconds[i],a.Icon));
            }
            if (steps.Count==0) throw new ReadError("Bereits vollständig.");
            var preview = new AutomaticPreview(Guid.NewGuid().ToString("N"),Timer.GetUtcNow().AddMinutes(5),steps.ToArray(),rows.Length);
            lock(autoGate) {
                LoadAutomatic();
                if (job!=null && (job.Status.Running || job.Status.Paused)) {
                    if(job.Owner.SteamId!=account || job.Status.App==app || job.Following?.Any(g=>g.App==app)==true)
                        throw new ReadError("Spiel bereits eingeplant oder Konto geändert.");
                    preview=preview with {BehindApp=job.Status.App,Position=2+(job.Following?.Length??0),GameName=game.Name};
                } else if(active!=null || job?.Following is {Length:>0})
                    throw new ReadError("Blockierte Warteschlange zuerst leeren.");
                automaticPreview=(account,app,preview);
            }
            return preview;
        },ct);

    internal AutomaticStatus StartAutomatic(ulong account,uint app,string ticket) {
        lock(autoGate) {
            LoadAutomatic();
            if (reader.Account!=account || !UsesSession(app) ||
                automaticPreview is not {} p || p.Account!=account || p.App!=app ||
                p.Preview.Ticket!=ticket || p.Preview.Expires<=Timer.GetUtcNow())
                throw new ReadError("Zeitplan ungültig, abgelaufen oder bereits aktiv.");
            automaticPreview=null;
            var steps=p.Preview.Steps;
            if(p.Preview.BehindApp!=0) {
                if(job==null || job.Owner.SteamId!=account || job.Status.App!=p.Preview.BehindApp ||
                    !(job.Status.Running || job.Status.Paused) || job.Status.App==app ||
                    job.Following?.Any(g=>g.App==app)==true || p.Preview.Position!=2+(job.Following?.Length??0))
                    throw new ReadError("Warteschlange geändert. Bitte neu prüfen.");
                Save(Notify(job with {Following=[.. job.Following??[],new(app,p.Preview.GameName!,steps,p.Preview.GameTotal)]},"queued",p.Preview.GameName,app));
                return StatusFor(account);
            }
            if(active!=null || job?.Status.Paused==true || job?.Following is {Length:>0})
                throw new ReadError("Warteschlange geändert. Bitte neu prüfen.");
            Save(Notify(new(1,new(botName!,account),new(app,true,0,steps.Length,steps[0].Name,
                Timer.GetUtcNow().AddSeconds(steps[0].Seconds),GameTotal:p.Preview.GameTotal,
                Notices:job?.Owner.SteamId==account?job.Status.Notices:null),steps,steps[0].Seconds),"started",p.Preview.GameName));
            Launch(false);
            return job!.Status;
        }
    }

    internal AutomaticStatus EditWaiting(ulong account,uint app,uint target,string action) {
        lock(autoGate) {
            LoadAutomatic();
            if(job==null || job.Owner.SteamId!=account || job.Status.App!=app || job.Following==null)
                throw new ReadError("Warteschlange oder Konto geändert.");
            var list=job.Following.ToList();
            int index=list.FindIndex(g=>g.App==target);
            if(index<0) throw new ReadError("Spiel nicht mehr in der Warteschlange.");
            if(action=="remove") list.RemoveAt(index);
            else {
                int next=action switch {"earlier"=>index-1,"later"=>index+1,_=>-1};
                if(next<0 || next>=list.Count) throw new ReadError("Ungültige Position.");
                (list[next],list[index])=(list[index],list[next]);
            }
            automaticPreview=null;
            Save(job with {Following=list.Count==0?null:list.ToArray()});
            return StatusFor(account);
        }
    }

    private void Launch(bool reconcile) {
        active=new();
        _=RunAutomatic(job!,active,reconcile);
    }

    internal void ResumeAutomatic(ulong account) {
        lock(autoGate) {
            if (active!=null || account==0 || reader.Account!=account ||
                SavedStatus() is not {} saved || saved.Account!=account || !saved.Status.Paused || saved.Status.ManualPause) return;
            Launch(true);
        }
    }

    private Interruption[] Interrupted(AutomaticStatus state,string reason) =>
        [.. state.Interruptions??[],new(Timer.GetUtcNow(),reason)];

    internal AutomaticStatus ManualControl(ulong account,uint app,bool resume) {
        lock(autoGate) {
            LoadAutomatic();
            if (job==null || account==0 || account!=reader.Account || job.Owner.SteamId!=account || job.Status.App!=app)
                throw new ReadError("Auftrag gehört zu einem anderen Spiel oder Konto.");
            if (resume) {
                if (active!=null || !job.Status.Paused || !job.Status.ManualPause || !UsesSession(app))
                    throw new ReadError("Keine manuelle Pause oder Steam-Sitzung verfügbar.");
                Launch(true);
            } else {
                if (active==null || !job.Status.Running || job.Status.Next==null || job.AwaitingReadback)
                    throw new ReadError("Pausieren ist nur während der Wartezeit möglich.");
                PauseAutomatic("Manuell pausiert",true);
            }
            return StatusFor(account);
        }
    }

    internal void PauseAutomatic(string reason,bool manual=false) {
        lock(autoGate) {
            automaticPreview=null;
            if (active==null || job==null) return;
            var source=active;
            active=null;
            var now=Timer.GetUtcNow();
            var s=job.Status;
            int seconds=s.Next is {} next ? Math.Clamp((int)Math.Ceiling((next-now).TotalSeconds),1,job.RemainingSeconds)
                : job.RemainingSeconds;
            var paused=job with { RemainingSeconds=seconds,Status=s with {Running=false,Paused=true,
                ManualPause=manual||s.ManualPause,Interruptions=Interrupted(s,reason),Next=null,Message=reason,PausedAt=s.Paused?s.PausedAt:now,ResumedAt=null,PauseReason=reason} };
            paused=Notify(paused,manual?"manual":"paused",reason);
            try { Save(paused); }
            catch(Exception e) {
                job=paused;
                if(manual) throw;
                AutomaticLog?.Invoke($"{botName}: Pause konnte nicht gespeichert werden ({e.GetType().Name}).");
            } finally {source.Cancel();}
        }
    }

    private SavedSchedule Terminal(string reason) => job! with {Status=job.Status with {
        Running=false,Paused=false,ManualPause=false,Next=null,Message=reason,EndedAt=Timer.GetUtcNow()}};

    internal void StopAutomatic(ulong? account=null,uint? app=null,bool includeWaiting=true) {
        lock(autoGate) {
            LoadAutomatic();
            if (job==null || (account.HasValue && (account!=job.Owner.SteamId || app!=job.Status.App)))
                throw new ReadError("Auftrag gehört zu einem anderen Spiel oder Konto.");
            if(!includeWaiting && job.Following is {Length:>0})
                throw new ReadError("Weitere Spiele eingeplant. Bitte die gesamte Warteschlange bestätigen.");
            automaticPreview=null;
            if (!job.Status.Running && !job.Status.Paused && job.Following is not {Length:>0}) return;
            var source=active;
            active=null;
            var stopped=Notify(Terminal("Manuell gestoppt") with {Following=null},"stopped");
            try {Save(stopped);}
            catch {
                job=stopped with {Status=stopped.Status with {Message="Stopp nicht gespeichert. Vor Neustart Speicher prüfen."}};
                throw;
            } finally {source?.Cancel();}
        }
    }

    private void Checkpoint(CancellationTokenSource source) {
        lock(autoGate) {
            if (source!=active || job?.Status.Next is not {} due || job.AwaitingReadback) return;
            int seconds=Math.Clamp((int)Math.Ceiling((due-Timer.GetUtcNow()).TotalSeconds),1,job.RemainingSeconds);
            if (seconds==job.RemainingSeconds) return;
            try { Save(job with {RemainingSeconds=seconds}); }
            catch(Exception e) {
                AutomaticLog?.Invoke($"{botName}: Restzeit nicht gespeichert ({e.GetType().Name}).");
                PauseAutomatic("Speicherfehler · Restzeit prüfen");
            }
        }
    }

    private async Task<T> RetryRead<T>(Func<CancellationToken,Task<T>> read,CancellationToken stop,Func<bool>? safeToRetry=null) {
        for(int attempt=0;;attempt++) {
            stop.ThrowIfCancellationRequested();
            using var timeout=CancellationTokenSource.CreateLinkedTokenSource(stop);
            timeout.CancelAfter(TimeSpan.FromSeconds(90));
            try { return await read(timeout.Token); }
            catch(Exception e) when (attempt<3 && !stop.IsCancellationRequested && (safeToRetry?.Invoke()??true) &&
                e is TimeoutException or SteamKit2.AsyncJobFailedException or OperationCanceledException or HttpRequestException) {
                int seconds=5 << attempt;
                lock(autoGate) {
                    stop.ThrowIfCancellationRequested();
                    var reason=$"Steam nicht erreichbar · erneute Prüfung in {seconds} s";
                    job=job! with {Status=job.Status with {Message=reason,Next=null}};
                    AutomaticLog?.Invoke($"{botName}: {reason} ({e.GetType().Name}).");
                }
                await RetryDelay(TimeSpan.FromSeconds(seconds),stop);
            }
        }
    }

    private FinishedStep[] Finished(SavedSchedule saved,UnlockStep[] pending,bool sent) {
        var ids=pending.Select(x=>x.Api).ToHashSet(StringComparer.Ordinal);
        return [.. saved.Status.Completed??[],.. saved.Pending.Where(x=>!ids.Contains(x.Api))
            .Select(x=>new FinishedStep(x.Api,x.Name,x.Icon,Timer.GetUtcNow(),!sent || x.Api!=saved.Pending[0].Api))];
    }

    private Task<(UnlockStep[] Steps,int Total)> Reconcile(SavedSchedule saved,CancellationToken ct) {
        ulong account=saved.Owner.SteamId;
        uint app=saved.Status.App;
        return coordinator.Run(account,async () => {
            if (reader.Account!=account || !UsesSession(app))
                throw new ReadError("Konto oder SteamKit-Freigabe geändert.");
            if(!(await Read(account,0,t=>reader.Games(account,t),ct,true)).Any(g=>g.Id==app))
                throw new ReadError("Spiel fehlt in der Bibliothek.");
            var schema=await session!.Read(account,app,ct);
            if (schema.InitialRows!=null) throw new ReadError("Gespeicherte Bitfelder fehlen.");
            var rows=await Read(account,app,t=>reader is SteamReader steam
                ? steam.ReadAchievements(account,app,false,t) : reader.Achievements(account,app,t),ct,true);
            var grant=schema.Permissions(saved.Owner).Achievements.ToHashSet(StringComparer.Ordinal);
            var locked=rows.Where(a=>a.Unlocked==false).Select(a=>a.Api).ToHashSet(StringComparer.Ordinal);
            var names=rows.Select(a=>a.Api).ToHashSet(StringComparer.Ordinal);
            if (names.Count!=rows.Length || rows.Any(a=>a.Unlocked==null) ||
                saved.Pending.Any(x=>!names.Contains(x.Api)) || !locked.IsSubsetOf(grant) ||
                !locked.IsSubsetOf(saved.Pending.Select(x=>x.Api)))
                throw new ReadError("Steam-Status, Schema oder Freigabe geändert. Bitte neu planen.");
            if(saved.AwaitingReadback && locked.Contains(saved.Pending[0].Api))
                throw new ReadError("Letzte Steam-Änderung nicht bestätigt. Kein erneutes Senden. Verlauf prüfen.");
            var icons=rows.ToDictionary(x=>x.Api,x=>x.Icon);
            return (saved.Pending.Where(x=>locked.Contains(x.Api)).Select(x=>x with {Icon=icons[x.Api]}).ToArray(),rows.Length);
        },ct);
    }

    private async Task RunAutomatic(SavedSchedule saved,CancellationTokenSource source,bool reconcile) {
        var stop=source.Token;
        ulong account=saved.Owner.SteamId;
        uint app=saved.Status.App;
        string message="Abgeschlossen";
        try {
            if (reconcile) {
                // Yield so the login callback can release ASF's callback processing loop.
                await Task.Yield();
                var (steps,total)=await RetryRead(ct=>Reconcile(saved,ct),stop);
                lock(autoGate) {
                    stop.ThrowIfCancellationRequested();
                    if(reader.Account!=account) throw new ReadError("Konto geändert.");
                    int delay=steps.Length==0?0:steps[0].Api==saved.Pending[0].Api?saved.RemainingSeconds:steps[0].Seconds;
                    var now=Timer.GetUtcNow();
                    saved=saved with {Following=job!.Following,Pending=steps,AwaitingReadback=false,RemainingSeconds=delay,Status=saved.Status with {
                        Completed=Finished(saved,steps,saved.AwaitingReadback),ManualPause=false,GameTotal=total,
                        Done=saved.Status.Total-steps.Length,Paused=false,Running=steps.Length>0,ResumedAt=now,
                        Message=steps.Length==0?"Abgeschlossen":steps[0].Name,Next=steps.Length==0?null:now.AddSeconds(delay)}};
                    saved=ProgressNotices(saved,true);
                    if (steps.Length>0) Save(saved);
                    else job=saved;
                }
            }
            var remaining=saved.Pending.Select(s=>s.Api).ToHashSet(StringComparer.Ordinal);
            while(saved.Pending.Length>0) {
                var step=saved.Pending[0];
                stop.ThrowIfCancellationRequested();
                using (Timer.CreateTimer(_=>Checkpoint(source),null,CheckpointInterval,CheckpointInterval))
                    await WaitStep(TimeSpan.FromSeconds(saved.RemainingSeconds),stop).ConfigureAwait(false);
                lock(autoGate) {
                    stop.ThrowIfCancellationRequested();
                    job=saved with {Following=job!.Following,RemainingSeconds=1,Status=saved.Status with {Notices=job!.Status.Notices,Next=null,Message="Prüfe "+step.Name}};
                }
                bool sent=false;
                void BeforeSend() {
                    lock(autoGate) {
                        stop.ThrowIfCancellationRequested();
                        Save(job! with {AwaitingReadback=true});
                        sent=true;
                    }
                }
                try {
                    await RetryRead(async ct=>{
                        var preview=await SteamChange(account,"auto","unlock",app,[step.Api],ct,remaining,stop);
                        if (preview.Ticket==null) throw new ReadError("Keine Vorschau.");
                        stop.ThrowIfCancellationRequested();
                        return await SteamChange(account,"auto","confirm",app,[preview.Ticket],ct,remaining,stop,BeforeSend);
                    },stop,()=>!sent);
                } catch(Exception e) when (!stop.IsCancellationRequested && (e is ProgressChanged || sent)) {
                    // Resolve ambiguous writes by reading only. Never resend an unconfirmed operation.
                    var (steps,total)=await RetryRead(ct=>Reconcile(saved with {AwaitingReadback=sent},ct),stop);
                    lock(autoGate) {
                        stop.ThrowIfCancellationRequested();
                        if(steps.Length>=saved.Pending.Length) throw new ReadError("Steam-Status erneut geändert. Bitte neu planen.");
                        var now=Timer.GetUtcNow();
                        int delay=steps.Length==0?0:steps[0].Api==step.Api?1:steps[0].Seconds;
                        saved=saved with {Following=job!.Following,Pending=steps,RemainingSeconds=delay,Status=saved.Status with {
                            Completed=Finished(saved,steps,sent),GameTotal=total,
                            Done=saved.Status.Total-steps.Length,Running=steps.Length>0,Message=steps.FirstOrDefault()?.Name??"Abgeschlossen",
                            Next=steps.Length==0?null:now.AddSeconds(delay)}};
                        remaining=steps.Select(x=>x.Api).ToHashSet(StringComparer.Ordinal);
                        saved=ProgressNotices(saved);
                        if(steps.Length>0) Save(saved);
                        else job=saved;
                    }
                    continue;
                }
                remaining.Remove(step.Api);
                lock(autoGate) {
                    stop.ThrowIfCancellationRequested();
                    var rest=saved.Pending[1..];
                    var next=rest.FirstOrDefault();
                    saved=saved with {Following=job!.Following,Pending=rest,RemainingSeconds=next?.Seconds??0,Status=saved.Status with {
                        Completed=Finished(saved,rest,true),Done=saved.Status.Done+1,Message=next?.Name??"Abgeschlossen",Running=next!=null,
                        Next=next==null?null:Timer.GetUtcNow().AddSeconds(next.Seconds)}};
                    saved=ProgressNotices(saved);
                    if(next==null) job=saved;
                    else Save(saved);
                }
            }
        } catch(OperationCanceledException) when(stop.IsCancellationRequested) {
            // The lifecycle handler already persisted the pause or manual stop.
        } catch(ReadError e) {
            message="Angehalten · "+e.Message;
        } catch(Exception e) {
            message=$"Angehalten · {e.GetType().Name}. Steam-Status und Verlauf prüfen.";
        } finally {
            lock(autoGate) {
                if (active==source) {
                    if(message!="Abgeschlossen") AutomaticLog?.Invoke($"{botName} · App {app} · {message}");
                    if (reader.Account==0 && job!.Pending.Length>0) PauseAutomatic("Steam offline");
                    else {
                        active=null;
                        var terminal=message=="Abgeschlossen"?Notify(Terminal(message),"complete"):Notify(Terminal(message),"error",message);
                        try {
                            automaticPreview=null;
                            if(message=="Abgeschlossen" && terminal.Pending.Length==0 && terminal.Following is [var first,..]) {
                                // Replace the head atomically. A crash before this commit rechecks the old
                                // readback, a crash afterwards resumes the new game with its full delay.
                                var next=new AutomaticStatus(first.App,false,0,first.Steps.Length,"Steam-Prüfung",
                                    Paused:true,GameTotal:first.Total,Notices:terminal.Status.Notices);
                                Save(new(1,terminal.Owner,next,first.Steps,first.Steps[0].Seconds,
                                    Following:terminal.Following.Length==1?null:terminal.Following[1..]));
                                if(reader.Account==account) Launch(true);
                            } else Save(terminal);
                        }
                        catch(Exception e) {
                            job=terminal with {Status=terminal.Status with {Message="Endstatus nicht gespeichert. Speicher prüfen."}};
                            AutomaticLog?.Invoke($"{botName}: Zeitplanfehler ({e.GetType().Name}).");
                        }
                    }
                }
                source.Dispose();
            }
        }
    }
}
