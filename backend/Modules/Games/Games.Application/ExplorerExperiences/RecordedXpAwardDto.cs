namespace Games.Application.ExplorerExperiences;

// The numbers of one award as they were recorded, read without loading the aggregate that holds it.
public sealed record RecordedXpAwardDto(int Amount, int TotalBefore, int TotalAfter, int Coins);
