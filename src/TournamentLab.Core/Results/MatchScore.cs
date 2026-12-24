using TournamentLab.Core.Domain;

namespace TournamentLab.Core.Results;

public static class MatchScore
{
    public static Outcome Parse(string? score) => score?.Trim() switch
    {
        "1:0" => Outcome.SideAWins,
        "0:1" => Outcome.SideBWins,
        "0,5:0,5" or "0.5:0.5" or "=" => Outcome.Draw,
        _ => throw new TournamentRuleException("Допустимы 1:0, 0:1 или = (ничья).")
    };

    public static string Display(Outcome result) => result switch
    {
        Outcome.Pending => "ожидается результат",
        Outcome.SideAWins => "1:0",
        Outcome.SideBWins => "0:1",
        Outcome.Draw => "0,5:0,5",
        _ => throw new ArgumentOutOfRangeException(nameof(result))
    };
}
