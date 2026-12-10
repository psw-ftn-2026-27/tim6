using Exploration.Application.QuestionnaireAnswers;
using Exploration.Application.Questionnaires;
using Exploration.Domain.QuestionnaireAnswers;
using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Application.QuestionnaireResponding;

public sealed class QuestionnaireRespondingService
{
    private readonly IQuestionnaireRepository _questionnaireRepository;
    private readonly IQuestionnaireAnswerRepository _answerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public QuestionnaireRespondingService(
        IQuestionnaireRepository questionnaireRepository,
        IQuestionnaireAnswerRepository answerRepository,
        IUnitOfWork unitOfWork)
    {
        _questionnaireRepository = questionnaireRepository;
        _answerRepository = answerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> SubmitAsync(Guid touristId, Guid questionnaireId, SaveQuestionnaireAnswerDto dto)
    {
        var questionnaire = await _questionnaireRepository.GetByIdAsync(questionnaireId);
        if (questionnaire is null)
        {
            throw new NotFoundException($"Tour survey {questionnaireId} does not exist.");
        }

        var alreadyAnswered = await _answerRepository.ExistsAsync(questionnaireId, touristId);
        questionnaire.EnsureAcceptsAnswer(alreadyAnswered);

        var location = new Location(dto.Location.Latitude, dto.Location.Longitude);
        var answer = new QuestionnaireAnswer(questionnaireId, touristId, dto.Difficulties, dto.Tags, location, dto.Transport);

        _answerRepository.Add(answer);
        await _unitOfWork.SaveChangesAsync();

        return answer.Id;
    }

    public async Task UpdateAsync(Guid touristId, Guid questionnaireId, SaveQuestionnaireAnswerDto dto)
    {
        var answer = await GetOwnAnswerOfOpenQuestionnaireAsync(touristId, questionnaireId);

        var location = new Location(dto.Location.Latitude, dto.Location.Longitude);
        answer.Update(dto.Difficulties, dto.Tags, location, dto.Transport);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid touristId, Guid questionnaireId)
    {
        var answer = await GetOwnAnswerOfOpenQuestionnaireAsync(touristId, questionnaireId);

        _answerRepository.Remove(answer);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<QuestionnaireAnswer> GetOwnAnswerOfOpenQuestionnaireAsync(Guid touristId, Guid questionnaireId)
    {
        var questionnaire = await _questionnaireRepository.GetByIdAsync(questionnaireId);
        if (questionnaire is null)
        {
            throw new NotFoundException($"Tour survey {questionnaireId} does not exist.");
        }

        questionnaire.EnsureOpenForAnswers();

        var answer = await _answerRepository.GetAsync(questionnaireId, touristId);
        if (answer is null)
        {
            throw new NotFoundException($"Tourist {touristId} has no answer to tour survey {questionnaireId}.");
        }
        return answer;
    }
}
