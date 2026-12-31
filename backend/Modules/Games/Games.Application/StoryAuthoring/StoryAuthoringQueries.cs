using Games.Application.Challenges;
using Games.Application.GroupHunts;
using Games.Application.LocationChallenges;
using Games.Application.Quizzes;
using Games.Application.SocialChallenges;
using Games.Application.Stories;
using Games.Domain.Challenges;
using Games.Domain.Quizzes;
using Games.Domain.Stories;
using Shared.Domain.Exceptions;

namespace Games.Application.StoryAuthoring;

public sealed class StoryAuthoringQueries
{
    private readonly IStoryReadRepository _storyReadRepository;
    private readonly IStoryRepository _storyRepository;
    private readonly IQuizReadRepository _quizReadRepository;
    private readonly ILocationChallengeReadRepository _locationChallengeReadRepository;
    private readonly ISocialChallengeReadRepository _socialChallengeReadRepository;
    private readonly IGroupHuntReadRepository _huntReadRepository;

    public StoryAuthoringQueries(IStoryReadRepository storyReadRepository, IStoryRepository storyRepository,
        IQuizReadRepository quizReadRepository, ILocationChallengeReadRepository locationChallengeReadRepository,
        ISocialChallengeReadRepository socialChallengeReadRepository, IGroupHuntReadRepository huntReadRepository)
    {
        _storyReadRepository = storyReadRepository;
        _storyRepository = storyRepository;
        _quizReadRepository = quizReadRepository;
        _locationChallengeReadRepository = locationChallengeReadRepository;
        _socialChallengeReadRepository = socialChallengeReadRepository;
        _huntReadRepository = huntReadRepository;
    }

    // Unpaged: administrators create the stories, so the list stays small, like the other administrator lists.
    public Task<List<StorySummaryDto>> GetAllAsync()
    {
        return _storyReadRepository.GetAllAsync();
    }

    // Loads the aggregate, because its methods derive what is missing, the schedule and the total price.
    public async Task<StoryDto> GetAsync(Guid storyId)
    {
        var story = await _storyRepository.GetByIdAsync(storyId)
            ?? throw new NotFoundException($"Story {storyId} does not exist.");
        var availableCoins = await CountAvailableCoinsAsync();

        return new StoryDto(
            story.Id,
            story.Name,
            story.Xp,
            story.ReleaseGapInDays,
            story.FinalText,
            story.Status,
            story.FirstPublishedAt,
            story.Episodes.Select(episode => ToEpisodeDto(story, episode)).ToList(),
            story.MissingForPublishing(),
            story.TotalPrice(),
            availableCoins);
    }

    // Every awarded XP brings one coin, so the XP of all published challenges is what an explorer can earn (P8).
    private async Task<int> CountAvailableCoinsAsync()
    {
        return await _quizReadRepository.SumPublishedXpAsync()
            + await _locationChallengeReadRepository.SumPublishedXpAsync()
            + await _socialChallengeReadRepository.SumPublishedXpAsync()
            + await _huntReadRepository.SumPublishedXpAsync();
    }

    private static EpisodeDto ToEpisodeDto(Story story, Episode episode)
    {
        return new EpisodeDto(
            episode.Id,
            episode.Number,
            episode.Content.Title,
            episode.Content.StoryPart,
            ToLocationDto(episode.Content.Location),
            ToQuestionDto(episode.Content.Question),
            episode.Content.Price,
            episode.MissingParts(),
            story.ReleaseDay(episode.Id),
            story.ReleaseMoment(episode.Id));
    }

    private static LocationDto? ToLocationDto(Location? location)
    {
        return location is null ? null : new LocationDto(location.Latitude, location.Longitude);
    }

    private static QuestionDto? ToQuestionDto(Question? question)
    {
        return question is null
            ? null
            : new QuestionDto(
                question.Text,
                question.Options.Select(option => new AnswerOptionDto(option.Text, option.IsCorrect)).ToList());
    }
}
