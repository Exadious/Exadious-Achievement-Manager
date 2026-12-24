using ArchiSteamFarm.Core;
using ArchiSteamFarm.Plugins.Interfaces;
using ArchiSteamFarm.Steam;
using SteamKit2;
using SteamKit2.Internal;

namespace EXAAchievementManager;

public sealed partial class EXAAchievementManager : IBotSteamClient {
    internal bool SessionEnabled => Config.Enabled && Config.SteamKitApps is { Length: > 0 }
        && ASF.GlobalConfig is { } config && (!config.IPC || !string.IsNullOrWhiteSpace(config.IPCPassword));

    public Task<IReadOnlyCollection<ClientMsgHandler>?> OnBotSteamHandlersInit(Bot bot, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyCollection<ClientMsgHandler>?>(Config.Enabled ? [new SessionHandler()] : null);
    }

    public Task OnBotSteamCallbacksInit(Bot bot, CallbackManager callbackManager, CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        if (Config.Enabled) {
            var handler = bot.GetRequiredHandler<SessionHandler>();
            callbackManager.Subscribe<SteamClient.DisconnectedCallback>(_ => {
                handler.Disconnected();
                if (libraries.TryGetValue(bot,out var library)) library.PauseAutomatic("Steam-Verbindung getrennt");
            });
        }
        return Task.CompletedTask;
    }

    private Library CreateLibrary(Bot bot) {
        var reader = new SteamReader(bot,Config.AssumeZeroForPortalWake,Config.AssumeZeroForPortalMissingBlocks);
        ISessionStore? session = SessionEnabled ? new SessionStore(reader, bot,
            app => SessionEnabled && Config.SteamKitApps!.Contains(app)) : null;
        return new Library(reader, bot.BotName, Path.Combine(ArchiSteamFarm.SharedInfo.ConfigDirectory, dataFolder),
            Writer, session: session) { AutomaticLog=warn };
    }
}

internal interface ISessionStore {
    bool Enabled(uint app);
    Task<SessionSchema> Read(ulong account, uint app, CancellationToken token);
    Task Store(ulong account, uint app, SessionSchema schema, Change[] changes, CancellationToken token);
}

internal sealed class SessionStore(SteamReader reader, Bot bot, Func<uint,bool> enabled) : ISessionStore {
    public bool Enabled(uint app) => enabled(app);
    public async Task<SessionSchema> Read(ulong account, uint app, CancellationToken token) {
        if (!Enabled(app) || reader.Account != account) throw new ReadError("SteamKit-Sitzung nicht verfügbar.");
        var schema = await reader.ReadSession(account, app, token);
        if (reader.Account != account) throw new ReadError("Steam-Konto gewechselt.");
        return schema;
    }

    public async Task Store(ulong account, uint app, SessionSchema schema, Change[] changes, CancellationToken token) {
        if (!Enabled(app) || reader.Account != account) throw new ReadError("SteamKit-Sitzung nicht verfügbar.");
        await bot.GetRequiredHandler<SessionHandler>().Send(schema.Build(account, app, changes), token);
    }
}

// One outstanding request per bot. Ignore late replies and messages belonging to other handlers.
internal sealed class SessionHandler : ClientMsgHandler {
    private sealed record Waiter(ulong Job, TaskCompletionSource<CMsgClientStoreUserStatsResponse> Result);
    private Waiter? waiting;

    private sealed record ReadJob(ulong Job, TaskCompletionSource<CMsgClientGetUserStatsResponse> Result);
    private ReadJob? reading;

    internal void Disconnected() {
        Volatile.Read(ref waiting)?.Result.TrySetException(new ReadError("Steam-Verbindung getrennt."));
        Volatile.Read(ref reading)?.Result.TrySetException(new ReadError("Steam-Verbindung getrennt."));
    }

    internal static void ConfigureRead(CMsgClientGetUserStats body, ulong account, uint app, uint? crc) {
        body.game_id = app;
        body.steam_id_for_user = account;
        if (crc.HasValue) {
            body.schema_local_version = -1;
            body.crc_stats = crc.Value;
        }
    }

    internal async Task<CMsgClientGetUserStatsResponse> ReadStats(ulong account, uint app, CancellationToken token, uint? crc = 0) {
        if (Client?.SteamID?.ConvertToUInt64() != account) throw new ReadError("Steam-Konto gewechselt.");
        var message = new ClientMsgProtobuf<CMsgClientGetUserStats>(EMsg.ClientGetUserStats) {
            SourceJobID = Client.GetNextJobID()
        };
        ConfigureRead(message.Body,account,app,crc);
        var job = new ReadJob(message.SourceJobID, new(TaskCreationOptions.RunContinuationsAsynchronously));
        if (Interlocked.CompareExchange(ref reading, job, null) != null) throw new ReadError("Statistikabfrage läuft.");
        try {
            token.ThrowIfCancellationRequested();
            Client.Send(message);
            var result = await job.Result.Task.WaitAsync(TimeSpan.FromSeconds(6), token);
            if (result.game_id != app || (EResult)result.eresult != EResult.OK || Client.SteamID?.ConvertToUInt64() != account)
                throw new ReadError($"Statistikantwort abgelehnt (App {result.game_id}, {(EResult)result.eresult}).");
            return result;
        } finally {
            Interlocked.CompareExchange(ref reading, null, job);
        }
    }

    public override void HandleMsg(IPacketMsg packetMsg) {
        if (packetMsg.MsgType == EMsg.ClientGetUserStatsResponse) {
            var job = Volatile.Read(ref reading);
            if (job != null && packetMsg.IsProto && job.Job == packetMsg.TargetJobID) {
                try {
                    job.Result.TrySetResult(new ClientMsgProtobuf<CMsgClientGetUserStatsResponse>(packetMsg).Body);
                } catch (Exception) {
                    job.Result.TrySetException(new ReadError("Ungültige Statistikantwort."));
                }
            }
            return;
        }
        var active = Volatile.Read(ref waiting);
        if (active == null || packetMsg.MsgType != EMsg.ClientStoreUserStatsResponse ||
            !packetMsg.IsProto || packetMsg.TargetJobID != active.Job) return;
        try {
            active.Result.TrySetResult(new ClientMsgProtobuf<CMsgClientStoreUserStatsResponse>(packetMsg).Body);
        } catch (Exception) {
            active.Result.TrySetException(new ReadError("Ungültige Steam-Antwort."));
        }
    }

    internal async Task Send(CMsgClientStoreUserStats2 body, CancellationToken token) {
        if (Client?.SteamID?.ConvertToUInt64() != body.settee_steam_id || body.settor_steam_id != body.settee_steam_id)
            throw new ReadError("Steam-Konto stimmt nicht überein.");
        var request = new ClientMsgProtobuf<CMsgClientStoreUserStats2>(EMsg.ClientStoreUserStats2) {
            SourceJobID = Client.GetNextJobID()
        };
        request.Body.game_id = body.game_id;
        request.Body.settor_steam_id = body.settor_steam_id;
        request.Body.settee_steam_id = body.settee_steam_id;
        request.Body.crc_stats = body.crc_stats;
        request.Body.stats.AddRange(body.stats);
        var active = new Waiter(request.SourceJobID, new(TaskCreationOptions.RunContinuationsAsynchronously));
        if (Interlocked.CompareExchange(ref waiting, active, null) != null)
            throw new ReadError("Steam-Anfrage läuft bereits.");
        try {
            token.ThrowIfCancellationRequested();
            Client.Send(request);
            var reply = await active.Result.Task.WaitAsync(TimeSpan.FromSeconds(15), token);
            Validate(reply, body.game_id);
        } finally {
            Interlocked.CompareExchange(ref waiting, null, active);
        }
    }

    internal static void Validate(CMsgClientStoreUserStatsResponse reply, ulong app) {
        if (reply.game_id != app || (EResult)reply.eresult != EResult.OK || reply.stats_out_of_date ||
            reply.stats_failed_validation.Count != 0)
            throw new ReadError($"Steam hat die Anfrage nicht vollständig bestätigt ({(EResult)reply.eresult}, " +
                $"veraltet: {reply.stats_out_of_date}, abgelehnte Felder: {reply.stats_failed_validation.Count}).");
    }
}
