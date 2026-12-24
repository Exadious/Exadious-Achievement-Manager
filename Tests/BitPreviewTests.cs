using EXAAchievementManager;
using SteamKit2;
using SteamKit2.Internal;
using Xunit;

public sealed class BitPreviewTests {
    [Theory]
    [InlineData("31",true)]
    [InlineData("0",false)]
    [InlineData("32",false)]
    [InlineData("-1",false)]
    public void SimulateWithoutCreatingRawValues(string target,bool mapped) {
        var bits = new KeyValue("bits");
        var rows = Enumerable.Range(0,51).Select(i => new Achievement(i == 1 ? BitPreview.Wake : $"api{i}",
            i == 1 ? "Weckruf" : $"name{i}","","","",false,null,null,null)).ToArray();
        var stats = new KeyValue("stats");
        for (int i=0;i<rows.Length;i++) {
            if (i%20 == 0) {
                bits = new KeyValue("bits");
                stats.Children.Add(new KeyValue((100+i).ToString()){Children={new("type","4"),bits}});
            }
            bits.Children.Add(new KeyValue(i==1 ? target : (i%20).ToString()){Children={new("name",rows[i].Api)}});
        }
        var root = new KeyValue("620"){Children={stats}};
        using var buffer = new MemoryStream();
        root.SaveToStream(buffer,true);
        var data = new CPlayer_GetUserStats_Response {schema=buffer.ToArray(),crc_stats=0};
        var extra = new CMsgClientGetUserStatsResponse {game_id=620,eresult=(int)EResult.OK,schema=data.schema,crc_stats=0};
        var trace = new StatTrace();
        var progress = new CPlayer_GetAchievementsProgress_Response {achievement_progress={new(){appid=620,total=51,unlocked=0}}};
        var resolved = AchievementStates.FromProgress(rows,progress,620);
        BitPreview? Preview() => BitPreview.Attach(resolved,620,data,trace,progress)[1].Preview;
        Assert.Null(Preview());
        trace.Observe(data,extra,620);
        var result = BitPreview.Attach(resolved,620,data,trace,progress);
        var preview = Assert.Single(result,a=>a.Preview != null).Preview!;
        Assert.Equal("Weckruf",preview.Name);
        Assert.Equal(51,preview.Total);
        if(mapped) Assert.Contains("0x80000000",preview.Mapping);
        else Assert.Null(preview.Mapping);
        Assert.All(result,a=>Assert.False(a.Unlocked));
        Assert.DoesNotContain("Preview",System.Text.Json.JsonSerializer.Serialize(result));
        Assert.Empty(data.stats);
        Assert.Empty(SessionSchema.Parse(data,620).Permissions(new Owner("Demo",1)).Achievements);
        progress.achievement_progress[0].unlocked=1;
        Assert.Null(Preview());
        progress.achievement_progress[0].unlocked=0;
        progress.achievement_progress[0].total=50;
        Assert.Null(Preview());
        progress.achievement_progress[0].total=51;
        resolved[0]=resolved[0] with {Unlocked=true};
        Assert.Null(Preview());
    }
}
