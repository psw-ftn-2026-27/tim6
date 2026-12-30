using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

public sealed record DemandSummary
{
    public const int MaxMostCommonValues = 3;

    public int SearchCount { get; }
    public double? AverageResultCount { get; }
    public List<TourDifficulty> MostCommonDifficulties { get; }
    public List<string> MostCommonTags { get; }
    public List<PriceRange> MostCommonPriceRanges { get; }

    public DemandSummary(
        int searchCount,
        double? averageResultCount,
        List<TourDifficulty> mostCommonDifficulties,
        List<string> mostCommonTags,
        List<PriceRange> mostCommonPriceRanges)
    {
        if (mostCommonDifficulties.Count > MaxMostCommonValues
            || mostCommonTags.Count > MaxMostCommonValues
            || mostCommonPriceRanges.Count > MaxMostCommonValues)
        {
            throw new DomainException($"A demand summary shows at most {MaxMostCommonValues} most common values of each filter.");
        }

        SearchCount = searchCount;
        AverageResultCount = averageResultCount;
        MostCommonDifficulties = mostCommonDifficulties;
        MostCommonTags = mostCommonTags;
        MostCommonPriceRanges = mostCommonPriceRanges;
    }
}
