using System.Text.Json;
using System.IO.Compression;
using ASFAchievementManager;
using Xunit;

public sealed class ManagerTests : IDisposable {
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("asfam-");
    private readonly LibraryTests.Fake steam = new();
    private readonly Owner owner = new("A", 42);
    [Fact]
    public async Task RetainsTwentyNewestAndPreservesExportsAndOtherBots() {
        await Run("backup", "B");
        await Run("backup");
        var first = (await State()).Backups.Single().Id;
        var export = await Run($"export {first:N}");
        for (int i=0; i<19; i++) await Run("backup");
        var before = await State();
        Assert.Equal(20, before.Backups.Count);
        await Run("favorite 1 on");
        var after = await State();
        Assert.Equal(before.Backups.Skip(1), after.Backups.Take(19));
        Assert.Equal("auto", after.Backups.Last().Kind);
        Assert.Equal(20, Directory.GetFiles(Folder, "backup-*.json").Length);
        Assert.False(File.Exists(Path.Combine(Folder, BackupManager.FileName(first))));
        Assert.True(File.Exists(Path.Combine(Folder, export)));
        Assert.Contains(after.History, h=>h.Action=="backup-expired" && h.BackupId==first);
        Assert.Single(Directory.GetFiles(BackupManager.Folder(root.FullName,new("B",42)),"backup-*.json"));
    }

    [Fact]
    public async Task DeleteRequiresConfirmationAndCannotUndoAnOlderEditInstead() {
        await Run("favorite 1 on");
        await Run("favorite 2 on");
        var id = (await State()).Backups.Last().Id;
        var cmd = $"backup-delete {id:N}";
        Assert.Throws<ReadError>(()=>new LocalOperation("42",[id.ToString("N")]).Parse("backup-delete"));
        Assert.Throws<ReadError>(()=>new LocalOperation("42",["../state.json"],true).Parse("backup-delete"));
        await Assert.ThrowsAsync<ReadError>(()=>Run(cmd));
        await Assert.ThrowsAsync<ReadError>(()=>Run(cmd+" confirm","B"));
        Assert.Equal(2,(await State()).Backups.Count);
        var op = new LocalOperation("42",[id.ToString("N")],true).Parse("backup-delete");
        await Run(string.Join(" ",op.Args));
        Assert.Single((await State()).Backups);
        Assert.False(File.Exists(Path.Combine(Folder,BackupManager.FileName(id))));
        Assert.Contains((await State()).History,h=>h.Action=="backup-delete" && h.BackupId==id);
        await Assert.ThrowsAsync<ReadError>(()=>Run("undo"));
        await Assert.ThrowsAsync<ReadError>(()=>Run(cmd+" confirm"));
        Assert.Contains("App 2",await Run("favorites"));
    }

    [Fact]
    public async Task HistoryRotationKeepsRecentEntriesAndArchivesTheRest() {
        var store=new BackupManager(root.FullName,owner,()=>{});
        var data=await store.Load(default);
        for(int i=0;i<BackupManager.HistoryLimit;i++)
            data.History.Add(new(DateTimeOffset.UtcNow,owner,1,"note",i.ToString(),null,null,null,null));
        await store.Create(data,0,null,default);
        var archive=Assert.Single(Directory.GetFiles(Folder,"history-*.json"));
        var older=await Files.Read<HistoryEntry[]>(Path.GetFileName(archive),default);
        var current=await State();
        Assert.Equal(BackupManager.HistoryLimit+1,older.Length+current.History.Count);
        Assert.Equal("0",older[0].Field);
        Assert.Equal("manual",current.History.Last().Action);
    }

    [Fact]
    public async Task LockedExpiredFileDoesNotPreventCommitAndCleanupIsRetried() {
        var store=new BackupManager(root.FullName,owner,()=>{});
        var data=await store.Load(default);
        var id=Guid.NewGuid();
        var path=Path.Combine(Folder,BackupManager.FileName(id));
        Directory.CreateDirectory(path);
        data.PendingRemoval=[id];
        await store.Create(data,0,null,default);
        Assert.Contains(id,(await State()).PendingRemoval!);
        Directory.Delete(path);
        await store.Create(await State(),0,null,default);
        var current=await State();
        Assert.Null(current.PendingRemoval);
        Assert.Equal(2,current.Backups.Count);
    }

    private string Folder => BackupManager.Folder(root.FullName, owner);
    private JsonStorage Files => new(Folder);
    private Task<AccountData> State() => Files.Read<AccountData>("state.json", default);
    // Construct a fresh library for each request to exercise persistence, not the memory cache.
    private Task<string> Run(string command, string bot = "A") =>
        new Library(steam, bot, root.FullName).Execute(command.Split(' '), default);
    public void Dispose() => root.Delete(true);

    [Fact]
    public async Task ArchiveIncludesEveryReferencedSnapshotAndJournal() {
        await Run("favorite 3 on");
        await Run("backup 3");
        Assert.Contains("App 3", await Run("favorites"));
        Assert.Contains("App 3", await Run("recent"));
        var state = await State();
        using var archive = ZipFile.OpenRead(Path.Combine(Folder, await Run("archive")));
        Assert.Equal(state.Backups.Count + 1, archive.Entries.Count);
        foreach (var b in state.Backups) Assert.NotNull(archive.GetEntry(BackupManager.FileName(b.Id)));
        await using var stream = archive.GetEntry("state.json")!.Open();
        var saved = await JsonSerializer.DeserializeAsync<AccountData>(stream, JsonStorage.Options);
        Assert.Equal(state.History, saved!.History);
    }

    [Fact]
    public async Task MissingBackupPreventsIncompleteArchive() {
        await Run("favorite 1 on");
        var id = (await State()).Backups.Single().Id;
        File.Delete(Path.Combine(Folder, BackupManager.FileName(id)));
        await Assert.ThrowsAsync<FileNotFoundException>(() => Run("archive"));
        Assert.Empty(Directory.GetFiles(Folder, "archive-*"));
        Assert.Contains("App 1", await Run("favorites"));
    }

    [Fact]
    public async Task PersistsMetadataAndHistory() {
        await Run("favorite 1 on");
        await Run("favorite 1 WIN on");
        await Run("watch 1 1 on");
        await Run("time 1 WIN 2020-01-02T03:04:05Z");
        var local = await Run("local 1");
        Assert.Contains("time:WIN = 2020", local);
        Assert.Contains("watch:1", local);
        Assert.Contains("achievement:WIN", local);
        var data = await State();
        Assert.Equal(4, data.Backups.Count);
        Assert.All(data.History, h => Assert.Equal(owner, h.Owner));
        var last = data.History.Last();
        Assert.Null(last.Before);
        Assert.Equal("2020-01-02T03:04:05Z", last.After);
        Assert.Contains("2020", await Run("history app=1 time:WIN --oldest"));
        var exported = await Run("history export");
        Assert.Equal(data.History.Count, (await Files.Read<HistoryEntry[]>(exported, default)).Length);
        Assert.Contains("keine Einträge", await Run("local 1", "B"));
        steam.Account = 99;
        Assert.Contains("keine Einträge", await Run("local 1"));
    }

    [Fact]
    public async Task RenameAndUndoRequireCurrentBackup() {
        await Run("profile 1 save First hidden WIN");
        await Run("profile 1 rename First Second");
        Assert.Contains("Second", await Run("profiles 1"));
        var id = (await State()).Backups.Last().Id;
        Assert.Contains(id.ToString("N"), await Run("undo"));
        await Assert.ThrowsAsync<ReadError>(() => Run($"undo {Guid.NewGuid():N} confirm"));
        await Run($"undo {id:N} confirm");
        Assert.Contains("First", await Run("profiles 1"));
        Assert.DoesNotContain("Second", await Run("profiles 1"));
        await Run("profile 1 delete First confirm");
        Assert.Contains("keine Einträge", await Run("profiles 1"));
    }

    [Fact]
    public async Task BackupRoundTripAndScopedRestore() {
        await Run("favorite 1 on");
        await Run("backup 1");
        var first = (await State()).Backups.Last().Id;
        var export = await Run($"export {first:N}");
        var saved = await Files.Read<Backup>(export, default);
        Assert.Equal(5u, Assert.Single(saved.Steam!.Statistics).Raw);
        Assert.Equal("WIN", Assert.Single(saved.Steam.Achievements).Api);
        await Run("favorite 1 off");
        await Run("favorite 2 on");
        await Run("backup 1");
        var second = (await State()).Backups.Last().Id;
        Assert.Contains("favorite", await Run($"compare {first:N} {second:N}"));
        await Files.Write("import.json", saved, default);
        await Run("import confirm");
        var imported = (await State()).Backups.Last().Id;
        Assert.NotEqual(first, imported);
        Assert.Contains("1 lokale", await Run($"restore {imported:N}"));
        Assert.DoesNotContain("favorite", await Run("local 1"));
        await Run($"restore {imported:N} confirm");
        Assert.Contains("favorite", await Run("local 1"));
        Assert.Contains("favorite", await Run("local 2"));
        Assert.Equal(2, steam.Details);
    }

    [Fact]
    public async Task FullRestoreAndConcurrentWrites() {
        await Task.WhenAll(Enumerable.Range(1,10).Select(n => Run($"favorite {n} on")));
        var state = await State();
        Assert.Equal(10, state.Games.Count);
        Assert.Equal(10, state.Backups.Count);
        Assert.Contains("Seite 2/2", await Run("backups --page 2"));
        await Run("backup");
        var backup = (await State()).Backups.Last();
        await Run("favorite 1 off");
        await Run("favorite 9 off");
        await Run($"restore {backup.Id:N} confirm");
        Assert.Equal(10, (await State()).Games.Count);
    }

    [Theory]
    [InlineData("owner")]
    [InlineData("app")]
    [InlineData("version")]
    [InlineData("field")]
    public async Task RejectsInvalidImports(string reason) {
        await Run("backup 1");
        var id = (await State()).Backups.Single().Id;
        var backup = await Files.Read<Backup>(BackupManager.FileName(id), default);
        var invalid = reason switch {
            "owner" => backup with { Owner = new("B", 42) },
            "app" => backup with { Info = backup.Info with { App = 2 } },
            "version" => backup with { Version = 9 },
            _ => backup with { Games = new() { [1] = new() { ["bad"] = "value" } } }
        };
        await Files.Write("import.json", invalid, default);
        await Assert.ThrowsAsync<ReadError>(() => Run("import confirm"));
        Assert.Single((await State()).Backups);
        Assert.Contains("Fehler", await Run("history --errors"));
    }

    [Fact]
    public async Task CorruptStateIsNeverOverwritten() {
        await Run("favorite 1 on");
        var path = Path.Combine(Folder, "state.json");
        await File.WriteAllTextAsync(path, "{");
        await Assert.ThrowsAsync<JsonException>(() => Run("favorite 1 off"));
        Assert.Equal("{", await File.ReadAllTextAsync(path));
        await Assert.ThrowsAsync<ReadError>(() => Files.Read<AccountData>("../state.json", default));
    }

    [Fact]
    public async Task CancelledWriteKeepsOriginalAndReleasesGate() {
        await Run("favorite 1 on");
        var state = await State();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Files.Write("state.json", state with { Version = 2 }, new(true), true));
        Assert.Equal(1, (await State()).Version);
        Assert.Empty(Directory.GetFiles(Folder, "*.tmp"));
        var coordinator = new OperationCoordinator();
        await Assert.ThrowsAsync<IOException>(() => coordinator.Run<int>(42, () => throw new IOException(), default));
        Assert.Equal(3, await coordinator.Run(42, () => Task.FromResult(3), default));
    }

    [Theory]
    [InlineData("favorite 1 MISSING on")]
    [InlineData("time 1 WIN 2020-12-01")]
    [InlineData("watch 1 999 on")]
    [InlineData("backup 99")]
    [InlineData("profile 1 save ../bad any")]
    public async Task FailedActionsOnlyRecordError(string command) {
        await Assert.ThrowsAsync<ReadError>(() => Run(command));
        var data = await State();
        Assert.Empty(data.Games);
        Assert.Empty(data.Backups);
        Assert.NotNull(Assert.Single(data.History).Error);
    }
}
