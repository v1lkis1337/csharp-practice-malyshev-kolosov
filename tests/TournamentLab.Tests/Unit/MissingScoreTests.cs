using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;

namespace TournamentLab.Tests.Unit;

public sealed class MissingScoreTests
{
    [Fact]
    public void MissingScore_PreservesTournamentRules()
    {
        var cup = new Tournament("Cup", TournamentFormat.RoundRobin);
        cup.Register("A", 1500);
        cup.Register("B", 1500);
        var match = Assert.Single(cup.StartRound().Matches);
        Assert.Throws<TournamentRuleException>(() => cup.RecordResult(match.Id, null!));
        Assert.Equal(Outcome.Pending, cup.Rounds[0].Matches[0].Result);
        cup.RecordResult(match.Id, "1:0");
        Assert.Equal(Outcome.SideAWins, cup.Rounds[0].Matches[0].Result);
    }
}
