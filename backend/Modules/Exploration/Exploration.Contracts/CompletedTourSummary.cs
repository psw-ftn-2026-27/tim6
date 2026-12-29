namespace Exploration.Contracts;

public sealed record CompletedTourSummary(Guid TourId, string Name, List<string> Tags, Guid AuthorId, DateTime CompletedAt);
