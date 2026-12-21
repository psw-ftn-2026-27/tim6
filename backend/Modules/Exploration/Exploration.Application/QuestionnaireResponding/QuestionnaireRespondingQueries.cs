using Exploration.Application.QuestionnaireAnswers;
using Exploration.Application.Questionnaires;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Application.QuestionnaireResponding;

public sealed class QuestionnaireRespondingQueries
{
    private readonly IQuestionnaireReadRepository _questionnaireReadRepository;
    private readonly IQuestionnaireAnswerReadRepository _answerReadRepository;

    public QuestionnaireRespondingQueries(
        IQuestionnaireReadRepository questionnaireReadRepository,
        IQuestionnaireAnswerReadRepository answerReadRepository)
    {
        _questionnaireReadRepository = questionnaireReadRepository;
        _answerReadRepository = answerReadRepository;
    }

    public Task<PageResult<PublishedQuestionnaireDto>> GetPublishedAsync(Guid touristId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return _questionnaireReadRepository.GetPublishedAsync(touristId, page, pageSize);
    }

    public async Task<OpenQuestionnaireDto> GetAsync(Guid questionnaireId, Guid touristId)
    {
        var questionnaire = await _questionnaireReadRepository.GetPublishedByIdAsync(questionnaireId);
        if (questionnaire is null)
        {
            throw new NotFoundException($"Tour survey {questionnaireId} does not exist.");
        }

        var answer = await _answerReadRepository.GetAsync(questionnaireId, touristId);
        return questionnaire with { Answer = answer };
    }
}
