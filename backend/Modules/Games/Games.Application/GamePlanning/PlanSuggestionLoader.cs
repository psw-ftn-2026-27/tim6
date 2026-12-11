using Games.Application.Challenges;
using Games.Application.LocationChallenges;
using Games.Application.Quizzes;
using Games.Domain.Challenges;
using Games.Domain.GamePlanning;

namespace Games.Application.GamePlanning;

// The one place a plan is suggested from what the explorer asked for. Showing a suggestion and
// starting a plan need the same one, so it lives here instead of being repeated in each class.
public sealed class PlanSuggestionLoader
{
    private readonly IQuizReadRepository _quizReadRepository;
    private readonly ILocationChallengeReadRepository _challengeReadRepository;
    private readonly GamePlanner _planner;

    public PlanSuggestionLoader(
        IQuizReadRepository quizReadRepository,
        ILocationChallengeReadRepository challengeReadRepository,
        GamePlanner planner)
    {
        _quizReadRepository = quizReadRepository;
        _challengeReadRepository = challengeReadRepository;
        _planner = planner;
    }

    public async Task<PlanSuggestionDto> SuggestAsync(Guid explorerId, PlanSuggestionQuery query)
    {
        var request = new PlanRequest(
            new Location(query.StartLatitude, query.StartLongitude),
            new Location(query.EndLatitude, query.EndLongitude),
            query.AvailableMinutes,
            query.Themes ?? []);

        var challengesById = await LoadPublishedAsync(explorerId);
        var candidates = challengesById.Values.Select(ToCandidate).ToList();

        var suggestion = _planner.Suggest(request, candidates, query.ExcludedIds ?? []);

        var plannedChallenges = suggestion.Challenges
            .Select(candidate => ToDto(candidate, challengesById))
            .ToList();

        return new PlanSuggestionDto(
            plannedChallenges,
            suggestion.WalkingMinutes,
            suggestion.ChallengeMinutes,
            suggestion.Outcome);
    }

    // The published quizzes and location challenges, which are the kinds a plan can hold.
    public async Task<Dictionary<Guid, ChallengeForPlanDto>> LoadPublishedAsync(Guid explorerId)
    {
        var quizzes = await _quizReadRepository.GetPublishedForPlanAsync(explorerId);
        var locationChallenges = await _challengeReadRepository.GetPublishedForPlanAsync(explorerId);

        return quizzes.Concat(locationChallenges).ToDictionary(challenge => challenge.Id);
    }

    private static PlanCandidate ToCandidate(ChallengeForPlanDto challenge)
    {
        return new PlanCandidate(
            challenge.Id,
            challenge.Name,
            ToLocation(challenge.Location),
            challenge.Theme,
            challenge.DurationInMinutes,
            challenge.IsSolved);
    }

    // A candidate holds no kind, so it is read from the challenge the candidate was made of.
    private static PlannedChallengeDto ToDto(PlanCandidate candidate,
        Dictionary<Guid, ChallengeForPlanDto> challengesById)
    {
        return new PlannedChallengeDto(
            candidate.ChallengeId,
            challengesById[candidate.ChallengeId].Kind,
            candidate.Name,
            candidate.Theme,
            candidate.DurationInMinutes,
            new LocationDto(candidate.Location.Latitude, candidate.Location.Longitude));
    }

    private static Location ToLocation(LocationDto location)
    {
        return new Location(location.Latitude, location.Longitude);
    }
}
