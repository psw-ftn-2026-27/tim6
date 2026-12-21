namespace Games.Application.ExplorerExperiences;

// NextLevelThreshold is null at the highest level.
public sealed record ExplorerLevelDto(
    int TotalXp,
    int Level,
    string Title,
    int LevelThreshold,
    int? NextLevelThreshold);
