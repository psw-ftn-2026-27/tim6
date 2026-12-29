using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Contracts;

namespace Exploration.Application.CompletedTourSharing;

public sealed class CompletedTourSharingQueries
{
    private readonly ITourExecutionReadRepository _executionReadRepository;
    private readonly ITourReadRepository _tourReadRepository;

    public CompletedTourSharingQueries(ITourExecutionReadRepository executionReadRepository, ITourReadRepository tourReadRepository)
    {
        _executionReadRepository = executionReadRepository;
        _tourReadRepository = tourReadRepository;
    }

    public async Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByUsersAsync(IEnumerable<Guid> userIds)
    {
        var completedTours = await _executionReadRepository.GetCompletedToursByUsersAsync(userIds.ToList());

        return completedTours
            .GroupBy(completed => completed.TouristId)
            .ToDictionary(
                group => group.Key,
                group => group.Select(completed => new CompletedTourSummary(
                    completed.TourId, completed.Name, completed.Tags, completed.AuthorId, completed.CompletedAt)).ToList());
    }

    public async Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByTagsAsync(IEnumerable<string> tags)
    {
        var userIds = await _executionReadRepository.GetUserIdsWithCompletedTourTaggedAsync(tags.ToList());
        return await GetCompletedToursByUsersAsync(userIds);
    }

    public Task<List<Guid>> GetPublishedTourIdsByAuthorAsync(Guid authorId)
    {
        return _tourReadRepository.GetPublishedIdsByAuthorAsync(authorId);
    }

    public async Task<Dictionary<Guid, TourCardSummary>> GetTourCardsAsync(IEnumerable<Guid> tourIds)
    {
        var cards = await _tourReadRepository.GetCardsAsync(tourIds.ToList());

        return cards.ToDictionary(card => card.TourId, ToSummary);
    }

    public async Task<PublishedTourPage> SearchPublishedToursByNameAsync(string nameFragment, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var found = await _tourReadRepository.SearchPublishedByNameAsync(nameFragment.Trim(), page, pageSize);

        return new PublishedTourPage(found.Items.Select(ToSummary).ToList(), found.TotalCount);
    }

    public async Task<Dictionary<Guid, TourActivitySummary>> GetTourActivityByUsersAsync(Guid tourId, IEnumerable<Guid> userIds)
    {
        var activities = await _executionReadRepository.GetActivityByUsersAsync(tourId, userIds.ToList());

        return activities.ToDictionary(
            activity => activity.TouristId,
            activity => new TourActivitySummary(activity.LastStartedAt, activity.LastCompletedAt));
    }

    private static TourCardSummary ToSummary(TourCardDto card)
    {
        return new TourCardSummary(card.TourId, card.Name, card.Description, card.IsPublished, card.UnpublishedAt);
    }
}
