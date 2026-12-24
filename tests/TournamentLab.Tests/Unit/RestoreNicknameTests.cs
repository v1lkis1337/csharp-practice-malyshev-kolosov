using TournamentLab.Tests.Scenarios;
using System.Text.Json.Nodes;
using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Services;

namespace TournamentLab.Tests.Unit;

public sealed class RestoreNicknameTests
{
    [Fact]
    public void RestoreNickname_PreservesTournamentRules()
    {
        var service = new TournamentService();
        var store = new MemoryStore();
        var cup = service.Create("Cup", TournamentFormat.RoundRobin);
        cup.Register("Neo", 1500);
        service.Save(store);
        var json = JsonNode.Parse(store.Data)!;
        json["Players"]![0]!["Nickname"] = " Neo ";
        store.Data = json.ToJsonString();
        var restored = service.Load(store);
        var player = Assert.Single(restored.Players);
        Assert.Equal("Neo", player.Nickname);
        Assert.Equal(cup.Players[0].Id, player.Id);
        Assert.Throws<TournamentRuleException>(() => restored.Register("neo", 1200));
    }
}
