using Games.Application.Challenges;

namespace Games.Application.GroupHuntStationAuthoring;

// A draft station may lack its location, radius, photo and help clue.
public sealed record StationContentDto(
    LocationDto? Location,
    int? RadiusInMeters,
    string? Photo,
    List<ClueDto> Clues,
    ClueDto? HelpClue);
