using Social.Application.DismissedRecommendations;
using Social.Domain.DismissedRecommendations;

namespace Social.Application.CompanionRecommendations;

public sealed class CompanionRecommendationsService
{
    private readonly IDismissedRecommendationRepository _dismissedRecommendationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CompanionRecommendationsService(
        IDismissedRecommendationRepository dismissedRecommendationRepository,
        IUnitOfWork unitOfWork)
    {
        _dismissedRecommendationRepository = dismissedRecommendationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task DismissRecommendationAsync(Guid userId, Guid dismissedUserId)
    {
        if (await _dismissedRecommendationRepository.GetAsync(userId, dismissedUserId) is not null)
        {
            return;
        }

        _dismissedRecommendationRepository.Add(new DismissedRecommendation(userId, dismissedUserId));
        await _unitOfWork.SaveChangesAsync();
    }
}
