namespace EXAAchievementManager;

internal static class CommandHelp {
    internal static string Get(string[] args) {
        if (args.Length > 1) return "ach help [games|local|backup|steam]";
        return args.FirstOrDefault()?.ToLowerInvariant() switch {
            "games" => "ach games [time] [Seite] | search <Name/AppID> [--page N] | game <AppID> | list <AppID> [Seite] | info <AppID> <API/Name> | stats <AppID> [Seite]",
            "local" => "ach local <AppID> | favorites | recent | favorite <AppID> [API] on/off | watch <AppID> <StatID> on/off | time <AppID> <API> <yyyy-MM-ddTHH:mm:ssZ/off> | profiles <AppID> | profile <AppID> save <Name> <Filter> [APIs] / rename <Name> <Neu> / delete <Name> confirm",
            "backup" => "ach backup [AppID] | backups | backup-delete <ID> confirm | compare <ID> <ID> | export <ID> | import confirm | restore <ID> [confirm] | undo [ID confirm] | archive | history [app=ID] [--errors] [--oldest] [--page N] | history export",
            "steam" => "Nur Owner mit SteamKit- oder Publisher-Freigabe: ach support <AppID> | unlock <AppID> <APIs> | reset <AppID> <APIs> | setstat <AppID> <StatID> <Wert> […] | confirm <Code>",
            _ => "ach version | bots [Seite] | bot <Name> [Befehl] | games | search <Text> | list <AppID> | stats <AppID> | help games | help local | help backup | help steam"
        };
    }
}
