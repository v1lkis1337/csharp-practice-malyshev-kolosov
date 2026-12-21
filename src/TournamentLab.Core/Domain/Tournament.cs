using TournamentLab.Core.Formats;

namespace TournamentLab.Core.Domain;

public enum Stage { Registration, RoundOpen, RoundClosed, Playoff, Finished }

// Изменение состава, запуск туров и запись результатов появятся в PR соответствующих историй.
public sealed class Tournament
{
    public required string Name { get; init; }
    public required TournamentFormat Format { get; init; }
    public Stage Stage { get; private set; } = Stage.Registration;
    public IReadOnlyList<Player> Players { get; private set; } = [];
    public IReadOnlyList<Round> Rounds { get; private set; } = [];
}
