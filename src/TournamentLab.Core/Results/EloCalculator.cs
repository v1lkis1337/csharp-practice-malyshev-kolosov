using TournamentLab.Core.Domain;

namespace TournamentLab.Core.Results;

public static class EloCalculator
{
    public static (long A, long B) Calculate(long a, long b, Outcome result)
    {
        double actual = result switch
        {
            Outcome.SideAWins => 1,
            Outcome.Draw => 0.5,
            Outcome.SideBWins => 0,
            _ => throw new TournamentRuleException("Эло рассчитывается только для сыгранных матчей.")
        };
        double expected = 1 / (1 + Math.Pow(10, ((double)b - a) / 400));
        long delta = (long)Math.Round(32 * (actual - expected), MidpointRounding.AwayFromZero);
        return (a + delta, b - delta);
    }

    public static IReadOnlyDictionary<Guid, long> AfterRound(Tournament cup, int number)
    {
        if (number < 0 || number > cup.Rounds.Count)
            throw new TournamentRuleException("Тур не найден.");
        var ratings = cup.Players.ToDictionary(p => p.Id, p => (long)p.InitialRating);
        foreach (var round in cup.Rounds.Take(number))
        foreach (var match in round.Matches)
        {
            if (match.Result == Outcome.Pending) continue;
            var (a, b) = Calculate(ratings[match.SideA], ratings[match.SideB], match.Result);
            ratings[match.SideA] = a;
            ratings[match.SideB] = b;
        }
        return ratings;
    }
}
