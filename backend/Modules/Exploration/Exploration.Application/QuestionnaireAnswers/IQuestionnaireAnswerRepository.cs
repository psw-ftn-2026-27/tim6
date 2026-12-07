using Exploration.Domain.QuestionnaireAnswers;

namespace Exploration.Application.QuestionnaireAnswers;

public interface IQuestionnaireAnswerRepository
{
    Task<bool> ExistsAsync(Guid questionnaireId, Guid touristId);
    void Add(QuestionnaireAnswer answer);
}
