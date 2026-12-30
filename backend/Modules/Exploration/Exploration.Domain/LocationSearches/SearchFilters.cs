using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

public sealed record SearchFilters
{
    private const int MaxTags = 10;
    private const int MaxTagLength = 50;

    public List<TourDifficulty> Difficulties { get; private init; }
    public List<string> Tags { get; private init; }
    public PriceRange PriceRange { get; private init; }

    private SearchFilters()
    {
        Difficulties = null!;
        Tags = null!;
        PriceRange = null!;
    }

    public SearchFilters(List<TourDifficulty> difficulties, List<string> tags, PriceRange priceRange)
    {
        if (difficulties is null)
        {
            throw new DomainException("Search filters require a list of difficulties, which may be empty.");
        }
        if (tags is null)
        {
            throw new DomainException("Search filters require a list of tags, which may be empty.");
        }
        if (tags.Count > MaxTags)
        {
            throw new DomainException($"A search can have at most {MaxTags} tags.");
        }
        if (tags.Any(tag => tag.Length > MaxTagLength))
        {
            throw new DomainException($"A search tag can have at most {MaxTagLength} characters.");
        }
        if (priceRange is null)
        {
            throw new DomainException("Search filters require a price range, which may have no bounds.");
        }

        Difficulties = difficulties.Distinct().ToList();
        Tags = tags;
        PriceRange = priceRange;
    }
}
