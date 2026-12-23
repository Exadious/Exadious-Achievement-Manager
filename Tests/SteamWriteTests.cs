using System.Net;
using System.Text.Json;
using ASFAchievementManager;
using Xunit;

public sealed class SteamWriteTests : IDisposable {
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("asfam-writes-");
    private readonly FakeSession session = new();
    private readonly Library lib;
    public SteamWriteTests() {
        lib = new(session, "Demo", root.FullName, session);
    }
    public void Dispose() => root.Delete(true);
    private sealed class Clock : TimeProvider {
        internal DateTimeOffset Now = DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow() => Now;
    }

    [Fact]
    public async Task ExpiredPreviewCannotWrite() {
        var clock = new Clock();
        var service = new Library(session,"Demo",root.FullName,session,clock);
        var plan = await service.SteamChange(42,"web","unlock",7,["A"],default);
        clock.Now = clock.Now.AddMinutes(2);
        await Assert.ThrowsAsync<ReadError>(() => service.SteamChange(42,"web","confirm",7,[plan.Ticket!],default));
        Assert.Equal(0,session.Calls);
    }
    private Task<AccountData> State() => new JsonStorage(BackupManager.Folder(root.FullName, new("Demo",42)))
        .Read<AccountData>("state.json",default);
    private Task<SteamResult> Run(string action, params string[] args) =>
        lib.SteamChange(42,"web",action,7,args,default);

    private sealed class FakeSession : ISteamReader, IPublisher {
        public ulong Account { get; set; } = 42;
        internal bool Unlocked, Ignore, Fail, Revoke;
        internal int Calls, Score = 2;
        internal Func<Task>? BeforeSend;
        internal static readonly Grant Policy = new(7,"Demo","42",["A","B"],["score","ratio"],1,0);
        public Grant? Find(Owner o, uint app) => Revoke || app != 7 || o != new Owner("Demo",42) ? null : Policy;
        public Task<Game[]> Games(ulong a,CancellationToken t) => Task.FromResult<Game[]>([new(7,"Test",10,false)]);
        public Task<Achievement[]> Achievements(ulong a,uint app,CancellationToken t) =>
            Task.FromResult<Achievement[]>([new("A","A","","","",false,Unlocked,null,null),
                new("B","B","","","",true,false,null,null)]);
        public Task<Statistic[]> Stats(ulong a,uint app,CancellationToken t) =>
            Task.FromResult<Statistic[]>([new(3,"score","Int32",Score,(uint)Score),new(4,"ratio","Float",1f,1065353216)]);
        public async Task Send(Owner o,uint app,Change[] changes,CancellationToken t) {
            Calls++;
            if (BeforeSend != null) await BeforeSend();
            if (Fail) throw new HttpRequestException("secret not to log");
            if (Ignore) return;
            foreach (var c in changes) {
                if (c.Name == "A") Unlocked = c.Value == 1;
                if (c.Name == "score") Score = (int)c.Value;
            }
        }
    }

    [Fact]
    public async Task UnlockAndResetRequireFreshConfirmationAndBackup() {
        var preview = await Run("unlock","A");
        Assert.False(session.Unlocked);
        Assert.Equal(0,session.Calls);
        session.BeforeSend = async () => {
            var state = await State();
            Assert.Equal("steam-before",state.Backups.Last().Kind);
            Assert.NotNull(state.History.Last().Error);
            var store = new BackupManager(root.FullName,new("Demo",42),()=>{});
            var saved = await store.Get(state,state.Backups.Last().Id,default);
            Assert.Equal(session.Unlocked,saved.Steam!.Achievements[0].Unlocked);
        };
        await Run("confirm",preview.Ticket!);
        Assert.True(session.Unlocked);
        await Assert.ThrowsAsync<ReadError>(()=>Run("confirm",preview.Ticket!));
        var reset = await Run("reset","A");
        await Run("confirm",reset.Ticket!);
        Assert.False(session.Unlocked);
        Assert.Equal(2,session.Calls);
        Assert.Null((await State()).History.Last().Error);
        await Assert.ThrowsAsync<ReadError>(()=>lib.Execute(["undo"],default));
    }

    [Fact]
    public async Task VerifiesStatAndRefreshesCache() {
        await lib.Execute(["stats","7"],default);
        var plan = await Run("setstat","3","14");
        await Run("confirm",plan.Ticket!);
        Assert.Contains("= 14",await lib.Execute(["stats","7"],default));
        var entry=(await State()).History.Last();
        Assert.Equal("2",entry.Before);
        Assert.Equal("14",entry.After);
        Assert.Null(entry.Error);
    }

    [Theory]
    [InlineData("setstat","4","5")]
    [InlineData("setstat","3","-1")]
    [InlineData("setstat","3","2147483648")]
    [InlineData("setstat","3","2")]
    [InlineData("unlock","A","A")]
    [InlineData("unlock","A","UNKNOWN")]
    public async Task InvalidBatchDoesNotWrite(string action,string first,string second) {
        await Assert.ThrowsAsync<ReadError>(()=>Run(action,first,second));
        Assert.Equal(0,session.Calls);
    }

    [Fact]
    public async Task StaleOrCrossChannelTicketCannotWrite() {
        var plan = await Run("setstat","3","42");
        await Assert.ThrowsAsync<ReadError>(()=>lib.SteamChange(42,"command", "confirm",7,[plan.Ticket!],default));
        session.Score=10;
        await Assert.ThrowsAsync<ReadError>(()=>Run("confirm",plan.Ticket!));
        plan=await Run("unlock","A");
        session.Revoke=true;
        await Assert.ThrowsAsync<ReadError>(()=>Run("confirm",plan.Ticket!));
        session.Account=43;
        await Assert.ThrowsAsync<ReadError>(()=>Run("unlock","A"));
        Assert.Equal(0,session.Calls);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task NeverReportsUnverifiedSuccess(bool fail) {
        var plan=await Run("unlock","A");
        session.Fail=fail;
        session.Ignore=true;
        var error=await Assert.ThrowsAsync<ReadError>(()=>Run("confirm",plan.Ticket!));
        Assert.Contains("0/1",error.Message);
        var record=(await State()).History.Last();
        Assert.NotNull(record.Error);
        Assert.DoesNotContain("secret",record.Error);
    }

    [Fact]
    public async Task PartialResultJournaledPerField() {
        var plan=await Run("unlock","A","B");
        var error=await Assert.ThrowsAsync<ReadError>(()=>Run("confirm",plan.Ticket!));
        Assert.Contains("1/2",error.Message);
        var entries=(await State()).History;
        Assert.Null(entries[^2].Error);
        Assert.NotNull(entries[^1].Error);
    }

    [Fact]
    public async Task MissingGrantOrInvalidPolicyFailsClosed() {
        Assert.Null(Publisher.Load(null));
        Assert.Throws<JsonException>(()=>Publisher.Load("""[{"App":7,"Bot":"Demo","SteamId64":"42","Achievements":["A"],"Statistics":[]}]"""));
        var readerOnly=new Library(session,"Demo",root.FullName);
        await Assert.ThrowsAsync<ReadError>(()=>readerOnly.SteamChange(42,"web","unlock",7,["A"],default));
        Assert.Equal(0,session.Calls);
    }

    private sealed class Capture : HttpMessageHandler {
        internal int Calls;
        internal string Reply = "{}";
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req,CancellationToken token) {
            Calls++;
            Assert.Equal(HttpMethod.Post,req.Method);
            Assert.Equal("https://partner.steam-api.com/ISteamUserStats/SetUserStatsForGame/v1/",req.RequestUri!.AbsoluteUri);
            Assert.Equal("test-key",req.Headers.GetValues("x-webapi-key").Single());
            var form=await req.Content!.ReadAsStringAsync(token);
            Assert.Contains("steamid=42&appid=7&count=2",form);
            Assert.Contains("name%5B0%5D=A&value%5B0%5D=1",form);
            Assert.Contains("name%5B1%5D=B&value%5B1%5D=1",form);
            Assert.DoesNotContain("test-key",form);
            return new(HttpStatusCode.OK) { Content = new StringContent(Reply) };
        }
    }

    [Fact]
    public async Task RealAdapterBuildsOnlyAuthorizedPublisherRequests() {
        var handler=new Capture();
        using var http=new HttpClient(handler);
        var writer=new Publisher([FakeSession.Policy],http,_=>"test-key",()=>true);
        Change[] batch=[new("A",1,"locked","free"),new("B",1,"locked","free")];
        await writer.Send(new("Demo",42),7,batch,default);
        await Assert.ThrowsAsync<ReadError>(()=>writer.Send(new("Demo",43),7,batch,default));
        await Assert.ThrowsAsync<ReadError>(()=>writer.Send(new("Demo",42),8,batch,default));
        Assert.Equal(1,handler.Calls);
        handler.Reply = """{"response":{"success":false}}""";
        await Assert.ThrowsAsync<ReadError>(()=>writer.Send(new("Demo",42),7,batch,default));
    }
}
