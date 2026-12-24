using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Standings;

namespace TournamentLab.Tests.Unit;

public sealed class StandingsTests
{
    private readonly Tournament cup = new("Cup", TournamentFormat.RoundRobin);

    public StandingsTests()
    {
        cup.Register("A", 1500);
        cup.Register("B", 1500);
    }

    [Fact]
    public void Build_PendingMatchAwardsNothing()
    {
        cup.StartRound();
        Assert.All(StandingsCalculator.Build(cup), row => Assert.Equal(0m, row.Points));
    }

    [Fact]
    public void Build_ByeIsNotAnOpponent()
    {
        cup.Register("C", 1500);
        var round = cup.StartRound();
        var bye = StandingsCalculator.Build(cup).Single(s => s.PlayerId == round.ByePlayerId);
        Assert.Equal((1m, 0m, 0m, 1500L), (bye.Points, bye.Buchholz, bye.Berger, bye.Rating));
    }

    [Fact]
    public void Build_DrawCountsHalfOfOpponentPoints()
    {
        cup.RecordResult(cup.StartRound().Matches.Single().Id, "=");
        Assert.All(StandingsCalculator.Build(cup), s =>
            Assert.Equal((0.5m, 0.5m, 0.25m), (s.Points, s.Buchholz, s.Berger)));
    }

    [Fact]
    public void Build_ThreeWayCycleFallsBackToId()
    {
        cup.Register("C", 1500);
        for (int i = 0; i < 3; i++)
        {
            var round = cup.StartRound();
            var game = round.Matches.Single();
            var playerA = cup.Players.Single(p => p.Id == game.SideA).Nickname;
            var playerB = cup.Players.Single(p => p.Id == game.SideB).Nickname;
            cup.RecordResult(game.Id, playerA + playerB is "AB" or "BC" or "CA" ? "1:0" : "0:1");
        }
        var rows = StandingsCalculator.Build(cup);
        Assert.All(rows, row => Assert.Equal(2m, row.Points));
        Assert.Equal(cup.Players.Select(p => p.Id).Order(), rows.Select(r => r.PlayerId));
    }

    [Fact]
    public void Build_CorrectionDuringLaterRoundPreservesPendingMatch()
    {
        cup.Register("C", 1500);
        var first = cup.StartRound().Matches.Single();
        cup.RecordResult(first.Id, "1:0");
        var next = cup.StartRound();
        cup.CorrectResult(first.Id, "=");
        Assert.Same(next, cup.Rounds[1]);
        Assert.Equal(Stage.RoundOpen, cup.Stage);
    }
}
