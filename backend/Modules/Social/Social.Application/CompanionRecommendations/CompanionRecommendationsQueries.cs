using Exploration.Contracts;
using Identity.Contracts;
using Social.Application.Clubs;
using Social.Application.DismissedRecommendations;
using Social.Application.Experiences;
using Social.Application.Following;
using Social.Domain.DismissedRecommendations;

namespace Social.Application.CompanionRecommendations;

public sealed class CompanionRecommendationsQueries
{
    private readonly IClubReadRepository _clubReadRepository;
    private readonly IFollowReadRepository _followReadRepository;
    private readonly IDismissedRecommendationReadRepository _dismissedRecommendationReadRepository;
    private readonly IExperienceReadRepository _experienceReadRepository;
    private readonly CompanionRecommender _recommender;
    private readonly IIdentityApi _identityApi;
    private readonly IExplorationApi _explorationApi;

    public CompanionRecommendationsQueries(
        IClubReadRepository clubReadRepository,
        IFollowReadRepository followReadRepository,
        IDismissedRecommendationReadRepository dismissedRecommendationReadRepository,
        IExperienceReadRepository experienceReadRepository,
        CompanionRecommender recommender,
        IIdentityApi identityApi,
        IExplorationApi explorationApi)
    {
        _clubReadRepository = clubReadRepository;
        _followReadRepository = followReadRepository;
        _dismissedRecommendationReadRepository = dismissedRecommendationReadRepository;
        _experienceReadRepository = experienceReadRepository;
        _recommender = recommender;
        _identityApi = identityApi;
        _explorationApi = explorationApi;
    }

    public async Task<CompanionRecommendationsDto> GetRecommendationsAsync(Guid userId)
    {
        var completedToursByUser = await _explorationApi.GetCompletedToursByUsersAsync([userId]);
        var userTourSummaries = completedToursByUser.GetValueOrDefault(userId, []);
        var candidateTourSummaries = await _explorationApi.GetCompletedToursByTagsAsync(
            userTourSummaries.SelectMany(tour => tour.Tags).Distinct());
        var clubs = await _clubReadRepository.GetClubsOfMemberAsync(userId);
        var followedUsers = await _followReadRepository.GetFollowedUsersAsync(userId);
        var sentRequests = await _followReadRepository.GetSentRequestsAsync(userId);
        var dismissedUserIds = await _dismissedRecommendationReadRepository.GetDismissedUserIdsAsync(userId);

        var userTours = userTourSummaries.Select(ToCompletedTour).ToList();
        var candidateTours = candidateTourSummaries.ToDictionary(
            candidate => candidate.Key,
            candidate => candidate.Value.Select(ToCompletedTour).ToList());
        var exclusions = BuildExclusions(followedUsers, sentRequests, dismissedUserIds);

        var recommendations = _recommender.RecommendCompanions(userId, userTours, candidateTours, clubs, exclusions);

        var recommendedUserIds = recommendations.Select(recommendation => recommendation.UserId).ToList();
        var users = await _identityApi.GetUsersByIdsAsync(recommendedUserIds);
        var latestExperiences = await _experienceReadRepository.GetLatestByAuthorsAsync(recommendedUserIds);
        return new CompanionRecommendationsDto(
            userTours.Count > 0,
            recommendations.Select(recommendation => ToDto(recommendation, users, latestExperiences)).ToList());
    }

    private static RecommendationExclusions BuildExclusions(
        List<FollowedUserDto> followedUsers,
        List<SentFollowRequestDto> sentRequests,
        List<Guid> dismissedUserIds)
    {
        return new RecommendationExclusions(
            followedUsers.Select(followed => followed.UserId).ToList(),
            sentRequests.Select(request => request.RecipientId).ToList(),
            dismissedUserIds);
    }

    private static CompanionRecommendationDto ToDto(
        CompanionRecommendation recommendation,
        Dictionary<Guid, UserSummaryDto> users,
        Dictionary<Guid, LatestExperienceDto> latestExperiences)
    {
        return new CompanionRecommendationDto(
            recommendation.UserId,
            users.TryGetValue(recommendation.UserId, out var user) ? user.Email : null,
            recommendation.Source,
            recommendation.SharedTags,
            recommendation.SharedClubNames,
            latestExperiences.GetValueOrDefault(recommendation.UserId));
    }

    private static CompletedTour ToCompletedTour(CompletedTourSummary summary)
    {
        return new CompletedTour(summary.TourId, summary.Tags.Select(tag => new Tag(tag)).ToList());
    }
}
