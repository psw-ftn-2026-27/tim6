using AutoMapper;
using Exploration.Application.DemandInsight;
using Exploration.Application.QuestionnaireAuthoring;
using Exploration.Application.TourAuthoring;
using Exploration.Application.Tours;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.QuestionnaireAnswers;
using Exploration.Domain.Tours;

namespace Exploration.Application;

public sealed class ExplorationMapperProfile : Profile
{
    public ExplorationMapperProfile()
    {
        CreateMap<Tour, TourDto>();
        CreateMap<TransportTime, TransportTimeDto>();
        CreateMap<RecommendedGroupSize, RecommendedGroupSizeDto>();
        CreateMap<TourPrice, TourPriceDto>();
        CreateMap<Location, LocationDto>();
        CreateMap<DifficultyVote, DifficultyVoteDto>();
        CreateMap<TagVote, TagVoteDto>();
        CreateMap<TransportVote, TransportVoteDto>();
        CreateMap<MostRequestedArea, MostRequestedAreaDto>();
        CreateMap<TourSuggestion, TourSuggestionDto>();
        CreateMap<DemandZone, DemandZoneDto>();
        CreateMap<HighlightedZone, HighlightedZoneDto>();
        CreateMap<PriceRange, PriceRangeDto>();
        CreateMap<DemandSummary, DemandSummaryDto>();
        CreateMap<WeeklyDemand, WeeklyDemandDto>();
        CreateMap<ZoneDemand, ZoneDemandDto>();
        CreateMap<DemandTourSuggestion, DemandTourSuggestionDto>();
        CreateMap<ZoneCoverage, ZoneCoverageDto>();
    }
}
