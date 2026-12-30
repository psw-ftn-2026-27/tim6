using Games.Domain.Challenges;

namespace Games.Domain.HuntWaitingRooms;

// Who asks to join a waiting room, from where, and when, in UTC.
public sealed record JoinRequest(Guid TouristId, Location Position, DateTime Moment);
