using TournamentLab.Core.Storage;
using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Services;

var service = new TournamentService();
Console.WriteLine("TournamentLab · Создание турнира");
Console.WriteLine("Для загрузки введите /load вместо названия. Перед выходом сохраните турнир командой 9.");
while (service.Current is null)
{
    Console.Write("Название (Enter — выход): ");
    if (Console.ReadLine() is not { Length: > 0 } name) return;
    if (name.Trim().Equals("/load", StringComparison.OrdinalIgnoreCase))
    {
        JsonFileStore.Execute(false, false, store => service.Load(store));
        continue;
    }
    Console.WriteLine("1 — Швейцарская система   2 — Круговая система");
    Console.WriteLine("3 — Плей-офф (4 игрока)   4 — Группы и плей-офф (8 игроков)");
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
Console.WriteLine($"Турнир «{tournament.Name}»");
if (tournament.Rounds.Count > 0) RoundMenu.Show(tournament);

if (tournament.GroupRounds > 0)
    Console.WriteLine("Первые четыре игрока попадут в группу A, следующие четыре — в B.");
if (tournament.Format == TournamentFormat.Playoff)
    Console.WriteLine("Посев по рейтингу, при равенстве по ID. Полуфиналы 1–4 и 2–3.");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 — Добавить игрока   2 — Список игроков   3 — Импорт CSV   0 — Выход");
    Console.WriteLine("4 — Новый тур   5 — Внести счёт   6 — Исправить счёт   7 — Отчёт   8 — Таблица");
    Console.WriteLine("9 — Сохранить JSON   10 — Загрузить JSON");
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
            case "9":
                JsonFileStore.Execute(true, false, service.Save);
                break;
            case "10":
                JsonFileStore.Execute(false, true, store =>
                {
                    tournament = service.Load(store);
                    Console.WriteLine($"Турнир «{tournament.Name}»");
                    RoundMenu.Show(tournament);
                });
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
