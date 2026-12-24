using Microsoft.Extensions.Caching.Memory;

namespace EXAAchievementManager;

internal sealed class ReadError(string message) : Exception(message);

internal sealed partial class Library(ISteamReader reader, string? botName = null, string? storageRoot = null,
    IPublisher? publisher = null, TimeProvider? clock = null, ISessionStore? session = null) {
    private static readonly OperationCoordinator coordinator = new();
    private readonly SemaphoreSlim gate = new(1, 1);
    private readonly MemoryCache cache = new(new MemoryCacheOptions { SizeLimit = 64 });
    private static readonly SemaphoreSlim requests = new(4, 4);

    private async Task<T[]> Read<T>(ulong account, uint app, Func<CancellationToken, Task<T[]>> load,
        CancellationToken token, bool fresh = false, bool publish = true) {
        var key = (account, app, typeof(T));
        if (!fresh && cache.TryGetValue<T[]>(key, out var cached) && cached != null) return cached;
        await requests.WaitAsync(token);
        try {
            if (reader.Account != account) throw new ReadError("Bot-Sitzung geändert.");
            var rows = await load(token);
            token.ThrowIfCancellationRequested();
            if (reader.Account != account) throw new ReadError("Bot-Sitzung geändert.");
            // Strict verification omits progress-derived states. Never cache it for display.
            if (!publish) return rows;
            cache.Set(key, rows, new MemoryCacheEntryOptions().SetSize(1)
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(app == 0 ? 5 : 1)));
            return rows;
        } finally {
            requests.Release();
        }
    }

    private async Task<StatReport> StatsReport(ulong account, uint app, CancellationToken token) {
        var reports = await Read<StatReport>(account, app, async ct => [await reader.Report(account, app, ct)], token);
        return reports[0];
    }

    internal async Task<string> Execute(string[] args, CancellationToken token, ulong? expectedAccount = null) {
        if (args.Length == 0) throw new ReadError("Befehl fehlt.");
        if (botName != null && storageRoot != null) {
            ulong account = reader.Account;
            if (expectedAccount.HasValue && expectedAccount != account) throw new ReadError("Bot-Sitzung geändert.");
            return await coordinator.Run(account, async () => {
                void Check() {
                    if (reader.Account != account) throw new ReadError("Bot-Sitzung geändert.");
                }
                Check();
                if (!Managers.Handles(args[0])) return await Query(args, token);
                var store = new BackupManager(storageRoot, new(botName, account), Check);
                var managers = new Managers(store, async (app, fresh) => {
                    var games = await Read(account, 0, ct => reader.Games(account, ct), token, fresh);
                    return games.FirstOrDefault(g => g.Id == app)
                        ?? throw new ReadError("Spiel fehlt in der Bibliothek.");
                }, (app, fresh) => Read(account, app, ct => reader.Achievements(account, app, ct), token, fresh),
                    (app, fresh) => Read(account, app, ct => reader.Stats(account, app, ct), token, fresh));
                var result = await managers.Execute(args, token);
                Check();
                return result;
            }, token);
        }
        return await Query(args, token);
    }

    private async Task<string> Query(string[] args, CancellationToken token) {
        var action = args[0].ToLowerInvariant();
        uint app = 0;
        int page = 1;
        string search = "";
        bool byTime = false;
        switch (action) {
            case "games":
                byTime = args.Length > 1 && args[1].Equals("time", StringComparison.OrdinalIgnoreCase);
                page = PageNumber(args, byTime ? 2 : 1);
                break;
            case "search":
                var end = Array.IndexOf(args, "--page");
                if (end >= 0) page = PageNumber(args, end + 1);
                else end = args.Length;
                search = string.Join(' ', args[1..end]).Trim();
                if (search.Length is 0 or > 200 || (end < args.Length && end + 1 == args.Length))
                    throw new ReadError("search <Name oder AppID> [--page N]");
                break;
            case "info":
                if (args.Length < 3 || !uint.TryParse(args[1], out app) || app == 0)
                    throw new ReadError("info <AppID> <API oder Name>");
                search = string.Join(' ', args[2..]);
                break;
            case "game" or "list" or "stats":
                if (args.Length < 2 || !uint.TryParse(args[1], out app) || app == 0 ||
                    (action == "game" && args.Length != 2)) throw new ReadError("Gültige AppID erforderlich.");
                page = PageNumber(args, 2);
                break;
            default: throw new ReadError("Unbekannter Befehl. Siehe ach help.");
        }

        await gate.WaitAsync(token);
        try {
            var account = reader.Account;
            if (account == 0) throw new ReadError("Bot ist offline.");
            var games = await Read(account, 0, ct => reader.Games(account, ct), token);
            if (app == 0) {
                IEnumerable<Game> matches = games.Where(g => g.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || g.Id.ToString() == search);
                if (byTime) matches = matches.OrderByDescending(g => g.Minutes);
                return Page("Spiele", matches.ToArray(), page, Describe);
            }
            var game = games.FirstOrDefault(g => g.Id == app)
                ?? throw new ReadError("AppID fehlt in der Bibliothek dieses Bots.");
            if (action == "game") return Describe(game);
            if (action == "stats") {
                var report = await StatsReport(account, app, token);
                if (report.Notice != null && report.Missing.Length == 0) return $"{game.Name} · {report.Notice}";
                return Page($"{game.Name} · {report.Notice ?? "Statistiken"}", report.Display.ToArray(), page, s =>
                    $"#{s.Id} {s.Name} ({s.Type}) " + (s.Raw.HasValue
                        ? $"= {s.Value ?? $"Rohwert 0x{s.Raw:X8}"}"
                        : s.InitialValue != null ? $"· Startwert {s.InitialValue} ({(s.InitialSource == "Schema" ? "Schema" : "implizite Null")})"
                        : $"· Kein Kontowert · Standard {s.DefaultValue ?? "–"}"));
            }
            var rows = await Read(account, app, ct => reader.Achievements(account, app, ct), token);
            if (action == "info") {
                var match = rows.FirstOrDefault(a => a.Api.Equals(search, StringComparison.OrdinalIgnoreCase))
                    ?? rows.FirstOrDefault(a => a.Name.Equals(search, StringComparison.OrdinalIgnoreCase));
                return match == null ? throw new ReadError("Achievement nicht gefunden.") : Describe(match);
            }
            var known = rows.Count(a => a.Unlocked.HasValue);
            var unlocked = rows.Count(a => a.Unlocked == true);
            var summary = known == rows.Length && known > 0
                ? $"{unlocked}/{known} ({100m * unlocked / known:0.##} %)"
                : $"{unlocked} frei, {rows.Length - known} unbekannt";
            return Page($"{game.Name} · {summary}", rows, page, Describe);
        } finally {
            gate.Release();
        }
    }

    private static string Describe(Game game) =>
        $"{game.Id} · {game.Name} · {game.Minutes?.ToString() ?? "?"} min" +
        (game.HasDlc == true ? " · DLC verfügbar" : "");

    private static string Describe(Achievement a) {
        var state = a.Unlocked switch { true => "frei", false => "gesperrt", null => "unbekannt" };
        return $"{a.Name} [{a.Api}] · {state}" + (a.Hidden ? " · versteckt" : "") +
            (a.Dlc is uint dlc ? $" · DLC {dlc}" : "") +
            (a.UnlockedUtc is {} utc ? $" · {utc:yyyy-MM-dd HH:mm:ss} UTC" : "") +
            (string.IsNullOrEmpty(a.Description) ? "" : $" — {a.Description}");
    }

    private static int PageNumber(string[] args, int index) {
        if (args.Length == index) return 1;
        if (args.Length == index + 1 && int.TryParse(args[index], out int page) && page > 0) return page;
        throw new ReadError("Ungültige Parameter oder Seitenzahl.");
    }

    internal static string Page<T>(string title, T[] rows, int page, Func<T, string> format) {
        const int size = 8;
        int pages = Math.Max(1, (rows.Length + size - 1) / size);
        if (page > pages) throw new ReadError($"Letzte Seite ist {pages}.");
        if (rows.Length == 0) return $"{title} · keine Einträge erhalten.";
        return $"{title} · {rows.Length} Einträge · Seite {page}/{pages}\n" +
            string.Join('\n', rows.Skip((page - 1) * size).Take(size)
                .Select(s => format(s).ReplaceLineEndings(" ")));
    }
}
