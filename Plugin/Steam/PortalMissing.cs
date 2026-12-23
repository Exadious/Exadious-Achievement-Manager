using SteamKit2.Internal;
using System.Security.Cryptography;

namespace ASFAchievementManager;

internal sealed partial class SessionSchema {
    private readonly HashSet<string> assumed = new(StringComparer.Ordinal);
    private string? missingProof;
    internal string? ProofFor(Change[] changes) =>
        changes.Any(c => assumed.Contains(c.Name)) ? missingProof : InitialProof;

    internal string WarningFor(Change[] changes) {
        if (missingProof == null || !changes.Any(c => assumed.Contains(c.Name))) return "";
        var masks = changes.Where(c => assumed.Contains(c.Name)).GroupBy(c => fields[c.Name].Id)
            .Select(g => $"Feld #{g.Key}: angenommen 0 → 0x{g.Aggregate(0u,(v,c) => v | fields[c.Name].Mask):X8}");
        return "\nExperimentelle Nullinitialisierung. Unbekannte Bits können verloren gehen. " +
            "Kein Backup des fehlenden Rohwerts.\n" + string.Join("\n",masks);
    }

    internal void AddMissingPortal(CPlayer_GetUserStats_Response data, StatTrace trace, Achievement[] rows,
        CPlayer_GetAchievementsProgress_Response totals, bool enabled) {
        if (!enabled || app != 620 || !trace.OnlyPortalZeroBlock || rows.Length != 51 ||
            data.stats.Count != 1 || data.stats[0].stat_id != 0 || !data.stats[0].ShouldSerializestat_value() ||
            data.crc_stats != crc || assumed.Count != 0) return;
        firstStatus = "Fehlende Portal-2-Felder gesperrt. Schema, Schutz oder Gesamtfortschritt nicht eindeutig.";
        var names = rows.Select(a => a.Api).ToHashSet(StringComparer.Ordinal);
        if (names.Count != 51 || names.Any(n => !LocalData.ValidId(n)) ||
            BitPreview.Map(data,app,names) is not { Id:0, Index:1, Known:0xFFFFFFFEu }) return;
        var bits = AchievementStates.FromBits(rows.Select(a => a with { Unlocked=null, UnlockedUtc=null }).ToArray(),data,app);
        var progress = totals.achievement_progress.Where(p => p.appid == app).ToArray();
        if (progress.Length != 1 || progress[0].total != 51 || !progress[0].ShouldSerializeunlocked() ||
            progress[0].unlocked != bits.Count(a => a.Unlocked == true) ||
            bits.Count(a => a.Unlocked == null) != 20) return;
        for (int i=0; i<rows.Length; i++) {
            bool actual = bits[i].Unlocked == true;
            if ((rows[i].Unlocked.HasValue && rows[i].Unlocked != actual) ||
                (!actual && rows[i].UnlockedUtc.HasValue)) return;
        }
        var pendingFields = new Dictionary<string,Field>(StringComparer.Ordinal);
        foreach (var (id,def) in StatDecoder.Fields(data,app)) {
            if (id == 0 || def["bits"].Children.Count == 0) continue;
            if (!ClientField(def) || def["default"].Value is not (null or "0") ||
                def["progress"].Children.Count != 0) return;
            foreach (var bit in def["bits"].Children) {
                if (!ClientField(bit) || bit["default"].Value is not (null or "0") ||
                    bit["progress"].Children.Count != 0 || !int.TryParse(bit.Name,out int index) ||
                    index is < 0 or > 31 || bit["name"].Value is not string api || fields.ContainsKey(api)) return;
                pendingFields.Add(api,new(id,0,1u << index,"Achievement",def));
            }
        }
        if (pendingFields.Count != 20) return;
        foreach (var pair in pendingFields) {
            fields.Add(pair.Key,pair.Value);
            assumed.Add(pair.Key);
        }
        InitialRows = AchievementStates.FromProgress(bits,totals,app);
        missingProof = $"portal:{data.stats[0].stat_value}:{Convert.ToHexString(SHA256.HashData(data.schema))}";
        firstStatus = "20 weitere Achievements mit experimenteller Nullinitialisierung. Unbekannte Bits können verloren gehen.";
    }
}
