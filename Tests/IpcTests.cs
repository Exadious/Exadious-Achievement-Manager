using System.Text.Json;
using ArchiSteamFarm.Steam;
using EXAAchievementManager;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using Plugin = EXAAchievementManager.EXAAchievementManager;

public sealed class IpcTests : IDisposable {
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("asfam-ipc-");
    private readonly LibraryTests.Fake reader = new();
    [Fact]
    public void PercentagesRespectZeroAndRejectInvalidData() {
        var rates=GlobalRates.Parse("""{"achievementpercentages":{"achievements":[{"name":"A","percent":0},{"name":"B","percent":"74.6"},{"name":"C","percent":101},{"name":"X","percent":"NaN"},{"name":"Y","percent":-1}]}}""");
        Assert.Equal(2,rates.Count);
        Assert.Equal(0,rates["A"]);
        Assert.Equal(74.6,rates["B"]);
        Assert.Empty(GlobalRates.Parse("{}"));
    }

    [Theory]
    [InlineData("ultra","rare","A")]
    [InlineData("rare","rare","B")]
    [InlineData("normal","rare","C")]
    [InlineData("common","rare","D")]
    [InlineData("missing","rare","E")]
    [InlineData("all","rare","ABCDE")]
    [InlineData("all","common","DCBAE")]
    public async Task CombinedAchievementFacets(string rarity,string sort,string expected) {
        var sample=new double?[]{0,1,10,50,null,5}.Select((p,i)=>
            new Achievement(((char)('A'+i)).ToString(),"Game","Search me","","",i!=5,false,null,9){GlobalPercent=p}).ToArray();
        var lib=new Library(new LibraryTests.Fake {Sample=sample},"Demo",root.FullName);
        var page=JsonSerializer.SerializeToElement(await lib.View("achievements",1,1,20,"search","locked",default,sort,rarity,"hidden","dlc"));
        Assert.Equal(expected,string.Concat(page.GetProperty("Results").GetProperty("Items").EnumerateArray().Select(x=>x.GetProperty("Api").GetString())));
        await Assert.ThrowsAsync<ReadError>(()=>lib.View("achievements",1,1,20,null,null,default,rarity:"invalid"));
    }

    [Fact]
    public void DashboardUsesUtcCalendarDaysAndIgnoresFutureEvents() {
        var now=DateTimeOffset.Parse("2026-12-23T00:01:00Z");
        var days=Library.DailyCounts([now,now.ToOffset(TimeSpan.FromHours(-8)),now.AddMinutes(-2),
            now.AddDays(-29),now.AddDays(-30),now.AddMinutes(2)],now);
        Assert.Equal(30,days.Length);
        Assert.Equal(4,days.Sum());
        Assert.Equal(2,days[29]);
        Assert.Equal(1,days[28]);
        Assert.Equal(1,days[0]);
    }

    [Fact]
    public void DashboardSeparatesMissingTimesFromZeroAndHandlesLargeLibraries() {
        var summary=JsonSerializer.SerializeToElement(Library.LibraryNumbers([
            new(1,"A",null,null),new(2,"B",0,null),new(3,"C",int.MaxValue,null),new(4,"D",200,null)]));
        Assert.Equal(1,summary.GetProperty("Missing").GetInt32());
        Assert.Equal(2,summary.GetProperty("Played").GetInt32());
        Assert.Equal(2147483847L,summary.GetProperty("Minutes").GetInt64());
        Assert.Equal("C",summary.GetProperty("Top")[0].GetProperty("Name").GetString());
    }

    [Fact]
    public async Task DashboardLimitsTopGamesAndOnlyReadsSelectedGame() {
        var lib=Service;
        var home=JsonSerializer.SerializeToElement(await lib.View("dashboard",0,1,8,null,null,default));
        Assert.Equal(5,home.GetProperty("Library").GetProperty("Top").GetArrayLength());
        Assert.Equal(0,reader.Details);
        var selected=JsonSerializer.SerializeToElement(await lib.View("dashboard",1,1,8,null,null,default));
        Assert.Equal(1,selected.GetProperty("Progress").GetProperty("Unlocked").GetInt32());
        Assert.Equal(1,reader.Details);
    }

    [Fact]
    public void DashboardKeepsUnknownAndUndatedAchievementsSeparate() {
        var now=DateTimeOffset.UtcNow;
        Achievement a=new("A","A","","","",false,true,null,null);
        var summary=JsonSerializer.SerializeToElement(Library.GameNumbers([a,a with {Unlocked=null},a with {UnlockedUtc=now}],now));
        Assert.Equal(1,summary.GetProperty("Undated").GetInt32());
        Assert.Equal(1,summary.GetProperty("Unknown").GetInt32());
        Assert.Equal(2,summary.GetProperty("Unlocked").GetInt32());
        Assert.Equal(1,summary.GetProperty("Daily")[29].GetInt32());
    }

    [Fact]
    public async Task BackupInspectionIsReadOnlyAndScoped() {
        var lib=Service;
        await lib.Execute(["backup"],default);
        var id=(await lib.Execute(["backup","1"],default)).Split(' ')[1];
        var list=JsonSerializer.SerializeToElement(await lib.View("backups",0,1,1,id[..8],"oldest",default,journal:new(7,"game","manual")));
        Assert.Equal(1,list.GetProperty("Total").GetInt32());
        Assert.Equal(2,list.GetProperty("Summary").GetProperty("Stored").GetInt32());
        var before=reader.Details;
        var info=JsonSerializer.SerializeToElement(await lib.View("backups",1,1,1,null,null,default,journal:new(Inspect:id)));
        Assert.Equal(1,info.GetProperty("Unlocked").GetInt32());
        Assert.Equal(1,info.GetProperty("Statistics").GetInt32());
        Assert.Equal(before,reader.Details);
        await Assert.ThrowsAsync<ReadError>(()=>lib.View("backups",2,1,1,null,null,default,journal:new(Inspect:id)));
        reader.Account=43;
        await Assert.ThrowsAsync<ReadError>(()=>lib.View("backups",0,1,1,null,null,default,journal:new(Inspect:id)));
    }

    [Fact]
    public async Task HistoryLinksDisappearAfterDeletion() {
        var lib=Service;
        var id=(await lib.Execute(["backup"],default)).Split(' ')[1];
        async Task<int> Count(string kind) => JsonSerializer.SerializeToElement(await lib.View("history",0,1,10,id,null,default,
            journal:new(1,"bot",kind))).GetProperty("Total").GetInt32();
        Assert.Equal(1,await Count("linked"));
        await lib.Execute(["backup-delete",id,"confirm"],default);
        Assert.Equal(0,await Count("linked"));
        Assert.Equal(2,await Count("local"));
        await Assert.ThrowsAsync<ReadError>(()=>lib.View("backups",0,1,1,null,null,default,journal:new(Inspect:id)));
    }

    [Theory]
    [InlineData("history",3,"bot","all")]
    [InlineData("backups",0,"wrong","all")]
    [InlineData("history",0,"all","wrong")]
    [InlineData("backups",0,"all","wrong")]
    public async Task InvalidJournalFilterFailsClosed(string area,int days,string scope,string kind) {
        await Assert.ThrowsAsync<ReadError>(()=>Service.View(area,0,1,20,null,null,default,journal:new(days,scope,kind)));
    }

    private Library Service => new(reader, "Demo", root.FullName);
    public void Dispose() => root.Delete(true);

    [Fact]
    public void TargetPermissionIsNotInheritedFromOrigin() {
        Assert.False(Plugin.CanTarget(EBotUserAccess.Master, false, 1, _ => EBotUserAccess.Operator));
        Assert.False(Plugin.CanTarget(EBotUserAccess.Master, false, 0, _ => EBotUserAccess.Master));
        Assert.False(Plugin.CanTarget(EBotUserAccess.None, true, 1, _ => EBotUserAccess.Owner));
        Assert.True(Plugin.CanTarget(EBotUserAccess.Master, false, 1, _ => EBotUserAccess.Master));
        Assert.True(Plugin.CanTarget(EBotUserAccess.Owner, false, 0, _ => throw new Exception()));
    }

    [Fact]
    public void ExactBotLookupFailsClosedForAmbiguousNames() {
        var bots = new BotService<object>(_ => new("Demo", null, false));
        var first = new object();
        bots.Register(first);
        Assert.Same(first, bots.Find("Demo"));
        Assert.Null(bots.Find("demo"));
        bots.Register(new());
        Assert.Null(bots.Find("Demo"));
    }

    [Fact]
    public async Task DisabledAndUnknownBotsReturnErrors() {
        var plugin = new Plugin(Console.WriteLine, Assert.Fail);
        var controller = new ManagerController(plugin);
        Assert.Equal(503, Assert.IsType<ObjectResult>(controller.Bots()).StatusCode);
        await plugin.OnASFInit();
        Assert.IsType<OkObjectResult>(controller.Bots());
        Assert.Equal(404, Assert.IsType<ObjectResult>(await controller.Games("Unknown")).StatusCode);
        Assert.Equal(400, Assert.IsType<ObjectResult>(await controller.GameData("Demo", 0, "statistics")).StatusCode);
    }

    [Fact]
    public async Task CommandInfoUsesExactApiOrLocalizedName() {
        Assert.Contains("Sieg", await Service.Execute(["info","1","win"], default));
        Assert.Contains("WIN", await Service.Execute(["info","1","Sieg"], default));
        await Assert.ThrowsAsync<ReadError>(() => Service.Execute(["info","1","S"], default));
        Assert.Contains("restore", CommandHelp.Get(["backup"]));
    }

    [Fact]
    public async Task TypedPagingAndAchievementFilters() {
        var lib = Service;
        var page = Assert.IsType<ResultPage<Game>>(await lib.View("games", 0, 2, 3, "portal", "time", default));
        Assert.Equal(10, page.Total);
        Assert.Equal(7u, page.Items[0].Id);
        var view = JsonSerializer.SerializeToElement(await lib.View("achievements", 1, 1, 20, "win", "locked", default));
        Assert.Equal(1, view.GetProperty("Unlocked").GetInt32());
        Assert.Equal(0, view.GetProperty("Results").GetProperty("Total").GetInt32());
        var values = Assert.IsType<ResultPage<StatLine>>(await lib.View("statistics", 1, 1, 10, "kill", null, default));
        Assert.Equal(5, Assert.Single(values.Items).Value);
        Assert.Equal(1, reader.Loads);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 101)]
    [InlineData(int.MaxValue, 100)]
    public async Task RejectsInvalidPages(int page, int size) =>
        await Assert.ThrowsAsync<ReadError>(() => Service.View("games", 0, page, size, null, null, default));

    [Fact]
    public async Task FavoriteFiltersUseOnlySelectedAccountAndApp() {
        var lib = Service;
        await lib.Execute(["favorite","1","on"], default);
        await lib.Execute(["favorite","1","WIN","on"], default);
        var games = Assert.IsType<ResultPage<Game>>(await lib.View("games",0,1,20,null,"favorites",default));
        Assert.Equal(1u, Assert.Single(games.Items).Id);
        foreach (var app in new uint[] {1,2}) {
            var view = JsonSerializer.SerializeToElement(await lib.View("achievements",app,1,20,null,"favorites",default,"time"));
            Assert.Equal(app == 1 ? 1 : 0, view.GetProperty("Results").GetProperty("Total").GetInt32());
        }
        await Assert.ThrowsAsync<ReadError>(() => lib.View("achievements",1,1,20,null,null,default,"bad"));
        var errors = JsonSerializer.SerializeToElement(await lib.View("history",0,1,20,null,"errors",default));
        Assert.Equal(0,errors.GetProperty("Total").GetInt32());
    }

    [Fact]
    public async Task IpcAndCommandsShareStateAndProtectIdentity() {
        var op = new LocalOperation("42", ["1","on"]).Parse("favorite");
        await Service.Execute(op.Args, default, op.Account);
        Assert.Contains("favorite", await Service.Execute(["local","1"], default));
        var dashboard = JsonSerializer.SerializeToElement(await Service.View("dashboard", 0, 1, 8, null, null, default));
        Assert.Equal(1, dashboard.GetProperty("FavoriteGames").GetInt32());
        var backups = JsonSerializer.SerializeToElement(await Service.View("backups", 1, 1, 10, null, null, default));
        string id = backups.GetProperty("Items")[0].GetProperty("Id").GetString()!;
        var preview = new LocalOperation("42", [id]).Parse("restore");
        Assert.Contains("confirm", await Service.Execute(preview.Args, default, preview.Account));
        var confirmed = new LocalOperation("42", [id], true).Parse("restore");
        reader.Account = 43;
        await Assert.ThrowsAsync<ReadError>(() => Service.Execute(confirmed.Args, default, confirmed.Account));
        reader.Account = 42;
        await Service.Execute(confirmed.Args, default, confirmed.Account);
        Assert.DoesNotContain("favorite", await Service.Execute(["local","1"], default));
    }

    [Theory]
    [InlineData("exit")]
    [InlineData("bot")]
    [InlineData("import")]
    [InlineData("restore")]
    [InlineData("undo")]
    public void RejectsUnsupportedOrEmbeddedConfirmation(string action) =>
        Assert.Throws<ReadError>(() => new LocalOperation("42", ["abc", "confirm"]).Parse(action));

    [Fact]
    public void DeleteNeedsExplicitConfirmation() {
        var request = new LocalOperation("42", ["1","delete","Plan"]);
        Assert.Throws<ReadError>(() => request.Parse("profile"));
        Assert.Equal("confirm", (request with { Confirm = true }).Parse("profile").Args.Last());
    }
}
