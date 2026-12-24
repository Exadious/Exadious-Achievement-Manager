using EXAAchievementManager;
using SteamKit2;
using SteamKit2.Internal;
using Xunit;

public sealed class ReadFallbackTests {
    private static Achievement Row(string api, bool? status=null) => new(api,api,"","","",false,status,null,null);
    private static byte[] Schema(uint app,string api,bool numeric=false) {
        var root=new KeyValue(app.ToString());
        var stats=new KeyValue("stats");
        var field=new KeyValue("9");
        field.Children.Add(new("type","ACHIEVEMENTS"));
        var bits=new KeyValue("bits");
        var bit=new KeyValue("3");
        bit.Children.Add(new("name",api));
        bits.Children.Add(bit);
        field.Children.Add(bits);
        stats.Children.Add(field);
        if(numeric) {
            var value=new KeyValue("17");
            value.Children.Add(new("type","INT"));
            value.Children.Add(new("name","count"));
            stats.Children.Add(value);
        }
        root.Children.Add(stats);
        using var buffer=new MemoryStream();
        root.SaveToStream(buffer,true);
        return buffer.ToArray();
    }

    [Theory]
    [InlineData(620,"ACH.SURVIVE_CONTAINER_RIDE",8,true)]
    [InlineData(108710,"1",0,false)]
    public void FillsMissingStatesByExactApiAndRealBit(int app,string api,int bits,bool expected) {
        var raw=new CPlayer_GetUserStats_Response {schema=Schema((uint)app,api)};
        var alternate=new CMsgClientGetUserStatsResponse {
            game_id=(uint)app,eresult=(int)EResult.OK,stats={new(){stat_id=9,stat_value=(uint)bits}},
            achievement_blocks={new(){achievement_id=9,unlock_time={0,0,0,100}}}
        };
        var merged=AchievementStates.Merge(raw,alternate,(uint)app);
        var rows=AchievementStates.FromBits([Row(api),Row("other")],merged,(uint)app);
        Assert.Equal(expected,rows[0].Unlocked);
        Assert.Equal("StatsBits",rows[0].StatusSource);
        Assert.Equal(expected?DateTimeOffset.FromUnixTimeSeconds(100):(DateTimeOffset?)null,rows[0].UnlockedUtc);
        Assert.Null(rows[1].Unlocked);
        Assert.Equal(!expected,AchievementStates.FromBits([Row(api,!expected)],merged,(uint)app)[0].Unlocked);
        Assert.Contains("nur Achievements",StatDecoder.Report(merged,(uint)app).Notice);
    }

    [Theory]
    [InlineData(620,51)]
    [InlineData(108710,67)]
    public void OnlyInferWhenTotalsIdentifyAllMissingStates(int app,int total) {
        var rows=Enumerable.Range(1,total).Select(i=>Row(i.ToString())).ToArray();
        var data=new CPlayer_GetAchievementsProgress_Response {achievement_progress={
            new(){appid=(uint)app,total=(uint)total,unlocked=0}
        }};
        Assert.All(AchievementStates.FromProgress(rows,data,(uint)app),row=>{
            Assert.False(row.Unlocked);
            Assert.Equal("GetAchievementsProgress",row.StatusSource);
            Assert.Null(row.UnlockedUtc);
        });
        var progress=data.achievement_progress.Single();
        progress.unlocked=1;
        Assert.All(AchievementStates.FromProgress(rows,data,(uint)app),row=>Assert.Null(row.Unlocked));
        rows[0]=Row("1",true);
        Assert.All(AchievementStates.FromProgress(rows,data,(uint)app).Skip(1),row=>Assert.False(row.Unlocked));
        progress.total++;
        Assert.Null(AchievementStates.FromProgress(rows,data,(uint)app)[1].Unlocked);
        progress.total--;
        progress.Resetunlocked();
        Assert.Null(AchievementStates.FromProgress(rows,data,(uint)app)[1].Unlocked);
    }

    [Fact]
    public void MissingValuesAreNotZeroAndWrongGameIsRejected() {
        var raw=new CPlayer_GetUserStats_Response {schema=Schema(620,"TEST",true)};
        var extra=new CMsgClientGetUserStatsResponse {game_id=730,eresult=1,stats={new(){stat_id=17,stat_value=0}}};
        Assert.Empty(AchievementStates.Merge(raw,extra,620).stats);
        Assert.Contains("keine Werte",StatDecoder.Report(raw,620).Notice);
        extra.game_id=620;
        var report=StatDecoder.Report(AchievementStates.Merge(raw,extra,620),620);
        Assert.Null(report.Notice);
        Assert.Equal(0,Assert.Single(report.Rows).Value);
    }

    [Fact]
    public void AcceptsOnlySteamIconHashes() {
        string hash=new('a',40);
        var games=SteamReader.MapGames(new(){games={new(){appid=620,name="A",img_icon_url=hash},
            new(){appid=108710,name="B",img_icon_url="https://invalid/"}}});
        Assert.Equal(hash,games[0].IconHash);
        Assert.Null(games[1].IconHash);
    }
}
