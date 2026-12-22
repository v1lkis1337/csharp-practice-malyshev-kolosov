using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Services;

namespace TournamentLab.Tests.Scenarios;

public sealed partial class TournamentScenarios
{
    [Fact, Trait("Story", "US-02"), Trait("TestStory", "TS-03")]
    public void TS03_Register()
    {
        var cup = new TournamentService().Create("Cup", TournamentFormat.Swiss);

        var player = cup.Register("Neo", 1500);

        Assert.Equal(player, Assert.Single(cup.Players));
        Assert.NotEqual(Guid.Empty, player.Id);
        Assert.Equal("Neo", player.Nickname);
        Assert.Equal(1500, player.InitialRating);
    }

    [Fact, Trait("Story", "US-02"), Trait("TestStory", "TS-04")]
    public void TS04_Duplicate()
    {
        var cup = new TournamentService().Create("Cup", TournamentFormat.Swiss);
        var first = cup.Register("Neo", 1500);

        Assert.Throws<TournamentRuleException>(() => cup.Register(" neo ", 1300));

        Assert.Equal(first, Assert.Single(cup.Players));
    }
}
