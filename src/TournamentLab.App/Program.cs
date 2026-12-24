using TournamentLab.Core.Storage;
using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Services;

var service = new TournamentService();
Console.WriteLine("TournamentLab · Создание турнира");
Console.WriteLine("Доступны туры в форматах 1 и 2. Данные хранятся до выхода из программы.");
while (service.Current is null)
{
    Console.Write("Название (Enter — выход): ");
    if (Console.ReadLine() is not { Length: > 0 } name) return;
    Console.WriteLine("1 — Швейцарская система   2 — Круговая система");
    Console.WriteLine("3 — Плей-офф              4 — Группы и плей-офф");
    Console.Write("Формат: ");
    if (Console.ReadLine() is not string choice) return;
    try
    {
        var format = choice.Trim() switch
        {
            "1" => TournamentFormat.Swiss,
            "2" => TournamentFormat.RoundRobin,
            "3" => TournamentFormat.Playoff,
            "4" => TournamentFormat.GroupsAndPlayoff,
            _ => throw new TournamentRuleException("Выберите формат от 1 до 4.")
        };
        service.Create(name, format);
    }
    catch (TournamentRuleException error)
    {
        Console.WriteLine(error.Message);
    }
}

var tournament = service.Current;
Console.WriteLine($"Турнир «{tournament.Name}». Регистрация открыта.");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 — Добавить игрока   2 — Список игроков   3 — Импорт CSV   0 — Выход");
    Console.WriteLine("4 — Новый тур   5 — Внести счёт   6 — Исправить счёт   7 — Отчёт   8 — Таблица");
    Console.Write("Команда: ");
    var command = Console.ReadLine()?.Trim();
    try
    {
        switch (command)
        {
            case null or "0":
                return;
            case "1":
                Console.Write("Ник: ");
                if (Console.ReadLine() is not string nick) return;
                Console.Write("Рейтинг (Enter — 1500): ");
                if (Console.ReadLine() is not string input) return;
                if (!int.TryParse(input.Trim() is "" ? "1500" : input, out var rating))
                {
                    Console.WriteLine("Введите целое число.");
                    break;
                }
                var player = tournament.Register(nick, rating);
                Console.WriteLine($"Добавлен {player.Nickname} ({player.InitialRating}).");
                break;
            case "2":
                Console.WriteLine($"Участников: {tournament.Players.Count}");
                var ratings = TournamentLab.Core.Results.EloCalculator.AfterRound(tournament, tournament.Rounds.Count);
                foreach (var p in tournament.Players)
                    Console.WriteLine($"{p.Nickname} · Эло {ratings[p.Id]} (старт {p.InitialRating})");
                break;
            case "3":
                Console.Write("Путь к CSV: ");
                if (Console.ReadLine() is not string path) return;
                try
                {
                    var csv = File.ReadAllText(path.Trim().Trim('"'));
                    var count = CsvImporter.Import(tournament, csv);
                    Console.WriteLine($"Добавлено игроков: {count}");
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException
                                               or ArgumentException or NotSupportedException)
                {
                    Console.WriteLine($"Не удалось прочитать файл: {error.Message}");
                }
                break;
            case "4":
                tournament.StartRound();
                RoundMenu.Show(tournament);
                break;
            case "5" or "6":
                RoundMenu.EnterScore(tournament, command == "6");
                break;
            case "7":
                RoundMenu.Show(tournament);
                break;
            case "8":
                RoundMenu.ShowTable(tournament);
                break;
            default:
                Console.WriteLine("Такой команды нет.");
                break;
        }
    }
    catch (TournamentRuleException error)
    {
        Console.WriteLine(error.Message);
    }
}
