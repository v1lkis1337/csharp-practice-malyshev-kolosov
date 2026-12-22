using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Storage;

namespace TournamentLab.Tests.Unit;

public sealed class CsvTests
{
    private readonly Tournament cup = new("Cup", TournamentFormat.Swiss);
    private const string Header = "nickname,rating\n";

    [Fact]
    public void Import_RequiresHeader()
    {
        Assert.Throws<TournamentRuleException>(() => CsvImporter.Import(cup, "Neo,1500"));
    }

    [Fact]
    public void Import_RejectsHeaderWithoutPlayers()
    {
        Assert.Throws<TournamentRuleException>(() => CsvImporter.Import(cup, Header));
    }

    [Fact]
    public void Import_ReadsEscapedQuoteAndComma()
    {
        CsvImporter.Import(cup, "\uFEFFnickname,rating\r\n\"Max,\"\"X\"\"\",1400\r\n");
        Assert.Equal("Max,\"X\"", Assert.Single(cup.Players).Nickname);
    }

    [Theory]
    [InlineData("Fox,1,2")]
    [InlineData("Fox")]
    [InlineData("\"Fox,1")]
    [InlineData("Fox,-1")]
    [InlineData("Fox,2147483648")]
    [InlineData(" ,1400")]
    [InlineData(" ")]
    public void Import_ReportsLineOfInvalidRecord(string line)
    {
        var error = Assert.Throws<TournamentRuleException>(
            () => CsvImporter.Import(cup, Header + "Neo,1\n" + line));
        Assert.StartsWith("Строка 3:", error.Message);
        Assert.Empty(cup.Players);
    }

    [Fact]
    public void Import_DetectsDuplicateWithinFile()
    {
        Assert.Throws<TournamentRuleException>(() => CsvImporter.Import(cup, Header + "Fox,1\n fox ,2"));
        Assert.Empty(cup.Players);
    }

    [Fact]
    public void Import_LeavesExistingRosterIntact()
    {
        var original = cup.Register("Neo", 1300);
        Assert.Throws<TournamentRuleException>(() => CsvImporter.Import(cup, Header + "Fox,1\nNEO,2"));
        Assert.Same(original, Assert.Single(cup.Players));
    }
}
