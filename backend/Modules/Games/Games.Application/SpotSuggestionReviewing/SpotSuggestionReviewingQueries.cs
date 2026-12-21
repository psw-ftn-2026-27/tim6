using Games.Application.Challenges;
using Games.Application.LocationChallenges;
using Games.Application.Quizzes;
using Games.Application.SocialChallenges;
using Games.Application.SpotBankEntries;
using Games.Application.SpotSuggestions;
using Games.Domain.Challenges;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Application.SpotSuggestionReviewing;

public sealed class SpotSuggestionReviewingQueries
{
    public const double SurroundingsRadiusInMeters = 200;

    private readonly ISpotSuggestionReadRepository _suggestionReadRepository;
    private readonly ISpotBankEntryReadRepository _bankEntryReadRepository;
    private readonly IQuizReadRepository _quizReadRepository;
    private readonly ISocialChallengeReadRepository _socialChallengeReadRepository;
    private readonly ILocationChallengeReadRepository _locationChallengeReadRepository;

    public SpotSuggestionReviewingQueries(
        ISpotSuggestionReadRepository suggestionReadRepository,
        ISpotBankEntryReadRepository bankEntryReadRepository,
        IQuizReadRepository quizReadRepository,
        ISocialChallengeReadRepository socialChallengeReadRepository,
        ILocationChallengeReadRepository locationChallengeReadRepository)
    {
        _suggestionReadRepository = suggestionReadRepository;
        _bankEntryReadRepository = bankEntryReadRepository;
        _quizReadRepository = quizReadRepository;
        _socialChallengeReadRepository = socialChallengeReadRepository;
        _locationChallengeReadRepository = locationChallengeReadRepository;
    }

    // The suggestions of every explorer, so the list is paged.
    public Task<PageResult<SpotSuggestionSummaryDto>> GetSuggestionsAsync(SpotSuggestionSearchDto search)
    {
        var clampedSearch = search with
        {
            Page = Math.Max(search.Page, 1),
            PageSize = Math.Clamp(search.PageSize, 1, 100)
        };

        return _suggestionReadRepository.SearchAsync(clampedSearch);
    }

    // The repositories return what lies in an area around the circle; the exact distance keeps only
    // what lies within it. The repository leaves the surroundings empty, and they are filled here.
    public async Task<SpotSuggestionDetailDto> GetSuggestionAsync(Guid suggestionId)
    {
        var suggestion = await _suggestionReadRepository.GetDetailAsync(suggestionId)
            ?? throw new NotFoundException($"Spot suggestion {suggestionId} does not exist.");
        var location = ToLocation(suggestion.Location);

        var bankEntries = await _bankEntryReadRepository.GetAroundAsync(location, SurroundingsRadiusInMeters);
        var challenges = await GetChallengesAroundAsync(location);

        return suggestion with
        {
            SurroundingsRadiusInMeters = SurroundingsRadiusInMeters,
            NearbySpotBankEntries = bankEntries.Where(entry => IsNearby(location, entry.Location)).ToList(),
            NearbyChallenges = challenges.Where(challenge => IsNearby(location, challenge.Location)).ToList()
        };
    }

    private async Task<List<NearbyChallengeDto>> GetChallengesAroundAsync(Location location)
    {
        var quizzes = await _quizReadRepository.GetAroundAsync(location, SurroundingsRadiusInMeters);
        var socialChallenges = await _socialChallengeReadRepository.GetAroundAsync(location, SurroundingsRadiusInMeters);
        var locationChallenges = await _locationChallengeReadRepository.GetAroundAsync(location, SurroundingsRadiusInMeters);

        return [.. quizzes, .. socialChallenges, .. locationChallenges];
    }

    private static bool IsNearby(Location location, LocationDto other)
    {
        return location.DistanceTo(ToLocation(other)) <= SurroundingsRadiusInMeters;
    }

    private static Location ToLocation(LocationDto location)
    {
        return new Location(location.Latitude, location.Longitude);
    }
}
