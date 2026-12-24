using System.Globalization;
using System.Text.Json;

namespace EXAAchievementManager;

internal static class GlobalRates {
    private static readonly HttpClient Client = new(new HttpClientHandler {
        AllowAutoRedirect=false, UseCookies=false
    }) { Timeout=TimeSpan.FromSeconds(4), MaxResponseContentBufferSize=2*1024*1024 };
    private static readonly Dictionary<uint,(DateTimeOffset Until,Dictionary<string,double> Rates)> Cache=new();

    internal static Dictionary<string,double> Parse(string json) {
        using var doc=JsonDocument.Parse(json);
        var rates=new Dictionary<string,double>(StringComparer.Ordinal);
        if(doc.RootElement.ValueKind!=JsonValueKind.Object ||
           !doc.RootElement.TryGetProperty("achievementpercentages",out var data) || data.ValueKind!=JsonValueKind.Object ||
           !data.TryGetProperty("achievements",out var items) || items.ValueKind!=JsonValueKind.Array) return rates;
        foreach(var item in items.EnumerateArray()) {
            if(item.ValueKind!=JsonValueKind.Object || !item.TryGetProperty("name",out var name) ||
                name.ValueKind!=JsonValueKind.String || string.IsNullOrWhiteSpace(name.GetString()) ||
                !item.TryGetProperty("percent",out var percent) ||
                !double.TryParse(percent.ToString(),NumberStyles.Float,CultureInfo.InvariantCulture,out var value) ||
                !(value is >=0 and <=100)) continue;
            rates.TryAdd(name.GetString()!,value);
        }
        return rates;
    }

    internal static async Task<Dictionary<string,double>> Get(uint app,CancellationToken token) {
        lock(Cache) {
            if(Cache.TryGetValue(app,out var entry) && entry.Until>DateTimeOffset.UtcNow) return entry.Rates;
        }
        Dictionary<string,double> rates;
        try {
            rates=Parse(await Client.GetStringAsync($"https://api.steampowered.com/ISteamUserStats/GetGlobalAchievementPercentagesForApp/v2/?gameid={app}",token));
        } catch(Exception e) when (!token.IsCancellationRequested && e is HttpRequestException or JsonException or OperationCanceledException) {
            rates=new();
        }
        lock(Cache) {
            if(Cache.Count>=128) Cache.Remove(Cache.MinBy(pair=>pair.Value.Until).Key);
            Cache[app]=(DateTimeOffset.UtcNow.AddMinutes(rates.Count==0?1:60),rates);
        }
        return rates;
    }
}
