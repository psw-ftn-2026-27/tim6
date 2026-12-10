namespace Social.Application.StoryAuthoring;

public sealed record StoryInsightUserDto(
    Guid UserId,
    string? Email,
    bool HasLiked);
