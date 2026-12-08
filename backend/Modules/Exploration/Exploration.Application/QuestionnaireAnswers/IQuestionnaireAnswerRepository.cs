using Exploration.Domain.QuestionnaireAnswers;

namespace Exploration.Application.QuestionnaireAnswers;

public interface IQuestionnaireAnswerRepository
{
    Task<bool> ExistsAsync(Guid questionnaireId, Guid touristId);
    Task<QuestionnaireAnswer?> GetAsync(Guid questionnaireId, Guid touristId);
    Task<List<QuestionnaireAnswer>> GetByQuestionnaireAsync(Guid questionnaireId);
    void Add(QuestionnaireAnswer answer);
    void Remove(QuestionnaireAnswer answer);
}
