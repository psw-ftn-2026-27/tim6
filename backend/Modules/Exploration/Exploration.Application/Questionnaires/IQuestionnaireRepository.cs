using Exploration.Domain.Questionnaires;

namespace Exploration.Application.Questionnaires;

public interface IQuestionnaireRepository
{
    Task<Questionnaire?> GetByIdAsync(Guid id);
    void Add(Questionnaire questionnaire);
    void Remove(Questionnaire questionnaire);
}
