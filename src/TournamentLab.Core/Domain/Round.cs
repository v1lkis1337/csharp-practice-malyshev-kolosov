namespace TournamentLab.Core.Domain;

public sealed record Round(int Number, IReadOnlyList<Match> Matches, Guid? ByePlayerId);
