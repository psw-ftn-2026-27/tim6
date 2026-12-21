using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;

namespace Games.Domain.SpotSuggestions;

// The explorer who suggests a spot: who they are, the level they reached and where they stand.
public sealed record SuggestingExplorer(Guid Id, ExplorerLevel Level, Location Position);
