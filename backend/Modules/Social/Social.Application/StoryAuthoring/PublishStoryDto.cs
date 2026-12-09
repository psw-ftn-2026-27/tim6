using Social.Domain.Stories;

namespace Social.Application.StoryAuthoring;

public sealed record PublishStoryDto(string Image, StoryReferenceType ReferenceType, Guid ReferenceId);
