using Games.Application.Challenges;
using Games.Application.ExplorerExperiences;
using Games.Application.SpotSuggestions;
using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
using Games.Domain.SpotSuggestions;
using Shared.Domain.Exceptions;

namespace Games.Application.SpotSuggesting;

public sealed class SpotSuggestingService
{
    private readonly ISpotSuggestionRepository _suggestionRepository;
    private readonly ExplorerExperienceLoader _experienceLoader;
    private readonly SpotSuggester _suggester;
    private readonly IUnitOfWork _unitOfWork;

    public SpotSuggestingService(
        ISpotSuggestionRepository suggestionRepository,
        ExplorerExperienceLoader experienceLoader,
        SpotSuggester suggester,
        IUnitOfWork unitOfWork)
    {
        _suggestionRepository = suggestionRepository;
        _experienceLoader = experienceLoader;
        _suggester = suggester;
        _unitOfWork = unitOfWork;
    }

    // The suggestions are loaded without a filter on their state; SpotSuggester decides which of
    // them are pending and which block the location.
    public async Task<Guid> SuggestAsync(Guid explorerId, SuggestSpotDto suggestion)
    {
        var experience = await _experienceLoader.LoadOrStartAsync(explorerId);
        var location = new Location(suggestion.Location.Latitude, suggestion.Location.Longitude);
        var position = new Location(suggestion.Position.Latitude, suggestion.Position.Longitude);
        var explorer = new SuggestingExplorer(explorerId, ExplorerLevel.FromTotalXp(experience.TotalXp), position);
        var authorSuggestions = await _suggestionRepository.GetByAuthorAsync(explorerId);
        var nearbySuggestions = await _suggestionRepository.GetAroundAsync(location, SpotSuggestion.BlockingDistanceInMeters);
        var content = new SpotContent(suggestion.Name, suggestion.Description, suggestion.Category,
            suggestion.Photos, ToClues(suggestion.Clues));

        var spotSuggestion = _suggester.Suggest(explorer, authorSuggestions, nearbySuggestions, location, content,
            DateTime.UtcNow);
        _suggestionRepository.Add(spotSuggestion);
        await _unitOfWork.SaveChangesAsync();

        return spotSuggestion.Id;
    }

    public async Task EditAsync(Guid explorerId, Guid suggestionId, EditSpotDto edit)
    {
        var suggestion = await _suggestionRepository.GetByIdAsync(suggestionId);
        if (suggestion is null)
        {
            throw new NotFoundException($"Spot suggestion {suggestionId} does not exist.");
        }

        var content = new SpotContent(edit.Name, edit.Description, edit.Category, edit.Photos, ToClues(edit.Clues));
        suggestion.Edit(explorerId, content);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task WithdrawAsync(Guid explorerId, Guid suggestionId)
    {
        var suggestion = await _suggestionRepository.GetByIdAsync(suggestionId);
        if (suggestion is null)
        {
            throw new NotFoundException($"Spot suggestion {suggestionId} does not exist.");
        }

        suggestion.EnsureCanBeWithdrawnBy(explorerId);
        _suggestionRepository.Remove(suggestion);
        await _unitOfWork.SaveChangesAsync();
    }

    private static List<Clue> ToClues(List<ClueDto> clues)
    {
        return clues.Select(clue => new Clue(clue.Text, clue.Photo)).ToList();
    }
}
