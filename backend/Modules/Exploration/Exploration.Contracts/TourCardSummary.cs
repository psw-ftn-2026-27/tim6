namespace Exploration.Contracts;

public sealed record TourCardSummary(Guid TourId, string Name, string Description, bool IsPublished, DateTime? UnpublishedAt);
