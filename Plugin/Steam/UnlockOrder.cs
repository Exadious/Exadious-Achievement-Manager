using System.Text.Json;

namespace ASFAchievementManager;

internal sealed record UnlockRank(string Api, double Mean, int Earliest, int Latest);
internal sealed record Comparison(int Count, UnlockRank[] Order, int[] Seconds);
internal static class UnlockOrder {
    internal static Comparison Schedule(Dictionary<string,int>[] ranks, Dictionary<string,long>[] gaps) {
        var order = Compare(ranks);
        int sessionSeconds = 0;
        var seconds = new List<int>();
        foreach (var rank in order) {
            // Use the median of bounded gaps. Exclude calendar-length breaks from play time.
            var values = gaps.Select(g => Math.Clamp(g[rank.Api],120L,2700L)).Order().ToArray();
            int gap = (int)((values[(values.Length-1)/2]+values[values.Length/2])/2);
            if (sessionSeconds > 0 && sessionSeconds + gap > 7200) {
                sessionSeconds = 0;
                gap += 3600;
            }
            sessionSeconds += gap > 3600 ? gap-3600 : gap;
            seconds.Add(gap);
        }
        return new(ranks.Length,order,seconds.ToArray());
    }

    internal static Comparison PortalSchedule() {
        using var stream = typeof(UnlockOrder).Assembly.GetManifestResourceStream("PortalGaps.json")!;
        return Schedule(Portal(),JsonSerializer.Deserialize<Dictionary<string,long>[]>(stream)!);
    }
    internal static Dictionary<string,int>[] Portal() {
        using var stream = typeof(UnlockOrder).Assembly.GetManifestResourceStream("PortalRanks.json")!;
        return JsonSerializer.Deserialize<Dictionary<string,int>[]>(stream)!;
    }

    internal static Dictionary<string,int> Ranks(Achievement[] rows) {
        if (rows.Length == 0 || rows.Any(a => a.Unlocked != true || a.UnlockedUtc is null ||
            a.UnlockedUtc <= DateTimeOffset.UnixEpoch || a.UnlockedUtc > DateTimeOffset.UtcNow) ||
            rows.DistinctBy(a => a.Api).Count() != rows.Length)
            throw new ReadError("Vergleich benötigt öffentliche 100-%-Profile mit vollständigen Zeitstempeln.");
        Dictionary<string,int> result = new(StringComparer.Ordinal);
        foreach (var group in rows.OrderBy(a => a.UnlockedUtc).GroupBy(a => a.UnlockedUtc)) {
            int rank = result.Count + 1;
            foreach (var row in group) result.Add(row.Api,rank);
        }
        if (rows.Length > 1 && result.Values.Distinct().Count() == 1)
            throw new ReadError("Alle Zeitstempel identisch. Keine Reihenfolge erkennbar.");
        return result;
    }

    internal static UnlockRank[] Compare(Dictionary<string,int>[] profiles) {
        if (profiles.Length < 2 || profiles[0].Count == 0 ||
            profiles.Any(p => !profiles[0].Keys.ToHashSet().SetEquals(p.Keys)))
            throw new ReadError("Unterschiedliche Achievement-Listen.");
        return profiles[0].Keys.Select(api => {
            var ranks = profiles.Select(p => p[api]).ToArray();
            return new UnlockRank(api,ranks.Average(),ranks.Min(),ranks.Max());
        }).OrderBy(r => r.Mean).ThenBy(r => r.Latest).ThenBy(r => r.Api,StringComparer.Ordinal).ToArray();
    }
}

internal sealed partial class SteamReader {
    internal async Task<Comparison> PublicRanks(uint app, ulong[] ids, CancellationToken token) {
        var player = Service;
        var schema = await player.GetGameAchievements(new() { appid=app,language="german" }).ToTask().WaitAsync(token);
        var definitions = Check(schema.Result,schema.Body);
        List<Dictionary<string,int>> result = [];
        List<Dictionary<string,long>> intervals = [];
        foreach (var id in ids) {
            token.ThrowIfCancellationRequested();
            var reply = await player.GetUserAchievements(new() { steamid=id,appid=app }).ToTask().WaitAsync(token);
            var rows = MapAchievements(definitions,Check(reply.Result,reply.Body));
            result.Add(UnlockOrder.Ranks(rows));
            var times = rows.Select(a=>a.UnlockedUtc!.Value.ToUnixTimeSeconds()).Order().ToArray();
            intervals.Add(result.Last().ToDictionary(p=>p.Key,p=>p.Value==1 ? 0L : times[p.Value-1]-times[p.Value-2]));
        }
        return UnlockOrder.Schedule(result.ToArray(),intervals.ToArray());
    }
}

internal sealed partial class Library {
    internal async Task<Comparison> CompareProfiles(uint app, string[] ids, CancellationToken token) {
        if (ids.Length == 0 && app == 620)
            return UnlockOrder.PortalSchedule();
        if (app == 0 || ids.Length is < 2 or > 5 || reader is not SteamReader steam)
            throw new ReadError("Zwei bis fünf verschiedene öffentliche SteamID64 erforderlich.");
        var account = reader.Account;
        HashSet<ulong> distinct = [];
        foreach (var text in ids) {
            if (text is not {Length:17} || !text.All(char.IsAsciiDigit) || !ulong.TryParse(text,out var id) ||
                id >> 32 != 0x01100001 || id == account || !distinct.Add(id))
                throw new ReadError("Ungültige, eigene oder doppelte SteamID64.");
        }
        await requests.WaitAsync(token);
        try {
            var profiles = await steam.PublicRanks(app,distinct.ToArray(),token);
            if (account == 0 || account != reader.Account) throw new ReadError("Bot-Sitzung geändert.");
            return profiles;
        } finally { requests.Release(); }
    }
}
