namespace EXAAchievementManager;

internal static class HistoryManager {
    internal static string List(AccountData data, string[] args, int page) {
        IEnumerable<HistoryEntry> rows = data.History;
        var oldest = args.Contains("--oldest");
        foreach (var filter in args) {
            if (filter == "--oldest") continue;
            if (filter == "--errors") rows = rows.Where(h => h.Error != null);
            else if (filter.StartsWith("app=", StringComparison.Ordinal)) {
                if (!uint.TryParse(filter[4..], out var id)) throw new ReadError("Ungültiger App-Filter.");
                rows = rows.Where(h => h.App == id);
            } else rows = rows.Where(h => Format(h).Contains(filter, StringComparison.OrdinalIgnoreCase));
        }
        return Library.Page("Historie", (oldest ? rows : rows.Reverse()).ToArray(), page, Format);
    }

    private static string Format(HistoryEntry h) =>
        $"{h.Utc:u} · {h.App} · {h.Action} {h.Field} · " +
        (h.Error != null ? $"Fehler: {h.Error}" : h.Before == h.After ? $"OK {h.BackupId:N}" :
        $"{h.Before ?? "–"} → {h.After ?? "–"}");
}
