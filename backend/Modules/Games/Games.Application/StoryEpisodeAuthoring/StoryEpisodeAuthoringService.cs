using Games.Application.Quizzes;
using Games.Application.Stories;
using Games.Domain.Challenges;
using Games.Domain.Quizzes;
using Games.Domain.Stories;
using Shared.Domain.Exceptions;

namespace Games.Application.StoryEpisodeAuthoring;

// An episode has no repository of its own: every command loads its story and changes the episode through it.
public sealed class StoryEpisodeAuthoringService
{
    private readonly IStoryRepository _storyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StoryEpisodeAuthoringService(IStoryRepository storyRepository, IUnitOfWork unitOfWork)
    {
        _storyRepository = storyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> AddEpisodeAsync(Guid storyId, EpisodeContentDto dto)
    {
        var story = await GetStoryAsync(storyId);

        var episodeId = story.AddEpisode(ToContent(dto));
        await _unitOfWork.SaveChangesAsync();

        return episodeId;
    }

    public async Task EditEpisodeAsync(Guid storyId, Guid episodeId, EpisodeContentDto dto)
    {
        var story = await GetStoryAsync(storyId);

        story.EditEpisode(episodeId, ToContent(dto));
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveEpisodeAsync(Guid storyId, Guid episodeId)
    {
        var story = await GetStoryAsync(storyId);

        story.RemoveEpisode(episodeId);
        await _unitOfWork.SaveChangesAsync();
    }

    // The direction only picks the domain method; whether the episode can move is the story's decision.
    public async Task MoveEpisodeAsync(Guid storyId, Guid episodeId, MoveEpisodeDto dto)
    {
        var story = await GetStoryAsync(storyId);

        if (dto.Direction == EpisodeMoveDirection.Up)
        {
            story.MoveEpisodeUp(episodeId);
        }
        else
        {
            story.MoveEpisodeDown(episodeId);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Story> GetStoryAsync(Guid storyId)
    {
        return await _storyRepository.GetByIdAsync(storyId)
            ?? throw new NotFoundException($"Story {storyId} does not exist.");
    }

    private static EpisodeContent ToContent(EpisodeContentDto dto)
    {
        return new EpisodeContent(
            dto.Title,
            dto.StoryPart,
            dto.Location is null ? null : new Location(dto.Location.Latitude, dto.Location.Longitude),
            dto.Question is null ? null : ToQuestion(dto.Question),
            dto.Price);
    }

    private static Question ToQuestion(QuestionDto question)
    {
        return new Question(
            question.Text,
            question.Options.Select(option => new AnswerOption(option.Text, option.IsCorrect)).ToList());
    }
}
