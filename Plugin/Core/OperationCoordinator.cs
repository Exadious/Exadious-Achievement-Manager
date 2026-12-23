using System.Collections.Concurrent;

namespace ASFAchievementManager;

internal sealed class OperationCoordinator {
    // All games share the account journal. A bot-wide restore must exclude every game operation.
    private readonly ConcurrentDictionary<ulong, SemaphoreSlim> gates = new();

    internal async Task<T> Run<T>(ulong account, Func<Task<T>> work, CancellationToken token) {
        if (account == 0) throw new ReadError("Bot ist offline.");
        var gate = gates.GetOrAdd(account, static _ => new(1, 1));
        await gate.WaitAsync(token);
        try {
            token.ThrowIfCancellationRequested();
            return await work();
        } finally {
            gate.Release();
        }
    }
}
