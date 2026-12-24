using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Results;

namespace TournamentLab.Tests.Unit;

public sealed class EloTests
{
    [Theory]
    [InlineData(Outcome.SideAWins, 1608, 1392)]
    [InlineData(Outcome.SideBWins, 1576, 1424)]
    [InlineData(Outcome.Draw, 1592, 1408)]
    public void Calculate_AccountsForRatingGap(Outcome result, long a, long b)
    {
        Assert.Equal((a, b), EloCalculator.Calculate(1600, 1400, result));
    }

    [Fact]
    public void Draw_EqualPlayersKeepRatings() =>
        Assert.Equal((1500L, 1500L), EloCalculator.Calculate(1500, 1500, Outcome.Draw));

    [Fact]
    public void Calculate_PreservesTotalAtHighRatings()
    {
        var (a, b) = EloCalculator.Calculate(int.MaxValue, int.MaxValue, Outcome.SideAWins);
        Assert.Equal(2L * int.MaxValue, a + b);
    }

    [Fact]
    public void Calculate_RejectsUnplayedMatch() =>
        Assert.Throws<TournamentRuleException>(() => EloCalculator.Calculate(1, 2, Outcome.Pending));

    [Fact]
    public void AfterRound_RejectsMissingRound() =>
        Assert.Throws<TournamentRuleException>(() =>
            EloCalculator.AfterRound(new Tournament("Cup", TournamentFormat.Swiss), 1));

    [Fact]
    public void AfterRound_IgnoresByeAndPendingMatches()
    {
        var cup = new Tournament("Cup", TournamentFormat.RoundRobin);
        foreach (var nick in new[] { "A", "B", "C" }) cup.Register(nick, 1500);
        cup.StartRound();
        Assert.All(EloCalculator.AfterRound(cup, 1).Values, r => Assert.Equal(1500L, r));
    }
}
