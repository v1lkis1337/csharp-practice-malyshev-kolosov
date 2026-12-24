using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Standings;

namespace TournamentLab.Tests.Scenarios;

public sealed partial class TournamentScenarios
{
    private static Tournament Bracket(bool groups = false)
    {
        var cup = new Tournament("Cup", groups ? TournamentFormat.GroupsAndPlayoff : TournamentFormat.Playoff);
        for (int i = 1; i <= (groups ? 8 : 4); i++) cup.Register($"P{i}", 1500);
        return cup;
    }

    [Fact, Trait("Story", "US-09"), Trait("TestStory", "TS-19")]
    public void TS19_SeededBracket()
    {
        var cup = new Tournament("Cup", TournamentFormat.Playoff);
        foreach (int i in new[] { 4, 2, 1, 3 }) cup.Register($"P{i}", 1600 - i);
        Guid Seed(int i) => cup.Players.Single(p => p.Nickname == $"P{i}").Id;
        var games = cup.StartRound().Matches;
        Assert.Equal((Seed(1), Seed(4)), (games[0].SideA, games[0].SideB));
        Assert.Equal((Seed(2), Seed(3)), (games[1].SideA, games[1].SideB));
        cup.RecordResult(games[0].Id, "1:0");
        cup.RecordResult(games[1].Id, "0:1");
        var final = cup.StartRound().Matches.Single();
        Assert.Equal((Seed(1), Seed(3)), (final.SideA, final.SideB));
        cup.RecordResult(final.Id, "0:1");
        Assert.Equal(Seed(3), cup.Champion);
        Assert.Equal(Stage.Finished, cup.Stage);
        cup.CorrectResult(final.Id, "1:0");
        Assert.Equal(Seed(1), cup.Champion);
    }

    [Fact, Trait("Story", "US-09"), Trait("TestStory", "TS-21")]
    public void TS21_KnockoutDraw()
    {
        var cup = Bracket();
        var round = cup.StartRound();
        Assert.Throws<TournamentRuleException>(() => cup.RecordResult(round.Matches[0].Id, "="));
        Assert.Same(round, cup.Rounds.Single());
        Assert.Throws<TournamentRuleException>(() => cup.StartRound());
        Assert.Null(cup.Champion);
    }

    [Fact, Trait("Story", "US-03"), Trait("TestStory", "TS-24")]
    public void TS24_LockedFinal()
    {
        var cup = Bracket();
        var games = cup.StartRound().Matches;
        foreach (var m in games) cup.RecordResult(m.Id, "1:0");
        cup.StartRound();
        var before = cup.Rounds;
        var table = StandingsCalculator.Build(cup);
        var error = Assert.Throws<TournamentRuleException>(() => cup.CorrectResult(games[0].Id, "0:1"));
        Assert.Contains("финал", error.Message);
        Assert.Same(before, cup.Rounds);
        Assert.Equal(table.ToArray(), StandingsCalculator.Build(cup).ToArray());
    }

    [Fact, Trait("Story", "US-04"), Trait("TestStory", "TS-09")]
    public void TS09_Draw()
    {
        var cup = Bracket(true);
        var game = cup.StartRound().Matches[0];
        cup.RecordResult(game.Id, "=");
        foreach (var row in cup.GroupTable(0))
        {
            Assert.Equal(1500L, row.Rating);
            Assert.Equal(row.PlayerId == game.SideA || row.PlayerId == game.SideB ? 0.5m : 0m, row.Points);
        }
    }

    [Fact, Trait("Story", "US-09"), Trait("TestStory", "TS-20")]
    public void TS20_GroupPlayoff()
    {
        var cup = Bracket(true);
        var ids = cup.Players.Select(p => p.Id).ToArray();
        for (int i = 0; i < 3; i++)
        foreach (var m in cup.StartRound().Matches)
            cup.RecordResult(m.Id, Array.IndexOf(ids, m.SideA) < Array.IndexOf(ids, m.SideB) ? "1:0" : "0:1");

        var games = cup.StartRound().Matches;
        Assert.Equal((ids[0], ids[5]), (games[0].SideA, games[0].SideB));
        Assert.Equal((ids[4], ids[1]), (games[1].SideA, games[1].SideB));
        var old = cup.Rounds;
        var error = Assert.Throws<TournamentRuleException>(() =>
            cup.CorrectResult(old[0].Matches[0].Id, "0:1"));
        Assert.Contains("полуфинал", error.Message);
        Assert.Same(old, cup.Rounds);
        cup.CorrectResult(old[0].Matches[1].Id, "0:1");
        Assert.Same(old[3], cup.Rounds[3]);
        foreach (var m in games) cup.RecordResult(m.Id, "1:0");
        cup.RecordResult(cup.StartRound().Matches.Single().Id, "1:0");
        Assert.Equal(ids[0], cup.Champion);
        Assert.Equal(4, StandingsCalculator.Build(cup).Count);
        Assert.Equal(3m, cup.GroupTable(0)[0].Points);
    }
}
