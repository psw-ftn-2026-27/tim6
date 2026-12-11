using Games.Domain.Challenges;

namespace Games.Application.GamePlanning;

// What the explorer asked a plan for, with the challenges they removed from earlier suggestions.
// It is bound from the query string, where a list with no values is missing altogether, and from
// the body when the explorer starts the suggested plan.
public sealed record PlanSuggestionQuery(
    double StartLatitude,
    double StartLongitude,
    double EndLatitude,
    double EndLongitude,
    int AvailableMinutes,
    List<ChallengeTheme>? Themes,
    List<Guid>? ExcludedIds);
