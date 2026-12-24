using ArchiSteamFarm.Steam;
using SteamKit2;
using SteamKit2.Internal;

namespace EXAAchievementManager;

internal record Game(uint Id, string Name, int? Minutes, bool? HasDlc, string? IconHash = null);
internal record Achievement(string Api, string Name, string Description, string Icon, string GrayIcon,
    bool Hidden, bool? Unlocked, DateTimeOffset? UnlockedUtc, uint? Dlc, string? StatusSource = null) {
    internal BitPreview? Preview { get; init; }
    public double? GlobalPercent { get; init; }
}
internal record Statistic(uint Id, string Name, string Type, object? Value, uint Raw);
internal record StatLine(uint Id, string Name, string Type, object? Value, uint? Raw, object? DefaultValue) {
    public object? InitialValue { get; init; }
    public string? InitialSource { get; init; }
}
internal record StatReport(Statistic[] Rows, string? Notice) {
    internal string? Diagnostics { get; init; }
    // Schema defaults are presentation metadata only, never input to a Steam operation or backup.
    internal StatLine[] Missing { get; init; } = [];
    internal IEnumerable<StatLine> Display => Rows.Select(s => new StatLine(s.Id,s.Name,s.Type,
        s.Value is float f && !float.IsFinite(f) ? null : s.Value,s.Raw,null)).Concat(Missing);
}

internal interface ISteamReader {
    ulong Account { get; }
    Task<Game[]> Games(ulong account, CancellationToken token);
    Task<Achievement[]> Achievements(ulong account, uint app, CancellationToken token);
    Task<Statistic[]> Stats(ulong account, uint app, CancellationToken token);
    async Task<StatReport> Report(ulong account, uint app, CancellationToken token) =>
        new(await Stats(account, app, token), null);
}

internal sealed partial class SteamReader(Bot bot, bool assumeZeroForPortalWake = false, bool assumeZeroForPortalMissingBlocks = false) : ISteamReader {
    public ulong Account => bot.IsConnectedAndLoggedOn ? bot.SteamID : 0;
    private Player Service => bot.GetRequiredHandler<SteamUnifiedMessages>().CreateService<Player>();

    private static T Check<T>(EResult result, T body) =>
        result switch {
            EResult.OK => body,
            EResult.Timeout or EResult.Busy or EResult.ServiceUnavailable or EResult.NoConnection =>
                throw new TimeoutException($"Steam vorübergehend nicht verfügbar ({result})."),
            _ => throw new ReadError($"Steam meldet {result}.")
        };

    public async Task<Game[]> Games(ulong account, CancellationToken token) {
        var reply = await Service.GetOwnedGames(new() {
            steamid = account, include_appinfo = true, include_extended_appinfo = true,
            include_free_sub = true, include_played_free_games = true, skip_unvetted_apps = false
        }).ToTask().WaitAsync(token);
        return MapGames(Check(reply.Result, reply.Body));
    }

    internal static Game[] MapGames(CPlayer_GetOwnedGames_Response response) =>
        response.games.Where(g => g.appid > 0).DistinctBy(g => g.appid)
            .Select(g => new Game((uint)g.appid, string.IsNullOrWhiteSpace(g.name) ? $"App {g.appid}" : g.name,
                g.ShouldSerializeplaytime_forever() && g.playtime_forever >= 0 ? g.playtime_forever : null,
                g.ShouldSerializehas_dlc() ? g.has_dlc : null,
                g.img_icon_url is { Length: 40 } hash && hash.All(Uri.IsHexDigit) ? hash : null))
            .OrderBy(g => g.Name, StringComparer.OrdinalIgnoreCase).ThenBy(g => g.Id).ToArray();

    public Task<Achievement[]> Achievements(ulong account, uint app, CancellationToken token) =>
        ReadAchievements(account, app, true, token);

    internal async Task<SessionSchema> ReadSession(ulong account,uint app,CancellationToken token) {
        var trace = app == 620 ? new StatTrace() : null;
        var data = await ReadRaw(account,app,token,trace:trace,session:true);
        var session = SessionSchema.Parse(data,app);
        if (trace == null || !(trace.EmptyPair || (assumeZeroForPortalMissingBlocks && trace.OnlyPortalZeroBlock))) return session;
        var player = Service;
        var schema = await player.GetGameAchievements(new() { appid=app,language="german" }).ToTask().WaitAsync(token);
        var user = await player.GetUserAchievements(new() { steamid=account,appid=app }).ToTask().WaitAsync(token);
        var definitions = Check(schema.Result,schema.Body);
        var states = Check(user.Result,user.Body);
        if ((trace.EmptyPair && states.achievements.Any(x => x.unlocked || x.unlock_time != 0)) ||
            states.achievements.Any(x => !x.unlocked && x.unlock_time != 0) ||
            states.achievements.Any(x => !definitions.achievements.Any(d => d.internal_key == x.internal_key)) ||
            definitions.achievements.DistinctBy(x => x.internal_key).Count() != definitions.achievements.Count) return session;
        var rows = MapAchievements(definitions,states);
        var reply = await player.GetAchievementsProgress(new() {
            steamid=account, appids={app}, include_unvetted_apps=true
        }).ToTask().WaitAsync(token);
        if (trace.OnlyPortalZeroBlock) {
            if (reply.Result == EResult.OK)
                session.AddMissingPortal(data,trace,rows,reply.Body,assumeZeroForPortalMissingBlocks);
            return session;
        }
        return SessionSchema.FirstUnlock(data,app,trace,rows,Check(reply.Result,reply.Body),assumeZeroForPortalWake);
    }

    internal async Task<Achievement[]> ReadAchievements(ulong account, uint app, bool allowProgress, CancellationToken token) {
        var player = Service;
        var schema = await player.GetGameAchievements(new() { appid = app, language = "german" }).ToTask().WaitAsync(token);
        var definitions = Check(schema.Result, schema.Body);
        if (definitions.achievements.Count == 0) return [];
        token.ThrowIfCancellationRequested();
        var user = await player.GetUserAchievements(new() { steamid = account, appid = app }).ToTask().WaitAsync(token);
        var rows = MapAchievements(definitions, Check(user.Result, user.Body));
        if (rows.All(a => a.Unlocked.HasValue)) return rows;
        var trace = app == 620 ? new StatTrace() : null;
        CPlayer_GetUserStats_Response? raw = null;
        try {
            raw = await ReadRaw(account, app, token, trace: trace);
            rows = AchievementStates.FromBits(rows, raw, app);
        } catch (Exception e) when (e is ReadError or TimeoutException or InvalidDataException or AsyncJobFailedException) {
            bot.ArchiLogger.LogGenericWarning($"App {app}: Statistik-Fallback nicht verfügbar ({e.GetType().Name}).");
        }
        if (!allowProgress || rows.All(a => a.Unlocked.HasValue)) return rows;
        try {
            var progress = await player.GetAchievementsProgress(new() {
                steamid = account, appids = { app }, include_unvetted_apps = true
            }).ToTask().WaitAsync(TimeSpan.FromSeconds(6), token);
            if (progress.Result == EResult.OK) {
                var resolved = AchievementStates.FromProgress(rows, progress.Body, app);
                return trace != null && raw != null && Account == account
                    ? BitPreview.Attach(resolved,app,raw,trace,progress.Body) : resolved;
            }
        } catch (Exception e) when (e is TimeoutException or AsyncJobFailedException) {
            bot.ArchiLogger.LogGenericWarning($"App {app}: Fortschritt nicht verfügbar.");
        }
        return rows;
    }

    internal static Achievement[] MapAchievements(CPlayer_GetGameAchievements_Response schema,
        CPlayer_GetUserAchievements_Response user) {
        if ((schema.schema_hash != 0 && user.schema_hash != 0 && schema.schema_hash != user.schema_hash) ||
            (schema.schema_version != 0 && user.schema_version != 0 && schema.schema_version != user.schema_version))
            throw new ReadError("Abweichende Achievement-Schemata. Bitte erneut laden.");
        var states = user.achievements.ToDictionary(a => a.internal_key);
        var groups = schema.groups.ToDictionary(g => g.groupid, g => g.dlcappid);
        return schema.achievements.Select(a => {
            states.TryGetValue(a.internal_key, out var state);
            bool? unlocked = state?.unlocked;
            return new Achievement(a.internal_name ?? "", a.localized_name ?? a.internal_name ?? "",
                a.localized_desc ?? "", a.icon ?? "", a.icon_gray ?? "",
                a.hidden, unlocked, unlocked == true && state!.unlock_time > 0
                    ? DateTimeOffset.FromUnixTimeSeconds(state.unlock_time) : null,
                groups.TryGetValue(a.groupid, out var dlc) && dlc > 0 ? dlc : null,
                unlocked.HasValue ? "GetUserAchievements" : null);
        }).ToArray();
    }

    public async Task<Statistic[]> Stats(ulong account, uint app, CancellationToken token) =>
        (await Report(account, app, token)).Rows;

    public async Task<StatReport> Report(ulong account, uint app, CancellationToken token) {
        var trace = new StatTrace();
        var data = await ReadRaw(account, app, token, statistics: true, trace: trace);
        return StatDecoder.Report(data, app, trace.EmptyPair) with { Diagnostics = trace.ToString() };
    }

    internal async Task<CPlayer_GetUserStats_Response> ReadRaw(ulong account, uint app, CancellationToken token,
        bool statistics = false, StatTrace? trace = null, bool session = false) {
        var primary = await Raw(account, app, token);
        trace?.Add(StatTrace.Player(primary));
        if (!StatDecoder.NeedsSupplement(primary, app, statistics) &&
            !(session && StatDecoder.NeedsSupplement(primary,app,true))) {
            trace?.Add("ClientGetUserStats entfällt. Alle angeforderten Felder sind vorhanden.");
            return primary;
        }
        try {
            var extra = await bot.GetRequiredHandler<SessionHandler>().ReadStats(account, app, token);
            if (Account != account) throw new ReadError("Steam-Konto gewechselt.");
            trace?.Observe(primary,extra,app);
            if (app == 620 && trace?.EmptyPair == true) {
                var minimal = await bot.GetRequiredHandler<SessionHandler>().ReadStats(account,app,token,null);
                if (Account != account) throw new ReadError("Steam-Konto gewechselt.");
                if (trace.ObserveMinimal(primary,minimal))
                    return AchievementStates.Merge(primary,minimal,app);
                if (statistics || (session && assumeZeroForPortalWake))
                    await ProbePortal(account,primary,trace,token);
            }
            if (session && !StatTrace.SameSnapshot(primary,extra,app)) return primary;
            if (primary.ShouldSerializecrc_stats() && extra.ShouldSerializecrc_stats() && primary.crc_stats != extra.crc_stats)
                trace?.Add("Client-Antwort verworfen. Die Statistik-CRCs weichen ab.");
            var before = primary.stats.Count(s => s.ShouldSerializestat_value());
            var merged = AchievementStates.Merge(primary, extra, app);
            if (statistics) bot.ArchiLogger.LogGenericInfo($"App {app}: Player={before}, Client={extra.stats.Count}, " +
                $"zusammen={merged.stats.Count(s => s.ShouldSerializestat_value())} (inkl. Achievement-Blöcke).");
            return merged;
        } catch (Exception e) when (e is ReadError or TimeoutException) {
            if (Account != account) throw;
            trace?.Add("ClientGetUserStats · " + (e is TimeoutException ? "Zeitüberschreitung" : e.Message));
            bot.ArchiLogger.LogGenericWarning($"App {app}: ClientGetUserStats nicht verfügbar ({e.GetType().Name}).");
            return primary;
        }
    }

    // Diagnostic only. Do not merge probe data into a snapshot, permission or write.
    private async Task ProbePortal(ulong account,CPlayer_GetUserStats_Response original,StatTrace trace,CancellationToken token) {
        try {
            if (Account != account) throw new ReadError("Steam-Konto gewechselt.");
            var reply = await Service.GetUserStats(new() { steamid=account,appid=620,crc_stats=uint.MaxValue })
                .ToTask().WaitAsync(TimeSpan.FromSeconds(6),token);
            var player = Check(reply.Result,reply.Body);
            trace.Add("CRC-Gegenprobe · " + StatTrace.Player(player));
            var client = await bot.GetRequiredHandler<SessionHandler>().ReadStats(account,620,token,uint.MaxValue);
            if (Account != account) throw new ReadError("Steam-Konto gewechselt.");
            trace.Add("CRC-Gegenprobe · " + StatTrace.Client(client));
            trace.ObserveProbe(original,player,client);
        } catch (Exception e) when (e is ReadError or TimeoutException or AsyncJobFailedException) {
            if (Account != account) throw;
            trace.Add($"CRC-Gegenprobe nicht abgeschlossen ({e.GetType().Name}). Bit 0 unbekannt.");
        }
    }

    private async Task<CPlayer_GetUserStats_Response> Raw(ulong account, uint app, CancellationToken token) {
        var reply = await Service.GetUserStats(new() { steamid = account, appid = app }).ToTask().WaitAsync(token);
        return Check(reply.Result, reply.Body);
    }
}
