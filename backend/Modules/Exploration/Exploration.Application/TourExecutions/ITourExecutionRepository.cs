using Exploration.Domain.TourExecutions;
using Shared.Domain;

namespace Exploration.Application.TourExecutions;

public interface ITourExecutionRepository
{
    Task<TourExecution?> GetByIdAsync(Guid id);
    Task<TourExecution?> GetActiveByTouristIdAsync(Guid touristId);
    Task<TourExecution?> GetLatestAsync(Guid touristId, Guid tourId);
    Task<List<TourExecution>> GetAllForTourAsync(Guid touristId, Guid tourId);
    Task<List<TourExecution>> GetAllByTouristIdAsync(Guid touristId);
    Task<PageResult<TourExecution>> GetPageByTouristIdAsync(Guid touristId, int page, int pageSize);
    void Add(TourExecution execution);
}
