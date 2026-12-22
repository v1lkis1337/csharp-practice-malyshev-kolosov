using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Services;

namespace TournamentLab.Tests.Unit;

public sealed class CreationTests
{
    [Theory]
    [InlineData(TournamentFormat.Swiss)]
    [InlineData(TournamentFormat.RoundRobin)]
    [InlineData(TournamentFormat.Playoff)]
    [InlineData(TournamentFormat.GroupsAndPlayoff)]
    public void Constructor_PreservesSelectedFormat(TournamentFormat format)
    {
        var cup = new Tournament("Cup", format);
        Assert.Equal(format, cup.Format);
    }

    [Fact]
    public void Constructor_TrimsOnlyOuterSpaces()
    {
        var cup = new Tournament("  Winter Cup  ", TournamentFormat.Swiss);
        Assert.Equal("Winter Cup", cup.Name);
    }

    [Fact]
    public void Constructor_RejectsUnknownFormat()
    {
        Assert.Throws<TournamentRuleException>(() => new Tournament("Cup", (TournamentFormat)99));
    }

    [Fact]
    public void Create_DoesNotReplaceActiveTournament()
    {
        var service = new TournamentService();
        var original = service.Create("Cup", TournamentFormat.Swiss);
        Assert.Throws<TournamentRuleException>(() => service.Create("New", TournamentFormat.Playoff));
        Assert.Same(original, service.Current);
    }
}
