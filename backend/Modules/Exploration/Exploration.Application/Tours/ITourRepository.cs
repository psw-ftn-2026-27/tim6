using Exploration.Domain.Tours;

namespace Exploration.Application.Tours;

public interface ITourRepository
{
    Task<Tour?> GetByIdAsync(Guid id);
    Task<List<Tour>> GetByIdsAsync(List<Guid> ids);
    Task<bool> ExistsForQuestionnaireAsync(Guid questionnaireId);
    void Add(Tour tour);
}
