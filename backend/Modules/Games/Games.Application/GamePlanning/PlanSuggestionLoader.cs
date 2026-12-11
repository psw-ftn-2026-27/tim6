using Games.Application.ChallengeProgresses;
using Games.Application.Challenges;
using Games.Application.LocationChallenges;
using Games.Application.Quizzes;
using Games.Domain.Challenges;
using Games.Domain.GamePlanning;

namespace Games.Application.GamePlanning;

// The one place a plan is suggested from what the explorer asked for, and where the published
// challenges and the explorer's solving times a plan is measured against are read. Showing,
// starting, settling and ending a plan need the same steps, so they live here instead of being
// repeated in each class.
public sealed class PlanSuggestionLoader
{
    private readonly IQuizReadRepository _quizReadRepository;
    private readonly ILocationChallengeReadRepository _challengeReadRepository;
    private readonly IChallengeProgressReadRepository _progressReadRepository;
    private readonly GamePlanner _planner;

    public PlanSuggestionLoader(
        IQuizReadRepository quizReadRepository,
        ILocationChallengeReadRepository challengeReadRepository,
        IChallengeProgressReadRepository progressReadRepository,
        GamePlanner planner)
    {
        _quizReadRepository = quizReadRepository;
        _challengeReadRepository = challengeReadRepository;
        _progressReadRepository = progressReadRepository;
        _planner = planner;
    }

    public async Task<PlanSuggestionDto> SuggestAsync(Guid explorerId, PlanSuggestionQuery query)
    {
        var request = ToRequest(query);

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

    public static PlanRequest ToRequest(PlanSuggestionQuery query)
    {
        return new PlanRequest(
            new Location(query.StartLatitude, query.StartLongitude),
            new Location(query.EndLatitude, query.EndLongitude),
            query.AvailableMinutes,
            query.Themes ?? []);
    }

    public async Task<HashSet<Guid>> LoadPublishedIdsAsync(Guid explorerId)
    {
        var challengesById = await LoadPublishedAsync(explorerId);
        return [.. challengesById.Keys];
    }

    // When the explorer solved each challenge they have solved.
    public async Task<Dictionary<Guid, DateTime>> LoadSolvedAtAsync(Guid explorerId)
    {
        var completed = await _progressReadRepository.GetCompletedChallengesByUsersAsync([explorerId]);
        return completed.ToDictionary(challenge => challenge.ChallengeId, challenge => challenge.SolvedAt);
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
