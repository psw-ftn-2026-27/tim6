using Exploration.Application.QuestionnaireResponding;

namespace Exploration.Application.QuestionnaireAnswers;

public interface IQuestionnaireAnswerReadRepository
{
    Task<QuestionnaireAnswerDto?> GetAsync(Guid questionnaireId, Guid touristId);
}
