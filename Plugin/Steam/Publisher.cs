using System.Globalization;
using System.Text.Json;
using ArchiSteamFarm.Core;

namespace EXAAchievementManager;

// Only for an operator-controlled publisher server. No secret is part of an IPC DTO.
internal sealed record Grant(uint App, string Bot, string SteamId64, string[] Achievements,
    string[] Statistics, uint? UnlockValue = null, uint? ResetValue = null) {
    internal string? FirstUnlockStatus { get; init; }
    internal bool FirstUnlockOnly { get; init; }
    internal void Validate() {
        if (App == 0 || !LocalData.ValidId(Bot) || !ulong.TryParse(SteamId64, NumberStyles.None,
            CultureInfo.InvariantCulture, out var id) || id == 0 || id.ToString() != SteamId64 ||
            Achievements.Concat(Statistics).Any(x => !LocalData.ValidId(x)) ||
            Achievements.Union(Statistics).Count() != Achievements.Length + Statistics.Length ||
            (Achievements.Length > 0 && (UnlockValue == null || ResetValue == null || UnlockValue == ResetValue)))
            throw new JsonException();
    }
}

internal record Change(string Name, uint Value, string Before, string Target);
internal interface IPublisher {
    Grant? Find(Owner owner, uint app);
    Task Send(Owner owner, uint app, Change[] changes, CancellationToken token);
}

internal sealed class Publisher(Grant[] grants, HttpClient http, Func<uint,string?> secret, Func<bool> enabled) : IPublisher {
    private static readonly HttpClient Client = new(new HttpClientHandler {
        AllowAutoRedirect = false, UseCookies = false
    }) { Timeout = TimeSpan.FromSeconds(15), MaxResponseContentBufferSize = 1024 * 1024 };
    internal const string Unavailable = "Nur Lesen. Keine aktive SteamKit- oder Publisher-Freigabe für dieses Spiel und diesen Bot.";
    internal bool Active => enabled() && grants.Any(g => !string.IsNullOrWhiteSpace(secret(g.App)));

    internal static Publisher? Load(string? json) {
        if (string.IsNullOrWhiteSpace(json)) return null;
        var entries = JsonSerializer.Deserialize<Grant[]>(json, JsonStorage.Options) ?? throw new JsonException();
        foreach (var g in entries) (g ?? throw new JsonException()).Validate();
        if (entries.DistinctBy(g => (g.App,g.Bot,g.SteamId64)).Count() != entries.Length) throw new JsonException();
        return new(entries, Client, app => Environment.GetEnvironmentVariable($"ASFAM_PUBLISHER_KEY_{app}"),
            () => ASF.GlobalConfig is { } config && (!config.IPC || !string.IsNullOrWhiteSpace(config.IPCPassword)));
    }

    public Grant? Find(Owner owner, uint app) {
        var g = grants.FirstOrDefault(x => x.App == app && x.Bot == owner.Bot && x.SteamId64 == owner.SteamId.ToString());
        return g != null && enabled() && !string.IsNullOrWhiteSpace(secret(app)) ? g : null;
    }

    public async Task Send(Owner owner, uint app, Change[] changes, CancellationToken token) {
        var g = Find(owner, app) ?? throw new ReadError(Unavailable);
        var key = secret(app);
        if (string.IsNullOrWhiteSpace(key) || changes.Length == 0) throw new ReadError(Unavailable);
        var fields = new Dictionary<string,string> {
            ["steamid"] = g.SteamId64, ["appid"] = app.ToString(CultureInfo.InvariantCulture),
            ["count"] = changes.Length.ToString(CultureInfo.InvariantCulture)
        };
        for (int i = 0; i < changes.Length; i++) {
            var c = changes[i];
            if (!(g.Statistics.Contains(c.Name) && c.Value <= int.MaxValue) &&
                !(g.Achievements.Contains(c.Name) && (c.Value == g.UnlockValue || c.Value == g.ResetValue)))
                throw new ReadError(Unavailable);
            fields[$"name[{i}]"] = c.Name;
            fields[$"value[{i}]"] = c.Value.ToString(CultureInfo.InvariantCulture);
        }
        using var request = new HttpRequestMessage(HttpMethod.Post,
            "https://partner.steam-api.com/ISteamUserStats/SetUserStatsForGame/v1/") {
            Content = new FormUrlEncodedContent(fields)
        };
        request.Headers.Add("x-webapi-key", key);
        using var response = await http.SendAsync(request, token);
        if (!response.IsSuccessStatusCode) throw new ReadError($"Steam HTTP {(int)response.StatusCode}. Änderung nicht bestätigt.");
        if (response.Headers.TryGetValues("x-eresult", out var codes) && codes.Any(value => value != "1"))
            throw new ReadError("Steam hat die Anfrage abgelehnt.");
        var body = await response.Content.ReadAsByteArrayAsync(token);
        if (body.Length > 0) {
            using var json = JsonDocument.Parse(body);
            var root = json.RootElement;
            if (Rejected(root) || (root.TryGetProperty("response", out var inner) && Rejected(inner)))
                throw new ReadError("Steam meldet einen Fehler. Änderung nicht bestätigt.");
        }
        // A successful HTTP exchange alone does not confirm the requested state.
    }

    private static bool Rejected(JsonElement payload) {
        if (payload.ValueKind != JsonValueKind.Object) return true;
        foreach (var field in payload.EnumerateObject()) {
            string value = field.Value.ToString();
            switch (field.Name.ToLowerInvariant()) {
                case "error" or "errormsg" when value is not ("" or "0" or "False"): return true;
                case "success" or "eresult" when value is not ("1" or "True" or "OK"): return true;
                case "result" when field.Value.ValueKind != JsonValueKind.Object &&
                    value is not ("1" or "True" or "OK"): return true;
            }
        }
        return false;
    }
}
