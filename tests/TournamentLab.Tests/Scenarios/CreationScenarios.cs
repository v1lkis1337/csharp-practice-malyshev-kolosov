using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Services;

namespace TournamentLab.Tests.Scenarios;

public sealed partial class TournamentScenarios
{
    [Fact, Trait("Story", "US-01"), Trait("TestStory", "TS-01")]
    public void TS01_CreateSwiss()
    {
        var service = new TournamentService();

        var cup = service.Create("Cup", TournamentFormat.Swiss);

        Assert.Same(cup, service.Current);
        Assert.Equal(Stage.Registration, cup.Stage);
        Assert.Equal(TournamentFormat.Swiss, cup.Format);
        Assert.Empty(cup.Players);
        Assert.Empty(cup.Rounds);
    }

    [Fact, Trait("Story", "US-01"), Trait("TestStory", "TS-02")]
    public void TS02_BlankTitle()
    {
        var service = new TournamentService();

        Assert.Throws<TournamentRuleException>(() => service.Create("  ", TournamentFormat.Swiss));

        Assert.Null(service.Current);
    }
}
