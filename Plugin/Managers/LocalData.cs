using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace EXAAchievementManager;

internal record Owner(string Bot, ulong SteamId);
internal record Snapshot(Game Game, Achievement[] Achievements, StatValue[] Statistics);
internal record StatValue(uint Id, string Name, string Type, uint Raw);
internal record BackupInfo(Guid Id, DateTimeOffset Utc, uint App, string Kind);
internal record Backup(int Version, Owner Owner, BackupInfo Info, Dictionary<uint, Dictionary<string,string>> Games,
    Snapshot? Steam, HistoryEntry[] History);
internal record HistoryEntry(DateTimeOffset Utc, Owner Owner, uint App, string Action, string Field,
    string? Before, string? After, Guid? BackupId, string? Error);
internal record AccountData(int Version, Owner Owner, Dictionary<uint, Dictionary<string,string>> Games,
    List<BackupInfo> Backups, List<HistoryEntry> History) {
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public List<Guid>? PendingRemoval { get; set; }
}
internal record Profile(string Filter, string[] Selection);

internal static class LocalData {
    internal static void Require(bool ok) {
        if (!ok) throw new ReadError("Ungültige Parameter oder inkompatible Sicherung.");
    }

    internal static bool ValidId(string? id) => id is { Length: > 0 and <= 256 } && !id.Any(char.IsControl);

    internal static bool ValidName(string name) => Regex.IsMatch(name, @"\A[a-zA-Z0-9_-]{1,48}\z");

    internal static DateTimeOffset Time(string value) {
        Require(DateTimeOffset.TryParseExact(value, "yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var time));
        return time;
    }

    internal static void Validate(Dictionary<uint, Dictionary<string,string>> games, uint scope) {
        foreach (var (app, fields) in games) {
            Require(app > 0 && (scope == 0 || scope == app));
            if (fields == null) throw new ReadError("Fehlender Spieldatensatz.");
            foreach (var (key, value) in fields) {
                if (value == null) throw new ReadError("Fehlender Feldwert.");
                var parts = key.Split(':', 2);
                var id = parts.Length == 2 ? parts[1] : "";
                switch (parts[0]) {
                    case "favorite": Require(key == "favorite" && value == "true"); break;
                    case "achievement": Require(ValidId(id) && value == "true"); break;
                    case "watch": Require(uint.TryParse(id, out var n) && id == n.ToString() && value == "true"); break;
                    case "time": Require(ValidId(id)); Time(value); break;
                    case "profile":
                        Require(ValidName(id));
                        var profile = JsonSerializer.Deserialize<Profile>(value, JsonStorage.Options) ?? throw new JsonException();
                        Require(ValidId(profile.Filter) && profile.Selection.Length <= 5000 && profile.Selection.All(ValidId)
                            && profile.Selection.Distinct().Count() == profile.Selection.Length);
                        break;
                    default: throw new ReadError("Unbekanntes lokales Feld.");
                }
            }
        }
    }

    internal static Dictionary<uint, Dictionary<string,string>> Scope(AccountData data, uint app) =>
        data.Games.Where(g => app == 0 || app == g.Key).ToDictionary(g => g.Key, g => new Dictionary<string,string>(g.Value));

    internal static IEnumerable<(uint App, string Key, string? Old, string? New)> Diff(
        Dictionary<uint, Dictionary<string,string>> left, Dictionary<uint, Dictionary<string,string>> right) {
        foreach (uint app in left.Keys.Union(right.Keys)) {
            var a = left.GetValueOrDefault(app) ?? [];
            var b = right.GetValueOrDefault(app) ?? [];
            foreach (var key in a.Keys.Union(b.Keys)) {
                var old = a.GetValueOrDefault(key);
                var current = b.GetValueOrDefault(key);
                if (old != current) yield return (app, key, old, current);
            }
        }
    }
}
