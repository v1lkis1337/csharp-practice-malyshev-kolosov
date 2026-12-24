using TournamentLab.Core.Formats;
using TournamentLab.Core.Pairing;
using TournamentLab.Core.Standings;
using TournamentLab.Core.Results;

namespace TournamentLab.Core.Domain;

public sealed partial class Tournament
{
    public int GroupRounds => Format == TournamentFormat.GroupsAndPlayoff ? 3 : 0;
    public bool IsKnockout(int number) =>
        (Format is TournamentFormat.Playoff or TournamentFormat.GroupsAndPlayoff) && number > GroupRounds;

    public Guid? Champion => Stage == Stage.Finished && IsKnockout(Rounds.Count)
        ? Winner(Rounds[^1].Matches.Single()) : null;

    private static Guid Winner(Match match) => match.Result switch
    {
        Outcome.SideAWins => match.SideA,
        Outcome.SideBWins => match.SideB,
        _ => throw new TournamentRuleException("Сначала определите победителя матча.")
    };

    private Player[] Group(int index) => Players.Skip(index * 4).Take(4).ToArray();

    public IReadOnlyList<Standing> GroupTable(int index) => GroupTable(index, Rounds);

    private IReadOnlyList<Standing> GroupTable(int index, IReadOnlyList<Round> history)
    {
        if (GroupRounds == 0 || index is < 0 or > 1)
            throw new TournamentRuleException("Группа не найдена.");
        var ratings = EloCalculator.AfterRound(this, Math.Min(GroupRounds, Rounds.Count));
        var members = Group(index).ToDictionary(p => p.Id, p => ratings[p.Id]);
        var games = history.Take(GroupRounds).Select(r => r with
        {
            Matches = r.Matches.Where(m => members.ContainsKey(m.SideA)).ToArray()
        }).ToArray();
        return StandingsCalculator.Rank(members, games);
    }

    private (Guid A, Guid B)[] CrossPairs(IReadOnlyList<Round> history)
    {
        var a = GroupTable(0, history);
        var b = GroupTable(1, history);
        return [(a[0].PlayerId, b[1].PlayerId), (b[0].PlayerId, a[1].PlayerId)];
    }

    private Round BuildBracketRound()
    {
        int needed = GroupRounds == 0 ? 4 : 8;
        if (Players.Count != needed)
            throw new TournamentRuleException($"Для этого формата нужно ровно {needed} участников.");
        int number = Rounds.Count + 1;
        if (number <= GroupRounds)
        {
            var games = Enumerable.Range(0, 2)
                .SelectMany(i => RoundRobinStrategy.Build(Group(i), number).Matches);
            return new Round(number, games.ToList().AsReadOnly(), null);
        }

        (Guid A, Guid B)[] pairs;
        if (number == GroupRounds + 2)
        {
            var semis = Rounds[^1].Matches;
            pairs = [(Winner(semis[0]), Winner(semis[1]))];
        }
        else if (GroupRounds > 0) pairs = CrossPairs(Rounds);
        else
        {
            var seeds = Players.OrderByDescending(p => p.InitialRating).ThenBy(p => p.Id).ToArray();
            pairs = [(seeds[0].Id, seeds[3].Id), (seeds[1].Id, seeds[2].Id)];
        }
        var matches = pairs.Select(p => new Match(Guid.NewGuid(), p.A, p.B, Outcome.Pending));
        return new Round(number, matches.ToList().AsReadOnly(), null);
    }

    private void CheckDependencies(int number, IReadOnlyList<Round> updated)
    {
        if (number <= GroupRounds && Rounds.Count > GroupRounds)
        {
            var expected = CrossPairs(updated);
            var semis = Rounds[GroupRounds].Matches;
            for (int i = 0; i < semis.Count; i++)
                if (expected[i] != (semis[i].SideA, semis[i].SideB))
                    throw new TournamentRuleException($"Изменится уже назначенный полуфинал №{i + 1}.");
        }
        if (IsKnockout(number) && number < Rounds.Count)
            throw new TournamentRuleException("Победитель уже назначен в финал. Исправление отклонено.");
    }
}
