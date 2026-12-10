using Games.Application.ChallengeMap;
using Games.Application.Challenges;
using Games.Application.QuizAuthoring;
using Games.Application.QuizSolving;
using Games.Application.Quizzes;
using Games.Application.SpotSuggestionReviewing;
using Games.Domain.Challenges;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.Quizzes;

internal sealed class QuizReadRepository : IQuizReadRepository
{
    private readonly GamesDbContext _dbContext;

    public QuizReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<QuizDto>> GetAllAsync()
    {
        // Nested JSON collections lose their order when projected in a query over many rows,
        // so the questions are read as stored and mapped to DTOs after the query.
        var quizzes = await _dbContext.Quizzes
            .AsNoTracking()
            .OrderByDescending(quiz => quiz.CreatedAt)
            .ThenBy(quiz => quiz.Id)
            .Select(quiz => new { quiz.Id, quiz.Name, quiz.Instructions, quiz.Xp, quiz.Status, quiz.Questions, quiz.Location })
            .ToListAsync();

        return quizzes
            .Select(quiz => new QuizDto(
                quiz.Id,
                quiz.Name,
                quiz.Instructions,
                quiz.Xp,
                quiz.Status,
                quiz.Questions
                    .Select(question => new QuestionDto(
                        question.Text,
                        question.Options
                            .Select(option => new AnswerOptionDto(option.Text, option.IsCorrect))
                            .ToList()))
                    .ToList(),
                quiz.Location is null ? null : new LocationDto(quiz.Location.Latitude, quiz.Location.Longitude)))
            .ToList();
    }

    public Task<List<QuizOnMapDto>> GetPublishedForMapAsync(Guid touristId)
    {
        return _dbContext.Quizzes
            .Where(quiz => quiz.Status == ChallengeStatus.Published)
            .Select(quiz => new QuizOnMapDto(
                quiz.Id,
                quiz.Name,
                quiz.Xp,
                new LocationDto(quiz.Location!.Latitude, quiz.Location.Longitude),
                _dbContext.ChallengeProgresses.Any(progress =>
                    progress.ChallengeId == quiz.Id && progress.TouristId == touristId && progress.SolvedAt != null)))
            .ToListAsync();
    }

    // Only a published quiz can be tried again, so a retired, archived or deleted one drops out (P14).
    // A progress exists from the first submission, so a quiz on which the tourist earned nothing is here too.
    public Task<List<PartiallySolvedQuizDto>> GetPartiallySolvedAsync(Guid touristId)
    {
        return _dbContext.ChallengeProgresses
            .Where(progress => progress.TouristId == touristId && progress.SolvedAt == null)
            .Join(_dbContext.Quizzes.Where(quiz => quiz.Status == ChallengeStatus.Published),
                progress => progress.ChallengeId,
                quiz => quiz.Id,
                (progress, quiz) => new { quiz.Id, quiz.Name, progress.EarnedXp, quiz.Xp })
            .OrderBy(quiz => quiz.Name)
            .ThenBy(quiz => quiz.Id)
            .Select(quiz => new PartiallySolvedQuizDto(quiz.Id, quiz.Name, quiz.EarnedXp, quiz.Xp))
            .ToListAsync();
    }

    // Drafts included, so the administrator sees what is planned around a suggested spot.
    public Task<List<NearbyChallengeDto>> GetAroundAsync(Location location, double radiusInMeters)
    {
        var box = CoordinateBox.Around(location, radiusInMeters);

        return _dbContext.Quizzes
            .Where(challenge => challenge.Status != ChallengeStatus.Archived
                && challenge.Location != null
                && challenge.Location.Latitude >= box.MinLatitude
                && challenge.Location.Latitude <= box.MaxLatitude
                && challenge.Location.Longitude >= box.MinLongitude
                && challenge.Location.Longitude <= box.MaxLongitude)
            .Select(challenge => new NearbyChallengeDto(
                challenge.Id,
                ChallengeKind.Quiz,
                challenge.Name,
                challenge.Status,
                new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude)))
            .ToListAsync();
    }
}
