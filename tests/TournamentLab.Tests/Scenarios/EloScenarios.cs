using TournamentLab.Core.Results;

namespace TournamentLab.Tests.Scenarios;

public sealed partial class TournamentScenarios
{
    [Fact, Trait("Story", "US-04"), Trait("TestStory", "TS-08")]
    public void TS08_EqualElo()
    {
        var cup = CreateCup();
        var match = cup.StartRound().Matches.Single();

        cup.RecordResult(match.Id, "1:0");
        var ratings = EloCalculator.AfterRound(cup, 1);

        Assert.Equal(1516L, ratings[match.SideA]);
        Assert.Equal(1484L, ratings[match.SideB]);
    }

    [Fact, Trait("Story", "US-04"), Trait("TestStory", "TS-25")]
    public void TS25_ReplayElo()
    {
        var cup = CreateCup(3);
        var first = cup.StartRound().Matches.Single();
        cup.RecordResult(first.Id, "1:0");
        cup.RecordResult(cup.StartRound().Matches.Single().Id, "=");

        cup.CorrectResult(first.Id, "0:1");

        Assert.Equal(1484L, EloCalculator.AfterRound(cup, 1)[first.SideA]);
        Assert.Equal(1516L, EloCalculator.AfterRound(cup, 1)[first.SideB]);
        for (int i = 0; i < 2; i++)
        {
            var ratings = EloCalculator.AfterRound(cup, 2);
            Assert.Equal(new long[] { 1485, 1516, 1499 }, cup.Players.Select(p => ratings[p.Id]));
        }
    }
}
