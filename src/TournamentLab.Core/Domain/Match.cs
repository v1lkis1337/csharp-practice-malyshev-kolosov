namespace TournamentLab.Core.Domain;

public enum Outcome { Pending, SideAWins, SideBWins, Draw }

public sealed record Match(Guid Id, Guid SideA, Guid SideB, Outcome Result);
