using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using ArchiSteamFarm.IPC.Controllers.Api;
using ArchiSteamFarm.IPC.Responses;
using Microsoft.AspNetCore.Mvc;

namespace ASFAchievementManager;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record LocalOperation(string SteamId64, string[] Arguments, bool Confirm = false) {
    internal (ulong Account, string[] Args) Parse(string action) {
        if (action is not ("favorite" or "watch" or "time" or "profile" or "backup" or "restore" or "undo"
            or "backup-delete" or "archive" or "export" or "import" or "compare" or "history-export"))
            throw new ReadError("Unbekannte Aktion.");
        int limit = action == "profile" && Arguments?.ElementAtOrDefault(1) == "save" ? 5004 : 256;
        if (!ulong.TryParse(SteamId64, NumberStyles.None, CultureInfo.InvariantCulture, out var account) || account == 0
            || Arguments == null || Arguments.Length > limit || Arguments.Any(s => !LocalData.ValidId(s)))
            throw new ReadError("SteamID64 oder Argumente ungültig.");
        if (action == "history-export") {
            if (Arguments.Length != 0) throw new ReadError("Keine Argumente erwartet.");
            return (account, ["history", "export"]);
        }
        if (action == "backup-delete") {
            if (!Confirm || Arguments.Length != 1 || !Guid.TryParseExact(Arguments[0], "N", out var id) || id == Guid.Empty)
                throw new ReadError("Backup-ID und Bestätigung erforderlich.");
            return (account, [action, Arguments[0], "confirm"]);
        }
        bool delete = action == "profile" && Arguments.ElementAtOrDefault(1) == "delete";
        if (delete || action is "restore" or "undo" or "import") {
            int length = delete ? 3 : action == "import" ? 0 : action == "undo" && !Confirm ? 0 : 1;
            if (Arguments.Length != length || (!Confirm && (delete || action == "import")))
                throw new ReadError("Argumente oder Bestätigung fehlen.");
            if (Confirm) return (account, [action, .. Arguments, "confirm"]);
        }
        return (account, [action, .. Arguments]);
    }
}

[Route(ManagerController.Root)]
public sealed class ManagerController(ASFAchievementManager plugin) : ArchiController {
    internal const string Root = "/Api/ASFAchievementManager";
    private ObjectResult Error(int code, string reason) => StatusCode(code, new GenericResponse(false, reason));
    private IActionResult ResultOf(object result) => Ok(new GenericResponse<object>(result));

    [HttpGet("Settings")]
    public IActionResult Settings() => plugin.Config.Enabled
        ? ResultOf(new { plugin.Name, Version = plugin.Version.ToString(), plugin.Config.LogBotEvents,
            Transport = HttpContext == null ? "Unknown" : Transport(),
            SteamWrites = plugin.SessionEnabled || plugin.Writer?.Active == true, SteamKit = plugin.SessionEnabled, MaxPageSize = 100 })
        : Error(503, "Plugin deaktiviert.");

    [HttpGet("Bots")]
    public IActionResult Bots() => plugin.Config.Enabled
        ? ResultOf(plugin.Bots.List().Select(b => {
            var target=plugin.Bots.Find(b.Name);
            var service=target==null?null:plugin.For(target);
            var saved=service?.SavedStatus();
            var account=b.Online?b.SteamId64:saved?.Account??b.SteamId64;
            return new { b.Name, SteamId64=account?.ToString(CultureInfo.InvariantCulture), b.Online,
                ScheduleReadFailed=service?.ScheduleReadFailed==true, Notices=saved?.Account==account?saved?.Status.Notices:null,
                AutomaticApp=saved?.Account==account?saved?.Status.App:null };
        }).ToArray())
        : Error(503, "Plugin deaktiviert.");

    private async Task<IActionResult> Run(string bot, Func<Library,CancellationToken,Task<object>> work) {
        if (!plugin.Config.Enabled) return Error(503, "Plugin deaktiviert.");
        if (!LocalData.ValidId(bot)) return Error(400, "Ungültiger Botname.");
        var target = plugin.Bots.Find(bot);
        if (target == null) return Error(404, "Bot nicht gefunden.");
        if (!target.IsConnectedAndLoggedOn) return Error(409, "Bot ist offline.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(HttpContext.RequestAborted);
        timeout.CancelAfter(TimeSpan.FromSeconds(45));
        try {
            return ResultOf(await work(plugin.For(target), timeout.Token));
        } catch (ReadError e) {
            return Error(400, e.Message);
        } catch (OperationCanceledException) when (!HttpContext.RequestAborted.IsCancellationRequested) {
            return Error(504, "Zeitlimit erreicht.");
        } catch (Exception e) when (e is not OperationCanceledException) {
            plugin.LogIpc(e);
            return e is IOException or UnauthorizedAccessException or JsonException
                ? Error(500, "Speicherzugriff fehlgeschlagen.") : Error(502, "Datenabruf fehlgeschlagen.");
        }
    }

    [HttpGet("Bots/{bot}/Games")]
    public Task<IActionResult> Games(string bot, string? q = null, string? sort = null, int page = 1, int size = 25) =>
        Run(bot, (lib, ct) => lib.View("games", 0, page, size, q, sort, ct));

    [HttpGet("Bots/{bot}/Dashboard")]
    public Task<IActionResult> Dashboard(string bot, uint app=0) =>
        Run(bot, (lib, ct) => lib.View("dashboard", app, 1, 8, null, null, ct));

    [HttpGet("Bots/{bot}/Games/{app}")]
    public Task<IActionResult> Game(string bot, uint app) =>
        Run(bot, (lib, ct) => lib.View("game", app, 1, 1, null, null, ct));

    [HttpGet("Bots/{bot}/Games/{app}/{area}")]
    public Task<IActionResult> GameData(string bot, uint app, string area, string? q = null, string? filter = null,
        int page = 1, int size = 25, string? sort = null, string? rarity=null, string? visibility=null, string? scope=null) {
        area = area.ToLowerInvariant();
        if (area is not ("achievements" or "statistics" or "profiles" or "times" or "local"))
            return Task.FromResult<IActionResult>(Error(404, "Unbekannter Bereich."));
        if (app == 0) return Task.FromResult<IActionResult>(Error(400, "AppID fehlt."));
        return Run(bot, (lib, ct) => lib.View(area, app, page, size, q, filter, ct, sort, rarity, visibility, scope));
    }

    [HttpPost("Bots/{bot}/Games/{app}/Order")]
    [Consumes("application/json")]
    [RequestSizeLimit(1024)]
    public Task<IActionResult> Order(string bot, uint app, [FromBody] string[] ids) {
        if (Request.Headers["X-ASFAM-Request"].ToString() != "1")
            return Task.FromResult<IActionResult>(Error(403,"X-ASFAM-Request fehlt."));
        return Run(bot,async (lib,ct) => await lib.CompareProfiles(app,ids,ct));
    }

    [HttpPost("Bots/{bot}/Games/{app}/Automatic/{actionName}")]
    [Consumes("application/json")]
    [RequestSizeLimit(2048)]
    public Task<IActionResult> Automatic(string bot,uint app,string actionName,[FromBody] LocalOperation request) {
        if (Request.Headers["X-ASFAM-Request"].ToString()!="1" ||
            string.IsNullOrWhiteSpace(Request.Headers["Authentication"].ToString()))
            return Task.FromResult<IActionResult>(Error(403,"IPC-Authentifizierung erforderlich."));
        if (app==0 || !ulong.TryParse(request.SteamId64,out var account) || account==0 ||
            request.Arguments==null || request.Confirm!=(actionName is "start" or "resume" or "stopQueue" or "remove" or "earlier" or "later"))
            return Task.FromResult<IActionResult>(Error(400,"Ungültige Anfrage."));
        // Status and cancellation are local, including during a scheduler pause.
        bool edit=actionName is "remove" or "earlier" or "later";
        if (edit || (actionName is "status" or "stop" or "stopQueue" && request.Arguments.Length==0)) {
            if (!plugin.Config.Enabled || plugin.Bots.Find(bot) is not {} target)
                return Task.FromResult<IActionResult>(Error(404,"Bot nicht gefunden."));
            var service=plugin.For(target);
            if (target.IsConnectedAndLoggedOn ? target.SteamID!=account : service.SavedStatus()?.Account!=account)
                return Task.FromResult<IActionResult>(Error(409,"Konto geändert."));
            try {
                if(edit) {
                    if(request.Arguments.Length!=1 || !uint.TryParse(request.Arguments[0],out var queued) || queued==0)
                        throw new ReadError("Ungültige Spiel-ID.");
                    return Task.FromResult(ResultOf(service.EditWaiting(account,app,queued,actionName)));
                }
                if (actionName is "stop" or "stopQueue") service.StopAutomatic(account,app,actionName=="stopQueue");
                var status=service.StatusFor(account);
                return Task.FromResult(ResultOf(status.App==app ? status : new AutomaticStatus()));
            } catch(ReadError e) {return Task.FromResult<IActionResult>(Error(400,e.Message));}
            catch(Exception e) {
                plugin.LogIpc(e);
                return Task.FromResult<IActionResult>(Error(500,"Auftragsstatus konnte nicht gespeichert werden. Speicher prüfen."));
            }
        }
        return Run(bot,async (lib,ct) => {
            if (plugin.Bots.Find(bot)?.SteamID!=account) throw new ReadError("Bot-Sitzung geändert.");
            switch(actionName) {
                case "pause" or "resume" when request.Arguments.Length==0:
                    return lib.ManualControl(account,app,actionName=="resume");
                case "preview":
                    var comparison=await lib.CompareProfiles(app,request.Arguments,ct);
                    return await lib.PrepareAutomatic(account,app,comparison,ct);
                case "start" when request.Arguments.Length==1:
                    return lib.StartAutomatic(account,app,request.Arguments[0]);

                default: throw new ReadError("Ungültige Zeitplanaktion.");
            }
        });
    }

    [HttpGet("Bots/{bot}/History")]
    public Task<IActionResult> History(string bot, uint app = 0, string? q = null, int page = 1, int size = 25, string? filter = null,
        int days=0,string? scope=null,string? kind=null) =>
        Run(bot, (lib, ct) => lib.View("history", app, page, size, q, filter, ct,journal:new(days,scope,kind)));

    [HttpGet("Bots/{bot}/Backups")]
    public Task<IActionResult> Backups(string bot, uint app = 0, int page = 1, int size = 25,
        string? q=null,string? filter=null,int days=0,string? scope=null,string? kind=null,string? inspect=null) =>
        Run(bot, (lib, ct) => lib.View("backups", app, page, size, q, filter, ct,journal:new(days,scope,kind,inspect)));

    // ASF's trusted-proxy middleware resolves the request scheme. Never trust raw client headers.
    private string Transport() => Request.IsHttps ? "HTTPS" :
        HttpContext.Connection.RemoteIpAddress is { } ip && System.Net.IPAddress.IsLoopback(ip)
        && !Request.Headers.ContainsKey("X-Forwarded-Proto") && !Request.Headers.ContainsKey("X-Forwarded-For")
        && !Request.Headers.ContainsKey("X-Original-For") && !Request.Headers.ContainsKey("X-Original-Proto")
        ? "Loopback" : "HTTP";
    private bool ProtectedTransport() => Transport() is "HTTPS" or "Loopback";

    [HttpGet("Bots/{bot}/Games/{app}/Permissions")]
    public Task<IActionResult> Permissions(string bot, uint app) => Run(bot, async (lib, ct) => {
        var grant = await lib.Permission(app,ct);
        string? reason = grant == null ? plugin.Config.SteamKitApps?.Contains(app) == true
            ? "Nur Lesen · SteamKit ist inaktiv. ASF-IPC-Passwort und Plugin-Konfiguration prüfen."
            : $"Nur Lesen · App {app} fehlt in SteamKitApps und es gibt keine Publisher-Freigabe." : null;
        return new {
            SteamKit = lib.UsesSession(app),
            FirstUnlockStatus = grant?.FirstUnlockStatus, FirstUnlockOnly = grant?.FirstUnlockOnly == true,
            Reason = reason, Achievements = reason == null ? grant!.Achievements : Array.Empty<string>(),
            Statistics = reason == null && ProtectedTransport() ? grant!.Statistics : Array.Empty<string>()
        };
    });

    [HttpPost("Bots/{bot}/Games/{app}/Steam/{operation}")]
    [Consumes("application/json")]
    [RequestSizeLimit(65536)]
    public Task<IActionResult> WriteSteam(string bot, uint app, string operation, [FromBody] LocalOperation request) {
        if (Request.Headers["X-ASFAM-Request"].ToString() != "1"
            || string.IsNullOrWhiteSpace(Request.Headers["Authentication"].ToString()))
            return Task.FromResult<IActionResult>(Error(403, "IPC-Authentifizierung und X-ASFAM-Request erforderlich."));
        var channel = ProtectedTransport() ? "web" : "web-http";
        if (channel == "web-http" && operation == "setstat")
            return Task.FromResult<IActionResult>(Error(403, "Statistikänderungen erfordern HTTPS oder Loopback."));
        if (app == 0 || !ulong.TryParse(request.SteamId64, NumberStyles.None, CultureInfo.InvariantCulture, out var account)
            || account == 0 || request.Arguments == null || operation is not ("unlock" or "reset" or "setstat" or "confirm")
            || request.Confirm != (operation == "confirm"))
            return Task.FromResult<IActionResult>(Error(400, "Ungültige Steam-Anfrage."));
        return Run(bot, async (lib, ct) => await lib.SteamChange(account, channel, operation, app, request.Arguments, ct));
    }

    [HttpPost("Bots/{bot}/Operations/{actionName}")]
    [Consumes("application/json")]
    [RequestSizeLimit(65536)]
    public Task<IActionResult> Operation(string bot, string actionName, [FromBody] LocalOperation request) {
        if (Request.Headers["X-ASFAM-Request"].ToString() != "1")
            return Task.FromResult<IActionResult>(Error(403, "X-ASFAM-Request fehlt."));
        return Run(bot, async (lib, ct) => {
            var operation = request.Parse(actionName.ToLowerInvariant());
            return new { Message = await lib.Execute(operation.Args, ct, operation.Account) };
        });
    }
}
