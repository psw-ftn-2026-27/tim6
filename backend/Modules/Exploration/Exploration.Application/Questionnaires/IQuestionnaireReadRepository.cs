using Exploration.Application.QuestionnaireAuthoring;

namespace Exploration.Application.Questionnaires;

public interface IQuestionnaireReadRepository
{
    Task<List<QuestionnaireDto>> GetByAuthorAsync(Guid authorId);
}
