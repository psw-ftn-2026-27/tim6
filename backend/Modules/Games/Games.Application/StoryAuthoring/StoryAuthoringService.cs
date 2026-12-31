using Games.Application.Stories;
using Games.Application.StoryPlays;
using Games.Domain.Stories;
using Shared.Domain.Exceptions;

namespace Games.Application.StoryAuthoring;

public sealed class StoryAuthoringService
{
    private readonly IStoryRepository _storyRepository;
    private readonly IStoryPlayRepository _playRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StoryAuthoringService(IStoryRepository storyRepository, IStoryPlayRepository playRepository,
        IUnitOfWork unitOfWork)
    {
        _storyRepository = storyRepository;
        _playRepository = playRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> CreateAsync(StoryDetailsDto dto)
    {
        var story = new Story(dto.Name, dto.Xp, dto.ReleaseGapInDays, dto.FinalText);

        _storyRepository.Add(story);
        await _unitOfWork.SaveChangesAsync();

        return story.Id;
    }

    public async Task EditDetailsAsync(Guid storyId, StoryDetailsDto dto)
    {
        var story = await GetStoryAsync(storyId);

        story.EditDetails(dto.Name, dto.Xp, dto.ReleaseGapInDays, dto.FinalText);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid storyId)
    {
        var story = await GetStoryAsync(storyId);

        story.Delete(await _playRepository.ExistsForStoryAsync(storyId));
        _storyRepository.Remove(story);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Story> GetStoryAsync(Guid storyId)
    {
        return await _storyRepository.GetByIdAsync(storyId)
            ?? throw new NotFoundException($"Story {storyId} does not exist.");
    }
}
