using System.Text.Json;
using static global::ASFAchievementManager.LocalData;

namespace ASFAchievementManager;

internal sealed class Managers(BackupManager store, Func<uint,bool,Task<Game>> game,
    Func<uint,bool,Task<Achievement[]>> achievements, Func<uint,bool,Task<Statistic[]>> stats) {

    internal static bool Handles(string command) => command.ToLowerInvariant() is
        "local" or "favorite" or "watch" or "time" or "profiles" or "profile" or "backup" or "backups"
        or "backup-delete" or "compare" or "export" or "import" or "restore" or "undo" or "history" or "archive" or "favorites" or "recent";

    private static Guid Id(string text) => Guid.TryParseExact(text, "N", out var id) && id != Guid.Empty
        ? id : throw new ReadError("Ungültige Backup-ID.");

    internal async Task<string> Execute(string[] args, CancellationToken token) {
        string action = args[0].ToLowerInvariant();
        int page = 1;
        if (args.Length >= 3 && args[^2] == "--page") {
            Require(action is "local" or "profiles" or "history" or "backups" or "compare" or "favorites" or "recent");
            Require(int.TryParse(args[^1], out page) && page > 0);
            args = args[..^2];
        }
        var data = await store.Load(token);
        uint app = 0;
        try {
            switch (action) {
                case "archive":
                    Require(args.Length == 1);
                    return await store.Archive(data, token);
                case "favorites":
                    Require(args.Length == 1);
                    return Library.Page("Favoriten", data.Games.Where(g => g.Value.ContainsKey("favorite"))
                        .Select(g => g.Key).Order().ToArray(), page, id => $"App {id}");
                case "recent":
                    Require(args.Length == 1);
                    return Library.Page("Zuletzt lokal bearbeitet", data.History.AsEnumerable().Reverse()
                        .Where(h => h.Error == null && h.Before != h.After).DistinctBy(h => h.App).ToArray(),
                        page, h => $"App {h.App} · {h.Utc:u} · {h.Action}");
                case "history":
                    if (args is [_, "export"]) return await store.Export(data, null, token);
                    return HistoryManager.List(data, args[1..], page);
                case "backups":
                    Require(args.Length == 1);
                    return Library.Page("Sicherungen", data.Backups.AsEnumerable().Reverse().Take(BackupManager.Limit).ToArray(), page,
                        b => $"{b.Id:N} · {b.Utc:u} · {(b.App == 0 ? "Bot lokal" : b.App)} · {b.Kind}");
                case "backup-delete":
                    Require(args is [_, _, "confirm"]);
                    await store.Delete(data, Id(args[1]), token);
                    return "Backup gelöscht.";
                case "backup":
                    Require(args.Length <= 2);
                    Snapshot? snapshot = null;
                    if (args.Length == 2) {
                        app = App(args);
                        var title = await game(app, true);
                        var rows = await achievements(app, true);
                        var values = await stats(app, true);
                        snapshot = new(title, rows, values.Select(s => new StatValue(s.Id, s.Name, s.Type, s.Raw)).ToArray());
                    }
                    var created = await store.Create(data, app, snapshot, token);
                    return $"Backup {created:N} · " + (snapshot == null ? "Bot lokal" :
                        $"{snapshot.Achievements.Length} Achievements, {snapshot.Statistics.Length} Statistiken");
                case "export":
                    Require(args.Length == 2);
                    return await store.Export(data, await store.Get(data, Id(args[1]), token), token);
                case "import":
                    Require(args is [_, "confirm"]);
                    return $"Importiert, noch nicht angewendet: {await store.Import(data, token):N}";
                case "compare":
                    Require(args.Length == 3);
                    var left = await store.Get(data, Id(args[1]), token);
                    var right = await store.Get(data, Id(args[2]), token);
                    return Library.Page("Unterschiede", BackupManager.Compare(left, right).ToArray(), page, s => s);
                case "restore" or "undo":
                    var last = data.History.LastOrDefault(h => h.Error == null && h.BackupId != null && h.Before != h.After
                        && !h.Action.StartsWith("steam-", StringComparison.Ordinal));
                    Guid id;
                    if (action == "undo") {
                        id = last?.BackupId ?? throw new ReadError("Keine lokale Änderung zum Rückgängigmachen.");
                        if (!data.Backups.Any(b => b.Id == id)) throw new ReadError("Die Sicherung der letzten Änderung ist nicht mehr verfügbar.");
                        Require(args.Length == 1 || (args.Length == 3 && Id(args[1]) == id));
                    } else {
                        Require(args.Length is 2 or 3);
                        id = Id(args[1]);
                    }
                    var backup = await store.Get(data, id, token);
                    app = backup.Info.App;
                    if (args.Length < 3) {
                        var changes = Diff(Scope(data, app), backup.Games).ToArray();
                        var preview = string.Join(", ", changes.Take(5).Select(c => $"{c.App}/{c.Key}"));
                        return $"{changes.Length} lokale Änderungen ({preview}). Steam bleibt unverändert. ach {action} {id:N} confirm";
                    }
                    Require(args[2] == "confirm");
                    return await store.Apply(data, app, $"{action} {id:N}", backup.Games, token);
                default:
                    app = App(args);
                    var target = Scope(data, app);
                    var fields = target.GetValueOrDefault(app) ?? [];
                    if (action is "local" or "profiles") {
                        Require(args.Length == 2);
                        return Library.Page($"Lokal · {app}", fields.Where(p => action == "local" ||
                            p.Key.StartsWith("profile:", StringComparison.Ordinal)).OrderBy(p => p.Key).ToArray(),
                            page, p => $"{p.Key} = {p.Value}");
                    }
                    await game(app, false);
                    await Edit(action, args, app, fields);
                    target[app] = fields;
                    return await store.Apply(data, app, action, target, token);
            }
        } catch (Exception e) when (e is not OperationCanceledException && !token.IsCancellationRequested &&
            action is "favorite" or "watch" or "profile" or "time" or "backup" or "import" or "restore" or "undo" or "export" or "archive") {
            await store.Failure(app, action, e is ReadError ? e.Message : e.GetType().Name, token);
            throw;
        }
    }

    private static uint App(string[] args) => args.Length >= 2 && uint.TryParse(args[1], out var app) && app > 0
        ? app : throw new ReadError("AppID erforderlich.");

    private async Task Edit(string action, string[] args, uint app, Dictionary<string,string> fields) {
        async Task CheckApis(string[] ids) {
            if (ids.Length == 0) return;
            var known = (await achievements(app, false)).Select(a => a.Api).ToHashSet(StringComparer.Ordinal);
            if (!ids.All(known.Contains)) throw new ReadError("Unbekannte Achievement-API.");
        }
        switch (action) {
            case "favorite" or "watch":
                Require((action == "favorite" && args.Length == 3) || args.Length == 4);
                Require(args[^1] is "on" or "off");
                var key = "favorite";
                if (action == "watch") {
                    Require(uint.TryParse(args[2], out var stat));
                    if (args[^1] == "on") Require((await stats(app, false)).Any(s => s.Id == stat));
                    key = $"watch:{stat}";
                } else if (args.Length == 4) {
                    if (args[^1] == "on") await CheckApis([args[2]]);
                    key = "achievement:" + args[2];
                }
                if (args[^1] == "on") fields[key] = "true";
                else fields.Remove(key);
                break;
            case "time":
                Require(args.Length == 4);
                if (args[3] == "off") fields.Remove("time:" + args[2]);
                else {
                    Time(args[3]);
                    await CheckApis([args[2]]);
                    fields["time:" + args[2]] = args[3];
                }
                break;
            case "profile":
                Require(args.Length >= 4 && ValidName(args[3]));
                var name = "profile:" + args[3];
                switch (args[2]) {
                    case "save":
                        Require(args.Length >= 5 && ValidId(args[4]) && !fields.ContainsKey(name));
                        var selection = args[5..].Distinct().ToArray();
                        await CheckApis(selection);
                        fields[name] = JsonSerializer.Serialize(new Profile(args[4], selection));
                        break;
                    case "rename":
                        Require(args.Length == 5 && ValidName(args[4]) && !fields.ContainsKey("profile:" + args[4])
                            && fields.ContainsKey(name));
                        fields["profile:" + args[4]] = fields[name];
                        fields.Remove(name);
                        break;
                    case "delete":
                        Require(args.Length == 5 && args[4] == "confirm" && fields.Remove(name));
                        break;
                    default: throw new ReadError("profile <AppID> save/rename/delete …");
                }
                break;
            default: throw new ReadError("Unbekannte Aktion.");
        }
    }
}

