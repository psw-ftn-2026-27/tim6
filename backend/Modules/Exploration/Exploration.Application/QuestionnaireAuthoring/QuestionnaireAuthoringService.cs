using Exploration.Application.QuestionnaireAnswers;
using Exploration.Application.Questionnaires;
using Exploration.Application.Tours;
using Exploration.Domain.Questionnaires;
using Shared.Domain.Exceptions;

namespace Exploration.Application.QuestionnaireAuthoring;

public sealed class QuestionnaireAuthoringService
{
    private readonly IQuestionnaireRepository _questionnaireRepository;
    private readonly IQuestionnaireAnswerRepository _answerRepository;
    private readonly ITourRepository _tourRepository;
    private readonly IUnitOfWork _unitOfWork;

    public QuestionnaireAuthoringService(
        IQuestionnaireRepository questionnaireRepository,
        IQuestionnaireAnswerRepository answerRepository,
        ITourRepository tourRepository,
        IUnitOfWork unitOfWork)
    {
        _questionnaireRepository = questionnaireRepository;
        _answerRepository = answerRepository;
        _tourRepository = tourRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> CreateAsync(Guid authorId, CreateQuestionnaireDto dto)
    {
        var questionnaire = new Questionnaire(authorId, dto.Name, dto.Description);

        _questionnaireRepository.Add(questionnaire);
        await _unitOfWork.SaveChangesAsync();

        return questionnaire.Id;
    }

    public async Task PublishAsync(Guid questionnaireId, Guid authorId)
    {
        var questionnaire = await GetOwnedQuestionnaireAsync(questionnaireId, authorId);

        questionnaire.Publish();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CloseAsync(Guid questionnaireId, Guid authorId)
    {
        var questionnaire = await GetOwnedQuestionnaireAsync(questionnaireId, authorId);

        questionnaire.Close();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid questionnaireId, Guid authorId)
    {
        var questionnaire = await GetOwnedQuestionnaireAsync(questionnaireId, authorId);

        var hasToursCreated = await _tourRepository.ExistsForQuestionnaireAsync(questionnaireId);

        questionnaire.EnsureDeletable(hasToursCreated);
        var answers = await _answerRepository.GetByQuestionnaireAsync(questionnaireId);
        foreach (var answer in answers)
        {
            _answerRepository.Remove(answer);
        }
        _questionnaireRepository.Remove(questionnaire);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Questionnaire> GetOwnedQuestionnaireAsync(Guid questionnaireId, Guid authorId)
    {
        var questionnaire = await _questionnaireRepository.GetByIdAsync(questionnaireId);
        if (questionnaire is null || questionnaire.AuthorId != authorId)
        {
            throw new NotFoundException($"Tour survey {questionnaireId} does not exist.");
        }
        return questionnaire;
    }
}
