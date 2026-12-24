using TournamentLab.Tests.Scenarios;
using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Services;

namespace TournamentLab.Tests.Unit;

public sealed class DuplicateJsonKeysTests
{
    [Fact]
    public void DuplicateJsonKeys_PreservesTournamentRules()
    {
        var service = new TournamentService();
        var store = new MemoryStore();
        var cup = service.Create("Cup", TournamentFormat.RoundRobin);
        cup.Register("Neo", 1500);
        service.Save(store);
        store.Data = store.Data.Insert(1, "\"Name\":\"Other\",");
        Assert.Throws<TournamentRuleException>(() => service.Load(store));
        Assert.Same(cup, service.Current);
    }
}
