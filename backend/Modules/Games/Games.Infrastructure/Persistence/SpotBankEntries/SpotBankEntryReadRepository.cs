using Games.Application.Challenges;
using Games.Application.SpotBankEntries;
using Games.Application.SpotSuggestionReviewing;
using Games.Domain.Challenges;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.SpotBankEntries;

internal sealed class SpotBankEntryReadRepository : ISpotBankEntryReadRepository
{
    private readonly GamesDbContext _dbContext;

    public SpotBankEntryReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<NearbySpotBankEntryDto>> GetAroundAsync(Location location, double radiusInMeters)
    {
        var box = CoordinateBox.Around(location, radiusInMeters);

        return _dbContext.SpotBankEntries
            .Where(entry =>
                entry.Location.Latitude >= box.MinLatitude
                && entry.Location.Latitude <= box.MaxLatitude
                && entry.Location.Longitude >= box.MinLongitude
                && entry.Location.Longitude <= box.MaxLongitude)
            .Select(entry => new NearbySpotBankEntryDto(
                entry.Id,
                entry.Name,
                new LocationDto(entry.Location.Latitude, entry.Location.Longitude)))
            .ToListAsync();
    }
}
