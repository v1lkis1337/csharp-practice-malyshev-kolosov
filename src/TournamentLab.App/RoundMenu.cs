using TournamentLab.Core.Standings;
using TournamentLab.Core.Results;
using TournamentLab.Core.Domain;

internal static class RoundMenu
{
    public static void Show(Tournament cup)
    {
        if (cup.Rounds.Count == 0) Console.WriteLine("Туров пока нет.");
        var names = cup.Players.ToDictionary(p => p.Id, p => p.Nickname);
        var previous = EloCalculator.AfterRound(cup, 0);
        int index = 0;
        foreach (var round in cup.Rounds)
        {
            Console.WriteLine(cup.IsKnockout(round.Number)
                ? (round.Matches.Count == 1 ? "Финал" : "Полуфиналы") : $"Тур {round.Number}");
            var current = EloCalculator.AfterRound(cup, round.Number);
            foreach (var match in round.Matches)
            {
                Console.WriteLine($"  #{++index}  {names[match.SideA]} — {names[match.SideB]}   {MatchScore.Display(match.Result)}");
                if (match.Result != Outcome.Pending)
                {
                    long delta = current[match.SideA] - previous[match.SideA];
                    Console.WriteLine($"      Эло: {current[match.SideA]} ({delta:+0;-0;0}) / {current[match.SideB]} ({-delta:+0;-0;0})");
                }
            }
            previous = current;
            if (round.ByePlayerId is Guid id)
                Console.WriteLine($"  Свободный тур: {names[id]} (+1 очко)");
        }
        if (cup.Champion is Guid winner) Console.WriteLine($"Чемпион — {names[winner]}");
        if (cup.Stage == Stage.Finished) Console.WriteLine("Турнир завершён.");
    }

    public static void ShowTable(Tournament cup)
    {
        var names = cup.Players.ToDictionary(p => p.Id, p => p.Nickname);
        if (cup.GroupRounds > 0)
        {
            Console.WriteLine("Группа A");
            Print(cup.GroupTable(0));
            Console.WriteLine("Группа B");
            Print(cup.GroupTable(1));
            if (cup.Rounds.Count <= cup.GroupRounds) return;
            Console.WriteLine("Плей-офф");
        }
        Print(StandingsCalculator.Build(cup));
        if (cup.Champion is Guid winner) Console.WriteLine($"Чемпион — {names[winner]}");

        void Print(IReadOnlyList<Standing> rows)
        {
            Console.WriteLine("Место | Ник | Очки | Бухгольц | Бергер | Эло");
            int place = 0;
            foreach (var row in rows)
                Console.WriteLine($"{++place} | {names[row.PlayerId]} | {row.Points:0.##} | {row.Buchholz:0.##} | {row.Berger:0.##} | {row.Rating}");
        }
    }

    public static void EnterScore(Tournament cup, bool correction)
    {
        Show(cup);
        if (cup.Rounds.Count == 0) return;
        Console.Write("Номер матча: ");
        if (!int.TryParse(Console.ReadLine(), out int number) || number < 1 ||
            cup.Rounds.SelectMany(r => r.Matches).ElementAtOrDefault(number - 1) is not Match match)
            throw new TournamentRuleException("Нет матча с таким номером.");

        var round = cup.Rounds.Single(r => r.Matches.Contains(match));
        Console.Write(cup.IsKnockout(round.Number) ? "Счёт (1:0, 0:1): " : "Счёт (1:0, 0:1, =): ");
        if (Console.ReadLine() is not string score) return;
        if (correction)
        {
            Console.Write("Подтвердите замену результата (да): ");
            if (!string.Equals(Console.ReadLine()?.Trim(), "да", StringComparison.OrdinalIgnoreCase)) return;
            cup.CorrectResult(match.Id, score);
        }
        else cup.RecordResult(match.Id, score);
        Show(cup);
        ShowTable(cup);
    }
}
