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
        var authorSuggestions = await _suggestionRepository.GetByAuthorAsync(explorerId);
        var nearbySuggestions = await _suggestionRepository.GetAroundAsync(location, SpotSuggestion.BlockingDistanceInMeters);
        var clues = suggestion.Clues.Select(clue => new Clue(clue.Text, clue.Photo)).ToList();

        var spotSuggestion = _suggester.Suggest(ExplorerLevel.FromTotalXp(experience.TotalXp), position,
            authorSuggestions, nearbySuggestions, explorerId, suggestion.Name, suggestion.Description,
            suggestion.Category, location, suggestion.Photos, clues);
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

        var clues = edit.Clues.Select(clue => new Clue(clue.Text, clue.Photo)).ToList();
        suggestion.Edit(explorerId, edit.Name, edit.Description, edit.Category, edit.Photos, clues);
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
}
