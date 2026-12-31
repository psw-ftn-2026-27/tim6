using Games.Application.ChallengeProgresses;
using Games.Application.Challenges;
using Games.Application.CompletedChallenges;
using Games.Application.ExplorerExperiences;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.ChallengeProgresses;

internal sealed class ChallengeProgressReadRepository : IChallengeProgressReadRepository
{
    private readonly GamesDbContext _dbContext;

    public ChallengeProgressReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Each kind of challenge has its own table, so the solved progresses are joined with each
    // table and the three results are combined into one query. A progress whose challenge no
    // longer exists matches no table and drops out. The rows are combined as anonymous objects,
    // because the database cannot combine rows already turned into DTOs.
    public async Task<List<CompletedChallengeDto>> GetCompletedChallengesByUsersAsync(List<Guid> userIds)
    {
        var solvedProgresses = _dbContext.ChallengeProgresses
            .Where(progress => userIds.Contains(progress.TouristId) && progress.SolvedAt != null);

        var solvedQuizzes = solvedProgresses.Join(_dbContext.Quizzes,
            progress => progress.ChallengeId,
            quiz => quiz.Id,
            (progress, quiz) => new
            {
                progress.TouristId, ChallengeId = quiz.Id, quiz.Name, Kind = ChallengeKind.Quiz, progress.EarnedXp, progress.SolvedAt
            });
        var solvedSocialChallenges = solvedProgresses.Join(_dbContext.SocialChallenges,
            progress => progress.ChallengeId,
            challenge => challenge.Id,
            (progress, challenge) => new
            {
                progress.TouristId, ChallengeId = challenge.Id, challenge.Name, Kind = ChallengeKind.SocialChallenge, progress.EarnedXp, progress.SolvedAt
            });
        var solvedLocationChallenges = solvedProgresses.Join(_dbContext.LocationChallenges,
            progress => progress.ChallengeId,
            challenge => challenge.Id,
            (progress, challenge) => new
            {
                progress.TouristId, ChallengeId = challenge.Id, challenge.Name, Kind = ChallengeKind.LocationChallenge, progress.EarnedXp, progress.SolvedAt
            });

        var completedChallenges = await solvedQuizzes
            .Concat(solvedSocialChallenges)
            .Concat(solvedLocationChallenges)
            .OrderByDescending(completed => completed.SolvedAt)
            .ToListAsync();

        return completedChallenges
            .Select(completed => new CompletedChallengeDto(
                completed.TouristId, completed.ChallengeId, completed.Name, completed.Kind, completed.EarnedXp, completed.SolvedAt!.Value))
            .ToList();
    }

    public Task<int> GetTotalEarnedXpAsync(Guid touristId)
    {
        return _dbContext.ChallengeProgresses
            .Where(progress => progress.TouristId == touristId)
            .SumAsync(progress => progress.EarnedXp);
    }

    public Task<RecordedXpAwardDto?> GetLastXpAwardAsync(Guid challengeId, Guid touristId)
    {
        return _dbContext.ChallengeProgresses
            .Where(progress => progress.ChallengeId == challengeId && progress.TouristId == touristId
                && progress.LastXpAward != null)
            .Select(progress => new RecordedXpAwardDto(
                progress.LastXpAward!.Amount, progress.LastXpAward.TotalBefore, progress.LastXpAward.TotalAfter,
                progress.LastXpAward.Coins))
            .FirstOrDefaultAsync();
    }

    public Task<RecordedXpAwardDto?> GetXpAwardOfSolutionAtAsync(Guid challengeId, Guid touristId, DateTime solvedAt)
    {
        return _dbContext.ChallengeProgresses
            .Where(progress => progress.ChallengeId == challengeId && progress.TouristId == touristId
                && progress.SolvedAt == solvedAt && progress.LastXpAward != null)
            .Select(progress => new RecordedXpAwardDto(
                progress.LastXpAward!.Amount, progress.LastXpAward.TotalBefore, progress.LastXpAward.TotalAfter,
                progress.LastXpAward.Coins))
            .FirstOrDefaultAsync();
    }
}
