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

    public Player Register(string nickname, int rating)
    {
        if (Stage != Stage.Registration)
            throw new TournamentRuleException("Регистрация закрыта.");

        var player = ValidatePlayer(nickname, rating);
        if (Players.Any(p => string.Equals(p.Nickname, player.Nickname, StringComparison.OrdinalIgnoreCase)))
            throw new TournamentRuleException($"Ник «{player.Nickname}» уже занят.");

        Players = Array.AsReadOnly<Player>([.. Players, player]);
        return player;
    }

    private static Player ValidatePlayer(string nickname, int rating)
    {
        if (string.IsNullOrWhiteSpace(nickname) || nickname.Any(char.IsControl))
            throw new TournamentRuleException("Нужен непустой ник без управляющих символов.");
        if (rating < 0)
            throw new TournamentRuleException("Стартовый рейтинг должен быть неотрицательным.");
        return new Player(Guid.NewGuid(), nickname.Trim(), rating);
    }
}
