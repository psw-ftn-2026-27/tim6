namespace Games.Contracts;

public interface IGamesApi
{
    Task<Dictionary<Guid, List<CompletedChallengeSummary>>> GetCompletedChallengesByUsersAsync(IEnumerable<Guid> userIds);
}
