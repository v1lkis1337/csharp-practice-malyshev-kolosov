using TournamentLab.Core.Domain;
using TournamentLab.Core.Standings;

namespace TournamentLab.Core.Pairing;

public interface IPairingStrategy
{
    // Стратегия предлагает тур. Добавляет его в историю сам турнир после проверки.
    Round BuildRound(Tournament tournament, IReadOnlyList<Standing> standings);
}
