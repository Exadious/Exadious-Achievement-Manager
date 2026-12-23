using System.Text.Json;
using Xunit;
using Plugin = ASFAchievementManager.ASFAchievementManager;
using ASFAchievementManager;

public class PluginTests {
    [Fact]
    public async Task InitializesWithDefaults() {
        List<string> logs = [];
        var plugin = new Plugin(logs.Add, Assert.Fail);
        await plugin.OnLoaded();
        await plugin.OnASFInit();
        Assert.True(plugin.Config.Enabled);
        Assert.False(plugin.Config.LogBotEvents);
        Assert.Empty(plugin.Bots.List());
        Assert.Contains(plugin.Version.ToString(), logs[0]);
    }

    [Fact]
    public void BrandKeepsExistingInstallationIdentity() {
        var plugin = new Plugin(Console.WriteLine, Assert.Fail);
        Assert.Equal("Exadious Achievement Manager",plugin.Name);
        Assert.Equal("ASFAchievementManager",Plugin.StorageId);
        Assert.Equal("/ASFAchievementManager",plugin.WebPath);
        Assert.Equal("/Api/ASFAchievementManager",ManagerController.Root);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{\"Enabled\":1}")]
    [InlineData("{\"Enable\":true}")]
    public async Task InvalidSectionDisablesPlugin(string json) {
        List<string> warnings = [];
        var plugin = new Plugin(Assert.Fail, warnings.Add);
        await plugin.OnASFInit(new Dictionary<string, JsonElement> {
            ["ASFAchievementManager"] = JsonSerializer.Deserialize<JsonElement>(json)
        });
        Assert.False(plugin.Config.Enabled);
        Assert.Single(warnings);
    }

    [Fact]
    public async Task ReadsPluginSection() {
        var plugin = new Plugin(Console.WriteLine, Assert.Fail);
        await plugin.OnASFInit(new Dictionary<string, JsonElement> {
            ["ASFAchievementManager"] = JsonSerializer.SerializeToElement(new { Enabled = false, LogBotEvents = true })
        });
        Assert.Equal(new PluginConfig { Enabled = false, LogBotEvents = true }, plugin.Config);
    }

    [Fact]
    public async Task CancellationPreventsInitialization() {
        var plugin = new Plugin(Assert.Fail, Assert.Fail);
        await Assert.ThrowsAsync<OperationCanceledException>(() => plugin.OnASFInit(null, new(true)));
        Assert.False(plugin.Config.Enabled);
    }

    private sealed class FakeBot(string name) {
        internal BotInfo State = new(name, null, false);
    }

    [Fact]
    public void TracksLiveStateAndRemovesOnlyOriginalInstance() {
        var service = new BotService<FakeBot>(b => b.State);
        var old = new FakeBot("B");
        Assert.True(service.Register(old));
        Assert.False(service.Register(old));
        old.State = new("B", 42, true);
        Assert.Equal(old.State, Assert.Single(service.List()));
        service.Register(new("B"));
        service.Register(new("A"));
        Assert.True(service.Remove(old));
        Assert.False(service.Remove(old));
        Assert.Equal(new[] { "A", "B" }, service.List().Select(b => b.Name));
        Assert.All(service.List(), b => Assert.Null(b.SteamId64));
    }
}
