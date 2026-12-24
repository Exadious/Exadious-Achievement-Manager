using System.Text.Json;

namespace EXAAchievementManager;

internal sealed record JournalOptions(int Days=0,string? Scope=null,string? Kind=null,string? Inspect=null);
internal sealed record JournalStats(int Stored,int Errors,int Steam,int PendingCleanup,int Limit);

internal sealed record ResultPage<T>(int Page, int Size, int Total, T[] Items) {
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public JournalStats? Summary { get; init; }
    public string? Notice { get; init; }
    public string? Diagnostics { get; init; }
}

internal sealed partial class Library {
    internal static int[] DailyCounts(IEnumerable<DateTimeOffset> times,DateTimeOffset now) {
        var days=new int[30];
        foreach(var time in times) {
            var age=(now.UtcDateTime.Date-time.UtcDateTime.Date).Days;
            if(age is >=0 and <30 && time<=now) days[29-age]++;
        }
        return days;
    }

    internal static object LibraryNumbers(Game[] games) => new {
        Total=games.Length,
        Played=games.Count(g=>g.Minutes>0),
        Missing=games.Count(g=>g.Minutes is null or <0),
        Minutes=games.Where(g=>g.Minutes>0).Sum(g=>(long)g.Minutes!.Value),
        Top=games.Where(g=>g.Minutes>0).OrderByDescending(g=>g.Minutes).ThenBy(g=>g.Id).Take(5).ToArray()
    };

    internal static object GameNumbers(Achievement[] items,DateTimeOffset now) => new {
        Total=items.Length,Unlocked=items.Count(a=>a.Unlocked==true),Unknown=items.Count(a=>a.Unlocked==null),
        Undated=items.Count(a=>a.Unlocked==true && a.UnlockedUtc==null),
        Daily=DailyCounts(items.Where(a=>a.Unlocked==true && a.UnlockedUtc.HasValue).Select(a=>a.UnlockedUtc!.Value),now)
    };
    internal Task<object> View(string area, uint app, int page, int size, string? query, string? filter,
        CancellationToken token, string? sort = null, string? rarity=null, string? visibility=null, string? scope=null, JournalOptions? journal=null) {
        var account = reader.Account;
        return coordinator.Run<object>(account, async () => {
            void Check() {
                if (account != reader.Account) throw new ReadError("Bot-Sitzung geändert.");
            }
            Check();
            var store = new BackupManager(storageRoot!, new(botName!, account), Check);
            var result = await BuildView(store, account, area, app, page, size, query, filter, token, sort, rarity, visibility, scope, journal);
            Check();
            return result;
        }, token);
    }

    private async Task<object> BuildView(BackupManager store, ulong account, string area, uint app, int page,
        int size, string? query, string? filter, CancellationToken token, string? sort, string? rarity, string? visibility, string? scope, JournalOptions? journal) {
        if (page < 1 || size is < 1 or > 100 || query?.Length > 200 || filter?.Length > 32)
            throw new ReadError("Ungültige Seitengröße oder Suchparameter.");
        string text = query?.Trim() ?? "";
        bool Match(string? s) => s?.Contains(text, StringComparison.OrdinalIgnoreCase) == true;
        ResultPage<T> Slice<T>(IEnumerable<T> rows) {
            var values = rows.ToArray();
            long start = ((long)page - 1) * size;
            if (page != 1 && start >= values.Length) throw new ReadError("Seite nicht vorhanden.");
            return new(page, size, values.Length, values.Skip((int)start).Take(size).ToArray());
        }
        if (area is "games" or "game" or "achievements" or "statistics") {
            var games = await Read(account, 0, ct => reader.Games(account, ct), token);
            if (area == "games") {
                var matches = games.Where(g => Match(g.Name) || g.Id.ToString() == text);
                if (filter == "favorites") {
                    var entries = (await store.Load(token)).Games;
                    return Slice(matches.Where(g => entries.GetValueOrDefault(g.Id)?.ContainsKey("favorite") == true));
                }
                return Slice(filter switch {
                    null or "name" => matches,
                    "time" => matches.OrderByDescending(g => g.Minutes),
                    _ => throw new ReadError("Sortierung name, time oder favorites erwartet.")
                });
            }
            var game = games.FirstOrDefault(g => g.Id == app) ?? throw new ReadError("Spiel nicht gefunden.");
            if (area == "game") return game;
            if (area == "statistics") {
                var report = await StatsReport(account, app, token);
                return Slice(report.Display.Where(s => Match(s.Name) || s.Id.ToString() == text)) with {
                    Notice = report.Notice, Diagnostics = report.Diagnostics
                };
            }
            var rows = await Read(account, app, ct => reader.Achievements(account, app, ct), token);
            if(reader is SteamReader && (rarity!=null || sort is "rare" or "common")) {
                var rates=await GlobalRates.Get(app,token);
                rows=rows.Select(a=>a with {GlobalPercent=rates.TryGetValue(a.Api,out var percent)?percent:null}).ToArray();
            }
            var matchesText = rows.Where(a => Match(a.Name) || Match(a.Api) || Match(a.Description));
            var favorites = filter == "favorites" ? (await store.Load(token)).Games.GetValueOrDefault(app) : null;
            var selected = filter switch {
                null or "all" => matchesText,
                "hidden" => matchesText.Where(a => a.Hidden),
                "visible" => matchesText.Where(a => !a.Hidden),
                "unlocked" => matchesText.Where(a => a.Unlocked == true),
                "locked" => matchesText.Where(a => a.Unlocked == false),
                "unknown" => matchesText.Where(a => a.Unlocked == null),
                "favorites" => matchesText.Where(a => favorites?.ContainsKey("achievement:" + a.Api) == true),
                _ => throw new ReadError("Unbekannter Achievement-Filter.")
            };
            selected = rarity switch {
                null or "all" => selected,
                "ultra" => selected.Where(a=>a.GlobalPercent<1),
                "rare" => selected.Where(a=>a.GlobalPercent is >=1 and <10),
                "normal" => selected.Where(a=>a.GlobalPercent is >=10 and <50),
                "common" => selected.Where(a=>a.GlobalPercent>=50),
                "missing" => selected.Where(a=>a.GlobalPercent==null),
                _ => throw new ReadError("Unbekannte Seltenheit.")
            };
            selected = visibility switch {
                null or "all" => selected,
                "hidden" => selected.Where(a=>a.Hidden),
                "visible" => selected.Where(a=>!a.Hidden),
                _ => throw new ReadError("Ungültige Sichtbarkeit.")
            };
            selected = scope switch {
                null or "all" => selected,
                "dlc" => selected.Where(a=>a.Dlc>0),
                "base" => selected.Where(a=>a.Dlc is null or 0),
                _ => throw new ReadError("Ungültiger DLC-Filter.")
            };
            selected = sort switch {
                "rare" => selected.OrderBy(a=>a.GlobalPercent??101),
                "common" => selected.OrderByDescending(a=>a.GlobalPercent),
                null or "default" => selected,
                "name" => selected.OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase),
                "time" => selected.OrderByDescending(a => a.UnlockedUtc),
                "api" => selected.OrderBy(a => a.Api, StringComparer.OrdinalIgnoreCase),
                _ => throw new ReadError("Unbekannte Sortierung.")
            };
            return new { HasRates=rows.Any(a=>a.GlobalPercent!=null), Total = rows.Length, Unlocked = rows.Count(a => a.Unlocked == true),
                Preview = rows.FirstOrDefault(a => a.Preview != null)?.Preview,
                Unknown = rows.Count(a => !a.Unlocked.HasValue), Results = Slice(selected) };
        }

        var data = await store.Load(token);
        if (area == "dashboard") {
            var history = data.History.AsEnumerable().Reverse().Take(8).ToArray();
            object? library=null, progress=null;
            var now=Timer.GetUtcNow();
            try {
                var games=await Read(account,0,ct=>reader.Games(account,ct),token);
                library=LibraryNumbers(games);
                if(app!=0 && games.Any(g=>g.Id==app)) {
                    var items=await Read(account,app,ct=>reader.Achievements(account,app,ct),token);
                    progress=GameNumbers(items,now);
                }
            } catch(Exception e) when (!token.IsCancellationRequested && e is ReadError or TimeoutException or HttpRequestException or SteamKit2.AsyncJobFailedException or OperationCanceledException) {
                // Keep local activity and backup controls available when Steam is unavailable.
            }
            return new {
                Library=library,Progress=progress,AsOfUtc=now,
                Activity=DailyCounts(data.History.Select(h=>h.Utc),now),
                ManagedGames = data.Games.Count,
                FavoriteGames = data.Games.Count(g => g.Value.ContainsKey("favorite")),
                BackupCount = Math.Min(BackupManager.Limit, data.Backups.Count),
                OlderBackups = Math.Max(0,data.Backups.Count-BackupManager.Limit),
                PendingCleanup = data.PendingRemoval?.Count??0,
                LastBackupUtc = data.Backups.LastOrDefault()?.Utc,
                RecentApps = data.History.AsEnumerable().Reverse().Where(h => h.Error == null && h.Before != h.After)
                    .Select(h => h.App).Distinct().Take(8).ToArray(),
                RecentEvents = history.Select(h => new { h.Utc, h.App, h.Action, h.Field, h.Error })
            };
        }
        var options=journal??new();
        if(options.Days is not (0 or 1 or 7 or 30 or 90) || options.Scope is not (null or "all" or "bot" or "game"))
            throw new ReadError("Ungültiger Zeitraum oder Umfang.");
        var since=options.Days==0?DateTimeOffset.MinValue:Timer.GetUtcNow().AddDays(-options.Days);
        bool Included(uint id,DateTimeOffset time) => time>=since && (app==0 || app==id) &&
            (options.Scope!="bot" || id==0) && (options.Scope!="game" || id!=0);
        var retained=data.Backups.AsEnumerable().Reverse().Take(BackupManager.Limit).ToArray();
        if(area=="backups") {
            if(options.Inspect is {} raw) {
                if(!Guid.TryParseExact(raw,"N",out var id) || !retained.Any(b=>b.Id==id && (app==0 || b.App==app)))
                    throw new ReadError("Backup unbekannt.");
                var backup=await store.Get(data,id,token);
                return new {
                    Id=raw,backup.Info.App,backup.Info.Kind,backup.Info.Utc,
                    GameName=backup.Steam?.Game.Name, Games=backup.Games.Count,
                    Fields=backup.Games.Values.Sum(x=>x.Count), Events=backup.History.Length,
                    Achievements=backup.Steam?.Achievements.Length,
                    Unlocked=backup.Steam?.Achievements.Count(a=>a.Unlocked==true),
                    Unknown=backup.Steam?.Achievements.Count(a=>a.Unlocked==null),
                    Statistics=backup.Steam?.Statistics.Length
                };
            }
            if(options.Kind is not (null or "all" or "auto" or "manual" or "steam-before" or "import"))
                throw new ReadError("Ungültiger Sicherungstyp.");
            var matches=retained.Where(b=>Included(b.App,b.Utc) && (options.Kind is null or "all" || b.Kind==options.Kind)
                && (Match(b.Id.ToString("N")) || Match(b.Kind) || Match(b.App.ToString())));
            if(filter=="oldest") matches=matches.Reverse();
            else if(filter is not (null or "latest")) throw new ReadError("Ungültige Sortierung.");
            return Slice(matches.Select(b=>new { Id=b.Id.ToString("N"),b.Utc,b.App,b.Kind,
                Oldest=b.Id==retained[^1].Id && retained.Length==BackupManager.Limit })) with {
                Summary=new(retained.Length,0,retained.Count(b=>b.Kind=="steam-before"),data.PendingRemoval?.Count??0,BackupManager.Limit)
            };
        }
        if (area == "history") {
            var history = data.History.AsEnumerable().Reverse().Where(h => Included(h.App,h.Utc) &&
                (Match(h.Action) || Match(h.Field) || Match(h.Error) || Match(h.Before) || Match(h.After)
                || Match(h.BackupId?.ToString("N")) || Match(h.App.ToString())));
            bool Steam(HistoryEntry h)=>h.Action.StartsWith("steam-",StringComparison.Ordinal);
            history=options.Kind switch {
                null or "all"=>history,
                "steam"=>history.Where(Steam),
                "local"=>history.Where(h=>!Steam(h)),
                "linked"=>history.Where(h=>retained.Any(b=>b.Id==h.BackupId)),
                "changes"=>history.Where(h=>h.Error==null && h.Before!=h.After),
                _=>throw new ReadError("Ungültiger Ereignistyp.")
            };
            history = filter switch {
                null or "latest" => history,
                "errors" => history.Where(h => h.Error != null),
                "oldest" => history.Reverse(),
                _ => throw new ReadError("Ungültiger Verlaufsfilter.")
            };
            return Slice(history.Select(h => new { h.Utc, h.App, h.Action, h.Field, h.Before, h.After,
                BackupId = h.BackupId?.ToString("N"), HasBackup=retained.Any(b=>b.Id==h.BackupId), h.Error })) with {
                Summary=new(data.History.Count,data.History.Count(h=>h.Error!=null),data.History.Count(Steam),0,BackupManager.HistoryLimit)
            };
        }
        var fields = data.Games.GetValueOrDefault(app) ?? [];
        return area switch {
            "local" => Slice(fields.Where(p => Match(p.Key)).OrderBy(p => p.Key)),
            "profiles" => Slice(fields.Where(p => p.Key.StartsWith("profile:", StringComparison.Ordinal) && Match(p.Key[8..]))
                .Select(p => new { Name = p.Key[8..], Profile = JsonSerializer.Deserialize<Profile>(p.Value, JsonStorage.Options) })),
            "times" => Slice(fields.Where(p => p.Key.StartsWith("time:", StringComparison.Ordinal) && Match(p.Key[5..]))
                .Select(p => new { Api = p.Key[5..], LocalNoteUtc = p.Value })),
            _ => throw new ReadError("Unbekannter Datenbereich.")
        };
    }
}
