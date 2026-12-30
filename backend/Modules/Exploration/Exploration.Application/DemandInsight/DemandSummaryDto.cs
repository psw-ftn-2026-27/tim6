using Exploration.Domain.Tours;

namespace Exploration.Application.DemandInsight;

public sealed record DemandSummaryDto(
    int SearchCount,
    double? AverageResultCount,
    List<TourDifficulty> MostCommonDifficulties,
    List<string> MostCommonTags,
    List<PriceRangeDto> MostCommonPriceRanges);
