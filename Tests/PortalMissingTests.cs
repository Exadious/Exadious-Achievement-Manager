using EXAAchievementManager;
using SteamKit2;
using SteamKit2.Internal;
using Xunit;

public sealed class PortalMissingTests {
    private static SessionSchema Sample(bool enabled=true, string fault="", uint original=0) {
        var root = new KeyValue("620");
        var fields = new KeyValue("stats");
        root.Children.Add(fields);
        var rows = new List<Achievement>();
        for(int i=1;i<=51;i++) {
            if(i==1 || i==32) fields.Children.Add(new KeyValue(i==1?"0":"1"){
                Children={new("type","ACHIEVEMENTS"),new("bits")}});
            string api=i==1 ? BitPreview.Wake : $"api{i}";
            rows.Add(new(api,api,"","","",false,null,null,null));
            var bit=new KeyValue((i%32).ToString()){Children={new("name",api)}};
            if(i==45 && fault=="protected") bit.Children.Add(new("permission","1"));
            if(i==45 && fault=="progress") bit.Children.Add(new KeyValue("progress"){Children={new("stat","score")}});
            fields.Children.Last()["bits"].Children.Add(bit);
        }
        using var buffer = new MemoryStream();
        root.SaveToStream(buffer,true);
        var data=new CPlayer_GetUserStats_Response {schema=buffer.ToArray(),crc_stats=7,
            stats={new(){stat_id=0,stat_value=original}}};
        var client=new CMsgClientGetUserStatsResponse {game_id=620,eresult=(int)EResult.OK,schema=data.schema,crc_stats=7,
            stats={new(){stat_id=0,stat_value=original}}};
        if(fault=="crc")client.crc_stats++;
        if(fault=="value")client.stats[0].stat_value++;
        if(fault=="present")client.stats.Add(new(){stat_id=1,stat_value=8});
        if(fault=="user")rows[40]=rows[40] with {Unlocked=true};
        var trace=new StatTrace();
        trace.Observe(data,client,620);
        var schema=SessionSchema.Parse(data,620);
        schema.AddMissingPortal(data,trace,rows.ToArray(),new(){
            achievement_progress={new(){appid=620,total=51,unlocked=fault=="total"?1u:(original & 2)>>1}}
        },enabled);
        Assert.Single(data.stats);
        return schema;
    }
    [Theory]
    [InlineData("protected")]
    [InlineData("progress")]
    [InlineData("crc")]
    [InlineData("value")]
    [InlineData("present")]
    [InlineData("user")]
    [InlineData("total")]
    public void RefuseAmbiguousInputs(string fault) {
        var session=Sample(true,fault);
        Assert.Equal(31,session.Permissions(new("Demo",42)).Achievements.Length);
        Assert.Null(session.InitialRows);
    }
    [Fact]
    public void OnlyRequestedBitsArePlanned() {
        Assert.False(new PluginConfig().AssumeZeroForPortalMissingBlocks);
        Assert.Equal(31,Sample(false).Permissions(new("Demo",42)).Achievements.Length);
        var session=Sample(original:3);
        Assert.Equal(51,session.Permissions(new("Demo",42)).Achievements.Length);
        Assert.True(session.InitialRows![0].Unlocked);
        Change[] changes=[new("api32",1,"gesperrt","frei"),new("api51",1,"gesperrt","frei")];
        var stat=Assert.Single(session.Build(42,620,changes).stats);
        Assert.Equal(1u,stat.stat_id);
        Assert.Equal(0x80001u,stat.stat_value);
        Assert.Contains("0x00080001",session.WarningFor(changes));
        Assert.NotNull(session.ProofFor(changes));
        Assert.NotEqual(session.ProofFor(changes),Sample().ProofFor(changes));
        Assert.Null(session.ProofFor([new(BitPreview.Wake,0,"","")]));
        Assert.Throws<ReadError>(()=>session.Build(42,620,[new("api32",0,"","")]));
    }
    [Fact]
    public void ActualPortalProfilesAndTies() {
        var order=UnlockOrder.Compare(UnlockOrder.Portal());
        Assert.Equal(51,order.Length);
        Assert.Equal(BitPreview.Wake,order[0].Api);
        Assert.Equal("ACH.WAKE_UP",order[1].Api);
        Assert.Equal("ACH.LASER",order[2].Api);
        Achievement Row(string id,int time)=>new(id,id,"","","",false,true,DateTimeOffset.FromUnixTimeSeconds(time),null);
        var ranks=UnlockOrder.Ranks([Row("a",2),Row("c",1),Row("b",1)]);
        Assert.Equal(3,ranks["a"]);
        Assert.Equal(1,ranks["b"]);
        Assert.Throws<ReadError>(()=>UnlockOrder.Ranks([Row("a",1),Row("b",1)]));
        Assert.Throws<ReadError>(()=>UnlockOrder.Ranks([Row("a",1) with {Unlocked=false}]));
        Assert.Throws<ReadError>(()=>UnlockOrder.Compare([ranks,new(){{"other",1}}]));
    }
}
