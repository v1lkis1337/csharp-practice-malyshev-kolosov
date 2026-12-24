using TournamentLab.Core.Domain;
using TournamentLab.Core.Standings;

namespace TournamentLab.Core.Pairing;

public sealed class SwissStrategy : IPairingStrategy
{
    public Round BuildRound(Tournament tournament, IReadOnlyList<Standing> standings) =>
        Build(tournament.Rounds, standings);

    public static Round Build(IReadOnlyList<Round> rounds, IReadOnlyList<Standing> standings)
    {
        if (standings.Count < 2)
            throw new TournamentRuleException("Нужно хотя бы два участника.");

        var points = standings.ToDictionary(s => s.PlayerId, s => s.Points);
        var order = points.Keys.OrderByDescending(id => points[id]).ThenBy(id => id).ToArray();
        var balance = order.ToDictionary(id => id, _ => 0);
        var byes = order.ToDictionary(id => id, _ => 0);
        var played = new HashSet<(Guid, Guid)>();
        foreach (var round in rounds)
        {
            if (round.ByePlayerId is Guid skip)
            {
                if (!byes.ContainsKey(skip)) throw new TournamentRuleException("Неизвестный участник пропуска тура.");
                byes[skip]++;
            }
            foreach (var m in round.Matches)
            {
                if (m.Result == Outcome.Pending)
                    throw new TournamentRuleException("Сначала завершите предыдущий тур.");
                if (!balance.ContainsKey(m.SideA) || !balance.ContainsKey(m.SideB))
                    throw new TournamentRuleException("В матче есть неизвестный участник.");
                balance[m.SideA]++;
                balance[m.SideB]--;
                played.Add((m.SideA, m.SideB));
                played.Add((m.SideB, m.SideA));
            }
        }

        IEnumerable<Guid?> candidates = order.Length % 2 == 0 ? [null] :
            order.OrderBy(id => byes[id]).ThenBy(id => points[id]).ThenBy(id => id)
                .Select(id => (Guid?)id);
        var pairs = new List<Match>();
        foreach (var bye in candidates)
        {
            if (TryPair(order.Where(id => id != bye).ToArray()))
                return new Round(rounds.Count + 1, pairs.AsReadOnly(), bye);
        }
        throw new TournamentRuleException("Нельзя составить полный тур без повторных встреч.");

        bool TryPair(Guid[] free)
        {
            if (free.Length == 0) return true;
            var first = free[0];
            // Первый имеет максимум очков, поэтому порядок уже соответствует близости очков.
            foreach (var other in free.Skip(1))
            {
                if (played.Contains((first, other))) continue;
                var forward = Cost(first, other);
                var reverse = Cost(other, first);
                var swap = reverse < forward || (reverse == forward && first.CompareTo(other) > 0);
                pairs.Add(new Match(Guid.NewGuid(), swap ? other : first, swap ? first : other, Outcome.Pending));
                if (TryPair(free.Where(id => id != first && id != other).ToArray())) return true;
                pairs.RemoveAt(pairs.Count - 1);
            }
            return false;
        }

        int Cost(Guid a, Guid b) => Math.Abs(balance[a] + 1) + Math.Abs(balance[b] - 1);
    }
}
