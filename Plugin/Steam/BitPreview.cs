using SteamKit2.Internal;
using System.Globalization;

namespace ASFAchievementManager;

// Presentation only. No raw Steam value, session grant, change, or confirmation ticket.
internal sealed record BitPreview(string Api, string Name, int Total, string? Mapping) {
    internal const string Wake = "ACH.SURVIVE_CONTAINER_RIDE";

    internal static Achievement[] Attach(Achievement[] rows, uint app, CPlayer_GetUserStats_Response data,
        StatTrace trace, CPlayer_GetAchievementsProgress_Response progress) {
        if (app != 620 || !trace.EmptyPair || data.stats.Count != 0 || rows.Length == 0 ||
            rows.Any(a => a.Unlocked != false || a.UnlockedUtc != null || string.IsNullOrWhiteSpace(a.Api))) return rows;
        var totals = progress.achievement_progress.Where(p => p.appid == app).ToArray();
        if (totals.Length != 1 || !totals[0].ShouldSerializeunlocked() || totals[0].unlocked != 0 ||
            totals[0].total != rows.Length) return rows;
        var names = rows.Select(a => a.Api).ToHashSet(StringComparer.Ordinal);
        if (names.Count != rows.Length || !names.Contains(Wake)) return rows;
        var mapping = Map(data,app,names)?.Description;
        return rows.Select(a => a.Api == Wake
            ? a with { Preview = new(a.Api,a.Name,rows.Length,mapping) } : a).ToArray();
    }

    internal sealed record Block(uint Id,int Index,uint Known) {
        internal string Description {
            get {
                uint target = 1u << Index;
                string text = $"Feld #{Id} · Bit {Index} · Zielmaske 0x{target:X8} · Bekannte Bits 0x{Known:X8} · Unbekannte Bits 0x{~Known:X8}";
                if (Id != 0 || Index != 1 || ~Known != 1u) return text;
                return text + $" · Simulation bei Bit 0 = 0: 0x00000000 → 0x{target:X8}" +
                    $" · Bei Bit 0 = 1: 0x00000001 → 0x{(target | 1u):X8}. Ohne Kontowert bleibt das Ziel offen.";
            }
        }
    }

    internal static Block? Map(CPlayer_GetUserStats_Response data, uint app, HashSet<string> expected) {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        Block? result = null;
        foreach (var (id,field) in StatDecoder.Fields(data,app)) {
            var groups = field.Children.Where(k => string.Equals(k.Name,"bits",StringComparison.OrdinalIgnoreCase)).ToArray();
            var type = field["type"].Value?.ToUpperInvariant();
            if (groups.Length == 0 && type is "1" or "2" or "3" or "INT" or "INTEGER" or "FLOAT" or "AVGRATE" or "AVERAGERATE") continue;
            if (groups.Length != 1 || groups[0].Children.Count == 0 ||
                type is not ("4" or "ACHIEVEMENTS" or "ACHIEVEMENT")) return null;
            uint known = 0;
            int? index = null;
            foreach (var bit in groups[0].Children) {
                var api = bit["name"].Value;
                if (api == null || !expected.Contains(api) || !seen.Add(api) ||
                    !int.TryParse(bit.Name,NumberStyles.None,CultureInfo.InvariantCulture,out int i) ||
                    i is < 0 or > 31 || (known & (1u << i)) != 0) return null;
                known |= 1u << i;
                if (api == Wake) index = i;
            }
            if (index is int target)
                result = new(id,target,known);
        }
        return seen.SetEquals(expected) ? result : null;
    }
}
