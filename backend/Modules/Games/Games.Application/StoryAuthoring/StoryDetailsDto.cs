namespace Games.Application.StoryAuthoring;

// The basic data of a story, the same when it is created and when it is edited. A draft may lack
// its final text.
public sealed record StoryDetailsDto(string Name, int Xp, int ReleaseGapInDays, string? FinalText);
