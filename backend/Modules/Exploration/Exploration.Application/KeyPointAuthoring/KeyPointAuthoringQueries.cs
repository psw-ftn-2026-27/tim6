using AutoMapper;
using Exploration.Application.Tours;
using Exploration.Domain.LocationSearches;
using Shared.Domain.Exceptions;

namespace Exploration.Application.KeyPointAuthoring;

public sealed class KeyPointAuthoringQueries
{
    private readonly ITourReadRepository _tourReadRepository;
    private readonly IMapper _mapper;

    public KeyPointAuthoringQueries(ITourReadRepository tourReadRepository, IMapper mapper)
    {
        _tourReadRepository = tourReadRepository;
        _mapper = mapper;
    }

    public async Task<TourKeyPointsDto> GetKeyPointsAsync(Guid tourId, Guid authorId)
    {
        var keyPoints = await _tourReadRepository.GetKeyPointsAsync(tourId, authorId);
        if (keyPoints is null)
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }

        var zonePosition = await _tourReadRepository.GetDemandZoneAsync(tourId);
        if (zonePosition is null)
        {
            return keyPoints;
        }

        var zone = new DemandZone(zonePosition.Row, zonePosition.Column);
        return keyPoints with { DemandZoneCenter = _mapper.Map<LocationDto>(zone.Center()) };
    }
}
