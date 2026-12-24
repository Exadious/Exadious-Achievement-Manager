using System.Security.Cryptography;
using System.Text;
using System.IO.Compression;
using System.Text.Json;
using static global::EXAAchievementManager.LocalData;

namespace EXAAchievementManager;

internal sealed class BackupManager(string root, Owner owner, Action check) {
    internal static string Folder(string root, Owner owner) => Path.Combine(root,
        owner.SteamId.ToString(), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(owner.Bot))));
    private readonly JsonStorage storage = new(Folder(root, owner));
    internal const int Limit = 20;
    private const string State = "state.json";
    internal static string FileName(Guid id) => $"backup-{id:N}.json";

    internal async Task<AccountData> Load(CancellationToken token) {
        AccountData data;
        try {
            data = await storage.Read<AccountData>(State, token);
        } catch (FileNotFoundException) {
            return new(1, owner, [], [], []);
        }
        Require(data.Version == 1 && data.Owner == owner && data.Backups.All(b => b != null && b.Id != Guid.Empty)
            && data.Backups.DistinctBy(b => b.Id).Count() == data.Backups.Count
            && data.History.All(h => h != null && h.Owner == owner));
        if (data.PendingRemoval is {} pending)
            Require(pending.All(id => id != Guid.Empty && !data.Backups.Any(b => b.Id == id)));
        Validate(data.Games, 0);
        return data;
    }

    internal const int HistoryLimit = 2000;

    private async Task RotateHistory(AccountData data,CancellationToken token) {
        // Keep the most recent batch, including all pending Steam journal rows, together.
        if (data.History.Count <= HistoryLimit && (data.History.Count<=100 ||
            JsonSerializer.SerializeToUtf8Bytes(data.History,JsonStorage.Options).Length < 4*1024*1024)) return;
        int count=data.History.Count-Math.Clamp(data.History.Count/2,100,HistoryLimit/2);
        var segment=data.History.GetRange(0,count);
        var bytes=JsonSerializer.SerializeToUtf8Bytes(segment,JsonStorage.Options);
        var digest=Convert.ToHexString(SHA256.HashData(bytes));
        // A crash before committing state can only leave an identical archive on retry.
        await storage.Write($"history-{digest}.json",segment,token,true);
        data.History.RemoveRange(0,count);
    }

    private async Task Commit(AccountData data, CancellationToken token) {
        check();
        await RotateHistory(data,token);
        check();
        await storage.Write(State, data, token, true);
        // Only remove files after the replacement index is durable. Interrupted cleanup
        // is idempotent and retried on the next commit.
        if (data.PendingRemoval is not { Count: > 0 } pending) return;
        // A locked old file must not undo the committed journal or block new backups.
        foreach (var id in pending.ToArray()) {
            try { storage.DeleteBackup(id); pending.Remove(id); }
            catch(Exception e) when (e is IOException or UnauthorizedAccessException or ReadError) { }
        }
        if(pending.Count==0) data.PendingRemoval=null;
        // The persisted list is already safe to replay if clearing it fails.
        try { await storage.Write(State, data, CancellationToken.None, true); }
        catch(Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }

    private void Remove(AccountData data, BackupInfo info, string action) {
        Require(data.Backups.Remove(info));
        (data.PendingRemoval ??= []).Add(info.Id);
        data.History.Add(Entry(info.App, action, info.Id.ToString("N"), info.Id));
    }

    internal async Task Delete(AccountData data, Guid id, CancellationToken token) {
        var info = data.Backups.SingleOrDefault(b => b.Id == id) ?? throw new ReadError("Backup unbekannt.");
        Remove(data, info, "backup-delete");
        await Commit(data, token);
        if(data.PendingRemoval?.Contains(id)==true)
            throw new ReadError("Backup aus der Liste entfernt. Datei noch gesperrt. Bereinigung wird erneut versucht.");
    }

    private HistoryEntry Entry(uint app, string action, string field, Guid? id,
        string? before = null, string? after = null, string? error = null) =>
        new(DateTimeOffset.UtcNow, owner, app, action, field, before, after, id, error);

    internal async Task Failure(uint app, string action, string error, CancellationToken token) {
        var original = await Load(token);
        original.History.Add(Entry(app, action, "", null, error: error));
        await Commit(original, token);
    }

    private static void Verify(Backup backup, Owner expected) {
        Require(backup.Version == 1 && backup.Owner == expected && backup.Info.Id != Guid.Empty
            && backup.Info.Utc != default && backup.Info.Utc.Offset == TimeSpan.Zero
            && backup.History.All(h => h != null && h.Owner == expected));
        Validate(backup.Games, backup.Info.App);
        if (backup.Steam is { } steam) {
            Require(backup.Info.App != 0 && steam.Game.Id == backup.Info.App
                && steam.Achievements.All(a => a != null && ValidId(a.Api))
                && steam.Statistics.All(s => s != null && ValidId(s.Name))
                && steam.Achievements.DistinctBy(a => a.Api).Count() == steam.Achievements.Length
                && steam.Statistics.DistinctBy(s => s.Id).Count() == steam.Statistics.Length);
        }
    }

    internal async Task<Backup> Get(AccountData data, Guid id, CancellationToken token) {
        var info = data.Backups.FirstOrDefault(b => b.Id == id) ?? throw new ReadError("Backup unbekannt.");
        var backup = await storage.Read<Backup>(FileName(id), token);
        Verify(backup, owner);
        Require(backup.Info == info);
        return backup;
    }

    private async Task<Guid> Save(AccountData data, Backup backup, CancellationToken token) {
        Verify(backup, owner);
        check();
        var info = backup.Info;
        await storage.Write(FileName(info.Id), backup, token);
        data.Backups.Add(info);
        // All captures, including imports, are appended in creation order.
        while (data.Backups.Count > Limit) Remove(data, data.Backups[0], "backup-expired");
        data.History.Add(Entry(info.App, info.Kind, "backup", info.Id));
        return info.Id;
    }

    private Backup Capture(AccountData data, uint app, string kind, Snapshot? steam) =>
        new(1, owner, new(Guid.NewGuid(), DateTimeOffset.UtcNow, app, kind), Scope(data, app), steam,
            kind == "manual" ? data.History.Where(h => app == 0 || h.App == app).ToArray() : []);

    internal async Task<Guid> Create(AccountData data, uint app, Snapshot? steam, CancellationToken token) {
        var id = await Save(data, Capture(data, app, "manual", steam), token);
        await Commit(data, token);
        return id;
    }

    internal async Task<Guid> PrepareSteam(AccountData data, Snapshot snapshot, string action, Change[] changes,
        CancellationToken token) {
        var app = snapshot.Game.Id;
        var id = await Save(data, Capture(data, app, "steam-before", snapshot), token);
        foreach (var c in changes)
            data.History.Add(Entry(app, "steam-" + action, c.Name, id, c.Before, c.Target, "Bestätigung ausstehend"));
        await Commit(data, token);
        return id;
    }

    internal async Task FinishSteam(AccountData data, Guid id, string?[] errors) {
        for (int i = 0; i < errors.Length; i++) {
            int index = data.History.Count - errors.Length + i;
            if (data.History[index].BackupId != id) throw new InvalidOperationException();
            data.History[index] = data.History[index] with { Error = errors[i] };
        }
        // The account-specific journal remains valid even when the session disconnected during the POST.
        await storage.Write(State, data, CancellationToken.None, true);
    }

    internal async Task<Guid> Import(AccountData data, CancellationToken token) {
        var input = await storage.Read<Backup>("import.json", token);
        Verify(input, owner);
        var id = await Save(data, input with {
            Info = new(Guid.NewGuid(), DateTimeOffset.UtcNow, input.Info.App, "import")
        }, token);
        await Commit(data, token);
        return id;
    }

    internal async Task<string> Export(AccountData data, Backup? backup, CancellationToken token) {
        string name = $"export-{Guid.NewGuid():N}.json";
        check();
        if (backup != null) await storage.Write(name, backup, token);
        else await storage.Write(name, data.History, token);
        data.History.Add(Entry(backup?.Info.App ?? 0, "export", name, backup?.Info.Id));
        await Commit(data, token);
        return name;
    }

    internal async Task<string> Archive(AccountData data, CancellationToken token) {
        string name = $"archive-{Guid.NewGuid():N}.zip";
        string path = Path.Combine(Folder(root, owner), name);
        string temp = path + ".tmp";
        try {
            await using (var file = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                16384, FileOptions.Asynchronous))
            using (var archive = new ZipArchive(file, ZipArchiveMode.Create)) {
                async Task Add<T>(string entry, T value) {
                    await using var output = archive.CreateEntry(entry, CompressionLevel.Fastest).Open();
                    await JsonSerializer.SerializeAsync(output, value, JsonStorage.Options, token);
                }
                await Add(State, data);
                foreach (var b in data.Backups)
                    await Add(FileName(b.Id), await Get(data, b.Id, token));
            }
            token.ThrowIfCancellationRequested();
            check();
            File.Move(temp, path);
        } finally {
            File.Delete(temp);
        }
        data.History.Add(Entry(0, "archive", name, null));
        await Commit(data, token);
        return name;
    }

    internal async Task<string> Apply(AccountData data, uint app, string action,
        Dictionary<uint, Dictionary<string,string>> proposed, CancellationToken token) {
        Validate(proposed, app);
        var changes = Diff(Scope(data, app), proposed).ToArray();
        if (changes.Length == 0) return "Keine lokalen Änderungen.";
        var id = await Save(data, Capture(data, app, "auto", null), token);
        if (app == 0) data.Games.Clear();
        else data.Games.Remove(app);
        foreach (var (key, fields) in proposed)
            if (fields.Count > 0) data.Games.Add(key, fields);
        foreach (var change in changes)
            data.History.Add(Entry(change.App, action, change.Key, id, change.Old, change.New));
        await Commit(data, token);
        return $"{changes.Length} lokale Änderungen · Sicherung {id:N}";
    }

    internal static IEnumerable<string> Compare(Backup a, Backup b) {
        Require(a.Owner == b.Owner && a.Info.App == b.Info.App);
        foreach (var row in Diff(a.Games, b.Games))
            yield return $"{row.App} {row.Key}: {row.Old ?? "–"} → {row.New ?? "–"}";
        if (a.Steam is not {} first || b.Steam is not {} second) {
            if (a.Steam != b.Steam) yield return "Steam-Daten nur in einer Sicherung enthalten.";
            yield break;
        }
        var left = first.Achievements.ToDictionary(x => x.Api);
        var right = second.Achievements.ToDictionary(x => x.Api);
        foreach (var key in left.Keys.Union(right.Keys))
            if (left.GetValueOrDefault(key) != right.GetValueOrDefault(key)) yield return $"Achievement {key} geändert";
        var old = first.Statistics.ToDictionary(x => x.Id);
        var current = second.Statistics.ToDictionary(x => x.Id);
        foreach (var key in old.Keys.Union(current.Keys))
            if (old.GetValueOrDefault(key) != current.GetValueOrDefault(key))
                yield return $"Stat #{key}: {old.GetValueOrDefault(key)?.Raw} → {current.GetValueOrDefault(key)?.Raw}";
    }
}

