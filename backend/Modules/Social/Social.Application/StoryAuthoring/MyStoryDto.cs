using Social.Domain.Stories;

namespace Social.Application.StoryAuthoring;

public sealed record MyStoryDto(
    Guid Id,
    string Image,
    StoryReferenceType ReferenceType,
    Guid ReferenceId,
    string ReferenceName,
    DateTime PublishedAt,
    bool IsActive,
    bool IsHighlight,
    int ViewCount,
    int LikeCount);
