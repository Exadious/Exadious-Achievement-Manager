using System.Collections.Concurrent;

namespace EXAAchievementManager;

internal sealed record BotInfo(string Name, ulong? SteamId64, bool Online);

// Keep the host instance so a reconnect is visible without a second init event.
internal sealed class BotService<T>(Func<T, BotInfo> snapshot) where T : class {
    private readonly ConcurrentDictionary<T, byte> bots = new(ReferenceEqualityComparer.Instance);

    internal bool Register(T bot) => bots.TryAdd(bot, 0);
    internal bool Remove(T bot) => bots.TryRemove(bot, out _);
    internal T[] Instances() => bots.Keys.ToArray();
    internal T? Find(string name) {
        var matches = bots.Keys.Where(b => snapshot(b).Name.Equals(name, StringComparison.Ordinal)).Take(2).ToArray();
        return matches.Length == 1 ? matches[0] : null;
    }
    internal BotInfo[] List() => bots.Keys.Select(snapshot).OrderBy(b => b.Name, StringComparer.Ordinal).ToArray();
}
