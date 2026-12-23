using System.Text.Json;
using System.Text.Json.Serialization;

namespace ASFAchievementManager;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record PluginConfig {
    public bool Enabled { get; init; } = true;
    public bool LogBotEvents { get; init; }
    public bool AssumeZeroForPortalMissingBlocks { get; init; }
    public bool AssumeZeroForPortalWake { get; init; }
    public uint[]? SteamKitApps { get; init; }

    internal static PluginConfig Read(IReadOnlyDictionary<string, JsonElement>? properties) {
        if (properties is null || !properties.TryGetValue(nameof(ASFAchievementManager), out var section))
            return new();

        var config = section.Deserialize<PluginConfig>() ?? throw new JsonException();
        if (config.SteamKitApps is { } apps && (apps.Contains(0u) || apps.Distinct().Count() != apps.Length))
            throw new JsonException();
        return config;
    }
}
