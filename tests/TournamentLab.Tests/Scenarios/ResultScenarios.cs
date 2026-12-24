using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;

namespace TournamentLab.Tests.Scenarios;

public sealed partial class TournamentScenarios
{
    private static Tournament CreateCup(int count = 2)
    {
        var cup = new Tournament("Cup", TournamentFormat.RoundRobin);
        for (int i = 0; i < count; i++) cup.Register(((char)('A' + i)).ToString(), 1500);
        return cup;
    }

    [Fact, Trait("Story", "US-03"), Trait("TestStory", "TS-06")]
    public void TS06_InvalidScore()
    {
        var cup = CreateCup();
        var match = cup.StartRound().Matches.Single();

        Assert.Throws<TournamentRuleException>(() => cup.RecordResult(match.Id, "2:2"));

        Assert.Equal(Outcome.Pending, cup.Rounds.Single().Matches.Single().Result);
        Assert.Equal(Stage.RoundOpen, cup.Stage);
    }
}
