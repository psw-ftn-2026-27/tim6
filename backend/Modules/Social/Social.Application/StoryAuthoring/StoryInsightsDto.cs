namespace Social.Application.StoryAuthoring;

public sealed record StoryInsightsDto(
    string Image,
    int ViewCount,
    int LikeCount,
    List<StoryInsightUserDto> Users);
