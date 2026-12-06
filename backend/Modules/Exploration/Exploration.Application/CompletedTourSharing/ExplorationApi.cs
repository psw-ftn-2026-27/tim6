using Exploration.Contracts;

namespace Exploration.Application.CompletedTourSharing;

public sealed class ExplorationApi : IExplorationApi
{
    private readonly CompletedTourSharingQueries _completedTourSharingQueries;

    public ExplorationApi(CompletedTourSharingQueries completedTourSharingQueries)
    {
        _completedTourSharingQueries = completedTourSharingQueries;
    }

    public Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByUsersAsync(IEnumerable<Guid> userIds)
    {
        return _completedTourSharingQueries.GetCompletedToursByUsersAsync(userIds);
    }

    public Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByTagsAsync(IEnumerable<string> tags)
    {
        return _completedTourSharingQueries.GetCompletedToursByTagsAsync(tags);
    }
}
