using Games.Application.CoinAccounts;
using Games.Application.ExplorerExperiences;
using Games.Application.Stories;
using Games.Application.StoryPlays;
using Games.Domain.Challenges;
using Games.Domain.Stories;
using Games.Domain.StoryPlays;
using Shared.Domain.Exceptions;

namespace Games.Application.StoryPlaying;

public sealed class StoryPlayingService
{
    private readonly IStoryRepository _storyRepository;
    private readonly IStoryPlayRepository _playRepository;
    private readonly ExplorerExperienceLoader _experienceLoader;
    private readonly CoinAccountLoader _accountLoader;
    private readonly StoryProgression _progression;
    private readonly IUnitOfWork _unitOfWork;

    public StoryPlayingService(
        IStoryRepository storyRepository,
        IStoryPlayRepository playRepository,
        ExplorerExperienceLoader experienceLoader,
        CoinAccountLoader accountLoader,
        StoryProgression progression,
        IUnitOfWork unitOfWork)
    {
        _storyRepository = storyRepository;
        _playRepository = playRepository;
        _experienceLoader = experienceLoader;
        _accountLoader = accountLoader;
        _progression = progression;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> StartAsync(Guid storyId, Guid explorerId)
    {
        var story = await GetStoryAsync(storyId);
        var existingPlay = await _playRepository.GetAsync(storyId, explorerId);

        var play = _progression.Start(story, existingPlay, explorerId, DateTime.UtcNow);
        _playRepository.Add(play);
        await _unitOfWork.SaveChangesAsync();

        return play.Id;
    }

    // The price and the unlocked episode are saved together, so neither is ever stored alone (P4).
    public async Task UnlockEpisodeAsync(Guid storyId, Guid episodeId, Guid explorerId)
    {
        var story = await GetStoryAsync(storyId);
        var play = await GetPlayAsync(storyId, explorerId);
        var experience = await _experienceLoader.LoadOrStartAsync(explorerId);
        var account = await _accountLoader.LoadOrStartAsync(experience);

        _progression.Unlock(story, play, account, episodeId, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    // The experience is always loaded, so the service does not branch on whether the episode is the
    // last one; StoryProgression decides (P10).
    public async Task SolveEpisodeAsync(Guid storyId, Guid episodeId, Guid explorerId, SolveEpisodeDto dto)
    {
        var story = await GetStoryAsync(storyId);
        var play = await GetPlayAsync(storyId, explorerId);
        var experience = await _experienceLoader.LoadOrStartAsync(explorerId);

        _progression.Solve(story, play, experience, episodeId,
            new Location(dto.Position.Latitude, dto.Position.Longitude), dto.OptionIndex, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Story> GetStoryAsync(Guid storyId)
    {
        return await _storyRepository.GetByIdAsync(storyId)
            ?? throw new NotFoundException($"Story {storyId} does not exist.");
    }

    private async Task<StoryPlay> GetPlayAsync(Guid storyId, Guid explorerId)
    {
        return await _playRepository.GetAsync(storyId, explorerId)
            ?? throw new NotFoundException($"You have not started story {storyId}.");
    }
}
