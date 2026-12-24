using SteamKit2;
using SteamKit2.Internal;
using System.Globalization;

namespace EXAAchievementManager;

internal static class StatDecoder {
    internal static Dictionary<uint, KeyValue> Fields(CPlayer_GetUserStats_Response data, uint app) {
        var fields = new Dictionary<uint, KeyValue>();
        if (data.schema is { Length: > 0 } bytes) {
            var root = new KeyValue();
            using var stream = new MemoryStream(bytes, writable: false);
            if (!root.TryReadAsBinary(stream))
                throw new ReadError("Statistik-Schema ist nicht lesbar.");
            var stats = root["stats"];
            if (stats.Children.Count == 0) stats = root[app.ToString()]["stats"];
            foreach (var field in stats.Children)
                if (uint.TryParse(field.Name, out var id)) fields.Add(id, field);
        }

        return fields;
    }

    internal static Statistic[] Decode(CPlayer_GetUserStats_Response data, uint app) => Report(data, app).Rows;

    private static bool IsAchievement(KeyValue? field) =>
        field?["type"].Value?.ToUpperInvariant() is "4" or "5" or "ACHIEVEMENTS" or "GROUPACHIEVEMENTS" or "ACHIEVEMENT"
        || field?["bits"].Children.Count > 0;

    internal static bool NeedsSupplement(CPlayer_GetUserStats_Response data, uint app, bool statistics) {
        var fields = Fields(data,app);
        if (fields.Count == 0) return true;
        var reported = data.stats.Where(x => x.ShouldSerializestat_id() && x.ShouldSerializestat_value()).Select(x => x.stat_id).ToHashSet();
        return fields.Any(pair => IsAchievement(pair.Value) != statistics && !reported.Contains(pair.Key));
    }

    private static string Label(KeyValue? field) => field?["type"].Value?.ToUpperInvariant() switch {
        "1" or "INT" or "INTEGER" => "Int32",
        "2" or "FLOAT" => "Float",
        "3" or "AVGRATE" or "AVERAGERATE" => "AvgRate",
        _ => "Unbekannt"
    };

    private static object? InitialValue(KeyValue field, string type) {
        // Steamworks defines zero as the initial value if no default was specified.
        // That says nothing about the actual current value of an existing account.
        var value = field["default"].Value ?? "0";
        if (type == "Int32" && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i)) return i;
        if (type is "Float" or "AvgRate" && float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float f)
            && float.IsFinite(f)) return f;
        return null;
    }

    internal static StatReport Report(CPlayer_GetUserStats_Response data, uint app, bool emptyPair = false) {
        var fields = Fields(data, app);
        List<Statistic> result = [];
        foreach (var item in data.stats) {
            if (!item.ShouldSerializestat_id()) continue;
            fields.TryGetValue(item.stat_id, out var field);
            if (IsAchievement(field) || !item.ShouldSerializestat_value()) continue;
            var raw = item.stat_value;
            string label = Label(field);
            object? value = label switch {
                "Int32" => (object)unchecked((int)raw),
                "Float" or "AvgRate" => BitConverter.UInt32BitsToSingle(raw),
                _ => null
            };
            result.Add(new(item.stat_id, field?["name"].Value ?? $"#{item.stat_id}", label, value, raw));
        }
        var reported = result.Select(x => x.Id).ToHashSet();
        var missing = fields.Where(p => !IsAchievement(p.Value) && !reported.Contains(p.Key)).Select(p => {
            string label = Label(p.Value);
            var start = InitialValue(p.Value,label);
            var line = new StatLine(p.Key,p.Value["name"].Value ?? $"#{p.Key}",label,null,null,start);
            if (!emptyPair || data.stats.Count != 0 || start == null) return line;
            return line with {
                InitialValue = start,
                InitialSource = p.Value["default"].Value == null ? "ImplicitZero" : "Schema"
            };
        }).OrderBy(x => x.Id).ToArray();
        string? notice = missing.Length > 0
            ? $"{result.Count} Kontowerte gemeldet. Für {missing.Length} Felder liefert Steam keine Werte. Standardwerte gelten für neue Spieler."
            : result.Count > 0 ? null : fields.Count == 0
                ? "Steam hat weder Statistikwerte noch ein auswertbares Schema geliefert."
                : "Das Steam-Schema enthält nur Achievements und keine separaten Statistikfelder.";
        int initialized = missing.Count(x => x.InitialValue != null);
        if (initialized > 0) notice = $"Steam liefert keine Werte. {initialized} von {missing.Length} Startwerten lokal berechnet. " +
            "Diese Vorschau zeigt mögliche Anfangswerte für neue Spieler und ist schreibgeschützt.";
        return new(result.ToArray(), notice) { Missing = missing };
    }
}
