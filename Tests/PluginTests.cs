using System.Text.Json;
using Xunit;
using Plugin = EXAAchievementManager.EXAAchievementManager;
using EXAAchievementManager;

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
    public void BrandUsesExaIdentity() {
        var plugin = new Plugin(Console.WriteLine, Assert.Fail);
        Assert.Equal("Exadious Achievement Manager",plugin.Name);
        Assert.Equal("EXAAchievementManager",Plugin.StorageId);
        Assert.Equal("/EXAAchievementManager",plugin.WebPath);
        Assert.Equal("/Api/EXAAchievementManager",ManagerController.Root);
    }

    [Fact]
    public void UpgradePreservesLegacyConfigurationAndDetectsConflicts() {
        var settings = new Dictionary<string, JsonElement> {
            [Plugin.LegacyId] = JsonSerializer.SerializeToElement(new { Enabled = false })
        };
        Assert.False(PluginConfig.Read(settings).Enabled);
        settings[Plugin.StorageId] = JsonSerializer.SerializeToElement(new { Enabled = true });
        Assert.Throws<JsonException>(() => PluginConfig.Read(settings));
        var root = Directory.CreateTempSubdirectory();
        try {
            Assert.Equal(Plugin.StorageId, Plugin.ResolveFolder(root.FullName));
            root.CreateSubdirectory(Plugin.LegacyId);
            Assert.Equal(Plugin.LegacyId, Plugin.ResolveFolder(root.FullName));
            root.CreateSubdirectory(Plugin.StorageId);
            Assert.Throws<IOException>(() => Plugin.ResolveFolder(root.FullName));
        } finally { root.Delete(true); }
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{\"Enabled\":1}")]
    [InlineData("{\"Enable\":true}")]
    public async Task InvalidSectionDisablesPlugin(string json) {
        List<string> warnings = [];
        var plugin = new Plugin(Assert.Fail, warnings.Add);
        await plugin.OnASFInit(new Dictionary<string, JsonElement> {
            ["EXAAchievementManager"] = JsonSerializer.Deserialize<JsonElement>(json)
        });
        Assert.False(plugin.Config.Enabled);
        Assert.Single(warnings);
    }

    [Fact]
    public async Task ReadsPluginSection() {
        var plugin = new Plugin(Console.WriteLine, Assert.Fail);
        await plugin.OnASFInit(new Dictionary<string, JsonElement> {
            ["EXAAchievementManager"] = JsonSerializer.SerializeToElement(new { Enabled = false, LogBotEvents = true })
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
