using TournamentLab.Core.Domain;
using TournamentLab.Core.Results;

internal static class RoundMenu
{
    public static void Show(Tournament cup)
    {
        if (cup.Rounds.Count == 0) Console.WriteLine("Туров пока нет.");
        var names = cup.Players.ToDictionary(p => p.Id, p => p.Nickname);
        int index = 0;
        foreach (var round in cup.Rounds)
        {
            Console.WriteLine($"Тур {round.Number}");
            foreach (var match in round.Matches)
                Console.WriteLine($"  #{++index}  {names[match.SideA]} — {names[match.SideB]}   {MatchScore.Display(match.Result)}");
            if (round.ByePlayerId is Guid id)
                Console.WriteLine($"  Свободный тур: {names[id]} (+1 очко)");
        }
        if (cup.Stage == Stage.Finished) Console.WriteLine("Турнир завершён.");
    }

    public static void EnterScore(Tournament cup, bool correction)
    {
        Show(cup);
        if (cup.Rounds.Count == 0) return;
        Console.Write("Номер матча: ");
        if (!int.TryParse(Console.ReadLine(), out int number) || number < 1 ||
            cup.Rounds.SelectMany(r => r.Matches).ElementAtOrDefault(number - 1) is not Match match)
            throw new TournamentRuleException("Нет матча с таким номером.");

        Console.Write("Счёт (1:0, 0:1, =): ");
        if (Console.ReadLine() is not string score) return;
        if (correction)
        {
            Console.Write("Подтвердите замену результата (да): ");
            if (!string.Equals(Console.ReadLine()?.Trim(), "да", StringComparison.OrdinalIgnoreCase)) return;
            cup.CorrectResult(match.Id, score);
        }
        else cup.RecordResult(match.Id, score);
        Show(cup);
    }
}
