using Games.Application.Challenges;
using Games.Application.ExplorerExperiences;
using Games.Application.Quizzes;
using Games.Application.Stories;
using Games.Application.StoryPlays;
using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
using Games.Domain.Quizzes;
using Games.Domain.Stories;
using Games.Domain.StoryPlays;
using Shared.Domain.Exceptions;

namespace Games.Application.StoryPlaying;

public sealed class StoryPlayingQueries
{
    private readonly IStoryReadRepository _storyReadRepository;
    private readonly IStoryRepository _storyRepository;
    private readonly IStoryPlayRepository _playRepository;
    private readonly StoryProgression _progression;

    public StoryPlayingQueries(
        IStoryReadRepository storyReadRepository,
        IStoryRepository storyRepository,
        IStoryPlayRepository playRepository,
        StoryProgression progression)
    {
        _storyReadRepository = storyReadRepository;
        _storyRepository = storyRepository;
        _playRepository = playRepository;
        _progression = progression;
    }

    // Unpaged: administrators create the stories, so the list stays small, like the administrator's own list.
    public Task<List<AvailableStoryDto>> GetAvailableAsync(Guid explorerId)
    {
        return _storyReadRepository.GetAvailableAsync(explorerId);
    }

    // Loads the aggregates, because the release moments and the distance come from the domain. The
    // position is known only when both coordinates are given. A story that is not published is reported
    // as missing to an explorer who has not started it (P11).
    public async Task<StoryForPlayingDto> GetAsync(Guid storyId, Guid explorerId, double? latitude, double? longitude)
    {
        var position = latitude is null || longitude is null ? null : new Location(latitude.Value, longitude.Value);
        var story = await _storyRepository.GetByIdAsync(storyId);
        var play = await _playRepository.GetAsync(storyId, explorerId);
        if (story is null || (play is null && story.Status != ChallengeStatus.Published))
        {
            throw new NotFoundException($"Story {storyId} does not exist.");
        }

        var state = ToState(play);
        return new StoryForPlayingDto(
            story.Id,
            story.Name,
            state,
            story.Episodes.Select(episode => ToEpisodeDto(story, episode, play, position)).ToList(),
            state == StoryPlayState.Finished ? story.FinalText : null,
            ToAwardDto(play?.XpAward));
    }

    // Each state adds only what the explorer may see in it, so a locked episode keeps its content (P8).
    private EpisodeForPlayingDto ToEpisodeDto(Story story, Episode episode, StoryPlay? play, Location? position)
    {
        var content = episode.Content;
        // A story that an explorer sees was published, so every episode has a title and a release moment.
        var locked = new EpisodeForPlayingDto(episode.Id, episode.Number, content.Title!, content.Price,
            story.ReleaseMoment(episode.Id)!.Value, EpisodePlayState.Locked, null, null, null, null);

        var episodePlay = play?.Episodes.SingleOrDefault(unlocked => unlocked.EpisodeId == episode.Id);
        if (episodePlay is null)
        {
            return locked;
        }

        var opened = locked with
        {
            State = EpisodePlayState.Unlocked,
            StoryPart = content.StoryPart,
            Location = new LocationDto(content.Location!.Latitude, content.Location.Longitude)
        };
        if (episodePlay.SolvedAt is not null)
        {
            return opened with { State = EpisodePlayState.Solved };
        }
        if (position is null)
        {
            return opened;
        }

        var metersToGo = _progression.MetersToGo(episode, position);
        return opened with
        {
            MetersToGo = metersToGo,
            Question = metersToGo > 0 ? null : ToQuestionDto(content.Question!)
        };
    }

    private static StoryPlayState ToState(StoryPlay? play)
    {
        if (play is null)
        {
            return StoryPlayState.NotStarted;
        }
        return play.FinishedAt is null ? StoryPlayState.Started : StoryPlayState.Finished;
    }

    // The correct option is never sent (P9).
    private static QuestionForSolvingDto ToQuestionDto(Question question)
    {
        return new QuestionForSolvingDto(question.Text, question.Options.Select(option => option.Text).ToList());
    }

    private static XpAwardDto? ToAwardDto(XpAward? award)
    {
        return award is null
            ? null
            : XpAwardDto.From(award.Amount, award.TotalBefore, award.TotalAfter, award.Coins);
    }
}
