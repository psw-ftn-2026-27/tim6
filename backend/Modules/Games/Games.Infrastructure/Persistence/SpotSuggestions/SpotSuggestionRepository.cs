using Games.Application.SpotSuggestions;
using Games.Domain.Challenges;
using Games.Domain.SpotSuggestions;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.SpotSuggestions;

internal sealed class SpotSuggestionRepository : ISpotSuggestionRepository
{
    private readonly GamesDbContext _dbContext;

    public SpotSuggestionRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<SpotSuggestion?> GetByIdAsync(Guid id)
    {
        return _dbContext.SpotSuggestions.FirstOrDefaultAsync(suggestion => suggestion.Id == id);
    }

    public Task<List<SpotSuggestion>> GetByAuthorAsync(Guid authorId)
    {
        return _dbContext.SpotSuggestions
            .Where(suggestion => suggestion.AuthorId == authorId)
            .ToListAsync();
    }

    // The domain computes the exact distance, so the box only has to cover the circle.
    public Task<List<SpotSuggestion>> GetAroundAsync(Location location, double radiusInMeters)
    {
        var box = CoordinateBox.Around(location, radiusInMeters);

        return _dbContext.SpotSuggestions
            .Where(suggestion =>
                suggestion.Location.Latitude >= box.MinLatitude
                && suggestion.Location.Latitude <= box.MaxLatitude
                && suggestion.Location.Longitude >= box.MinLongitude
                && suggestion.Location.Longitude <= box.MaxLongitude)
            .ToListAsync();
    }

    public void Add(SpotSuggestion suggestion)
    {
        _dbContext.SpotSuggestions.Add(suggestion);
    }

    public void Remove(SpotSuggestion suggestion)
    {
        _dbContext.SpotSuggestions.Remove(suggestion);
    }
}
