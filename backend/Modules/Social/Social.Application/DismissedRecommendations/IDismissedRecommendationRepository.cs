using Social.Domain.DismissedRecommendations;

namespace Social.Application.DismissedRecommendations;

public interface IDismissedRecommendationRepository
{
    Task<DismissedRecommendation?> GetAsync(Guid dismisserId, Guid dismissedUserId);
    void Add(DismissedRecommendation dismissedRecommendation);
}
