namespace Exploration.Contracts;

public interface IExplorationApi
{
    Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByUsersAsync(IEnumerable<Guid> userIds);
    Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByTagsAsync(IEnumerable<string> tags);
}
