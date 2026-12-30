namespace Social.Application.ActivityPlanning;

public sealed record ProposedTourDto(Guid TourId, string? Name, string? Difficulty, double? LengthInKilometers);
