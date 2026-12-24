using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Pairing;
using TournamentLab.Core.Standings;

namespace TournamentLab.Tests.Unit;

public sealed class SwissTests
{
    private readonly Tournament cup = new("Swiss", TournamentFormat.Swiss);

    [Fact]
    public void TooFewPlayersKeepsRegistrationOpen()
    {
        cup.Register("A", 1500);
        Assert.Throws<TournamentRuleException>(() => cup.StartRound());
        Assert.Empty(cup.Rounds);
        Assert.Equal(Stage.Registration, cup.Stage);
    }

    [Fact]
    public void ExhaustedPairsRejectAnotherDraw()
    {
        cup.Register("A", 1500);
        cup.Register("B", 1500);
        cup.RecordResult(cup.StartRound().Matches.Single().Id, "=");
        var history = cup.Rounds;
        Assert.Throws<TournamentRuleException>(() =>
            new SwissStrategy().BuildRound(cup, StandingsCalculator.Build(cup)));
        Assert.Same(history, cup.Rounds);
    }

    [Fact]
    public void CorrectionChangesNextDrawButKeepsAssignedMatches()
    {
        for (int i = 0; i < 4; i++) cup.Register($"P{i}", 1500);
        var games = cup.StartRound().Matches;
        foreach (var m in games) cup.RecordResult(m.Id, "1:0");
        cup.CorrectResult(games[0].Id, "0:1");
        var next = cup.StartRound();
        Assert.Contains(next.Matches, m => m.SideA == games[0].SideB && m.SideB == games[1].SideA);
        cup.CorrectResult(games[0].Id, "1:0");
        Assert.Same(next, cup.Rounds[1]);
        Assert.Throws<TournamentRuleException>(() => cup.StartRound());
    }
}
