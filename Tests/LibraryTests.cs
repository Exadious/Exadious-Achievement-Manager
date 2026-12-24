using ArchiSteamFarm.Steam;
using EXAAchievementManager;
using SteamKit2;
using SteamKit2.Internal;
using Xunit;
using Plugin = EXAAchievementManager.EXAAchievementManager;

public class LibraryTests {
    internal sealed class Fake : ISteamReader {
        public ulong Account { get; set; } = 42;
        public int Loads, Details;
        internal Achievement[]? Sample {get;init;}
        public async Task<Game[]> Games(ulong account, CancellationToken token) {
            Loads++;
            await Task.Yield();
            return Enumerable.Range(1, 10).Select(i => new Game((uint)i, $"Portal Game {i} ({account})", i, null)).ToArray();
        }
        public Task<Achievement[]> Achievements(ulong account, uint app, CancellationToken token) {
            Details++;
            if(Sample!=null) return Task.FromResult(Sample);
            return Task.FromResult<Achievement[]>([new("WIN", "Sieg", "Ziel", "", "", true, true,
                DateTimeOffset.FromUnixTimeSeconds(123), null)]);
        }
        public Task<Statistic[]> Stats(ulong account, uint app, CancellationToken token) =>
            Task.FromResult<Statistic[]>([new(1, "Kills", "Int32", 5, 5)]);
    }

    [Fact]
    public void MapsLibraryWithoutInventingPlaytime() {
        var games = SteamReader.MapGames(new() { games = {
            new() { appid = 2, name = "Z" }, new() { appid = 1, name = "A", playtime_forever = 0, has_dlc = true },
            new() { appid = 2 }, new() { appid = -1 }
        } });
        Assert.Equal(2, games.Length);
        Assert.Equal(new Game(1,"A",0,true), games[0]);
        Assert.Null(games[1].Minutes);
    }

    [Fact]
    public void JoinsByKeyAndPreservesUnknown() {
        CPlayer_GetGameAchievements_Response schema = new() {
            schema_hash = 42, groups = { new() { groupid = 1, dlcappid = 7 } },
            achievements = {
                new() { internal_key = 2, internal_name = "A" },
                new() { internal_key = 1, internal_name = "B", hidden = true, groupid = 1, icon = "abc" },
                new() { internal_key = 3, internal_name = "C" }
            }
        };
        CPlayer_GetUserAchievements_Response user = new() { schema_hash = 42,
            achievements = { new() { internal_key = 1, unlocked = true, unlock_time = 100 },
                new() { internal_key = 3, unlocked = false } } };
        var rows = SteamReader.MapAchievements(schema, user);
        Assert.Null(rows[0].Unlocked);
        Assert.True(rows[1].Hidden);
        Assert.Equal(7u, rows[1].Dlc);
        Assert.Equal("abc", rows[1].Icon);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(100), rows[1].UnlockedUtc);
        Assert.False(rows[2].Unlocked);
        user.schema_hash++;
        Assert.Throws<ReadError>(() => SteamReader.MapAchievements(schema, user));
    }

    [Fact]
    public void DecodesBinarySchemaAndExcludesAchievementBits() {
        var root = new KeyValue("10");
        var stats = new KeyValue("stats");
        root.Children.Add(stats);
        foreach (var id in new[] { "1", "2", "3", "4" }) {
            var field = new KeyValue(id);
            field.Children.Add(new("name", "value" + id));
            field.Children.Add(new("type", id));
            stats.Children.Add(field);
        }
        using var buffer = new MemoryStream();
        root.SaveToStream(buffer, true);
        var rows = StatDecoder.Decode(new() { schema = buffer.ToArray(), stats = {
            new() { stat_id = 1, stat_value = uint.MaxValue },
            new() { stat_id = 2, stat_value = BitConverter.SingleToUInt32Bits(2.5f) },
            new() { stat_id = 3, stat_value = BitConverter.SingleToUInt32Bits(-1.5f) },
            new() { stat_id = 4, stat_value = 7 }, new() { stat_id = 5, stat_value = 10 }
        } }, 10);
        Assert.Equal(4, rows.Length);
        Assert.Equal(-1, Assert.IsType<int>(rows[0].Value));
        Assert.Equal("value2", rows[1].Name);
        Assert.Equal(2.5f, rows[1].Value);
        Assert.Equal(-1.5f, rows[2].Value);
        Assert.Null(rows[3].Value);
        Assert.Equal(10u, rows[3].Raw);
    }

    [Fact]
    public async Task SearchPageAndSort() {
        var lib = new Library(new Fake());
        Assert.Contains("Seite 2/2", await lib.Execute(["search","pOrTaL","Game","--page","2"], default));
        Assert.Contains("1 Einträge", await lib.Execute(["search","10"], default));
        Assert.Contains("\n10 ·", await lib.Execute(["games","time"], default));
        Assert.Contains("Portal Game 2", await lib.Execute(["game","2"], default));
        Assert.Contains("keine Einträge", await lib.Execute(["search","missing"], default));
    }

    [Fact]
    public async Task SerializesRequestsAndSeparatesAccounts() {
        var fake = new Fake();
        var lib = new Library(fake);
        var results = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => lib.Execute(["list","2"], default)));
        Assert.All(results, s => Assert.Contains("100 %", s));
        Assert.Equal(1, fake.Loads);
        Assert.Equal(1, fake.Details);
        Assert.Contains("Kills (Int32) = 5", await lib.Execute(["stats","2"], default));
        fake.Account = 43;
        Assert.Contains("(43)", await lib.Execute(["list","2"], default));
        Assert.Equal(2, fake.Details);
        fake.Account = 0;
        await Assert.ThrowsAsync<ReadError>(() => lib.Execute(["games"], default));
    }

    [Theory]
    [InlineData("game 0")]
    [InlineData("games -1")]
    [InlineData("search --page")]
    [InlineData("search")]
    [InlineData("list 999")]
    [InlineData("stats x")]
    [InlineData("list 1 0")]
    public async Task RejectsInvalidRequests(string command) {
        var fake = new Fake();
        await Assert.ThrowsAsync<ReadError>(() => new Library(fake).Execute(command.Split(' '), default));
        Assert.Equal(0, fake.Details);
    }

    [Fact]
    public async Task CancellationSkipsSteam() {
        var fake = new Fake();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new Library(fake).Execute(["games"], new(true)));
        Assert.Equal(0, fake.Loads);
    }

    [Fact]
    public async Task CommandAccess() {
        var plugin = new Plugin(Console.WriteLine, Assert.Fail);
        await plugin.OnASFInit();
        foreach (var access in Enum.GetValues<EBotUserAccess>()) {
            var help = await plugin.OnBotCommand(null!, access, "ach help", ["ACH","help"]);
            Assert.Equal(access is EBotUserAccess.Master or EBotUserAccess.Owner, help != null);
        }
        Assert.Null(await plugin.OnBotCommand(null!, EBotUserAccess.Owner, "other", ["other"]));
    }
}

