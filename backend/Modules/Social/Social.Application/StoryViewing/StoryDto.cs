using Social.Domain.Stories;

namespace Social.Application.StoryViewing;

public sealed record StoryDto(
    Guid Id,
    Guid AuthorId,
    string? AuthorEmail,
    string Image,
    StoryReferenceType ReferenceType,
    Guid ReferenceId,
    string ReferenceName,
    DateTime PublishedAt,
    bool IsViewed,
    bool IsLiked);
