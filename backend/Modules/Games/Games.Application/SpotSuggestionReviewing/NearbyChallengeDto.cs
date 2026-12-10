using Games.Application.Challenges;
using Games.Domain.Challenges;

namespace Games.Application.SpotSuggestionReviewing;

// A challenge of any kind near a suggestion, drafts included, so the administrator sees what is planned there.
public sealed record NearbyChallengeDto(Guid Id, ChallengeKind Kind, string Name, ChallengeStatus Status, LocationDto Location);
