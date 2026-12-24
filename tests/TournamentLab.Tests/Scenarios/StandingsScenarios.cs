using TournamentLab.Core.Domain;
using TournamentLab.Core.Results;
using TournamentLab.Core.Standings;

namespace TournamentLab.Tests.Scenarios;

public sealed partial class TournamentScenarios
{
    [Fact, Trait("Story", "US-03"), Trait("TestStory", "TS-05")]
    public void TS05_RoundReport()
    {
        var cup = CreateCup();
        var match = cup.StartRound().Matches.Single();

        cup.RecordResult(match.Id, "1:0");

        Assert.Equal("1:0", MatchScore.Display(cup.Rounds[0].Matches[0].Result));
        var scores = StandingsCalculator.Build(cup).ToDictionary(s => s.PlayerId);
        Assert.Equal(1m, scores[match.SideA].Points);
        Assert.Equal(0m, scores[match.SideB].Points);
    }

    [Fact, Trait("Story", "US-03"), Trait("TestStory", "TS-07")]
    public void TS07_Protest()
    {
        var cup = CreateCup();
        var match = cup.StartRound().Matches.Single();
        cup.RecordResult(match.Id, "1:0");

        cup.CorrectResult(match.Id, "0:1");

        Assert.Single(cup.Rounds.Single().Matches);
        var scores = StandingsCalculator.Build(cup).ToDictionary(s => s.PlayerId);
        Assert.Equal((0m, 1484L), (scores[match.SideA].Points, scores[match.SideA].Rating));
        Assert.Equal((1m, 1516L), (scores[match.SideB].Points, scores[match.SideB].Rating));
    }

    [Fact, Trait("Story", "US-05"), Trait("TestStory", "TS-10")]
    public void TS10_TieBreak()
    {
        var cup = CreateCup(4);
        var players = cup.Players.ToDictionary(p => p.Nickname, p => p.Id);
        // Пять результатов промежуточного среза, шестой матч ещё открыт.
        Match Win(string a, string b) => new(Guid.NewGuid(), players[a], players[b], Outcome.SideAWins);
        Round[] rounds = [
            new(1, [Win("A", "D"), Win("B", "C")], null),
            new(2, [Win("C", "A"), Win("B", "D")], null),
            new(3, [Win("A", "B"), new Match(Guid.NewGuid(), players["C"], players["D"], Outcome.Pending)], null)
        ];

        var rows = StandingsCalculator.Rank(players.Values.ToDictionary(id => id, _ => 1500L), rounds);

        Assert.Equal((players["A"], 2m, 3m, 2m), (rows[0].PlayerId, rows[0].Points, rows[0].Buchholz, rows[0].Berger));
        Assert.Equal((players["B"], 2m, 3m, 1m), (rows[1].PlayerId, rows[1].Points, rows[1].Buchholz, rows[1].Berger));
    }

    [Fact, Trait("Story", "US-05"), Trait("TestStory", "TS-11")]
    public void TS11_HeadToHead()
    {
        var ids = "BACDE".Select((c, i) => (c, id: new Guid(i + 1, 0, 0, new byte[8])))
            .ToDictionary(x => x.c, x => x.id);
        Match Win(char a, char b) => new(Guid.NewGuid(), ids[a], ids[b], Outcome.SideAWins);
        Round[] rounds = [
            new(1, [Win('A','B'), Win('C','D')], ids['E']),
            new(2, [Win('A','C'), Win('D','E')], ids['B']),
            new(3, [Win('D','A'), Win('E','B')], ids['C']),
            new(4, [Win('E','A'), Win('B','C')], ids['D']),
            new(5, [Win('B','D'), Win('E','C')], ids['A'])
        ];

        var ratings = ids.Values.ToDictionary(id => id, _ => 1500L);
        // TS-11 задаёт показатели по десяти сыгранным матчам без бонусов за пропуск.
        var gamesOnly = rounds.Select(r => r with { ByePlayerId = null }).ToArray();
        var rows = StandingsCalculator.Rank(ratings, gamesOnly);
        Assert.Equal((2m, 8m, 3m), (rows[2].Points, rows[2].Buchholz, rows[2].Berger));
        var withByes = StandingsCalculator.Rank(ratings, rounds);
        Assert.Equal((3m, 12m, 5m), (withByes[2].Points, withByes[2].Buchholz, withByes[2].Berger));
        Assert.Equal("EDABC".Select(c => ids[c]), withByes.Select(r => r.PlayerId));

        Assert.Equal("EDABC".Select(c => ids[c]), rows.Select(r => r.PlayerId));
        Assert.Equal(rows[2].Berger, rows[3].Berger);
        Assert.Equal(rows[2].Buchholz, rows[3].Buchholz);
    }

    [Fact, Trait("Story", "US-03"), Trait("TestStory", "TS-27")]
    public void TS27_RebuildStandings()
    {
        var cup = CreateCup(4);
        var first = cup.StartRound();
        cup.RecordResult(first.Matches[0].Id, "1:0");
        cup.RecordResult(first.Matches[1].Id, "1:0");
        var second = cup.StartRound();
        cup.RecordResult(second.Matches[0].Id, "1:0");
        cup.RecordResult(second.Matches[1].Id, "0:1");
        var before = StandingsCalculator.Build(cup).ToDictionary(s => s.PlayerId);
        var c = cup.Players[2].Id;
        var d = cup.Players[3].Id;
        Assert.Equal((1m, 1m, 3m), (before[c].Buchholz, before[c].Berger, before[d].Buchholz));

        cup.CorrectResult(first.Matches[0].Id, "0:1");

        var table = StandingsCalculator.Build(cup);
        var after = table.ToDictionary(s => s.PlayerId);
        Assert.Equal((0m, 0m, 4m), (after[c].Buchholz, after[c].Berger, after[d].Buchholz));
        Assert.Equal(new decimal[] { 0, 2, 2, 0 }, cup.Players.Select(p => after[p.Id].Points));
        Assert.Equal(Outcome.SideBWins, cup.Rounds[0].Matches[0].Result);
        // В рабочей модели ID случайны, поэтому воспроизводим алфавитные ID из TS-27.
        var ids = cup.Players.Select((p, i) => (p.Id, key: new Guid(i + 1, 0, 0, new byte[8])))
            .ToDictionary(p => p.Id, p => p.key);
        var rounds = cup.Rounds.Select(r => r with {
            Matches = r.Matches.Select(m => m with { SideA = ids[m.SideA], SideB = ids[m.SideB] }).ToArray()
        }).ToArray();
        var fixedTable = StandingsCalculator.Rank(ids.Values.ToDictionary(id => id, _ => 1500L), rounds);
        Assert.Equal(new[] { 1, 2, 0, 3 }.Select(i => ids[cup.Players[i].Id]), fixedTable.Select(r => r.PlayerId));
    }
}
