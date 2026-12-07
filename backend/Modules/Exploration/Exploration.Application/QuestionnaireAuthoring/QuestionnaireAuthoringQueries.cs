using Exploration.Application.Questionnaires;

namespace Exploration.Application.QuestionnaireAuthoring;

public sealed class QuestionnaireAuthoringQueries
{
    private readonly IQuestionnaireReadRepository _questionnaireReadRepository;

    public QuestionnaireAuthoringQueries(IQuestionnaireReadRepository questionnaireReadRepository)
    {
        _questionnaireReadRepository = questionnaireReadRepository;
    }

    public Task<List<QuestionnaireDto>> GetMineAsync(Guid authorId)
    {
        return _questionnaireReadRepository.GetByAuthorAsync(authorId);
    }
}
