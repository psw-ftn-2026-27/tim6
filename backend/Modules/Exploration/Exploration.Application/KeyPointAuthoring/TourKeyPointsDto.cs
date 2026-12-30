using Exploration.Application.Tours;
using Exploration.Domain.Tours;

namespace Exploration.Application.KeyPointAuthoring;

public sealed record TourKeyPointsDto(TourStatus Status, List<KeyPointDto> KeyPoints, double LengthInKilometers,
    Guid? QuestionnaireId, LocationDto? DemandZoneCenter);
