using TournamentLab.Core.Formats;

namespace TournamentLab.Core.Domain;

public enum Stage { Registration, RoundOpen, RoundClosed, Playoff, Finished }

public sealed class Tournament
{
    public Tournament(string name, TournamentFormat format)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new TournamentRuleException("Укажите название турнира.");
        if (!Enum.IsDefined(format))
            throw new TournamentRuleException("Неизвестный формат турнира.");

        Name = name.Trim();
        Format = format;
    }

    public string Name { get; }
    public TournamentFormat Format { get; }
    public Stage Stage { get; private set; } = Stage.Registration;
    public IReadOnlyList<Player> Players { get; private set; } = [];
    public IReadOnlyList<Round> Rounds { get; private set; } = [];
}
