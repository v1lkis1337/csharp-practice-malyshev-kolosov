using TournamentLab.Core.Domain;
using TournamentLab.Core.Pairing;

namespace TournamentLab.Tests.Unit;

public sealed class RoundRobinTests
{
    private static Player[] Roster(int n) =>
        Enumerable.Range(1, n).Select(i => new Player(new Guid(i, 0, 0, new byte[8]), $"P{i}", 1500)).ToArray();

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void Build_RequiresOpponents(int n)
    {
        Assert.Throws<TournamentRuleException>(() => RoundRobinStrategy.Build(Roster(n), 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void Build_RejectsOutOfRangeRound(int number)
    {
        Assert.Throws<TournamentRuleException>(() => RoundRobinStrategy.Build(Roster(4), number));
    }

    [Fact]
    public void Build_TwoPlayersHaveOneMatchAndNoBye()
    {
        var round = RoundRobinStrategy.Build(Roster(2), 1);
        Assert.Single(round.Matches);
        Assert.Null(round.ByePlayerId);
    }

    [Fact]
    public void Build_FivePlayersHaveOneByeEach()
    {
        var players = Roster(5);
        var byes = Enumerable.Range(1, 5).Select(i => RoundRobinStrategy.Build(players, i).ByePlayerId);
        Assert.Equal(players.Select(p => (Guid?)p.Id).Order(), byes.Order());
    }

    [Theory]
    [InlineData(3)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(16)]
    public void Build_CoversRosterExactlyOncePerRound(int n)
    {
        var players = Roster(n);
        for (int i = 1; i <= n - 1 + n % 2; i++)
        {
            var round = RoundRobinStrategy.Build(players, i);
            var ids = round.Matches.SelectMany(m => new[] { m.SideA, m.SideB }).ToList();
            if (round.ByePlayerId is Guid id) ids.Add(id);
            Assert.Equal(players.Select(p => p.Id).Order(), ids.Order());
        }
    }

    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(8)]
    [InlineData(15)]
    public void Build_AllUnorderedPairsAppearOnce(int n)
    {
        var players = Roster(n);
        var pairs = Enumerable.Range(1, n - 1 + n % 2)
            .SelectMany(i => RoundRobinStrategy.Build(players, i).Matches)
            .Select(m => m.SideA.CompareTo(m.SideB) < 0 ? (m.SideA, m.SideB) : (m.SideB, m.SideA)).ToArray();
        Assert.Equal(n * (n - 1) / 2, pairs.Length);
        Assert.Distinct(pairs);
    }
}
