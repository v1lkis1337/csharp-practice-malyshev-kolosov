namespace TournamentLab.Core.Standings;

public sealed record Standing(
    Guid PlayerId, decimal Points, decimal Buchholz, decimal Berger, int Rating);
