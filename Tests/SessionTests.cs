using ASFAchievementManager;
using SteamKit2;
using SteamKit2.Internal;
using Xunit;

public sealed class SessionTests : IDisposable {
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("asfam-session-");
    public void Dispose() => root.Delete(true);

    private static CPlayer_GetUserStats_Response Response(uint bits = 8, uint crc = 9) {
        var root = new KeyValue("620");
        var fields = new KeyValue("stats");
        root.Children.Add(fields);
        KeyValue Add(KeyValue parent,string id,string api,string type,string permission = "0") {
            var field = new KeyValue(id);
            field.Children.Add(new("name",api));
            field.Children.Add(new("type",type));
            field.Children.Add(new("permission",permission));
            parent.Children.Add(field);
            return field;
        }
        var achievements = Add(fields,"12","block","4");
        var group = new KeyValue("bits");
        achievements.Children.Add(group);
        Add(group,"0","WIN","1");
        Add(group,"31","LAST","1");
        Add(group,"3","PROTECTED","1","2");
        var count = Add(fields,"13","Count","1");
        count.Children.Add(new("min","-10"));
        count.Children.Add(new("max","100"));
        count.Children.Add(new("maxchange","25"));
        Add(fields,"14","Ratio","2");
        Add(fields,"15","Server","1").Children.Add(new("bSetByTrustedGS","1"));
        Add(fields,"16","Avg","3");
        Add(fields,"17","Counter","1").Children.Add(new("incrementonly","1"));
        using var buffer = new MemoryStream();
        root.SaveToStream(buffer,true);
        return new() { crc_stats=crc,schema=buffer.ToArray(),stats={
            new(){stat_id=12,stat_value=bits},new(){stat_id=13,stat_value=5},
            new(){stat_id=14,stat_value=BitConverter.SingleToUInt32Bits(0.5f)},
            new(){stat_id=15,stat_value=1},new(){stat_id=16,stat_value=2},new(){stat_id=17,stat_value=5}
        }};
    }

    [Fact]
    public void MergesBitsAndPreservesProtectedNeighbor() {
        var schema=SessionSchema.Parse(Response(),620);
        var grant=schema.Permissions(new("Demo",42));
        Assert.Equal(new[]{"WIN","LAST"},grant.Achievements);
        Assert.Equal(new[]{"Count","Ratio","Counter"},grant.Statistics);
        var body=schema.Build(42,620,[new("WIN",1,"",""),new("LAST",1,"","")]);
        Assert.Equal(42ul,body.settor_steam_id);
        Assert.Equal(42ul,body.settee_steam_id);
        Assert.Equal(620ul,body.game_id);
        Assert.Equal(9u,body.crc_stats);
        Assert.False(body.explicit_reset);
        Assert.Equal(0x80000009u,Assert.Single(body.stats).stat_value);
        Assert.Equal(12u,body.stats[0].stat_id);
        var reset=SessionSchema.Parse(Response(0x80000009),620).Build(42,620,[new("WIN",0,"","")]);
        Assert.Equal(0x80000008u,Assert.Single(reset.stats).stat_value);
        Assert.Throws<ReadError>(()=>schema.Build(42,620,[new("PROTECTED",0,"","")]));
        Assert.Throws<ReadError>(()=>schema.Build(42,621,[new("WIN",1,"","")]));
    }

    [Fact]
    public void RequiresSchemaAndCrc() {
        var data=Response();
        data.Resetcrc_stats();
        Assert.Throws<ReadError>(()=>SessionSchema.Parse(data,620));
        Assert.Throws<ReadError>(()=>SessionSchema.Parse(new(),620));
    }

    [Fact]
    public void EncodesSignedAndFloatStats() {
        var schema=SessionSchema.Parse(Response(),620);
        var i=schema.StatChange(new(13,"Count","Int32",5),"-4");
        var f=schema.StatChange(new(14,"Ratio","Float",BitConverter.SingleToUInt32Bits(.5f)),"1.25");
        var body=schema.Build(42,620,[i,f]);
        Assert.Equal(unchecked((uint)-4),body.stats[0].stat_value);
        Assert.Equal(1.25f,BitConverter.UInt32BitsToSingle(body.stats[1].stat_value));
    }

    [Theory]
    [InlineData(13,"Count","-11")]
    [InlineData(13,"Count","50")]
    [InlineData(13,"Count","101")]
    [InlineData(14,"Ratio","NaN")]
    [InlineData(14,"Ratio","Infinity")]
    [InlineData(15,"Server","2")]
    [InlineData(16,"Avg","5")]
    [InlineData(17,"Counter","1")]
    public void RejectsUnsupportedOrInvalidStats(int id,string name,string text) {
        var schema=SessionSchema.Parse(Response(),620);
        var s=schema.Statistics.Single(x=>x.Id==id);
        Assert.Throws<ReadError>(()=>schema.StatChange(new(s.Id,name,s.Type,s.Raw),text));
    }

    [Fact]
    public void RequiresExplicitSuccessForTheCorrectApp() {
        var reply=new CMsgClientStoreUserStatsResponse {game_id=620,eresult=(int)EResult.OK};
        SessionHandler.Validate(reply,620);
        Assert.Throws<ReadError>(()=>SessionHandler.Validate(reply,621));
        reply.stats_out_of_date=true;
        Assert.Throws<ReadError>(()=>SessionHandler.Validate(reply,620));
        reply.stats_out_of_date=false;
        reply.eresult=(int)EResult.AccessDenied;
        Assert.Throws<ReadError>(()=>SessionHandler.Validate(reply,620));
        reply.eresult=(int)EResult.OK;
        reply.stats_failed_validation.Add(new(){stat_id=12});
        Assert.Throws<ReadError>(()=>SessionHandler.Validate(reply,620));
    }

    private sealed class Session : ISteamReader, ISessionStore {
        public ulong Account => 42;
        internal uint Bits=8,Crc=9;
        internal int Calls, Reads;
        internal bool Pair;
        internal bool Reject;
        internal bool LostReply;
        internal int Timeouts;
        internal List<uint> History = [];
        public bool Enabled(uint app)=>app==620;
        public Task<Game[]> Games(ulong a,CancellationToken t)=>Task.FromResult<Game[]>([new(620,"Game",1,false)]);
        public Task<Achievement[]> Achievements(ulong a,uint app,CancellationToken t){
            if(Timeouts>0){Timeouts--;throw new TimeoutException();}
            Reads++;
            var rows=new List<Achievement>{new("WIN","Win","","","",false,(Bits&1)!=0,null,null)};
            if(Pair) rows.Add(new("LAST","Last","","","",false,(Bits&0x80000000u)!=0,null,null));
            return Task.FromResult(rows.ToArray());
        }
        public Task<Statistic[]> Stats(ulong a,uint app,CancellationToken t)=>Task.FromResult(StatDecoder.Decode(Response(Bits,Crc),app));
        public Task<SessionSchema> Read(ulong a,uint app,CancellationToken t)=>Task.FromResult(SessionSchema.Parse(Response(Bits,Crc),app));
        public Task Store(ulong account,uint app,SessionSchema schema,Change[] changes,CancellationToken token) {
            var next=Assert.Single(schema.Build(account,app,changes).stats).stat_value;
            if(!Reject) Bits=next;
            History.Add(next);
            Calls++;
            if(LostReply)throw new TimeoutException();
            return Task.CompletedTask;
        }
    }

    private sealed class Multi : ISteamReader, ISessionStore {
        public ulong Account=>42;
        internal Dictionary<uint,Session> GamesById=new() {
            [620]=new(){Pair=true},[621]=new(){Pair=true},[622]=new(){Pair=true}
        };
        internal List<uint> Writes=[];
        public bool Enabled(uint app)=>GamesById.ContainsKey(app);
        public Task<Game[]> Games(ulong a,CancellationToken t)=>Task.FromResult(GamesById.Keys.Select(id=>new Game(id,"Game "+id,1,false)).ToArray());
        public Task<Achievement[]> Achievements(ulong a,uint app,CancellationToken t)=>GamesById[app].Achievements(a,app,t);
        public Task<Statistic[]> Stats(ulong a,uint app,CancellationToken t)=>GamesById[app].Stats(a,app,t);
        public Task<SessionSchema> Read(ulong a,uint app,CancellationToken t)=>GamesById[app].Read(a,app,t);
        public Task Store(ulong a,uint app,SessionSchema schema,Change[] changes,CancellationToken t) {
            Writes.Add(app);
            return GamesById[app].Store(a,app,schema,changes,t);
        }
    }

    private static async Task AddGame(Library lib,uint app,int position) {
        var p=await lib.PrepareAutomatic(42,app,PairOrder(),default);
        Assert.Equal(position,p.Position);
        lib.StartAutomatic(42,app,p.Ticket);
    }

    private static async Task<AutomaticStatus> WaitForEnd(Library lib,uint app) {
        for(int i=0;i<500;i++) {
            var s=lib.StatusFor(42);
            if(s.App==app && s.EndedAt!=null)return s;
            await Task.Delay(10);
        }
        throw new TimeoutException(lib.StatusFor(42).Message);
    }

    [Fact]
    public async Task NotificationsAreBoundedPersistedAndPrivate() {
        var multi=new Multi();
        var lib=new Library(multi,"Demo",root.FullName,session:multi);
        for(int i=0;i<26;i++){
            await AddGame(lib,620,1);
            lib.StopAutomatic(42,620);
        }
        var loaded=new Library(multi,"Demo",root.FullName,session:multi);
        Assert.Null(loaded.StatusFor(43).Notices);
        var events=loaded.StatusFor(42).Notices!;
        Assert.Equal(50,events.Length);
        Assert.Equal(50,events.Select(n=>n.Id).Distinct().Count());
        Assert.Equal("stopped",events[^1].Kind);
        Assert.Empty(multi.Writes);
    }

    [Fact]
    public async Task ThreeGamesPreserveOrderAndManualPauseAcrossRestart() {
        var multi=new Multi();
        var lib=new Library(multi,"Demo",root.FullName,session:multi);
        await AddGame(lib,620,1);
        await AddGame(lib,621,2);
        lib.ManualControl(42,620,false);
        await AddGame(lib,622,3);
        Assert.Throws<ReadError>(()=>lib.EditWaiting(43,620,621,"remove"));
        Assert.Throws<ReadError>(()=>lib.EditWaiting(42,620,620,"remove"));
        Assert.Throws<ReadError>(()=>lib.StopAutomatic(42,620,false));
        lib.EditWaiting(42,620,622,"earlier");
        await Assert.ThrowsAsync<ReadError>(()=>lib.PrepareAutomatic(42,621,PairOrder(),default));
        var waits=new List<int>();
        var loaded=new Library(multi,"Demo",root.FullName,session:multi) {
            WaitStep=(d,t)=>{waits.Add((int)d.TotalSeconds);return Task.CompletedTask;}
        };
        loaded.ResumeAutomatic(42);
        Assert.True(loaded.StatusFor(42).ManualPause);
        Assert.Equal(new uint[]{622,621},loaded.StatusFor(42).Waiting!.Select(g=>g.App));
        multi.GamesById[622].Bits=0x80000008;
        loaded.ManualControl(42,620,true);
        var end=await WaitForEnd(loaded,621);
        Assert.Equal("Abgeschlossen",end.Message);
        Assert.Equal(new uint[]{620,620,622,621,621},multi.Writes);
        var events=end.Notices!;
        Assert.Equal(new uint[]{620,622,621},events.Where(n=>n.Kind=="complete").Select(n=>n.App));
        Assert.Contains(events,n=>n.Kind=="manual");
        Assert.Contains(events,n=>n.Kind=="resumed");
        Assert.Single(events,n=>n.Kind=="earned");
        Assert.Equal(5,events.Count(n=>n.Kind=="unlock"));
        Assert.Equal(new[]{120,300,300,120,300},waits);
        Assert.Null(end.Waiting);
    }

    [Fact]
    public async Task QueueEditsDuringDelaySurviveProgressAndDoNotRestartRemovedGames() {
        var multi=new Multi();
        var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var lib=new Library(multi,"Demo",root.FullName,session:multi){WaitStep=(_,t)=>release.Task.WaitAsync(t)};
        await AddGame(lib,620,1);
        await AddGame(lib,621,2);
        await AddGame(lib,622,3);
        lib.EditWaiting(42,620,621,"later");
        lib.EditWaiting(42,620,621,"remove");
        release.SetResult();
        Assert.Equal("Abgeschlossen",(await WaitForEnd(lib,622)).Message);
        Assert.Equal(new uint[]{620,620,622,622},multi.Writes);
    }

    [Fact]
    public async Task RejectedWriteBlocksFollowingGamesAndStopClearsThem() {
        var multi=new Multi();
        multi.GamesById[620].Reject=true;
        var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var lib=new Library(multi,"Demo",root.FullName,session:multi){WaitStep=(_,t)=>release.Task.WaitAsync(t)};
        await AddGame(lib,620,1);
        await AddGame(lib,621,2);
        release.SetResult();
        var end=await WaitForEnd(lib,620);
        Assert.Equal("error",end.Notices![^1].Kind);
        Assert.DoesNotContain(end.Notices!,n=>n.Kind=="unlock");
        Assert.Equal(621u,Assert.Single(end.Waiting!).App);
        Assert.Equal(620u,Assert.Single(multi.Writes));
        lib.StopAutomatic(42,620);
        var loaded=new Library(multi,"Demo",root.FullName,session:multi);
        loaded.ResumeAutomatic(42);
        Assert.False(loaded.StatusFor(42).Running);
        Assert.Null(loaded.StatusFor(42).Waiting);
    }

    [Fact]
    public async Task QueuedPreviewCannotBecomeStandaloneStart() {
        var multi=new Multi();
        var lib=new Library(multi,"Demo",root.FullName,session:multi);
        await AddGame(lib,620,1);
        var p=await lib.PrepareAutomatic(42,621,PairOrder(),default);
        lib.StopAutomatic();
        Assert.Throws<ReadError>(()=>lib.StartAutomatic(42,621,p.Ticket));
        Assert.Empty(multi.Writes);
    }

    private static Comparison PairOrder() => new(2,[new("LAST",1,1,1),new("WIN",2,2,2)],[120,300]);

    [Fact]
    public void PortalScheduleBoundsAndBreaks() {
        var schedule=UnlockOrder.PortalSchedule();
        Assert.Equal(51,schedule.Seconds.Length);
        Assert.Equal(120,schedule.Seconds[0]);
        Assert.Contains(schedule.Seconds,x=>x>3600);
        Assert.All(schedule.Seconds,s=>Assert.InRange(s,120,6300));
        Assert.Equal(BitPreview.Wake,schedule.Order[0].Api);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AutomaticChecksEveryReadback(bool reject) {
        var s=new Session {Pair=true,Reject=reject};
        List<int> waits=[];
        var lib=new Library(s,"Demo",root.FullName,session:s) {
            WaitStep=(delay,_)=>{waits.Add((int)delay.TotalSeconds);return Task.CompletedTask;}
        };
        var p=await lib.PrepareAutomatic(42,620,PairOrder(),default);
        Assert.Empty(s.History);
        Assert.Throws<ReadError>(()=>lib.StartAutomatic(42,620,"wrong"));
        Assert.Throws<ReadError>(()=>lib.StartAutomatic(42,621,p.Ticket));
        lib.StartAutomatic(42,620,p.Ticket);
        for(int i=0;i<500 && lib.StatusFor(42).Running;i++) await Task.Delay(10);
        Assert.False(lib.StatusFor(42).Running);
        Assert.Equal(reject?0:2,lib.StatusFor(42).Done);
        Assert.Equal(reject?new[]{120}:new[]{120,300},waits);
        Assert.Equal(reject?new[]{0x80000008u}:new[]{0x80000008u,0x80000009u},s.History);
        Assert.Throws<ReadError>(()=>lib.StartAutomatic(42,620,p.Ticket));
    }

    [Fact]
    public async Task StopBeforeFirstWriteAndSkipUnlocked() {
        var s=new Session {Pair=true,Bits=9};
        var lib=new Library(s,"Demo",root.FullName,session:s);
        var p=await lib.PrepareAutomatic(42,620,PairOrder(),default);
        Assert.Equal("LAST",Assert.Single(p.Steps).Api);
        Assert.True(lib.StartAutomatic(42,620,p.Ticket).Running);
        Assert.Throws<ReadError>(()=>lib.StartAutomatic(42,620,p.Ticket));
        lib.StopAutomatic(42,620);
        for(int i=0;i<100 && lib.StatusFor(42).Running;i++) await Task.Delay(10);
        Assert.False(lib.StatusFor(42).Running);
        Assert.Empty(s.History);
    }

    [Fact]
    public async Task AlreadyEarnedAchievementIsSkipped() {
        var s=new Session {Pair=true};
        var lib=new Library(s,"Demo",root.FullName,session:s) {
            WaitStep=(_,_)=>{s.Bits=9;return Task.CompletedTask;}
        };
        var p=await lib.PrepareAutomatic(42,620,PairOrder(),default);
        lib.StartAutomatic(42,620,p.Ticket);
        for(int i=0;i<500 && lib.StatusFor(42).Running;i++) await Task.Delay(10);
        Assert.Equal("Abgeschlossen",lib.StatusFor(42).Message);
        Assert.Equal(0x80000009u,Assert.Single(s.History));
        var finished=lib.StatusFor(42).Completed!;
        Assert.Equal(2,finished.Length);
        Assert.Equal("WIN",Assert.Single(finished,x=>x.AlreadyUnlocked).Api);
    }

    [Fact]
    public async Task RelockedAchievementOutsidePlanStopsSchedule() {
        var s=new Session {Pair=true,Bits=9};
        var lib=new Library(s,"Demo",root.FullName,session:s) {
            WaitStep=(_,_)=>{s.Bits=8;return Task.CompletedTask;}
        };
        var p=await lib.PrepareAutomatic(42,620,PairOrder(),default);
        lib.StartAutomatic(42,620,p.Ticket);
        for(int i=0;i<500 && lib.StatusFor(42).Running;i++) await Task.Delay(10);
        Assert.Contains("Angehalten",lib.StatusFor(42).Message);
        Assert.Empty(s.History);
    }

    [Fact]
    public async Task AbruptRestartUsesLatestSavedSecondsAndIgnoresDowntime() {
        var time=new ScheduleClock();
        var s=new Session {Pair=true};
        var first=new Library(s,"Demo",root.FullName,clock:time,session:s) {
            CheckpointInterval=TimeSpan.FromMilliseconds(20)
        };
        var plan=await first.PrepareAutomatic(42,620,PairOrder(),default);
        first.StartAutomatic(42,620,plan.Ticket);
        time.Now=time.Now.AddSeconds(79);
        var file=Assert.Single(root.GetDirectories("automatic")[0].GetFiles("*.json"));
        var store=new JsonStorage(file.DirectoryName!);
        for(int i=0;i<200 && store.LoadCheckpoint<SavedSchedule>(file.Name)!.RemainingSeconds!=41;i++) await Task.Delay(10);
        var snapshot=root.CreateSubdirectory("crash");
        var copy=snapshot.CreateSubdirectory("automatic");
        file.CopyTo(Path.Combine(copy.FullName,file.Name));
        first.StopAutomatic(42,620);
        time.Now=time.Now.AddDays(1);
        var second=new Library(s,"Demo",snapshot.FullName,clock:time,session:s);
        Assert.Equal(41,second.StatusFor(42).Queue![0].DelaySeconds);
        second.ResumeAutomatic(42);
        for(int i=0;i<200 && second.StatusFor(42).Paused;i++)await Task.Delay(10);
        Assert.Equal(time.Now.AddSeconds(41),second.StatusFor(42).Next);
        second.StopAutomatic(42,620);
        Assert.Empty(s.History);
    }

    [Theory]
    [InlineData(2,true,1)]
    [InlineData(4,false,0)]
    public async Task BoundedRetriesOnlyBeforeSubmission(int failures,bool completed,int calls) {
        var s=new Session {Pair=true,Bits=9};
        List<int> delays=[];
        var lib=new Library(s,"Demo",root.FullName,session:s){
            WaitStep=(_,_)=>Task.CompletedTask,
            RetryDelay=(d,_)=>{delays.Add((int)d.TotalSeconds);return Task.CompletedTask;}
        };
        var plan=await lib.PrepareAutomatic(42,620,PairOrder(),default);
        s.Timeouts=failures;
        lib.StartAutomatic(42,620,plan.Ticket);
        for(int i=0;i<300 && lib.StatusFor(42).Running;i++)await Task.Delay(10);
        Assert.Equal(completed,lib.StatusFor(42).Message=="Abgeschlossen");
        Assert.Equal(calls,s.Calls);
        Assert.Equal(completed?new[]{5,10}:new[]{5,10,20},delays);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AmbiguousWriteOnlyReadsBack(bool rejected) {
        var s=new Session {Pair=true,Bits=9,LostReply=true,Reject=rejected};
        var lib=new Library(s,"Demo",root.FullName,session:s){WaitStep=(_,_)=>Task.CompletedTask};
        var plan=await lib.PrepareAutomatic(42,620,PairOrder(),default);
        lib.StartAutomatic(42,620,plan.Ticket);
        for(int i=0;i<300 && lib.StatusFor(42).Running;i++)await Task.Delay(10);
        Assert.Single(s.History);
        Assert.Equal(rejected?0:1,lib.StatusFor(42).Done);
        Assert.Contains(rejected?"Angehalten":"Abgeschlossen",lib.StatusFor(42).Message);
    }

    [Fact]
    public async Task CorruptScheduleIsReportedAndNotReplaced() {
        var s=new Session {Pair=true};
        var first=new Library(s,"Demo",root.FullName,session:s);
        var plan=await first.PrepareAutomatic(42,620,PairOrder(),default);
        first.StartAutomatic(42,620,plan.Ticket);
        first.StopAutomatic(42,620);
        var file=Assert.Single(root.GetDirectories("automatic")[0].GetFiles("*.json"));
        await File.WriteAllTextAsync(file.FullName,"{");
        var second=new Library(s,"Demo",root.FullName,session:s);
        second.ResumeAutomatic(42);
        Assert.True(second.ScheduleReadFailed);
        Assert.Equal("{",await File.ReadAllTextAsync(file.FullName));
        Assert.Empty(s.History);
    }

    [Fact]
    public async Task InterruptedUnconfirmedWriteIsNotSentAgain() {
        var s=new Session {Pair=true};
        var first=new Library(s,"Demo",root.FullName,session:s);
        var plan=await first.PrepareAutomatic(42,620,PairOrder(),default);
        first.StartAutomatic(42,620,plan.Ticket);
        var file=Assert.Single(root.GetDirectories("automatic")[0].GetFiles("*.json"));
        var storage=new JsonStorage(file.DirectoryName!);
        var saved=storage.LoadCheckpoint<SavedSchedule>(file.Name)!;
        first.StopAutomatic(42,620);
        storage.SaveCheckpoint(file.Name,saved with {AwaitingReadback=true,RemainingSeconds=1});
        var second=new Library(s,"Demo",root.FullName,session:s){WaitStep=(_,_)=>Task.CompletedTask};
        second.ResumeAutomatic(42);
        for(int i=0;i<200 && second.StatusFor(42).EndedAt==null;i++)await Task.Delay(10);
        Assert.Contains("Kein erneutes Senden",second.StatusFor(42).Message);
        Assert.Empty(s.History);
    }

    private sealed class ScheduleClock : TimeProvider {
        internal DateTimeOffset Now=DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow()=>Now;
    }

    [Fact]
    public async Task ManualPauseSurvivesLoginAndRestartUntilConfirmed() {
        var s=new Session {Pair=true};
        var time=new ScheduleClock();
        var first=new Library(s,"Demo",root.FullName,clock:time,session:s);
        var plan=await first.PrepareAutomatic(42,620,PairOrder(),default);
        first.StartAutomatic(42,620,plan.Ticket);
        time.Now=time.Now.AddSeconds(37);
        Assert.Throws<ReadError>(()=>first.ManualControl(42,621,false));
        Assert.True(first.ManualControl(42,620,false).ManualPause);
        first.PauseAutomatic("offline");
        time.Now=time.Now.AddDays(1);
        var second=new Library(s,"Demo",root.FullName,clock:time,session:s);
        second.ResumeAutomatic(42);
        Assert.True(second.StatusFor(42).ManualPause);
        Assert.Throws<ReadError>(()=>second.ManualControl(43,620,true));
        Assert.True(second.ManualControl(42,620,true).Resuming);
        Assert.Throws<ReadError>(()=>second.ManualControl(42,620,true));
        for(int i=0;i<500 && second.StatusFor(42).Paused;i++) await Task.Delay(10);
        var state=second.StatusFor(42);
        Assert.True(state.Running,state.Message);
        Assert.False(state.ManualPause);
        Assert.False(state.Resuming);
        Assert.Equal(time.Now.AddSeconds(83),state.Next);
        Assert.Equal(120,state.Queue![0].IntervalSeconds);
        Assert.Equal("Manuell pausiert",Assert.Single(state.Interruptions!).Reason);
        second.StopAutomatic();
        Assert.Empty(s.History);
    }

    [Fact]
    public async Task SchedulerPausePreservesRemainingTimeAndStopSurvivesRestart() {
        var s=new Session {Pair=true};
        var time=new ScheduleClock();
        var first=new Library(s,"Demo",root.FullName,clock:time,session:s) {
            WaitStep=(d,t)=>d.TotalSeconds==120?Task.CompletedTask:Task.Delay(Timeout.Infinite,t)
        };
        var p=await first.PrepareAutomatic(42,620,PairOrder(),default);
        first.StartAutomatic(42,620,p.Ticket);
        for(int i=0;i<500 && first.StatusFor(42).Done!=1;i++) await Task.Delay(10);
        Assert.Equal(1,first.StatusFor(42).Done);
        time.Now=time.Now.AddMinutes(1);
        first.PauseAutomatic("Scheduler");
        Assert.Null(first.StatusFor(42).Next);
        time.Now=time.Now.AddHours(8);
        var second=new Library(s,"Demo",root.FullName,clock:time,session:s);
        second.ResumeAutomatic(43);
        Assert.True(second.StatusFor(42).Paused);
        second.ResumeAutomatic(42);
        second.ResumeAutomatic(42);
        for(int i=0;i<500 && second.StatusFor(42).Paused;i++) await Task.Delay(10);
        var state=second.StatusFor(42);
        Assert.True(state.Running,state.Message);
        Assert.Equal(time.Now.AddSeconds(240),state.Next);
        var item=Assert.Single(state.Queue!);
        Assert.Equal("WIN",item.Api);
        Assert.Equal(2,item.Position);
        Assert.Equal(state.Next,item.Earliest);
        Assert.Equal(240,item.DelaySeconds);
        Assert.Null(second.StatusFor(43).Queue);
        Assert.Equal("Scheduler",state.PauseReason);
        second.PauseAutomatic("Offline");
        Assert.Null(Assert.Single(second.StatusFor(42).Queue!).Earliest);
        second.StopAutomatic(42,620);
        var third=new Library(s,"Demo",root.FullName,session:s);
        third.ResumeAutomatic(42);
        Assert.Empty(third.StatusFor(42).Queue!);
        Assert.Equal("Manuell gestoppt",third.StatusFor(42).Message);
        Assert.Single(s.History);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task InterruptedProcessRechecksPendingSteps(bool alreadyUnlocked) {
        var s=new Session {Pair=true};
        var first=new Library(s,"Demo",root.FullName,session:s);
        var p=await first.PrepareAutomatic(42,620,PairOrder(),default);
        first.StartAutomatic(42,620,p.Ticket);
        var queue=first.StatusFor(42).Queue!;
        Assert.Equal(new[]{"LAST","WIN"},queue.Select(x=>x.Api));
        Assert.Equal(TimeSpan.FromSeconds(300),queue[1].Earliest-queue[0].Earliest);
        var snapshot=root.CreateSubdirectory("snapshot");
        var folder=snapshot.CreateSubdirectory("automatic");
        var file=Assert.Single(root.GetDirectories("automatic")[0].GetFiles("*.json"));
        file.CopyTo(Path.Combine(folder.FullName,file.Name));
        first.StopAutomatic(42,620);
        if(alreadyUnlocked) s.Bits=0x80000008u;
        List<int> waits=[];
        var next=new Library(s,"Demo",snapshot.FullName,session:s) {
            WaitStep=(d,_)=>{waits.Add((int)d.TotalSeconds);return Task.CompletedTask;}
        };
        Assert.True(next.StatusFor(42).Paused);
        next.ResumeAutomatic(42);
        for(int i=0;i<500 && next.StatusFor(42).EndedAt==null;i++) await Task.Delay(10);
        Assert.Equal("Abgeschlossen",next.StatusFor(42).Message);
        Assert.Equal(2,next.StatusFor(42).Done);
        Assert.Equal(alreadyUnlocked?new[]{300}:new[]{120,300},waits);
        Assert.Equal(alreadyUnlocked?1:2,s.History.Count);
    }

    [Fact]
    public async Task KeylessPreviewRechecksVersionAndVerifiesReadback() {
        var session=new Session();
        var lib=new Library(session,"Demo",root.FullName,session:session);
        Assert.NotNull(await lib.Permission(620,default));
        Assert.Null(await lib.Permission(621,default));
        var preview=await lib.SteamChange(42,"web","unlock",620,["WIN"],default);
        session.Crc++;
        await Assert.ThrowsAsync<ReadError>(()=>lib.SteamChange(42,"web","confirm",620,[preview.Ticket!],default));
        Assert.Equal(0,session.Calls);
        foreach (var action in new[]{"unlock","reset"}) {
            preview=await lib.SteamChange(42,"web",action,620,["WIN"],default);
            var result=await lib.SteamChange(42,"web","confirm",620,[preview.Ticket!],default);
            Assert.Contains("1/1",result.Message);
            int before=session.Reads;
            await lib.View("achievements",620,1,25,null,null,default);
            await lib.View("achievements",620,1,25,null,null,default);
            Assert.Equal(before+1,session.Reads);
        }
        Assert.Equal(2,session.Calls);
        Assert.Equal(8u,session.Bits);
    }
}
