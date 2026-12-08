using AutoMapper;
using Exploration.Application.QuestionnaireAnswers;
using Exploration.Application.Questionnaires;
using Exploration.Domain.QuestionnaireAnswers;
using Shared.Domain.Exceptions;

namespace Exploration.Application.QuestionnaireAuthoring;

public sealed class QuestionnaireAuthoringQueries
{
    private readonly IQuestionnaireReadRepository _questionnaireReadRepository;
    private readonly IQuestionnaireAnswerReadRepository _answerReadRepository;
    private readonly IQuestionnaireAnswerRepository _answerRepository;
    private readonly QuestionnaireResultsCalculator _resultsCalculator;
    private readonly IMapper _mapper;

    public QuestionnaireAuthoringQueries(
        IQuestionnaireReadRepository questionnaireReadRepository,
        IQuestionnaireAnswerReadRepository answerReadRepository,
        IQuestionnaireAnswerRepository answerRepository,
        QuestionnaireResultsCalculator resultsCalculator,
        IMapper mapper)
    {
        _questionnaireReadRepository = questionnaireReadRepository;
        _answerReadRepository = answerReadRepository;
        _answerRepository = answerRepository;
        _resultsCalculator = resultsCalculator;
        _mapper = mapper;
    }

    public Task<List<QuestionnaireDto>> GetMineAsync(Guid authorId)
    {
        return _questionnaireReadRepository.GetByAuthorAsync(authorId);
    }

    public async Task<QuestionnaireResultsDto> GetResultsAsync(Guid questionnaireId, Guid authorId)
    {
        var questionnaire = await _questionnaireReadRepository.GetOwnedAsync(questionnaireId, authorId);
        if (questionnaire is null)
        {
            throw new NotFoundException($"Tour survey {questionnaireId} does not exist.");
        }

        var answers = await _answerRepository.GetByQuestionnaireAsync(questionnaireId);
        var results = _resultsCalculator.Calculate(answers);
        var submittedAnswers = await _answerReadRepository.GetByQuestionnaireAsync(questionnaireId);

        return new QuestionnaireResultsDto(
            questionnaire.Id,
            questionnaire.Name,
            questionnaire.Description,
            questionnaire.Status,
            submittedAnswers.Count,
            _mapper.Map<List<DifficultyVoteDto>>(results.DifficultyVotes),
            _mapper.Map<List<TagVoteDto>>(results.TagVotes),
            _mapper.Map<List<TransportVoteDto>>(results.TransportVotes),
            results.WithoutTransportCount,
            _mapper.Map<MostRequestedAreaDto?>(results.MostRequestedArea),
            submittedAnswers);
    }
}
