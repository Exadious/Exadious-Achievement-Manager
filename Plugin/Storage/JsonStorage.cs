using System.Text.Json;
using System.Text.Json.Serialization;

namespace ASFAchievementManager;

internal sealed class JsonStorage(string folder) {
    private const int Limit = 32 * 1024 * 1024;
    internal static readonly JsonSerializerOptions Options = new() {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        AllowDuplicateProperties = false,
        MaxDepth = 24
    };

    private string Resolve(string name) {
        if (Path.GetFileName(name) != name || !name.EndsWith(".json", StringComparison.Ordinal))
            throw new ReadError("Ungültiger Dateiname.");
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, name);
        if (new FileInfo(path).LinkTarget != null) throw new ReadError("Dateiverknüpfung abgelehnt.");
        return path;
    }

    // Checkpoints are serialized while holding the per-bot lifecycle lock.
    internal T? LoadCheckpoint<T>(string name) where T : class {
        try {
            using var stream = File.OpenRead(Resolve(name));
            if (stream.Length>Limit) throw new ReadError("Zeitplan zu groß.");
            return JsonSerializer.Deserialize<T>(stream,Options) ?? throw new JsonException();
        } catch (FileNotFoundException) { return null; }
    }

    internal void SaveCheckpoint<T>(string name,T value) {
        var path = Resolve(name);
        string temp = path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try {
            using (var stream = new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                JsonSerializer.Serialize(stream,value,Options);
                if (stream.Length>Limit) throw new ReadError("Zeitplan zu groß.");
                stream.Flush(true);
            }
            File.Move(temp,path,true);
        } finally { File.Delete(temp); }
    }

    internal void DeleteBackup(Guid id) => File.Delete(Resolve(BackupManager.FileName(id)));

    internal async Task<T> Read<T>(string name, CancellationToken token) where T : class {
        await using var file = new FileStream(Resolve(name), FileMode.Open, FileAccess.Read, FileShare.Read,
            16384, FileOptions.Asynchronous | FileOptions.SequentialScan);
        if (file.Length > Limit) throw new ReadError("JSON überschreitet 32 MiB.");
        return await JsonSerializer.DeserializeAsync<T>(file, Options, token) ?? throw new JsonException();
    }

    internal async Task Write<T>(string name, T value, CancellationToken token, bool replace = false) {
        var path = Resolve(name);
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try {
            await using (var file = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                16384, FileOptions.Asynchronous)) {
                await JsonSerializer.SerializeAsync(file, value, Options, token);
                if (file.Length > Limit) throw new ReadError("JSON überschreitet 32 MiB.");
                await file.FlushAsync(token);
                file.Flush(true);
            }
            token.ThrowIfCancellationRequested();
            File.Move(temp, path, replace);
        } finally {
            File.Delete(temp);
        }
    }
}
