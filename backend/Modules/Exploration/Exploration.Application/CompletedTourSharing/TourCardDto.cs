namespace Exploration.Application.CompletedTourSharing;

public sealed record TourCardDto(Guid TourId, string Name, string Description, bool IsPublished, DateTime? UnpublishedAt);
