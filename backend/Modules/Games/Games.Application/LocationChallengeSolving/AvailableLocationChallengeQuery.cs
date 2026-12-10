namespace Games.Application.LocationChallengeSolving;

// What the explorer asked for in the list of available location challenges.
public sealed record AvailableLocationChallengeQuery(
    string? SearchTerm,
    AvailableLocationChallengeState State,
    AvailableLocationChallengeSort Sort,
    int Page,
    int PageSize);
