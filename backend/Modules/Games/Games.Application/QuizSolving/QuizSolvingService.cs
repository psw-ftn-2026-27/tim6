using Games.Application.ChallengeProgresses;
using Games.Application.CoinAccounts;
using Games.Application.ExplorerExperiences;
using Games.Application.GamePlanning;
using Games.Application.QuizAttempts;
using Games.Application.Quizzes;
using Games.Domain.ChallengeProgresses;
using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
using Games.Domain.QuizAttempts;
using Games.Domain.Quizzes;
using Shared.Domain.Exceptions;

namespace Games.Application.QuizSolving;

public sealed class QuizSolvingService
{
    private readonly IQuizRepository _quizRepository;
    private readonly IChallengeProgressRepository _progressRepository;
    private readonly IQuizAttemptRepository _attemptRepository;
    private readonly ExplorerExperienceLoader _experienceLoader;
    private readonly CoinAccountLoader _accountLoader;
    private readonly ExperienceAwarding _experienceAwarding;
    private readonly ActivePlanSettlement _planSettlement;
    private readonly IUnitOfWork _unitOfWork;

    public QuizSolvingService(
        IQuizRepository quizRepository,
        IChallengeProgressRepository progressRepository,
        IQuizAttemptRepository attemptRepository,
        ExplorerExperienceLoader experienceLoader,
        CoinAccountLoader accountLoader,
        ExperienceAwarding experienceAwarding,
        ActivePlanSettlement planSettlement,
        IUnitOfWork unitOfWork)
    {
        _quizRepository = quizRepository;
        _progressRepository = progressRepository;
        _attemptRepository = attemptRepository;
        _experienceLoader = experienceLoader;
        _accountLoader = accountLoader;
        _experienceAwarding = experienceAwarding;
        _planSettlement = planSettlement;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> SubmitAttemptAsync(Guid quizId, Guid touristId, SubmitAttemptDto dto)
    {
        var quiz = await _quizRepository.GetByIdAsync(quizId);
        if (quiz is null)
        {
            throw new NotFoundException($"Quiz {quizId} does not exist.");
        }
        quiz.EnsureCanBeActivatedFrom(new Location(dto.Position.Latitude, dto.Position.Longitude));

        var answers = dto.Answers
            .Select(answer => new SelectedAnswer(answer.QuestionIndex, answer.OptionIndex))
            .ToList();
        var score = quiz.Grade(answers);

        var progress = await _progressRepository.GetAsync(quiz.Id, touristId);
        if (progress is null)
        {
            progress = new ChallengeProgress(quiz.Id, touristId);
            _progressRepository.Add(progress);
        }
        var experience = await _experienceLoader.LoadOrStartAsync(touristId);
        var account = await _accountLoader.LoadOrStartAsync(experience);
        var finishedAt = DateTime.UtcNow;
        var xpAward = _experienceAwarding.Award(progress, experience, account, quiz.Name, score.Xp,
            score.AllCorrect, finishedAt);

        var attempt = new QuizAttempt(quiz.Id, touristId, answers, score, xpAward, finishedAt);
        _attemptRepository.Add(attempt);
        var endedPlanIds = await _planSettlement.SettleAfterSolvingAsync(progress, experience, account);
        await _unitOfWork.SaveChangesAsync();

        await _planSettlement.CancelDeadlinesAsync(endedPlanIds);

        return attempt.Id;
    }
}
