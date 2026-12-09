namespace Social.Application.StoryViewing;

public sealed record FollowedStoryAuthorDto(
    Guid UserId,
    string? Email,
    bool HasUnviewedStories,
    DateTime LatestStoryPublishedAt,
    string LatestStoryImage);
