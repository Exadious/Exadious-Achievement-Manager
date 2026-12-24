using System.Text.Json;
using ArchiSteamFarm.Core;
using ArchiSteamFarm.Plugins.Interfaces;
using ArchiSteamFarm.Steam;

namespace EXAAchievementManager;

public sealed partial class EXAAchievementManager : IASF, IBot, IBotCommand, IBotConnection {
    internal const string StorageId = nameof(EXAAchievementManager);
    internal const string LegacyId = "ASFAchievementManager";
    private string dataFolder = StorageId;

    internal static string ResolveFolder(string root) {
        if (!Directory.Exists(Path.Combine(root, LegacyId))) return StorageId;
        if (Directory.Exists(Path.Combine(root, StorageId)))
            throw new IOException("Conflicting plugin data directories");
        return LegacyId;
    }

    public string Name => "Exadious Achievement Manager";
    public Version Version => typeof(EXAAchievementManager).Assembly.GetName().Version!;

    private readonly Action<string> info;
    private readonly Action<string> warn;
    internal Publisher? Writer { get; private set; }
    internal PluginConfig Config { get; private set; } = new() { Enabled = false };
    internal BotService<Bot> Bots { get; } = new(bot =>
        new(bot.BotName, bot.SteamID is > 0 and var id ? id : null, bot.IsConnectedAndLoggedOn));

    public EXAAchievementManager() : this(
        message => ASF.ArchiLogger.LogGenericInfo(message),
        message => ASF.ArchiLogger.LogGenericWarning(message)) { }

    internal EXAAchievementManager(Action<string> info, Action<string> warn) {
        this.info = info;
        this.warn = warn;
    }

    public Task OnLoaded(CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        info($"{Name} {Version} loaded");
        return Task.CompletedTask;
    }

    public Task OnASFInit(IReadOnlyDictionary<string, JsonElement>? additionalConfigProperties = null,
        CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        try {
            Config = PluginConfig.Read(additionalConfigProperties);
            dataFolder = ResolveFolder(ArchiSteamFarm.SharedInfo.ConfigDirectory);
            if (dataFolder == LegacyId) warn($"{Name} using legacy data directory. Rename it to {StorageId} while ASF is stopped.");
            info($"{Name} enabled={Config.Enabled}");
        } catch (IOException) {
            Config = new() { Enabled = false };
            warn($"{Name} disabled. Both legacy and current data folders exist. Check them before restarting.");
        } catch (JsonException) {
            Config = new() { Enabled = false };
            warn($"{Name} disabled due to invalid configuration in ASF.json");
        }
        try {
            Writer = Config.Enabled ? Publisher.Load(Environment.GetEnvironmentVariable("ASFAM_PUBLISHER_POLICY")) : null;
        } catch (JsonException) {
            Writer = null;
            warn($"{Name} invalid publisher policy. Steam writes disabled.");
        }
        return Task.CompletedTask;
    }

    public Task OnBotInit(Bot bot, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        if (Config.Enabled && Bots.Register(bot) && Config.LogBotEvents)
            info($"{Name} registered {bot.BotName}");
        return Task.CompletedTask;
    }

    public Task OnBotLoggedOn(Bot bot, CancellationToken cancellationToken = default) {
        if (Config.Enabled && bot.IsConnectedAndLoggedOn) For(bot).ResumeAutomatic(bot.SteamID);
        return Task.CompletedTask;
    }

    public Task OnBotDisconnected(Bot bot, SteamKit2.EResult reason, CancellationToken cancellationToken = default) {
        if (libraries.TryGetValue(bot,out var library)) library.PauseAutomatic($"Steam getrennt ({reason})");
        return Task.CompletedTask;
    }

    public Task OnBotDestroy(Bot bot, CancellationToken cancellationToken = default) {
        if (libraries.TryGetValue(bot,out var library)) library.PauseAutomatic("ASF oder Bot beendet");
        // Release references even during shutdown.
        if (Bots.Remove(bot) && Config.LogBotEvents)
            info($"{Name} removed {bot.BotName}");
        return Task.CompletedTask;
    }
}
