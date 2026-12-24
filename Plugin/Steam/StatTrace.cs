using SteamKit2;
using SteamKit2.Internal;

namespace EXAAchievementManager;

internal sealed class StatTrace {
    private readonly List<string> lines = [];
    internal bool EmptyPair { get; private set; }
    internal bool OnlyPortalZeroBlock { get; private set; }
    private bool minimalEmpty, probeEmpty;
    internal bool AllEmpty => EmptyPair && minimalEmpty && probeEmpty;
    internal bool ObserveMinimal(CPlayer_GetUserStats_Response original,CMsgClientGetUserStatsResponse minimal) {
        Add("Minimalabfrage ohne CRC und Schemaversion · " + Client(minimal));
        bool matches = SameSnapshot(original,minimal,620);
        minimalEmpty = matches && minimal.stats.Count == 0 && minimal.achievement_blocks.Count == 0;
        if (!matches) Add("Minimalabfrage verworfen · Schema oder CRC fehlt oder weicht ab.");
        if (!minimalEmpty) EmptyPair = false;
        return matches && minimal.stats.Any(x => x.ShouldSerializestat_value());
    }

    internal void ObserveProbe(CPlayer_GetUserStats_Response original,CPlayer_GetUserStats_Response player,
        CMsgClientGetUserStatsResponse client) {
        Add(ComparePortal(original,player,client));
        probeEmpty = player.stats.Count == 0 && client.stats.Count == 0 && client.achievement_blocks.Count == 0 &&
            SameSnapshot(player,client,620) && original.ShouldSerializecrc_stats() && original.crc_stats == player.crc_stats &&
            player.schema.AsSpan().SequenceEqual(original.schema);
    }
    internal void Add(string line) => lines.Add(line);
    public override string ToString() => string.Join("\n",lines);

    internal void Observe(CPlayer_GetUserStats_Response player,CMsgClientGetUserStatsResponse client,uint app) {
        Add(Client(client));
        OnlyPortalZeroBlock = app == 620 && SameSnapshot(player,client,app) &&
            player.stats.Count == 1 && client.stats.Count == 1 &&
            player.stats[0].ShouldSerializestat_id() && player.stats[0].stat_id == 0 &&
            player.stats[0].ShouldSerializestat_value() && client.stats[0].stat_id == 0 &&
            client.stats[0].ShouldSerializestat_value() &&
            client.achievement_blocks.Count <= 1 && client.achievement_blocks.All(x => x.achievement_id == 0);
        EmptyPair = player.stats.Count == 0 && client.stats.Count == 0 && client.achievement_blocks.Count == 0 &&
            player.crc_stats == 0 && SameSnapshot(player,client,app);
        if (EmptyPair) Add("Beide Standardantworten leer, Schema bytegleich, beide CRCs explizit 0.");
    }
    private static string Describe(string source, int bytes, uint? crc, IEnumerable<(uint Id,uint? Value)> rows) {
        var items = rows.ToArray();
        var values = items.Where(x => x.Value.HasValue).ToArray();
        return $"{source} · Schema {bytes} Bytes · CRC {crc?.ToString("X8") ?? "fehlt"} · " +
            $"{items.Length} Einträge · {values.Length} Rohwerte · {values.Count(x=>x.Value == 0)} explizite Nullen" +
            (items.Length == 0 ? "" : "\n" + string.Join(" ",items.Take(256).Select(x =>
                $"#{x.Id}={x.Value?.ToString("X8") ?? "fehlt"}")) + (items.Length > 256 ? " …" : ""));
    }

    internal static string Player(CPlayer_GetUserStats_Response data) =>
        Describe("Player.GetUserStats · OK",data.schema?.Length ?? 0,
            data.ShouldSerializecrc_stats() ? data.crc_stats : null,
            data.stats.Select(x => (x.stat_id,x.ShouldSerializestat_value() ? (uint?)x.stat_value : null)));

    internal static string Client(CMsgClientGetUserStatsResponse data) =>
        Describe($"ClientGetUserStats · {(EResult)data.eresult} · {data.achievement_blocks.Count} Achievement-Blöcke",
            data.schema?.Length ?? 0,data.ShouldSerializecrc_stats() ? data.crc_stats : null,
            data.stats.Select(x => (x.stat_id,x.ShouldSerializestat_value() ? (uint?)x.stat_value : null)));

    internal static string ComparePortal(CPlayer_GetUserStats_Response original,CPlayer_GetUserStats_Response player,
        CMsgClientGetUserStatsResponse client) {
        if (!SameSnapshot(player,client,620) || !original.ShouldSerializecrc_stats() ||
            original.crc_stats != player.crc_stats || !player.schema.AsSpan().SequenceEqual(original.schema))
            return "CRC-Gegenprobe widersprüchlich oder unvollständig. Bit 0 unbekannt.";
        var a = player.stats.Where(x => x.stat_id == 0).ToArray();
        var b = client.stats.Where(x => x.stat_id == 0).ToArray();
        if (a.Length != 1 || b.Length != 1 || !a[0].ShouldSerializestat_id() || !b[0].ShouldSerializestat_id() ||
            !a[0].ShouldSerializestat_value() || !b[0].ShouldSerializestat_value() || a[0].stat_value != b[0].stat_value)
            return "Kein beidseitig bestätigter Rohwert für Feld #0. Bit 0 unbekannt.";
        uint value = a[0].stat_value;
        return $"CRC-Gegenprobe · Feld #0 = 0x{value:X8} · Bit 0 = {value & 1u} · Nur Diagnose, keine Schreibfreigabe.";
    }

    internal static bool SameSnapshot(CPlayer_GetUserStats_Response first,CMsgClientGetUserStatsResponse second,uint app) {
        if (second.game_id != app || (EResult)second.eresult != EResult.OK ||
            !first.ShouldSerializecrc_stats() || !second.ShouldSerializecrc_stats() || first.crc_stats != second.crc_stats ||
            first.schema is not { Length: > 0 } || !first.schema.AsSpan().SequenceEqual(second.schema)) return false;
        Dictionary<uint,uint> values = [];
        foreach (var x in first.stats.Where(x => x.ShouldSerializestat_value()))
            if (!x.ShouldSerializestat_id() || !values.TryAdd(x.stat_id,x.stat_value)) return false;
        HashSet<uint> ids = [];
        return second.stats.All(x => x.ShouldSerializestat_id() && ids.Add(x.stat_id) &&
            (!x.ShouldSerializestat_value() || !values.TryGetValue(x.stat_id,out var v) || v == x.stat_value));
    }
}
