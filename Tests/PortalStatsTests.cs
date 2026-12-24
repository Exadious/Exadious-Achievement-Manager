using EXAAchievementManager;
using SteamKit2;
using SteamKit2.Internal;
using Xunit;

public sealed class PortalStatsTests {
    [Theory]
    [InlineData(0u,0u,"Bit 0 = 0")]
    [InlineData(3u,3u,"Bit 0 = 1")]
    [InlineData(1u,0u,"Bit 0 unbekannt")]
    public void PortalProbeRequiresCorroboration(uint a,uint b,string expected) {
        var original=Primary();
        original.stats.Clear();
        original.crc_stats=0;
        var player=new CPlayer_GetUserStats_Response {schema=original.schema,crc_stats=0,stats={new(){stat_id=0,stat_value=a}}};
        var client=new CMsgClientGetUserStatsResponse {
            game_id=620,eresult=(int)EResult.OK,schema=original.schema,crc_stats=0,stats={new(){stat_id=0,stat_value=b}}
        };
        Assert.Contains(expected,StatTrace.ComparePortal(original,player,client));
        client.game_id=621;
        Assert.Contains("unbekannt",StatTrace.ComparePortal(original,player,client));
        client.game_id=620;
        client.stats[0].Resetstat_id();
        Assert.Contains("unbekannt",StatTrace.ComparePortal(original,player,client));
        client.stats.Clear();
        Assert.Contains("unbekannt",StatTrace.ComparePortal(original,player,client));
        player.stats.Clear();
        Assert.Contains("unbekannt",StatTrace.ComparePortal(original,player,client));
        Assert.Empty(original.stats);
        Assert.Empty(SessionSchema.Parse(original,620).Permissions(new("Demo",42)).Achievements);
    }
    [Fact]
    public void EmptyPortalPairCreatesPreviewOnly() {
        var data = Primary();
        data.stats.Clear();
        data.crc_stats = 0;
        var extra = new CMsgClientGetUserStatsResponse {
            game_id=620,eresult=(int)EResult.OK,schema=data.schema,crc_stats=0
        };
        var trace = new StatTrace();
        trace.Observe(data,extra,620);
        Assert.True(trace.EmptyPair);
        var report = StatDecoder.Report(data,620,trace.EmptyPair);
        Assert.Empty(report.Rows);
        Assert.Empty(data.stats);
        Assert.Empty(SessionSchema.Parse(data,620).Statistics);
        Assert.Equal(118,report.Missing.Length);
        Assert.All(report.Display,line => {
            Assert.Equal(7,line.InitialValue);
            Assert.Equal("Schema",line.InitialSource);
            Assert.Null(line.Raw);
            Assert.Null(line.Value);
        });
        extra.achievement_blocks.Add(new(){achievement_id=0});
        trace.Observe(data,extra,620);
        Assert.False(trace.EmptyPair);
        extra.achievement_blocks.Clear();
        extra.Resetcrc_stats();
        trace.Observe(data,extra,620);
        Assert.False(trace.EmptyPair);
        extra.crc_stats=0;
        extra.schema=[0];
        trace.Observe(data,extra,620);
        Assert.False(trace.EmptyPair);
    }

    [Theory]
    [InlineData("INT",null,0)]
    [InlineData("Float","-1.25",-1.25f)]
    [InlineData("AVGRATE","2.5",2.5f)]
    [InlineData("FLOAT","NaN",null)]
    [InlineData("INT","invalid",null)]
    [InlineData("UNKNOWN",null,null)]
    public void TypedStartValues(string type,string? value,object? expected) {
        var field = new KeyValue("1"){Children={new("type",type)}};
        if(value != null) field.Children.Add(new("default",value));
        var root = new KeyValue("620"){Children={new KeyValue("stats"){Children={field}}}};
        using var buffer = new MemoryStream();
        root.SaveToStream(buffer,true);
        var data = new CPlayer_GetUserStats_Response {schema=buffer.ToArray(),crc_stats=0};
        var line = Assert.Single(StatDecoder.Report(data,620,true).Display);
        Assert.Equal(expected,line.InitialValue);
        if(value == null && expected != null) Assert.Equal("ImplicitZero",line.InitialSource);
        Assert.Null(Assert.Single(StatDecoder.Report(data,620).Display).InitialValue);
        data.stats.Add(new(){stat_id=1,stat_value=0});
        Assert.Null(Assert.Single(StatDecoder.Report(data,620,true).Display).InitialValue);
    }
    [Fact]
    public void TracePreservesAbsentAndExplicitZeroBeforeMerge() {
        var data = Primary();
        data.stats.Add(new(){stat_id=1});
        var before = StatTrace.Player(data);
        var client = new CMsgClientGetUserStatsResponse {
            game_id=620,eresult=(int)EResult.OK,crc_stats=12,schema=data.schema,
            stats={new(){stat_id=1,stat_value=0}}
        };
        Assert.True(StatTrace.SameSnapshot(data,client,620));
        AchievementStates.Merge(data,client,620);
        Assert.Contains("#1=fehlt",before);
        Assert.Contains("#1=00000000",StatTrace.Client(client));
        Assert.Contains("#1=00000000",StatTrace.Player(data));
    }

    [Fact]
    public void SessionRejectsConflictingOrIncompleteEvidence() {
        var data = Primary();
        var client = new CMsgClientGetUserStatsResponse {
            game_id=620,eresult=(int)EResult.OK,schema=data.schema,stats={new(){stat_id=0,stat_value=1}}
        };
        Assert.False(StatTrace.SameSnapshot(data,client,620));
        client.crc_stats=12;
        Assert.True(StatTrace.SameSnapshot(data,client,620));
        client.schema=[1];
        Assert.False(StatTrace.SameSnapshot(data,client,620));
        client.schema=data.schema;
        client.stats[0].stat_value=0;
        Assert.False(StatTrace.SameSnapshot(data,client,620));
        client.stats[0].stat_value=1;
        client.stats.Add(new(){stat_id=0,stat_value=1});
        Assert.False(StatTrace.SameSnapshot(data,client,620));
    }
    private static CPlayer_GetUserStats_Response Primary() {
        var root = new KeyValue("620");
        var stats = new KeyValue("stats");
        root.Children.Add(stats);
        stats.Children.Add(new KeyValue("0") { Children = { new("type","ACHIEVEMENTS") } });
        for (int i=1; i<=118; i++)
            stats.Children.Add(new KeyValue(i.ToString()) { Children = {
                new("type","INT"), new("name",$"counter{i}"), new("default","7")
            } });
        using var buffer = new MemoryStream();
        root.SaveToStream(buffer,true);
        return new() { schema=buffer.ToArray(), crc_stats=12, stats={new(){stat_id=0,stat_value=1}} };
    }

    [Fact]
    public void AchievementOnlyResponseStillNeedsStatistics() {
        var data = Primary();
        Assert.True(StatDecoder.NeedsSupplement(data,620,true));
        Assert.False(StatDecoder.NeedsSupplement(data,620,false));
        var report = StatDecoder.Report(data,620);
        Assert.Empty(report.Rows);
        Assert.Equal(118,report.Missing.Length);
        Assert.All(report.Missing,x => {
            Assert.Null(x.Raw);
            Assert.Null(x.Value);
            Assert.Equal(7,x.DefaultValue);
        });
    }

    [Theory]
    [InlineData(620,12,true)]
    [InlineData(620,13,false)]
    [InlineData(621,12,false)]
    public void FillGapsButKeepExplicitZero(int game,int crc,bool compatible) {
        var data = Primary();
        data.stats.Add(new(){stat_id=1,stat_value=0});
        data.stats.Add(new(){stat_id=2});
        var extra = new CMsgClientGetUserStatsResponse {
            game_id=(uint)game, crc_stats=(uint)crc, eresult=(int)EResult.OK
        };
        for (uint i=1; i<=118; i++) extra.stats.Add(new(){stat_id=i,stat_value=42});
        var merged = AchievementStates.Merge(data,extra,620);
        var report = StatDecoder.Report(merged,620);
        Assert.Equal(compatible ? 118 : 1,report.Rows.Length);
        Assert.Equal(0,report.Rows.Single(x=>x.Id==1).Value);
        if (compatible) Assert.Equal(42,report.Rows.Single(x=>x.Id==2).Value);
        Assert.Equal(!compatible,StatDecoder.NeedsSupplement(merged,620,true));
    }
}
