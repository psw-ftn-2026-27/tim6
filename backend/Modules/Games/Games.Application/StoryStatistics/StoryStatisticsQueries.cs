using Games.Application.Stories;
using Games.Application.StoryPlays;
using Games.Domain.Stories;
using Games.Domain.StoryPlays;
using Shared.Domain.Exceptions;

namespace Games.Application.StoryStatistics;

public sealed class StoryStatisticsQueries
{
    private readonly IStoryRepository _storyRepository;
    private readonly IStoryPlayRepository _playRepository;
    private readonly StoryStatisticsCalculator _calculator;

    public StoryStatisticsQueries(
        IStoryRepository storyRepository,
        IStoryPlayRepository playRepository,
        StoryStatisticsCalculator calculator)
    {
        _storyRepository = storyRepository;
        _playRepository = playRepository;
        _calculator = calculator;
    }

    // Loads the aggregates, because the results come from the rules of the story and its plays. A story
    // that was never published is reported as missing; a retired or archived one is shown (P6).
    public async Task<StoryStatisticsDto> GetAsync(Guid storyId)
    {
        var story = await _storyRepository.GetByIdAsync(storyId);
        if (story?.FirstPublishedAt is null)
        {
            throw new NotFoundException($"Story {storyId} does not exist.");
        }
        var plays = await _playRepository.GetAllForStoryAsync(storyId);

        var results = _calculator.Calculate(story, plays, DateTime.UtcNow);
        return new StoryStatisticsDto(
            story.Name,
            results.StartedCount,
            results.FinishedCount,
            results.FinishedPercentage,
            results.SpentCoins,
            results.AverageDuration,
            results.Episodes.Select(episode => ToEpisodeDto(story, episode)).ToList());
    }

    private static EpisodeStatisticsDto ToEpisodeDto(Story story, EpisodeResults results)
    {
        return new EpisodeStatisticsDto(
            results.Number,
            story.Episodes.Single(episode => episode.Number == results.Number).Content.Title!,
            results.UnlockedCount,
            results.SolvedCount,
            results.AbandonedCount,
            results.IsHighlighted);
    }
}
