using System.Text.Json;
using System.Text.Json.Serialization;

namespace EXAAchievementManager;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record PluginConfig {
    public bool Enabled { get; init; } = true;
    public bool LogBotEvents { get; init; }
    public bool AssumeZeroForPortalMissingBlocks { get; init; }
    public bool AssumeZeroForPortalWake { get; init; }
    public uint[]? SteamKitApps { get; init; }

    internal static PluginConfig Read(IReadOnlyDictionary<string, JsonElement>? properties) {
        if (properties is null) return new();
        bool current = properties.TryGetValue(EXAAchievementManager.StorageId, out var section);
        if (properties.TryGetValue(EXAAchievementManager.LegacyId, out var legacy)) {
            if (current) throw new JsonException();
            section = legacy;
        } else if (!current) return new();

        var config = section.Deserialize<PluginConfig>() ?? throw new JsonException();
        if (config.SteamKitApps is { } apps && (apps.Contains(0u) || apps.Distinct().Count() != apps.Length))
            throw new JsonException();
        return config;
    }
}
