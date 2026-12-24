using TournamentLab.Core.Formats;
using TournamentLab.Core.Results;

namespace TournamentLab.Core.Domain;

internal sealed record Snapshot(int Version, string Name, TournamentFormat Format, Stage Stage,
    Player[] Players, Round[] Rounds);

public sealed partial class Tournament
{
    internal Snapshot Capture() => new(1, Name, Format, Stage, [.. Players], [.. Rounds]);

    internal static Tournament Restore(Snapshot data)
    {
        if (data.Version != 1)
            throw new TournamentRuleException("Неизвестная версия сохранения.");
        var cup = new Tournament(data.Name, data.Format);
        var ids = new HashSet<Guid>();
        bool Unique(Guid id) => id != Guid.Empty && ids.Add(id);
        if (data.Players.Any(p => !Unique(p.Id))) throw Invalid();
        if (data.Players.Length > 0)
        {
            cup.RegisterBatch(data.Players.Select(p => (p.Nickname, p.InitialRating)));
            cup.Players = Array.AsReadOnly(data.Players
                .Select(p => p with { Nickname = p.Nickname.Trim() }).ToArray());
        }

        var opponents = new HashSet<(Guid, Guid)>();
        foreach (var round in data.Rounds)
        {
            if (round.Number != cup.Rounds.Count + 1 || round.Matches.Any(m =>
                !Unique(m.Id) || !Enum.IsDefined(m.Result))) throw Invalid();
            if (cup.Format == TournamentFormat.Swiss)
            {
                // После протеста очки меняются, но назначенные пары остаются прежними.
                var free = cup.Players.Select(p => p.Id).ToHashSet();
                if (free.Count < 2 || cup.Stage is Stage.RoundOpen or Stage.Finished) throw Invalid();
                if (round.ByePlayerId is Guid bye && (free.Count % 2 == 0 || !free.Remove(bye)))
                    throw Invalid();
                foreach (var m in round.Matches)
                {
                    if (!free.Remove(m.SideA) || !free.Remove(m.SideB) ||
                        !opponents.Add((m.SideA, m.SideB))) throw Invalid();
                    opponents.Add((m.SideB, m.SideA));
                }
                if (free.Count != 0) throw Invalid();
                cup.Rounds = Array.AsReadOnly<Round>([.. cup.Rounds, round]);
                cup.Stage = Stage.RoundOpen;
            }
            else
            {
                var expected = cup.StartRound();
                if (expected.ByePlayerId != round.ByePlayerId ||
                    !expected.Matches.Select(m => (m.SideA, m.SideB))
                        .SequenceEqual(round.Matches.Select(m => (m.SideA, m.SideB)))) throw Invalid();
            }

            var pending = round.Matches.Select(m => m with { Result = Outcome.Pending }).ToList();
            cup.Rounds = Array.AsReadOnly<Round>([.. cup.Rounds.SkipLast(1),
                round with { Matches = pending.AsReadOnly() }]);
            foreach (var m in round.Matches.Where(m => m.Result != Outcome.Pending))
                cup.RecordResult(m.Id, MatchScore.Display(m.Result));
        }
        if (cup.Stage != data.Stage) throw Invalid();
        return cup;
    }

    private static TournamentRuleException Invalid() => new("Сохранение содержит противоречивые данные.");
}
