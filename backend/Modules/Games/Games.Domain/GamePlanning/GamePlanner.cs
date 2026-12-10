namespace Games.Domain.GamePlanning;

// A plan spans many challenges, which no single challenge knows about, so the rules for suggesting
// one live here (P1, P4, P5, P6, P8).
public sealed class GamePlanner
{
    private const double WalkingSpeedInMetersPerMinute = 5000.0 / 60;

    public PlanSuggestion Suggest(PlanRequest request, IReadOnlyCollection<PlanCandidate> candidates,
        IReadOnlyCollection<Guid> excludedIds)
    {
        var directWalk = WalkingMinutes(request, []);
        if (directWalk > request.AvailableMinutes)
        {
            return CreateSuggestion([], directWalk, PlanOutcome.RouteDoesNotFit);
        }

        var route = new Route(request.Start, request.End);
        var nearby = candidates
            .Where(candidate => request.Themes.Contains(candidate.Theme)
                && !candidate.IsSolved
                && !excludedIds.Contains(candidate.ChallengeId)
                && route.IsNear(candidate.Location))
            .OrderBy(candidate => route.Projection(candidate.Location))
            .ThenBy(candidate => candidate.Name);

        // Each candidate is taken if the plan with it still fits, so a later, shorter one can fit
        // after an earlier one is skipped.
        var selected = new List<PlanCandidate>();
        foreach (var candidate in nearby)
        {
            List<PlanCandidate> extended = [.. selected, candidate];
            var totalMinutes = WalkingMinutes(request, extended) + extended.Sum(stop => stop.DurationInMinutes);
            if (totalMinutes <= request.AvailableMinutes)
            {
                selected = extended;
            }
        }

        var outcome = selected.Count == 0 ? PlanOutcome.NoChallengeFits : PlanOutcome.Plan;
        return CreateSuggestion(selected, WalkingMinutes(request, selected), outcome);
    }

    // The walk goes in straight lines from the start over every stop to the end.
    private static double WalkingMinutes(PlanRequest request, IReadOnlyList<PlanCandidate> stops)
    {
        var meters = 0.0;
        var current = request.Start;
        foreach (var stop in stops)
        {
            meters += current.DistanceTo(stop.Location);
            current = stop.Location;
        }
        meters += current.DistanceTo(request.End);

        return meters / WalkingSpeedInMetersPerMinute;
    }

    // Walking is shown in whole minutes, rounded up so that a plan never promises less time than it takes.
    private static PlanSuggestion CreateSuggestion(List<PlanCandidate> challenges, double walkingMinutes,
        PlanOutcome outcome)
    {
        return new PlanSuggestion(
            challenges,
            (int)Math.Ceiling(walkingMinutes),
            challenges.Sum(challenge => challenge.DurationInMinutes),
            outcome);
    }
}
