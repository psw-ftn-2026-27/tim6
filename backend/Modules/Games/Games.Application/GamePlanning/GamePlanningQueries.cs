using Games.Application.Challenges;
using Games.Application.LocationChallenges;
using Games.Application.Quizzes;
using Games.Domain.Challenges;
using Games.Domain.GamePlanning;

namespace Games.Application.GamePlanning;

public sealed class GamePlanningQueries
{
    private readonly IQuizReadRepository _quizReadRepository;
    private readonly ILocationChallengeReadRepository _challengeReadRepository;
    private readonly GamePlanner _planner;

    public GamePlanningQueries(
        IQuizReadRepository quizReadRepository,
        ILocationChallengeReadRepository challengeReadRepository,
        GamePlanner planner)
    {
        _quizReadRepository = quizReadRepository;
        _challengeReadRepository = challengeReadRepository;
        _planner = planner;
    }

    // Nothing is stored, so every request, also after the explorer removes a challenge, plans anew (P7).
    public async Task<PlanSuggestionDto> GetPlanSuggestionAsync(Guid explorerId, PlanSuggestionQuery query)
    {
        var request = new PlanRequest(
            new Location(query.StartLatitude, query.StartLongitude),
            new Location(query.EndLatitude, query.EndLongitude),
            query.AvailableMinutes,
            query.Themes ?? []);

        var quizzes = await _quizReadRepository.GetPublishedForPlanAsync(explorerId);
        var locationChallenges = await _challengeReadRepository.GetPublishedForPlanAsync(explorerId);
        var challengesById = quizzes.Concat(locationChallenges).ToDictionary(challenge => challenge.Id);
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
