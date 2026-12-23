using ASFAchievementManager;
using SteamKit2;
using SteamKit2.Internal;
using Xunit;

public sealed class AutomaticPortalTests {
    private sealed class SimulatedSteam : ISteamReader, ISessionStore {
        public ulong Account => 4242;
        internal readonly List<string> Sent=[];
        internal readonly CPlayer_GetUserStats_Response Data=new(){crc_stats=1};
        private readonly Achievement[] rows;

        internal SimulatedSteam() {
            var fields = new KeyValue("stats");
            var root = new KeyValue("620"){Children={fields}};
            rows=UnlockOrder.Portal()[0].Keys.Order(StringComparer.Ordinal)
                .Select(id=>new Achievement(id,id,"","","",false,null,null,null)).ToArray();
            for(int i=1;i<=rows.Length;i++) {
                if(i==1 || i==32) {
                    fields.Children.Add(new KeyValue((i/32).ToString()){
                        Children={new("type","ACHIEVEMENTS"),new("bits")}});
                    Data.stats.Add(new(){stat_id=(uint)i/32,stat_value=0});
                }
                fields.Children.Last()["bits"].Children.Add(new KeyValue((i%32).ToString()){
                    Children={new("name",rows[i-1].Api)}});
            }
            using var buffer = new MemoryStream();
            root.SaveToStream(buffer,true);
            Data.schema=buffer.ToArray();
        }
        public bool Enabled(uint app)=>app==620;
        public Task<Game[]> Games(ulong a,CancellationToken t)=>Task.FromResult<Game[]>([new(620,"Portal 2",1,false)]);
        public Task<Achievement[]> Achievements(ulong a,uint app,CancellationToken t)=>
            Task.FromResult(AchievementStates.FromBits(rows,Data,app));
        public Task<Statistic[]> Stats(ulong a,uint app,CancellationToken t)=>Task.FromResult<Statistic[]>([]);
        public Task<SessionSchema> Read(ulong a,uint app,CancellationToken t)=>Task.FromResult(SessionSchema.Parse(Data,app));
        public Task Store(ulong account,uint app,SessionSchema schema,Change[] changes,CancellationToken token) {
            var field=Assert.Single(schema.Build(account,app,changes).stats);
            Data.stats.Single(s=>s.stat_id==field.stat_id).stat_value=field.stat_value;
            Data.crc_stats++;
            Sent.Add(Assert.Single(changes).Name);
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task CompleteScheduleAcrossBothBlocks() {
        var root=Directory.CreateTempSubdirectory("asfam-auto-");
        try {
            var steam=new SimulatedSteam();
            List<int> waits=[];
            var lib=new Library(steam,"Demo",root.FullName,session:steam) {
                WaitStep=(delay,_)=>{waits.Add((int)delay.TotalSeconds);return Task.CompletedTask;}
            };
            var order=UnlockOrder.PortalSchedule();
            var preview=await lib.PrepareAutomatic(steam.Account,620,order,default);
            Assert.Empty(steam.Sent);
            lib.StartAutomatic(steam.Account,620,preview.Ticket);
            for(int i=0;i<3000 && lib.StatusFor(steam.Account).Running;i++) await Task.Delay(10);
            var result=lib.StatusFor(steam.Account);
            Assert.True(!result.Running && result.Done==51,result.Message);
            Assert.Equal(order.Order.Select(x=>x.Api),steam.Sent);
            Assert.Equal(order.Seconds,waits);
            Assert.Equal(0xFFFFFFFEu,steam.Data.stats[0].stat_value);
            Assert.Equal(0xFFFFFu,steam.Data.stats[1].stat_value);
        } finally {root.Delete(true);}
    }
}
