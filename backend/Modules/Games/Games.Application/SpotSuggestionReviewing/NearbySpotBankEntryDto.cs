using Games.Application.Challenges;

namespace Games.Application.SpotSuggestionReviewing;

public sealed record NearbySpotBankEntryDto(Guid Id, string Name, LocationDto Location);
