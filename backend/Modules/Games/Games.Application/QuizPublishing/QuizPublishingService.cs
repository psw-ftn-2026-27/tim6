using Games.Application.GamePlanning;
using Games.Application.Quizzes;
using Games.Domain.Quizzes;
using Shared.Contracts.Jobs;
using Shared.Domain.Exceptions;

namespace Games.Application.QuizPublishing;

public sealed class QuizPublishingService
{
    private readonly IQuizRepository _quizRepository;
    private readonly ActivePlanSettlement _planSettlement;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJobScheduler _jobs;

    public QuizPublishingService(
        IQuizRepository quizRepository,
        ActivePlanSettlement planSettlement,
        IUnitOfWork unitOfWork,
        IJobScheduler jobs)
    {
        _quizRepository = quizRepository;
        _planSettlement = planSettlement;
        _unitOfWork = unitOfWork;
        _jobs = jobs;
    }

    public async Task PublishAsync(Guid quizId)
    {
        var quiz = await GetQuizAsync(quizId);

        quiz.Publish();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RetireAsync(Guid quizId)
    {
        var quiz = await GetQuizAsync(quizId);

        quiz.Retire();
        var endedPlanIds = await _planSettlement.SettleAfterRetiringAsync(quiz.Id);
        await _unitOfWork.SaveChangesAsync();

        foreach (var planId in endedPlanIds)
        {
            await _jobs.CancelAsync(PlanDeadlineJobHandler.Name, planId);
        }
    }

    public async Task ArchiveAsync(Guid quizId)
    {
        var quiz = await GetQuizAsync(quizId);

        quiz.Archive();
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Quiz> GetQuizAsync(Guid quizId)
    {
        var quiz = await _quizRepository.GetByIdAsync(quizId);
        if (quiz is null)
        {
            throw new NotFoundException($"Quiz {quizId} does not exist.");
        }
        return quiz;
    }
}
