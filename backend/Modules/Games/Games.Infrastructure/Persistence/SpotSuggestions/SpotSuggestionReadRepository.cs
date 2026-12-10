using Games.Application.SpotSuggesting;
using Games.Application.SpotSuggestions;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.SpotSuggestions;

internal sealed class SpotSuggestionReadRepository : ISpotSuggestionReadRepository
{
    private readonly GamesDbContext _dbContext;

    public SpotSuggestionReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // The newest suggestion first, so a suggestion just sent is at the top of the list.
    public Task<List<SpotSuggestionDto>> GetByAuthorAsync(Guid authorId)
    {
        return _dbContext.SpotSuggestions
            .Where(suggestion => suggestion.AuthorId == authorId)
            .OrderByDescending(suggestion => suggestion.SubmittedAt)
            .ThenBy(suggestion => suggestion.Id)
            .Select(suggestion => new SpotSuggestionDto(
                suggestion.Id,
                suggestion.Name,
                suggestion.Description,
                suggestion.Category,
                suggestion.Photos.ToList(),
                suggestion.Clues.Select(clue => new ClueDto(clue.Text, clue.Photo)).ToList(),
                suggestion.SubmittedAt,
                suggestion.Status,
                suggestion.RejectionReason))
            .ToListAsync();
    }
}
