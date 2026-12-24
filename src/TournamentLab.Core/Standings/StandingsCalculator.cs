using TournamentLab.Core.Domain;
using TournamentLab.Core.Results;

namespace TournamentLab.Core.Standings;

public static class StandingsCalculator
{
    public static IReadOnlyList<Standing> Build(Tournament cup)
    {
        var ratings = EloCalculator.AfterRound(cup, cup.Rounds.Count);
        if (cup.GroupRounds == 0) return Rank(ratings, cup.Rounds);
        if (cup.Rounds.Count <= cup.GroupRounds)
            return cup.GroupTable(0).Concat(cup.GroupTable(1)).ToArray();
        var bracket = cup.Rounds.Skip(cup.GroupRounds).ToArray();
        var qualified = bracket[0].Matches.SelectMany(m => new[] { m.SideA, m.SideB });
        return Rank(qualified.ToDictionary(id => id, id => ratings[id]), bracket);
    }

    public static IReadOnlyList<Standing> Rank(IReadOnlyDictionary<Guid, long> ratings,
        IReadOnlyList<Round> rounds)
    {
        var points = ratings.Keys.ToDictionary(id => id, _ => 0m);
        var results = ratings.Keys.ToDictionary(id => id, _ => new Dictionary<Guid, decimal>());

        foreach (var round in rounds)
        {
            if (round.ByePlayerId is Guid bye) points[bye]++;
            foreach (var match in round.Matches)
            {
                if (match.Result == Outcome.Pending) continue;
                decimal score = match.Result switch
                {
                    Outcome.SideAWins => 1m,
                    Outcome.SideBWins => 0m,
                    Outcome.Draw => 0.5m,
                    _ => throw new TournamentRuleException("Неизвестный результат.")
                };
                points[match.SideA] += score;
                points[match.SideB] += 1 - score;
                results[match.SideA].Add(match.SideB, score);
                results[match.SideB].Add(match.SideA, 1 - score);
            }
        }

        // Коэффициенты зависят от итоговых очков соперников, поэтому нужен второй проход.
        var sorted = ratings.Select(pair =>
        {
            var games = results[pair.Key];
            var buchholz = games.Keys.Sum(opponent => points[opponent]);
            var berger = games.Sum(game => points[game.Key] * game.Value);
            return new Standing(pair.Key, points[pair.Key], buchholz, berger, pair.Value);
        }).OrderByDescending(row => row.Points)
          .ThenByDescending(row => row.Buchholz)
          .ThenByDescending(row => row.Berger)
          .ThenBy(row => row.PlayerId);

        var table = new List<Standing>();
        foreach (var group in sorted.GroupBy(row => (row.Points, row.Buchholz, row.Berger)))
        {
            var tied = group.ToArray();
            // При тройном равенстве личные встречи могут образовать цикл.
            if (tied.Length == 2 &&
                results[tied[0].PlayerId].TryGetValue(tied[1].PlayerId, out var score) && score == 0)
                Array.Reverse(tied);
            table.AddRange(tied);
        }
        return table.AsReadOnly();
    }
}
