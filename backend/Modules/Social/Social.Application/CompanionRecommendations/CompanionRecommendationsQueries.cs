using Identity.Contracts;
using Social.Application.Clubs;
using Social.Application.DismissedRecommendations;
using Social.Application.Following;
using Social.Domain.DismissedRecommendations;

namespace Social.Application.CompanionRecommendations;

public sealed class CompanionRecommendationsQueries
{
    private readonly IClubReadRepository _clubReadRepository;
    private readonly IFollowReadRepository _followReadRepository;
    private readonly IDismissedRecommendationReadRepository _dismissedRecommendationReadRepository;
    private readonly CompanionRecommender _recommender;
    private readonly IIdentityApi _identityApi;

    public CompanionRecommendationsQueries(
        IClubReadRepository clubReadRepository,
        IFollowReadRepository followReadRepository,
        IDismissedRecommendationReadRepository dismissedRecommendationReadRepository,
        CompanionRecommender recommender,
        IIdentityApi identityApi)
    {
        _clubReadRepository = clubReadRepository;
        _followReadRepository = followReadRepository;
        _dismissedRecommendationReadRepository = dismissedRecommendationReadRepository;
        _recommender = recommender;
        _identityApi = identityApi;
    }

    public async Task<List<CompanionRecommendationDto>> GetRecommendationsAsync(Guid userId)
    {
        var clubs = await _clubReadRepository.GetClubsOfMemberAsync(userId);
        var followedUsers = await _followReadRepository.GetFollowedUsersAsync(userId);
        var sentRequests = await _followReadRepository.GetSentRequestsAsync(userId);
        var dismissedUserIds = await _dismissedRecommendationReadRepository.GetDismissedUserIdsAsync(userId);

        var exclusions = new RecommendationExclusions(
            followedUsers.Select(followed => followed.UserId).ToList(),
            sentRequests.Select(request => request.RecipientId).ToList(),
            dismissedUserIds);

        var recommendations = _recommender.Recommend(userId, clubs, exclusions);

        var users = await _identityApi.GetUsersByIdsAsync(recommendations.Select(recommendation => recommendation.UserId));
        return recommendations.Select(recommendation => new CompanionRecommendationDto(
            recommendation.UserId,
            users.TryGetValue(recommendation.UserId, out var user) ? user.Email : null,
            recommendation.SharedClubNames)).ToList();
    }
}
