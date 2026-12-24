using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Standings;

namespace TournamentLab.Tests.Scenarios;

public sealed partial class TournamentScenarios
{
    private static Tournament SwissCup(int count)
    {
        var cup = new Tournament("Swiss", TournamentFormat.Swiss);
        for (int i = 1; i <= count; i++) cup.Register($"P{i}", 1500);
        return cup;
    }

    private static Round DrawRound(Tournament cup)
    {
        var round = cup.StartRound();
        foreach (var m in round.Matches) cup.RecordResult(m.Id, "=");
        return cup.Rounds[^1];
    }

    [Fact, Trait("Story", "US-08"), Trait("TestStory", "TS-15")]
    public void TS15_NoRematch()
    {
        var cup = SwissCup(4);
        for (int i = 0; i < 3; i++) DrawRound(cup);
        var matches = cup.Rounds.SelectMany(r => r.Matches).ToArray();
        Assert.Equal(Stage.Finished, cup.Stage);
        foreach (var p in cup.Players)
        {
            var a = matches.Where(m => m.SideA == p.Id).Select(m => m.SideB).ToArray();
            var b = matches.Where(m => m.SideB == p.Id).Select(m => m.SideA).ToArray();
            Assert.Equal(3, a.Union(b).Count());
            Assert.InRange(Math.Abs(a.Length - b.Length), 0, 1);
        }
    }

    [Fact, Trait("Story", "US-08"), Trait("TestStory", "TS-16")]
    public void TS16_OddField()
    {
        var cup = SwissCup(5);
        var first = DrawRound(cup);
        var second = DrawRound(cup);
        Assert.NotEqual(first.ByePlayerId, second.ByePlayerId);
        foreach (var r in cup.Rounds)
        {
            Assert.Equal(2, r.Matches.Count);
            Assert.NotNull(r.ByePlayerId);
            Assert.DoesNotContain(r.Matches, m => m.SideA == r.ByePlayerId || m.SideB == r.ByePlayerId);
        }
        foreach (var row in StandingsCalculator.Build(cup))
        {
            Assert.Equal(1500L, row.Rating);
            Assert.Equal(cup.Rounds.Any(r => r.ByePlayerId == row.PlayerId) ? 1.5m : 1m, row.Points);
        }
    }

    [Fact, Trait("Story", "US-08"), Trait("TestStory", "TS-28")]
    public void TS28_RotateBye()
    {
        var cup = SwissCup(5);
        var ids = cup.Players.Select(p => p.Id).Order().ToArray();
        Guid Id(int n) => ids[n - 1];
        bool HasPair(Round r, int a, int b) => r.Matches.Any(m =>
            (m.SideA == Id(a) && m.SideB == Id(b)) || (m.SideA == Id(b) && m.SideB == Id(a)));
        var first = DrawRound(cup);
        var second = cup.StartRound();
        Assert.Equal(Id(1), first.ByePlayerId);
        Assert.True(HasPair(first, 2, 3) && HasPair(first, 4, 5));
        Assert.Equal(Id(2), second.ByePlayerId);
        Assert.True(HasPair(second, 1, 4) && HasPair(second, 3, 5));
    }

    [Fact, Trait("Story", "US-08"), Trait("TestStory", "TS-29")]
    public void TS29_ScoreGroups()
    {
        var cup = SwissCup(4);
        var ids = cup.Players.Select(p => p.Id).Order().ToArray();
        var first = cup.StartRound();
        cup.RecordResult(first.Matches[0].Id, "1:0");
        cup.RecordResult(first.Matches[1].Id, "0:1");
        var next = cup.StartRound();
        Assert.Equal(new[] { (ids[3], ids[0]), (ids[1], ids[2]) },
            next.Matches.Select(m => (m.SideA, m.SideB)));
    }
}
