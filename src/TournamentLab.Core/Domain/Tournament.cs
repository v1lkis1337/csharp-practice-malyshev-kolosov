using TournamentLab.Core.Formats;

namespace TournamentLab.Core.Domain;

public enum Stage { Registration, RoundOpen, RoundClosed, Playoff, Finished }

public sealed partial class Tournament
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

    public Player Register(string nickname, int rating) =>
        RegisterBatch([(nickname, rating)]).Single();

    internal IReadOnlyList<Player> RegisterBatch(
        IEnumerable<(string Nickname, int Rating)> rows, int? firstLine = null)
    {
        if (Stage != Stage.Registration)
            throw new TournamentRuleException("Регистрация закрыта.");

        int limit = Format switch
        {
            TournamentFormat.Playoff => 4,
            TournamentFormat.GroupsAndPlayoff => 8,
            _ => int.MaxValue
        };
        var names = Players.Select(p => p.Nickname).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var added = new List<Player>();
        foreach (var (nickname, rating) in rows)
        {
            try
            {
                if (Players.Count + added.Count >= limit)
                    throw new TournamentRuleException($"В этом формате максимум {limit} участников.");
                var player = ValidatePlayer(nickname, rating);
                if (!names.Add(player.Nickname))
                    throw new TournamentRuleException($"Ник «{player.Nickname}» уже занят.");
                added.Add(player);
            }
            catch (TournamentRuleException error) when (firstLine.HasValue)
            {
                throw new TournamentRuleException($"Строка {firstLine + added.Count}: {error.Message}");
            }
        }

        // Изменяем состав один раз, когда все строки прошли проверку.
        if (added.Count == 0)
            throw new TournamentRuleException("Список игроков пуст.");
        Players = Array.AsReadOnly<Player>([.. Players, .. added]);
        return added.AsReadOnly();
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
