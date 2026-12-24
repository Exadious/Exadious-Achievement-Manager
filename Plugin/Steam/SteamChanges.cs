using System.Globalization;

namespace EXAAchievementManager;

internal sealed record SteamResult(string Message, string? Ticket = null);
internal sealed record Plan(Owner Owner, uint App, string Channel, string Action, string[] Arguments,
    Change[] Changes, DateTimeOffset Expires, string Ticket, uint? Crc, string? InitialProof);

internal sealed partial class Library {
    private sealed class ProgressChanged : Exception;
    private Plan? pending, automaticPending;

    internal bool UsesSession(uint app) => session?.Enabled(app) == true;
    internal async Task<Grant?> Permission(uint app, CancellationToken token) {
        var owner = new Owner(botName!,reader.Account);
        if (owner.SteamId == 0) return null;
        if (!UsesSession(app)) return publisher?.Find(owner, app);
        return await coordinator.Run(owner.SteamId, async () => {
            var games = await Read(owner.SteamId,0,ct=>reader.Games(owner.SteamId,ct),token);
            if (!games.Any(g=>g.Id == app)) throw new ReadError("Spiel fehlt in der Bibliothek.");
            return (await session!.Read(owner.SteamId,app,token)).Permissions(owner);
        }, token);
    }

    internal Task<SteamResult> SteamChange(ulong expected, string channel, string action, uint app,
        string[] args, CancellationToken token, HashSet<string>? remaining = null, CancellationToken stop = default, Action? beforeSend = null) => coordinator.Run(expected, async () => {
        var owner = new Owner(botName!, expected);
        void Check() {
            if (reader.Account != expected) throw new ReadError("Bot-Sitzung geändert.");
        }
        Check();
        Plan? plan = null;
        if (action == "confirm") {
            plan = channel=="auto" ? automaticPending : pending;
            if (plan == null || plan.Owner != owner || plan.Channel != channel || args.Length != 1 ||
                args[0] != plan.Ticket || plan.Expires <= (clock ?? TimeProvider.System).GetUtcNow() || (app != 0 && app != plan.App))
                throw new ReadError("Bestätigung ungültig oder abgelaufen. Bitte neue Vorschau anfordern.");
            if(channel=="auto") automaticPending=null; else pending=null;
            app = plan.App;
            args = plan.Arguments;
            action = plan.Action;
        }
        bool useSession = UsesSession(app);
        var grant = useSession ? null : publisher?.Find(owner,app) ?? throw new ReadError(Publisher.Unavailable);
        if (action is not ("unlock" or "reset" or "setstat") || args.Length is 0 or > 100 ||
            args.Any(s => !LocalData.ValidId(s))) throw new ReadError("Ungültige Steam-Aktion oder Argumente.");
        var games = await Read(expected, 0, ct => reader.Games(expected, ct), token, true);
        var game = games.FirstOrDefault(g => g.Id == app) ?? throw new ReadError("Spiel fehlt in der Bibliothek.");
        var schema = useSession ? await session!.Read(expected,app,token) : null;
        if (schema?.InitialProof != null && (action != "unlock" || args is not [BitPreview.Wake]))
            throw new ReadError("Erstfreischaltung nur für Weckruf zulässig.");
        grant ??= schema!.Permissions(owner);
        var snapshot = await SnapshotOf(expected, game, token, schema);
        if (remaining != null && (schema == null || schema.InitialRows != null || action != "unlock" ||
            snapshot.Achievements.Any(a=>a.Unlocked == null)))
            throw new ReadError("Status oder Freigabe geändert. Bitte neu planen.");
        stop.ThrowIfCancellationRequested();
        if(remaining!=null && !remaining.SetEquals(snapshot.Achievements.Where(a=>a.Unlocked==false).Select(a=>a.Api)))
            throw new ProgressChanged();
        var changes = Resolve(grant, snapshot, action, args, schema);
        schema?.Build(expected, app, changes);
        Check();
        if (plan == null) {
            var ticket = Guid.NewGuid().ToString("N");
            var prepared = new Plan(owner, app, channel, action, args.ToArray(), changes, (clock ?? TimeProvider.System).GetUtcNow().AddMinutes(2), ticket, schema?.Crc,schema?.ProofFor(changes));
            if(channel=="auto") automaticPending=prepared; else pending=prepared;
            var lines = changes.Select(c => $"{c.Name}: {c.Before} → {c.Target}");
            return new SteamResult($"{owner.Bot} · {owner.SteamId} · {game.Name} ({app}) · {action} · {(useSession ? "SteamKit (experimentell)" : "Publisher")}\n" +
                string.Join("\n", lines) + schema?.WarningFor(changes) + (schema?.InitialProof == null ? "" :
                $"\nErstfreischaltung · {schema.InitialNotice} Kein gespeicherter Rohwert. Steam kann den Vorgang ablehnen.") +
                "\nÄndert Steam. Lokales Undo ist nicht möglich.", ticket);
        }
        if (schema?.Crc != plan.Crc || schema?.ProofFor(changes) != plan.InitialProof || !changes.SequenceEqual(plan.Changes)) throw new ReadError("Steam-Werte geändert. Neue Vorschau erforderlich.");
        var store = new BackupManager(storageRoot!, owner, Check);
        var data = await store.Load(token);
        var backup = await store.PrepareSteam(data, snapshot, action, changes, token);
        string?[] errors = new string?[changes.Length];
        cache.Remove((expected, app, typeof(Achievement)));
        cache.Remove((expected, app, typeof(Statistic)));
        cache.Remove((expected, app, typeof(StatReport)));
        try {
            Check();
            token.ThrowIfCancellationRequested();
            stop.ThrowIfCancellationRequested();
            beforeSend?.Invoke();
            if (schema != null) await session!.Store(expected, app, schema, changes, token);
            else await publisher!.Send(owner, app, changes, token);
            Check();
            if (action == "setstat") {
                var values = await Read(expected, app, ct => reader.Stats(expected, app, ct), token, true);
                for (int i = 0; i < changes.Length; i++) {
                    var current = values.SingleOrDefault(s => s.Name == changes[i].Name);
                    if (current == null || current.Type != snapshot.Statistics.Single(s => s.Name == changes[i].Name).Type || current.Raw != changes[i].Value)
                        errors[i] = "Zielwert von Steam nicht bestätigt.";
                }
            } else {
                var rows = await Read(expected, app, ct => reader is SteamReader steam
                    ? steam.ReadAchievements(expected, app, false, ct) : reader.Achievements(expected, app, ct), token, true, publish:false);
                for (int i = 0; i < changes.Length; i++)
                    if (rows.SingleOrDefault(a => a.Api == changes[i].Name)?.Unlocked != (action == "unlock"))
                        errors[i] = "Status von Steam nicht bestätigt.";
            }
        } catch (Exception e) {
            Array.Fill(errors, e is ReadError ? e.Message : "Steam-Änderung nicht bestätigt. Status vor erneutem Versuch prüfen.");
        }
        try {
            await store.FinishSteam(data, backup, errors);
        } catch (Exception e) when (e is IOException or UnauthorizedAccessException or ReadError) {
            throw new ReadError($"Abschlussprotokoll fehlt. Steam-Status vor erneutem Versuch prüfen. Backup {backup:N}");
        }
        var failed = errors.Count(e => e != null);
        if (failed > 0) throw new ReadError($"{changes.Length - failed}/{changes.Length} bestätigt. " +
            $"{errors.First(e => e != null)} Backup {backup:N}");
        return new SteamResult($"Steam-Status erneut gelesen: {changes.Length}/{changes.Length} bestätigt. Backup {backup:N}");
    }, token);

    private async Task<Snapshot> SnapshotOf(ulong account, Game game, CancellationToken token, SessionSchema? schema) {
        var rows = schema?.InitialRows ?? await Read(account, game.Id, ct => reader is SteamReader steam
            ? steam.ReadAchievements(account, game.Id, false, ct) : reader.Achievements(account, game.Id, ct), token, true, publish:false);
        var stats = schema?.Statistics ?? await Read(account, game.Id, ct => reader.Stats(account, game.Id, ct), token, true);
        return new(game, rows, stats.Select(s => new StatValue(s.Id, s.Name, s.Type, s.Raw)).ToArray());
    }

    private static Change[] Resolve(Grant grant, Snapshot snapshot, string action, string[] args, SessionSchema? schema) {
        List<Change> result = [];
        if (action == "setstat") {
            if (args.Length % 2 != 0) throw new ReadError("StatID und Wert paarweise angeben.");
            for (int i = 0; i < args.Length; i += 2) {
                if (!uint.TryParse(args[i], NumberStyles.None, CultureInfo.InvariantCulture, out var id))
                    throw new ReadError("StatID erforderlich.");
                var stat = snapshot.Statistics.SingleOrDefault(s => s.Id == id);
                if (stat == null || !grant.Statistics.Contains(stat.Name) ||
                    snapshot.Statistics.Count(s => s.Name == stat.Name) != 1 ||
                    snapshot.Achievements.Any(a => a.Api == stat.Name))
                    throw new ReadError($"Statistik {id} ist nicht zum Schreiben freigegeben.");
                if (schema != null) {
                    result.Add(schema.StatChange(stat,args[i+1]));
                    continue;
                }
                if (stat.Type != "Int32" || !int.TryParse(args[i+1], NumberStyles.None, CultureInfo.InvariantCulture, out var value))
                    throw new ReadError("Publisher-Modus benötigt eine nichtnegative Int32-Zahl.");
                if (stat.Raw == value) throw new ReadError($"{stat.Name} hat bereits den Zielwert.");
                result.Add(new(stat.Name, (uint)value, unchecked((int)stat.Raw).ToString(), value.ToString()));
            }
        } else {
            bool unlock = action == "unlock";
            foreach (var name in args) {
                var row = snapshot.Achievements.SingleOrDefault(a => a.Api == name);
                if (row?.Unlocked is not bool current || !grant.Achievements.Contains(name)
                    || snapshot.Statistics.Any(s => s.Name == name))
                    throw new ReadError($"{name} ist unbekannt oder nicht freigegeben.");
                if (current == unlock) throw new ReadError($"{name} hat bereits den Zielstatus.");
                result.Add(new(name, (unlock ? grant.UnlockValue : grant.ResetValue)!.Value,
                    current ? "frei" : "gesperrt", unlock ? "frei" : "gesperrt"));
            }
        }
        if (result.DistinctBy(c => c.Name).Count() != result.Count) throw new ReadError("Doppelte Felder.");
        return result.ToArray();
    }
}
