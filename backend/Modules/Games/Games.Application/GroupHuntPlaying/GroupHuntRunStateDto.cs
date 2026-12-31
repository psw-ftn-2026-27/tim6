using Games.Application.Challenges;
using Games.Application.ExplorerExperiences;
using Games.Domain.GroupHuntRuns;

namespace Games.Application.GroupHuntPlaying;

// What a member sees of their group's run. MyClues holds only the signed-in member's clues; of the
// others only the count is in Members (P2). The duration and the XP award are there only for a
// successful run.
public sealed record GroupHuntRunStateDto(
    Guid Id,
    Guid HuntId,
    string HuntName,
    GroupHuntRunStatus Status,
    int ActiveStationNumber,
    int StationCount,
    DateTime FormedAt,
    DateTime? CompletedAt,
    TimeSpan? Duration,
    List<RunMemberDto> Members,
    List<ClueDto> MyClues,
    List<FoundStationDto> FoundStations,
    XpAwardDto? XpAward);
