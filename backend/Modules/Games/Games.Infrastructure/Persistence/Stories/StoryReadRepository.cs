using Games.Application.Stories;
using Games.Application.StoryAuthoring;
using Games.Application.StoryPlaying;
using Games.Domain.Challenges;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.Stories;

internal sealed class StoryReadRepository : IStoryReadRepository
{
    private readonly GamesDbContext _dbContext;

    public StoryReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<StorySummaryDto>> GetAllAsync()
    {
        return _dbContext.Stories
            .AsNoTracking()
            .OrderByDescending(story => story.CreatedAt)
            .ThenBy(story => story.Id)
            .Select(story => new StorySummaryDto(story.Id, story.Name, story.Status, story.Episodes.Count))
            .ToListAsync();
    }

    public Task<List<AvailableStoryDto>> GetAvailableAsync(Guid explorerId)
    {
        var myPlays = _dbContext.StoryPlays.Where(play => play.ExplorerId == explorerId);

        return _dbContext.Stories
            .AsNoTracking()
            .Where(story => story.Status == ChallengeStatus.Published || myPlays.Any(play => play.StoryId == story.Id))
            .OrderByDescending(story => story.FirstPublishedAt)
            .ThenBy(story => story.Id)
            .Select(story => new AvailableStoryDto(
                story.Id,
                story.Name,
                story.Episodes.Count,
                myPlays
                    .Where(play => play.StoryId == story.Id)
                    .SelectMany(play => play.Episodes)
                    .Count(episode => episode.SolvedAt != null),
                myPlays.Any(play => play.StoryId == story.Id && play.FinishedAt != null)
                    ? StoryPlayState.Finished
                    : myPlays.Any(play => play.StoryId == story.Id)
                        ? StoryPlayState.Started
                        : StoryPlayState.NotStarted))
            .ToListAsync();
    }
}
