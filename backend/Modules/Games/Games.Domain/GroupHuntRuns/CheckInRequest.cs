using Games.Domain.Challenges;

namespace Games.Domain.GroupHuntRuns;

// Which member says "I'm here", from where, and when, in UTC.
public sealed record CheckInRequest(Guid TouristId, Location Position, DateTime Moment);
