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
}
