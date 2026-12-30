using Exploration.Domain.Tours;

namespace Exploration.Application.Tours;

public interface ITourRepository
{
    Task<Tour?> GetByIdAsync(Guid id);
    Task<List<Tour>> GetByIdsAsync(List<Guid> ids);
    Task<bool> ExistsForQuestionnaireAsync(Guid questionnaireId);
    Task<List<Tour>> GetPublishedWithKeyPointWithinAsync(
        DateTime startsAt, DateTime endsBefore,
        double minLatitude, double maxLatitude, double minLongitude, double maxLongitude);
    void Add(Tour tour);
}
