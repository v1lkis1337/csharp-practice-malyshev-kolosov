using TournamentLab.Core.Domain;
using TournamentLab.Core.Pairing;
using TournamentLab.Core.Standings;

namespace TournamentLab.Tests.Scenarios;

public sealed partial class TournamentScenarios
{
    [Fact, Trait("Story", "US-08"), Trait("TestStory", "TS-17")]
    public void TS17_OpenRound()
    {
        var cup = SwissCup(4);
        cup.RecordResult(cup.StartRound().Matches[0].Id, "=");
        var before = cup.Rounds;
        Assert.Throws<TournamentRuleException>(() => cup.StartRound());
        Assert.Same(before, cup.Rounds);
    }

    [Fact, Trait("Story", "US-08"), Trait("TestStory", "TS-18")]
    public void TS18_NoPairing()
    {
        var cup = SwissCup(2);
        DrawRound(cup);
        var before = cup.Rounds;
        Assert.Throws<TournamentRuleException>(() => cup.StartRound());
        Assert.Same(before, cup.Rounds);
    }

    [Fact, Trait("Story", "US-08"), Trait("TestStory", "TS-26")]
    public void TS26_Backtrack()
    {
        Guid Id(int n) => new Guid(n, 0, 0, new byte[8]);
        var rows = Enumerable.Range(1, 6).Select(i => new Standing(Id(i), 0, 0, 0, 1500)).ToArray();
        // Задаём граф допустимых пар напрямую через историю запрещённых встреч.
        var allowed = new[] { (1, 2), (1, 3), (2, 4), (5, 6) };
        var history = new List<Round>();
        for (int i = 1; i <= 6; i++)
        for (int j = i + 1; j <= 6; j++)
            if (!allowed.Contains((i, j)))
                history.Add(new Round(history.Count + 1,
                    [new Match(Guid.NewGuid(), Id(i), Id(j), Outcome.Draw)], null));

        var next = SwissStrategy.Build(history, rows);
        Assert.Equal(3, next.Matches.Count);
        foreach (var (a, b) in allowed.Skip(1))
            Assert.Contains(next.Matches, m => (m.SideA == Id(a) && m.SideB == Id(b)) ||
                (m.SideA == Id(b) && m.SideB == Id(a)));
    }
}
