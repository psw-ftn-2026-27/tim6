using Games.Application.Challenges;

namespace Games.Application.GroupHuntAuthoring;

public sealed record StationDto(
    Guid Id,
    int Number,
    LocationDto? Location,
    int? RadiusInMeters,
    string? Photo,
    List<ClueDto> Clues,
    ClueDto? HelpClue);
