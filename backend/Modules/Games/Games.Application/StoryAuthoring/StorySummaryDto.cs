using Games.Domain.Challenges;

namespace Games.Application.StoryAuthoring;

public sealed record StorySummaryDto(Guid Id, string Name, ChallengeStatus Status, int EpisodeCount);
