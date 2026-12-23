using ArchiSteamFarm.Steam;
using System.Runtime.CompilerServices;

namespace ASFAchievementManager;

public sealed partial class ASFAchievementManager {
    private readonly ConditionalWeakTable<Bot, Library> libraries = new();

    internal static bool Allowed(EBotUserAccess access) =>
        access is EBotUserAccess.Master or EBotUserAccess.Owner;

    internal Library For(Bot bot) => libraries.GetValue(bot, CreateLibrary);

    internal static bool CanTarget(EBotUserAccess access, bool same, ulong sender, Func<ulong, EBotUserAccess> resolve) =>
        Allowed(access) && (same || access == EBotUserAccess.Owner || (sender != 0 && Allowed(resolve(sender))));

    private static string Status(Bot b) => $"{b.BotName} · {(b.IsConnectedAndLoggedOn ? "online" : "offline")} · {(b.SteamID == 0 ? "?" : b.SteamID.ToString())}";

    public async Task<string?> OnBotCommand(Bot bot, EBotUserAccess access, string message,
        string[] args, ulong steamID = 0, CancellationToken cancellationToken = default) {
        if (!Config.Enabled || args.Length == 0 || !args[0].Equals("ach", StringComparison.OrdinalIgnoreCase)
            || !Allowed(access)) return null;
        if (args.Length == 1 || args[1].Equals("help", StringComparison.OrdinalIgnoreCase))
            return CommandHelp.Get(args.Skip(2).ToArray());
        if (args.Length > 256 || args.Any(s => !LocalData.ValidId(s))) return "Ungültige Parameter.";
        if (args[1].Equals("version", StringComparison.OrdinalIgnoreCase))
            return args.Length == 2 ? $"{Name} {Version}" : "ach version";
        string[] command = args[1..];
        var origin = bot;
        bool Visible(Bot b) => CanTarget(access, ReferenceEquals(origin, b), steamID, b.GetAccess);
        if (args[1].Equals("bots", StringComparison.OrdinalIgnoreCase)) {
            int page = 1;
            if (args.Length > 3 || (args.Length == 3 && (!int.TryParse(args[2], out page) || page <= 0)))
                return "ach bots [Seite]";
            var visible = Bots.Instances().Where(Visible).OrderBy(b => b.BotName, StringComparer.Ordinal).ToArray();
            if (page > Math.Max(1, (visible.Length + 7) / 8)) return "Seite nicht vorhanden.";
            return Library.Page("Bots", visible, page, Status);
        }
        if (args[1].Equals("bot", StringComparison.OrdinalIgnoreCase)) {
            if (args.Length < 3) return "ach bot <Name> [Befehl]";
            var target = Bots.Find(args[2]);
            if (target == null || !Visible(target)) return "Bot nicht verfügbar.";
            if (args.Length == 3) return Status(target);
            bot = target;
            command = args[3..];
        }

        var prefix = $"<{bot.BotName}> ";
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(45));
        try {
            var library = For(bot);
            string action = command[0].ToLowerInvariant();
            if (action is "unlock" or "reset" or "setstat" or "confirm" or "support") {
                if (access != EBotUserAccess.Owner) return prefix + "Nur ASF Owner.";
                uint app = 0;
                if (action != "confirm" && (command.Length < 2 || !uint.TryParse(command[1], out app) || app == 0))
                    return prefix + CommandHelp.Get(["steam"]);
                if (action == "support") {
                    var grant = await library.Permission(app, timeout.Token);
                    return prefix + (grant == null ? Publisher.Unavailable :
                        $"{(library.UsesSession(app) ? "SteamKit (experimentell)" : "Publisher")} · {grant.Achievements.Length} Achievements und {grant.Statistics.Length} Statistiken. Keine Schreibprobe." +
                        (grant.FirstUnlockStatus == null ? "" : "\n" + grant.FirstUnlockStatus));
                }
                var result = await library.SteamChange(bot.SteamID, $"command:{steamID}", action, app,
                    command[(action == "confirm" ? 1 : 2)..], timeout.Token);
                return prefix + result.Message + (result.Ticket == null ? "" :
                    $"\nBinnen 2 Minuten: ach bot {bot.BotName} confirm {result.Ticket}");
            }
            return prefix + await library.Execute(command, timeout.Token);
        } catch (ReadError e) {
            return prefix + e.Message;
        } catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) {
            return prefix + "Zeitlimit erreicht.";
        } catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Text.Json.JsonException) {
            warn($"{Name} {prefix}Storage error ({e.GetType().Name})");
            return prefix + "JSON-Daten fehlen, sind ungültig oder nicht zugänglich.";
        } catch (Exception e) when (e is not OperationCanceledException) {
            warn($"{Name} {prefix}Steam read failed ({e.GetType().Name})");
            return prefix + "Steam-Daten konnten nicht gelesen werden.";
        }
    }
}
