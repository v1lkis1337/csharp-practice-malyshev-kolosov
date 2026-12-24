using TournamentLab.Core.Domain;
using TournamentLab.Core.Pairing;

namespace TournamentLab.Tests.Unit;

public sealed class RoundRobinDuplicateIdTests
{
    [Fact]
    public void RoundRobinDuplicateId_PreservesTournamentRules()
    {
        var id = Guid.NewGuid();
        Player[] players = [new(id, "A", 1500), new(id, "B", 1400)];
        Assert.Throws<TournamentRuleException>(() => RoundRobinStrategy.Build(players, 1));
    }
}
