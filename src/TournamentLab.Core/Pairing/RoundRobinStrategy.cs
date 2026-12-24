using TournamentLab.Core.Domain;
using TournamentLab.Core.Standings;

namespace TournamentLab.Core.Pairing;

public sealed class RoundRobinStrategy : IPairingStrategy
{
    public Round BuildRound(Tournament tournament, IReadOnlyList<Standing> standings) =>
        Build(tournament.Players, tournament.Rounds.Count + 1);

    public static Round Build(IReadOnlyList<Player> players, int number)
    {
        if (players.Count < 2)
            throw new TournamentRuleException("Нужно хотя бы два участника.");

        if (players.Select(p => p.Id).Distinct().Count() != players.Count)
            throw new TournamentRuleException("Повтор участника в круговом расписании.");

        // Фиксируем первого игрока, остальных размещаем на кольце нечётной длины.
        var ring = players.Skip(1).Select(p => (Guid?)p.Id).ToList();
        if (players.Count % 2 != 0) ring.Add(null);
        if (number < 1 || number > ring.Count)
            throw new TournamentRuleException("Такого тура нет в круговом расписании.");

        var matches = new List<Match>();
        Guid? bye = null;
        void Pair(Guid? left, Guid? right)
        {
            if (left is Guid a && right is Guid b)
                matches.Add(new Match(Guid.NewGuid(), a, b, Outcome.Pending));
            else
                bye = left ?? right;
        }

        int center = number - 1;
        if (number % 2 == 1) Pair(players[0].Id, ring[center]);
        else Pair(ring[center], players[0].Id);

        for (int step = 1; step <= ring.Count / 2; step++)
            Pair(ring[(center + step) % ring.Count], ring[(center - step + ring.Count) % ring.Count]);

        return new Round(number, matches.AsReadOnly(), bye);
    }
}
