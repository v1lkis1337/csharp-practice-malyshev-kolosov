using System.Text.Json.Nodes;
using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Services;
using TournamentLab.Core.Standings;
using TournamentLab.Tests.Scenarios;

namespace TournamentLab.Tests.Unit;

public sealed class StorageTests
{
    private readonly TournamentService service = new();
    private readonly MemoryStore store = new();

    [Theory]
    [InlineData(TournamentFormat.Playoff, 4)]
    [InlineData(TournamentFormat.GroupsAndPlayoff, 8)]
    [InlineData(TournamentFormat.RoundRobin, 5)]
    [InlineData(TournamentFormat.Swiss, 4)]
    public void ReloadAtEveryStage(TournamentFormat format, int size)
    {
        var cup = service.Create("Кубок", format);
        for (int i = 0; i < size; i++) cup.Register($"P{i}", 1500 + i);
        void Reload()
        {
            service.Save(store);
            var expected = store.Data;
            var restored = service.Load(store);
            Assert.Equal(cup.Champion, restored.Champion);
            Assert.Equal(StandingsCalculator.Build(cup).ToArray(), StandingsCalculator.Build(restored).ToArray());
            service.Save(store);
            Assert.Equal(expected, store.Data);
            cup = restored;
        }
        Reload();
        for (int n = 0; n < 6 && cup.Stage != Stage.Finished; n++)
        {
            var round = cup.StartRound();
            Reload();
            foreach (var m in round.Matches)
            {
                cup.RecordResult(m.Id, "1:0");
                Reload();
            }
        }
        Assert.Equal(Stage.Finished, cup.Stage);
    }

    [Fact]
    public void SwissRetainsPairingsAfterCorrection()
    {
        var cup = service.Create("Cup", TournamentFormat.Swiss);
        for (int i = 0; i < 5; i++) cup.Register($"P{i}", 1500);
        var first = cup.StartRound();
        foreach (var m in first.Matches) cup.RecordResult(m.Id, "=");
        var next = cup.StartRound();
        cup.CorrectResult(first.Matches[0].Id, "1:0");
        service.Save(store);
        var loaded = service.Load(store);
        Assert.Equal(next.ByePlayerId, loaded.Rounds[1].ByePlayerId);
        Assert.Equal(next.Matches.ToArray(), loaded.Rounds[1].Matches.ToArray());
    }

    [Theory]
    [InlineData("version")]
    [InlineData("duplicate")]
    [InlineData("unknown")]
    [InlineData("stage")]
    [InlineData("result")]
    [InlineData("null")]
    [InlineData("missing")]
    [InlineData("matchId")]
    public void InvalidSnapshotLeavesCurrentIntact(string fault)
    {
        var cup = service.Create("Cup", TournamentFormat.RoundRobin);
        cup.Register("A", 1500);
        cup.Register("B", 1500);
        cup.StartRound();
        service.Save(store);
        var json = JsonNode.Parse(store.Data)!;
        var match = json["Rounds"]![0]!["Matches"]![0]!;
        switch (fault)
        {
            case "version": json["Version"] = 2; break;
            case "duplicate": json["Players"]![1]!["Id"] = cup.Players[0].Id; break;
            case "unknown": match["SideA"] = Guid.NewGuid(); break;
            case "stage": json["Stage"] = 99; break;
            case "result": match["Result"] = -1; break;
            case "null": json["Players"]![0] = null; break;
            case "missing": json.AsObject().Remove("Rounds"); break;
            case "matchId": match["Id"] = Guid.Empty; break;
        }
        store.Data = json.ToJsonString();
        Assert.Throws<TournamentRuleException>(() => service.Load(store));
        Assert.Same(cup, service.Current);
    }
}
