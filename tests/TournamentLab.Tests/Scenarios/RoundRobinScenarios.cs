using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Pairing;

namespace TournamentLab.Tests.Scenarios;

public sealed partial class TournamentScenarios
{
    [Fact, Trait("Story", "US-07"), Trait("TestStory", "TS-14")]
    public void TS14_RoundRobin()
    {
        var cup = new Tournament("Cup", TournamentFormat.RoundRobin);
        foreach (var name in new[] { "A", "B", "C", "D" }) cup.Register(name, 1500);

        var rounds = Enumerable.Range(1, 3).Select(i => RoundRobinStrategy.Build(cup.Players, i)).ToArray();

        Assert.All(rounds, round => Assert.Equal(2, round.Matches.Count));
        foreach (var player in cup.Players)
        {
            var opponents = rounds.SelectMany(r => r.Matches)
                .Where(m => m.SideA == player.Id || m.SideB == player.Id)
                .Select(m => m.SideA == player.Id ? m.SideB : m.SideA);
            Assert.Equal(cup.Players.Select(p => p.Id).Where(id => id != player.Id).Order(), opponents.Order());
        }
    }
}
