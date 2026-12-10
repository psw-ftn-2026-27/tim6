using Games.Application.SpotSuggestions;
using Games.Domain.Challenges;
using Games.Domain.SpotSuggestions;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.SpotSuggestions;

internal sealed class SpotSuggestionRepository : ISpotSuggestionRepository
{
    private const double MetersPerDegreeOfLatitude = Math.PI * 6_371_000 / 180;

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

    // A box of latitudes and longitudes twice as wide as the circle, so the exact distance the
    // domain computes never misses a suggestion the box left out. A degree of longitude shrinks
    // towards the poles, so its half-width grows there.
    public Task<List<SpotSuggestion>> GetAroundAsync(Location location, double radiusInMeters)
    {
        var latitudeDelta = 2 * radiusInMeters / MetersPerDegreeOfLatitude;
        var longitudeDelta = latitudeDelta / Math.Max(Math.Cos(location.Latitude * Math.PI / 180), 0.01);

        return _dbContext.SpotSuggestions
            .Where(suggestion =>
                suggestion.Location.Latitude >= location.Latitude - latitudeDelta
                && suggestion.Location.Latitude <= location.Latitude + latitudeDelta
                && suggestion.Location.Longitude >= location.Longitude - longitudeDelta
                && suggestion.Location.Longitude <= location.Longitude + longitudeDelta)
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
