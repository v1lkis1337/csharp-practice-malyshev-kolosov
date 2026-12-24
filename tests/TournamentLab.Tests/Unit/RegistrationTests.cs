using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;

namespace TournamentLab.Tests.Unit;

public sealed class RegistrationTests
{
    private readonly Tournament cup = new("Cup", TournamentFormat.Swiss);

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("a\tb")]
    public void Register_RejectsInvalidNick(string nick)
    {
        Assert.Throws<TournamentRuleException>(() => cup.Register(nick, 1500));
        Assert.Empty(cup.Players);
    }

    [Fact]
    public void Register_TrimsNickname()
    {
        Assert.Equal("Fox", cup.Register(" Fox ", 0).Nickname);
    }

    [Fact]
    public void Register_AllowsZeroRating()
    {
        Assert.Equal(0, cup.Register("Fox", 0).InitialRating);
    }

    [Fact]
    public void Register_RejectsNegativeRating()
    {
        Assert.Throws<TournamentRuleException>(() => cup.Register("Fox", -1));
    }

    [Fact]
    public void Register_AssignsDistinctIds()
    {
        var a = cup.Register("Лис", 1500);
        var b = cup.Register("Рысь", 1500);
        Assert.NotEqual(a.Id, b.Id);
    }

    [Fact]
    public void Register_RejectsCyrillicDuplicate()
    {
        var original = cup.Register("Лис", 1500);
        Assert.Throws<TournamentRuleException>(() => cup.Register("ЛИС", 1400));
        Assert.Same(original, Assert.Single(cup.Players));
        Assert.Equal(1500, original.InitialRating);
    }
}
