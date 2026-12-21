namespace Social.Application.TravelCollectionReading;

public sealed record PublicCollectionStoryDto(Guid Id, string Image, DateTime PublishedAt, bool IsLiked);
