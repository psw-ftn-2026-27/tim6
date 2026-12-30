using Exploration.Contracts;
using Identity.Contracts;
using Social.Application.Audiences;
using Social.Application.Experiences;
using Social.Domain.Audiences;

namespace Social.Application.AudienceAnalytics;

public sealed class AudienceAnalyticsQueries
{
    private readonly IAudienceMembershipRepository _membershipRepository;
    private readonly IExperienceRepository _experienceRepository;
    private readonly AudienceAnalyzer _analyzer;
    private readonly IExplorationApi _explorationApi;
    private readonly IIdentityApi _identityApi;

    public AudienceAnalyticsQueries(
        IAudienceMembershipRepository membershipRepository,
        IExperienceRepository experienceRepository,
        AudienceAnalyzer analyzer,
        IExplorationApi explorationApi,
        IIdentityApi identityApi)
    {
        _membershipRepository = membershipRepository;
        _experienceRepository = experienceRepository;
        _analyzer = analyzer;
        _explorationApi = explorationApi;
        _identityApi = identityApi;
    }

    public async Task<AudienceOverviewDto> GetMyAudienceAsync(Guid authorId)
    {
        var memberships = await _membershipRepository.GetActiveByAuthorAsync(authorId);
        var memberIds = memberships.Select(membership => membership.TouristId).ToList();
        var completedToursByUser = await _explorationApi.GetCompletedToursByUsersAsync(memberIds);
        var experiences = await _experienceRepository.GetByAuthorsAsync(memberIds);

        var overview = _analyzer.Analyze(
            authorId, memberships, ToCompletedTours(completedToursByUser), experiences, DateTime.UtcNow);

        var users = await _identityApi.GetUsersByIdsAsync(memberIds);
        var originTours = await _explorationApi.GetTourCardsAsync(overview.TopOriginTourIds);
        return ToDto(overview, users, originTours);
    }

    private static List<CompletedTour> ToCompletedTours(Dictionary<Guid, List<CompletedTourSummary>> completedToursByUser)
    {
        return completedToursByUser
            .SelectMany(user => user.Value.Select(tour =>
                new CompletedTour(user.Key, tour.TourId, tour.Name, tour.AuthorId, tour.CompletedAt)))
            .ToList();
    }

    private static AudienceOverviewDto ToDto(
        AudienceOverview overview,
        Dictionary<Guid, UserSummaryDto> users,
        Dictionary<Guid, TourCardSummary> originTours)
    {
        return new AudienceOverviewDto(
            overview.MemberCount,
            overview.ReturningCount,
            overview.OneTourCount,
            overview.NewInLast30DaysCount,
            overview.TopOriginTourIds
                .Select(tourId => new AudienceTourDto(tourId, originTours.GetValueOrDefault(tourId)?.Name))
                .ToList(),
            overview.AverageRating,
            overview.Members
                .OrderByDescending(member => member.JoinedAt)
                .Select(member => ToDto(member, users.GetValueOrDefault(member.TouristId)?.Email))
                .ToList());
    }

    private static AudienceMemberDto ToDto(AudienceMember member, string? email)
    {
        return new AudienceMemberDto(
            member.TouristId,
            email,
            member.JoinedAt,
            member.Circle,
            member.CompletedTours
                .OrderByDescending(tour => tour.CompletedAt)
                .Select(tour => new AudienceTourDto(tour.TourId, tour.TourName))
                .ToList());
    }
}
