using SteamKit2;
using SteamKit2.Internal;

namespace EXAAchievementManager;

internal static class AchievementStates {
    // Session reads additionally require an identical schema, CRC and matching overlapping values.
    internal static CPlayer_GetUserStats_Response Merge(CPlayer_GetUserStats_Response primary,
        CMsgClientGetUserStatsResponse extra, uint app) {
        if (extra.game_id != app || (EResult)extra.eresult != EResult.OK) return primary;
        if (primary.ShouldSerializecrc_stats() && extra.ShouldSerializecrc_stats()
            && primary.crc_stats != extra.crc_stats) return primary;
        if (extra.schema is { Length: > 0 } && primary.schema is not { Length: > 0 }) primary.schema = extra.schema;
        var existing = primary.stats.ToDictionary(x => x.stat_id);
        foreach (var item in extra.stats.Where(x => x.ShouldSerializestat_id() && x.ShouldSerializestat_value())) {
            if (!existing.TryGetValue(item.stat_id, out var stat)) {
                stat = new() { stat_id = item.stat_id };
                primary.stats.Add(stat);
                existing.Add(item.stat_id,stat);
            }
            if (stat.ShouldSerializestat_value()) continue;
            stat.stat_value = item.stat_value;
            var block = extra.achievement_blocks.FirstOrDefault(b => b.achievement_id == item.stat_id);
            if (block != null && stat.unlock_times.Count == 0) {
                for (int i = 0; i < Math.Min(32, block.unlock_time.Count); i++)
                    if (block.unlock_time[i] > 0) stat.unlock_times.Add(new() { achievement_bit = (uint)i, unlock_time = block.unlock_time[i] });
            }
        }
        return primary;
    }

    internal static Achievement[] FromBits(Achievement[] rows, CPlayer_GetUserStats_Response data, uint app) {
        var states = new Dictionary<string,(bool Unlocked, DateTimeOffset? Time)>(StringComparer.Ordinal);
        var fields = StatDecoder.Fields(data, app);
        foreach (var item in data.stats) {
            if (!item.ShouldSerializestat_id() || !item.ShouldSerializestat_value() || !fields.TryGetValue(item.stat_id, out var field)) continue;
            foreach (var bit in field["bits"].Children) {
                string? api = bit["name"].Value;
                if (string.IsNullOrEmpty(api) || !uint.TryParse(bit.Name, out uint index) || index >= 32) continue;
                bool unlocked = (item.stat_value & (1u << (int)index)) != 0;
                var timestamp = item.unlock_times.FirstOrDefault(t => t.achievement_bit == index)?.unlock_time;
                DateTimeOffset? time = unlocked && timestamp is > 0 ? DateTimeOffset.FromUnixTimeSeconds(timestamp.Value) : null;
                if (!states.TryAdd(api, (unlocked, time))) throw new ReadError("Mehrdeutige Achievement-Zuordnung.");
            }
        }
        return rows.Select(a => a.Unlocked == null && states.TryGetValue(a.Api, out var state)
            ? a with { Unlocked = state.Unlocked, UnlockedUtc = state.Time, StatusSource = "StatsBits" } : a).ToArray();
    }

    internal static Achievement[] FromProgress(Achievement[] rows, CPlayer_GetAchievementsProgress_Response data, uint app) {
        var totals = data.achievement_progress.Where(p => p.appid == app).ToArray();
        if (totals.Length != 1 || rows.Length == 0) return rows;
        var p = totals[0];
        if (!p.ShouldSerializeunlocked() || p.total != rows.Length || p.unlocked > p.total) return rows;
        int known = rows.Count(a => a.Unlocked == true);
        int missing = rows.Count(a => a.Unlocked == null);
        // A partial count cannot identify individual unlocks. Only fill unambiguous gaps.
        if (p.unlocked != known && p.unlocked != known + missing) return rows;
        return rows.Select(a => a.Unlocked == null
            ? a with { Unlocked = p.unlocked > known, StatusSource = "GetAchievementsProgress" } : a).ToArray();
    }
}
