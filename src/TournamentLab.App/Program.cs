using TournamentLab.Core.Domain;
using TournamentLab.Core.Formats;
using TournamentLab.Core.Services;

var service = new TournamentService();
Console.WriteLine("TournamentLab · Создание турнира");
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
