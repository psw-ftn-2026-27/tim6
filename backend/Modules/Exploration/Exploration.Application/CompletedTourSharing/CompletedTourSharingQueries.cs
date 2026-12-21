using Exploration.Application.TourExecutions;
using Exploration.Contracts;

namespace Exploration.Application.CompletedTourSharing;

public sealed class CompletedTourSharingQueries
{
    private readonly ITourExecutionReadRepository _executionReadRepository;

    public CompletedTourSharingQueries(ITourExecutionReadRepository executionReadRepository)
    {
        _executionReadRepository = executionReadRepository;
    }

    public async Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByUsersAsync(IEnumerable<Guid> userIds)
    {
        var completedTours = await _executionReadRepository.GetCompletedToursByUsersAsync(userIds.ToList());

        return completedTours
            .GroupBy(completed => completed.TouristId)
            .ToDictionary(
                group => group.Key,
                group => group.Select(completed => new CompletedTourSummary(completed.TourId, completed.Name, completed.Tags)).ToList());
    }

    public async Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByTagsAsync(IEnumerable<string> tags)
    {
        var userIds = await _executionReadRepository.GetUserIdsWithCompletedTourTaggedAsync(tags.ToList());
        return await GetCompletedToursByUsersAsync(userIds);
    }
}
