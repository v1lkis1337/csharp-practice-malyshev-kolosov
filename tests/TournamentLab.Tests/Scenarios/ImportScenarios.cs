using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Storage;

namespace TournamentLab.Tests.Scenarios;

public sealed partial class TournamentScenarios
{
    [Fact, Trait("Story", "US-06"), Trait("TestStory", "TS-12")]
    public void TS12_ImportPlayers()
    {
        var cup = new Tournament("Cup", TournamentFormat.Swiss);

        var count = CsvImporter.Import(cup, "nickname,rating\nNeo,1500\nMax,1400");

        Assert.Equal(2, count);
        Assert.Equal(new[] { ("Neo", 1500), ("Max", 1400) },
            cup.Players.Select(p => (p.Nickname, p.InitialRating)));
    }

    [Fact, Trait("Story", "US-06"), Trait("TestStory", "TS-13")]
    public void TS13_AtomicImport()
    {
        var cup = new Tournament("Cup", TournamentFormat.Swiss);

        var error = Assert.Throws<TournamentRuleException>(
            () => CsvImporter.Import(cup, "nickname,rating\nNeo,1500\nMax,abc"));

        Assert.Contains("Строка 3:", error.Message);
        Assert.Empty(cup.Players);
    }
}
