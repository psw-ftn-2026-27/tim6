namespace Social.Application.StoryAuthoring;

public sealed record StoryReferenceOptionsDto(
    List<StoryReferenceOptionDto> Tours,
    List<StoryReferenceOptionDto> Challenges,
    List<StoryReferenceOptionDto> Blogs);
