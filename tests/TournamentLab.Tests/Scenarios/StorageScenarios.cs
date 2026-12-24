using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Services;
using TournamentLab.Core.Standings;
using TournamentLab.Core.Storage;

namespace TournamentLab.Tests.Scenarios;

internal sealed class MemoryStore : ITournamentStore
{
    public string Data { get; set; } = "";
    public string Load() => Data;
    public void Save(string snapshot) => Data = snapshot;
}

public sealed partial class TournamentScenarios
{
    [Fact, Trait("Story", "US-10"), Trait("TestStory", "TS-22")]
    public void TS22_Resume()
    {
        var service = new TournamentService();
        var cup = service.Create("Cup", TournamentFormat.RoundRobin);
        foreach (var nick in new[] { "A", "B", "C", "D" }) cup.Register(nick, 1500);
        var games = cup.StartRound().Matches;
        cup.RecordResult(games[0].Id, "1:0");
        var store = new MemoryStore();
        service.Save(store);

        var loaded = new TournamentService().Load(store);
        Assert.Equal(Stage.RoundOpen, loaded.Stage);
        Assert.Equal(cup.Rounds[0].Matches.ToArray(), loaded.Rounds[0].Matches.ToArray());
        loaded.RecordResult(games[1].Id, "=");
        var winner = StandingsCalculator.Build(loaded).Single(row => row.PlayerId == games[0].SideA);
        Assert.Equal(1m, winner.Points);
        Assert.Equal(1516L, winner.Rating);
        Assert.Equal(Stage.RoundClosed, loaded.Stage);
        Assert.Equal(2, loaded.StartRound().Number);
    }

    [Fact, Trait("Story", "US-10"), Trait("TestStory", "TS-23")]
    public void TS23_BrokenJson()
    {
        var service = new TournamentService();
        var cup = service.Create("Cup", TournamentFormat.Swiss);
        var player = cup.Register("A", 1500);
        var error = Assert.Throws<TournamentRuleException>(() =>
            service.Load(new MemoryStore { Data = "{\"Version\":1," }));
        Assert.Contains("JSON", error.Message);
        Assert.Same(cup, service.Current);
        Assert.Same(player, cup.Players.Single());
    }
}
