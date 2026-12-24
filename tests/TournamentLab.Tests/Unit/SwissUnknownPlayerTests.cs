using TournamentLab.Core.Domain;
using TournamentLab.Core.Pairing;
using TournamentLab.Core.Standings;

namespace TournamentLab.Tests.Unit;

public sealed class SwissUnknownPlayerTests
{
    [Fact]
    public void SwissUnknownPlayer_PreservesTournamentRules()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var unknown = Guid.NewGuid();
        Standing[] table = [new(a, 0, 0, 0, 1500), new(b, 0, 0, 0, 1500)];
        var match = new Match(Guid.NewGuid(), a, unknown, Outcome.Draw);
        Round[] played = [new(1, [match], null)];
        Round[] skipped = [new(1, [], unknown)];
        Assert.Throws<TournamentRuleException>(() => SwissStrategy.Build(played, table));
        Assert.Throws<TournamentRuleException>(() => SwissStrategy.Build(skipped, table));
    }
}
