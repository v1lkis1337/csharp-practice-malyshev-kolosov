using TournamentLab.Core.Standings;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Pairing;
using TournamentLab.Core.Results;

namespace TournamentLab.Core.Domain;

public sealed partial class Tournament
{
    public Round StartRound()
    {
        if (Stage == Stage.RoundOpen)
            throw new TournamentRuleException("Сначала завершите все матчи текущего тура.");
        if (Stage == Stage.Finished)
            throw new TournamentRuleException("Турнир уже завершён.");
        var next = Format switch
        {
            TournamentFormat.Swiss => new SwissStrategy().BuildRound(this, StandingsCalculator.Build(this)),
            TournamentFormat.RoundRobin => new RoundRobinStrategy().BuildRound(this, []),
            _ => throw new TournamentRuleException("Плей-офф пока недоступен.")
        };
        Rounds = Array.AsReadOnly<Round>([.. Rounds, next]);
        Stage = Stage.RoundOpen;
        return next;
    }

    public void RecordResult(Guid matchId, string score) => SetResult(matchId, score, false);
    public void CorrectResult(Guid matchId, string score) => SetResult(matchId, score, true);

    private void SetResult(Guid matchId, string score, bool correction)
    {
        var result = MatchScore.Parse(score);
        foreach (var round in Rounds)
        {
            var match = round.Matches.SingleOrDefault(m => m.Id == matchId);
            if (match is null) continue;
            if (correction && match.Result == Outcome.Pending)
                throw new TournamentRuleException("Нельзя исправить несыгранный матч.");
            if (!correction && match.Result != Outcome.Pending)
                throw new TournamentRuleException("Результат уже записан. Используйте исправление.");

            var matches = round.Matches.Select(m => m.Id == matchId ? m with { Result = result } : m);
            var revised = round with { Matches = matches.ToList().AsReadOnly() };
            Rounds = Rounds.Select(r => r.Number == round.Number ? revised : r).ToList().AsReadOnly();

            if (!correction && revised.Matches.All(m => m.Result != Outcome.Pending))
            {
                var total = Players.Count - 1 + Players.Count % 2;
                Stage = Rounds.Count == total ? Stage.Finished : Stage.RoundClosed;
            }
            return;
        }
        throw new TournamentRuleException("Матч не найден.");
    }
}
