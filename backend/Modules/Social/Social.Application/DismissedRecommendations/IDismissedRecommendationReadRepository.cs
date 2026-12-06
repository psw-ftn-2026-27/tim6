namespace Social.Application.DismissedRecommendations;

public interface IDismissedRecommendationReadRepository
{
    Task<List<Guid>> GetDismissedUserIdsAsync(Guid dismisserId);
}
