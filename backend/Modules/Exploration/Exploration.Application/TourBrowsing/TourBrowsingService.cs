using Exploration.Application.LocationSearches;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;

namespace Exploration.Application.TourBrowsing;

public sealed class TourBrowsingService
{
    private readonly ILocationSearchRepository _locationSearchRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TourBrowsingService(ILocationSearchRepository locationSearchRepository, IUnitOfWork unitOfWork)
    {
        _locationSearchRepository = locationSearchRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> RecordSearchAsync(RecordLocationSearchDto dto)
    {
        var search = dto.Search;
        var locationSearch = new LocationSearch(
            new Location(search.Latitude, search.Longitude),
            new SearchRadius(search.RadiusKilometers),
            new SearchFilters(search.Difficulties, search.Tags, new PriceRange(search.MinPrice, search.MaxPrice)),
            dto.ResultCount);

        _locationSearchRepository.Add(locationSearch);
        await _unitOfWork.SaveChangesAsync();

        return locationSearch.Id;
    }
}
