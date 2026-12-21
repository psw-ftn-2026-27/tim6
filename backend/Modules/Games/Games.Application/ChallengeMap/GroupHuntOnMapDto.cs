using Games.Application.Challenges;

namespace Games.Application.ChallengeMap;

public sealed record GroupHuntOnMapDto(Guid Id, string Name, int Xp, LocationDto MeetingPoint);
