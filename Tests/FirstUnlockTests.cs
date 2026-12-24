using EXAAchievementManager;
using SteamKit2;
using SteamKit2.Internal;
using Xunit;

public sealed class FirstUnlockTests {
    private static SessionSchema Create(int width=32, bool protect=false, int variant=0, uint unlocked=0, bool portal=false,
        bool assume=false, bool verify=false) {
        var root = new KeyValue("620");
        var stats = new KeyValue("stats");
        root.Children.Add(stats);
        var rows = new List<Achievement>();
        for(int i=0;i<51;i++) {
            if(i==0 || i==width) stats.Children.Add(new KeyValue((10+i+variant).ToString()){
                Children={new("type","ACHIEVEMENTS"),new("bits")}});
            string api=i==0 ? BitPreview.Wake : $"api{i}";
            rows.Add(new(api,api,"","","",false,null,null,null));
            var bit=new KeyValue((i<width?i+(portal?1:0):i-width).ToString()){Children={new("name",api)}};
            if(protect && i==0) bit.Children.Add(new("permission","1"));
            stats.Children.Last()["bits"].Children.Add(bit);
        }
        using var buffer = new MemoryStream();
        root.SaveToStream(buffer,true);
        var data=new CPlayer_GetUserStats_Response {schema=buffer.ToArray(),crc_stats=0};
        var trace=new StatTrace();
        trace.Observe(data,new(){game_id=620,eresult=(int)EResult.OK,schema=data.schema,crc_stats=0},620);
        var progress=new CPlayer_GetAchievementsProgress_Response {
            achievement_progress={new(){appid=620,total=51,unlocked=unlocked}}
        };
        if (verify) {
            var empty=new CMsgClientGetUserStatsResponse {game_id=620,eresult=(int)EResult.OK,schema=data.schema,crc_stats=0};
            trace.ObserveMinimal(data,empty);
            trace.ObserveProbe(data,data,empty);
        }
        var session=SessionSchema.FirstUnlock(data,620,trace,rows.ToArray(),progress,assume);
        if(portal && unlocked==0) {
            var resolved=AchievementStates.FromProgress(rows.ToArray(),progress,620);
            var preview=BitPreview.Attach(resolved,620,data,trace,progress)[0].Preview!;
            Assert.Contains("0xFFFFFFFE",preview.Mapping);
            Assert.Contains("0x00000000 → 0x00000002",preview.Mapping);
            Assert.Contains("0x00000001 → 0x00000003",preview.Mapping);
        }
        Assert.Empty(data.stats);
        return session;
    }

    [Fact]
    public void MinimalReplyPreservesRealValueAndBlocksZeroAssumption() {
        var original=new CPlayer_GetUserStats_Response {schema=[1],crc_stats=0};
        var empty=new CMsgClientGetUserStatsResponse {game_id=620,eresult=(int)EResult.OK,schema=[1],crc_stats=0};
        var trace=new StatTrace();
        trace.Observe(original,empty,620);
        trace.ObserveProbe(original,original,empty);
        Assert.False(trace.AllEmpty);
        var minimal=new CMsgClientGetUserStatsResponse {game_id=620,eresult=(int)EResult.OK,schema=[1],crc_stats=0,
            stats={new(){stat_id=0,stat_value=1}}};
        Assert.True(trace.ObserveMinimal(original,minimal));
        Assert.False(trace.AllEmpty);
        Assert.Equal(1u,Assert.Single(AchievementStates.Merge(original,minimal,620).stats).stat_value);
    }

    [Fact]
    public void MinimalQueryOmitsBothOptionalFields() {
        var request=new CMsgClientGetUserStats();
        SessionHandler.ConfigureRead(request,42,620,null);
        Assert.Equal(42ul,request.steam_id_for_user);
        Assert.Equal(620ul,request.game_id);
        Assert.False(request.ShouldSerializecrc_stats());
        Assert.False(request.ShouldSerializeschema_local_version());
    }

    [Fact]
    public void SimulateWeckrufOnlyAfterOptInAndEmptyProbes() {
        SessionSchema Sim(bool opt,bool verified,bool protect=false,uint count=0) =>
            Create(31,protect,-10,count,true,opt,verified);
        Assert.False(new PluginConfig().AssumeZeroForPortalWake);
        Assert.Null(Sim(false,true).InitialProof);
        Assert.Null(Sim(true,false).InitialProof);
        Assert.Null(Sim(true,true,true).InitialProof);
        Assert.Null(Sim(true,true,false,1).InitialProof);
        var session=Sim(true,true);
        Assert.Contains("überschrieben",session.InitialNotice);
        Assert.Equal(BitPreview.Wake,Assert.Single(session.Permissions(new("Demo",42)).Achievements));
        var stat=Assert.Single(session.Build(42,620,[new(BitPreview.Wake,1,"gesperrt","frei")]).stats);
        Assert.Equal(0u,stat.stat_id);
        Assert.Equal(2u,stat.stat_value);
    }

    [Fact]
    public void PortalEmptyBlockSimulatesBothCasesWithoutGrant() {
        var schema=Create(width:31,variant:-10,portal:true);
        var grant=schema.Permissions(new("Demo",42));
        Assert.Empty(grant.Achievements);
        Assert.Contains("Bit 0",grant.FirstUnlockStatus);
        Assert.Throws<ReadError>(()=>schema.Build(42,620,[new(BitPreview.Wake,1,"gesperrt","frei")]));
    }

    [Theory]
    [InlineData(0u,2u)]
    [InlineData(1u,3u)]
    [InlineData(0xFFFFFFFDu,0xFFFFFFFFu)]
    public void PortalPreservesBitZeroOnlyWithExplicitEvidence(uint original,uint expected) {
        var bits=new KeyValue("bits");
        for(int i=1;i<=31;i++) bits.Children.Add(new KeyValue(i.ToString()){
            Children={new("name",i==1?BitPreview.Wake:$"api{i}")}});
        var field=new KeyValue("0"){Children={new("type","4"),bits}};
        var root=new KeyValue("620"){Children={new KeyValue("stats"){Children={field}}}};
        using var buffer=new MemoryStream();
        root.SaveToStream(buffer,true);
        var data=new CPlayer_GetUserStats_Response {schema=buffer.ToArray(),crc_stats=123,stats={new(){stat_value=original}}};
        Assert.Throws<ReadError>(()=>SessionSchema.Parse(data,620));
        data.stats[0].stat_id=0;
        var schema=SessionSchema.Parse(data,620);
        var change=Assert.Single(schema.Build(42,620,[new(BitPreview.Wake,1,"gesperrt","frei")]).stats);
        Assert.True(change.ShouldSerializestat_id());
        Assert.Equal(0u,change.stat_id);
        Assert.Equal(expected,change.stat_value);
        Assert.Equal(2u,original ^ change.stat_value);
        data.stats.Add(new(){stat_id=0,stat_value=1});
        Assert.Throws<ReadError>(()=>SessionSchema.Parse(data,620));
    }

    [Theory]
    [InlineData(31,false,0)]
    [InlineData(32,true,0)]
    [InlineData(32,false,1)]
    public void RefuseAmbiguousProtectedOrNonempty(int width,bool protect,int count) {
        var session=Create(width,protect,unlocked:(uint)count);
        Assert.Null(session.InitialProof);
        Assert.Empty(session.Permissions(new("Demo",42)).Achievements);
    }

    private sealed class Fake : ISessionStore,ISteamReader {
        public ulong Account=>42;
        public bool Enabled(uint app)=>app==620;
        internal int Variant,Calls;
        public Task<SessionSchema> Read(ulong a,uint app,CancellationToken t)=>Task.FromResult(Create(variant:Variant));
        public Task<Game[]> Games(ulong a,CancellationToken t)=>Task.FromResult<Game[]>([new(620,"Portal 2",1,false)]);
        public Task<Statistic[]> Stats(ulong a,uint app,CancellationToken t)=>Task.FromResult<Statistic[]>([]);
        public Task<Achievement[]> Achievements(ulong a,uint app,CancellationToken t)=>
            Task.FromResult<Achievement[]>([new(BitPreview.Wake,"Weckruf","","","",false,Calls>0,null,null)]);
        public Task Store(ulong a,uint app,SessionSchema schema,Change[] changes,CancellationToken t) {
            var body=schema.Build(a,app,changes);
            var stat=Assert.Single(body.stats);
            Assert.Equal(10u,stat.stat_id);
            Assert.Equal(1u,stat.stat_value);
            Assert.True(body.ShouldSerializecrc_stats());
            Calls++;
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task RevalidateBeforeSendingSingleBitToFake() {
        var root=Directory.CreateTempSubdirectory("asfam-first-");
        try {
            var fake=new Fake();
            var lib=new Library(fake,"Demo",root.FullName,session:fake);
            var grant=await lib.Permission(620,default);
            Assert.True(grant!.FirstUnlockOnly);
            Assert.Equal(BitPreview.Wake,Assert.Single(grant.Achievements));
            Task<SteamResult> Run(string action,string api)=>lib.SteamChange(42,"command:1",action,620,[api],default);
            await Assert.ThrowsAsync<ReadError>(()=>Run("reset",BitPreview.Wake));
            await Assert.ThrowsAsync<ReadError>(()=>Run("unlock","api1"));
            var p=await Run("unlock",BitPreview.Wake);
            Assert.Contains("Erstfreischaltung",p.Message);
            fake.Variant++;
            await Assert.ThrowsAsync<ReadError>(()=>Run("confirm",p.Ticket!));
            fake.Variant=0;
            p=await Run("unlock",BitPreview.Wake);
            Assert.Equal(0,fake.Calls);
            await Run("confirm",p.Ticket!);
            await Assert.ThrowsAsync<ReadError>(()=>Run("confirm",p.Ticket!));
            Assert.Equal(1,fake.Calls);
        } finally {root.Delete(true);}
    }
}
