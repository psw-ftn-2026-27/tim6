using Games.Application.Challenges;

namespace Games.Application.ChallengeMap;

// DistanceInMeters is null when the tourist has not marked a position. GroupHunt holds what the
// section of a group hunt's pin shows and is null for every other kind.
public sealed record ChallengeOnMapDto(
    Guid Id,
    ChallengeKind Kind,
    string Name,
    int Xp,
    LocationDto Location,
    int ActivationRadiusInMeters,
    bool IsSolved,
    double? DistanceInMeters,
    bool CanActivate,
    GroupHuntOnMapSectionDto? GroupHunt = null);
