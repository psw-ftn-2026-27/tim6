using Games.Application.Challenges;
using Games.Application.SpotSuggesting;
using Games.Application.SpotSuggestionReviewing;
using Games.Application.SpotSuggestions;
using Games.Domain.SpotSuggestions;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Games.Infrastructure.Persistence.SpotSuggestions;

internal sealed class SpotSuggestionReadRepository : ISpotSuggestionReadRepository
{
    private const double EarthRadiusInMeters = 6_371_000;
    private const double RadiansPerDegree = Math.PI / 180;

    private readonly GamesDbContext _dbContext;

    public SpotSuggestionReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // The newest suggestion first, so a suggestion just sent is at the top of the list.
    public Task<List<SpotSuggestionDto>> GetByAuthorAsync(Guid authorId)
    {
        return _dbContext.SpotSuggestions
            .Where(suggestion => suggestion.AuthorId == authorId)
            .OrderByDescending(suggestion => suggestion.SubmittedAt)
            .ThenBy(suggestion => suggestion.Id)
            .Select(suggestion => new SpotSuggestionDto(
                suggestion.Id,
                suggestion.Name,
                suggestion.Description,
                suggestion.Category,
                suggestion.Photos.ToList(),
                suggestion.Clues.Select(clue => new ClueDto(clue.Text, clue.Photo)).ToList(),
                suggestion.SubmittedAt,
                suggestion.Status,
                suggestion.RejectionReason))
            .ToListAsync();
    }

    // The filters and the circle apply before the page is cut, so the total counts only the matches.
    public async Task<PageResult<SpotSuggestionSummaryDto>> SearchAsync(SpotSuggestionSearchDto search)
    {
        var matching = FilterByStatusAndPeriod(FilterByContent(_dbContext.SpotSuggestions, search), search);
        var ordered = search.Latitude is null || search.Longitude is null
            ? Newest(matching)
            : AroundPoint(matching, search);

        var totalCount = await ordered.CountAsync();
        var items = await ordered
            .Skip((search.Page - 1) * search.PageSize)
            .Take(search.PageSize)
            .Select(suggestion => new SpotSuggestionSummaryDto(
                suggestion.Id,
                suggestion.Name,
                suggestion.Category,
                suggestion.SubmittedAt,
                suggestion.Status,
                new LocationDto(suggestion.Location.Latitude, suggestion.Location.Longitude)))
            .ToListAsync();

        return new PageResult<SpotSuggestionSummaryDto>(items, totalCount);
    }

    public Task<SpotSuggestionDetailDto?> GetDetailAsync(Guid id)
    {
        return _dbContext.SpotSuggestions
            .Where(suggestion => suggestion.Id == id)
            .Select(suggestion => new SpotSuggestionDetailDto(
                suggestion.Id,
                suggestion.Name,
                suggestion.Description,
                suggestion.Category,
                new LocationDto(suggestion.Location.Latitude, suggestion.Location.Longitude),
                suggestion.Photos.ToList(),
                suggestion.Clues.Select(clue => new ClueDto(clue.Text, clue.Photo)).ToList(),
                suggestion.SubmittedAt,
                suggestion.Status,
                suggestion.RejectionReason,
                0,
                new List<NearbySpotBankEntryDto>(),
                new List<NearbyChallengeDto>()))
            .FirstOrDefaultAsync();
    }

    // The text is searched in the name and the description (P6).
    private static IQueryable<SpotSuggestion> FilterByContent(IQueryable<SpotSuggestion> suggestions,
        SpotSuggestionSearchDto search)
    {
        if (!string.IsNullOrWhiteSpace(search.SearchTerm))
        {
            var term = search.SearchTerm.Trim().ToLower();
            suggestions = suggestions.Where(suggestion =>
                suggestion.Name.ToLower().Contains(term) || suggestion.Description.ToLower().Contains(term));
        }
        if (search.Category is not null)
        {
            suggestions = suggestions.Where(suggestion => suggestion.Category == search.Category);
        }
        return suggestions;
    }

    // The state, and the period of submission, which includes both of its ends (P6).
    private static IQueryable<SpotSuggestion> FilterByStatusAndPeriod(IQueryable<SpotSuggestion> suggestions,
        SpotSuggestionSearchDto search)
    {
        if (search.Status is not null)
        {
            suggestions = suggestions.Where(suggestion => suggestion.Status == search.Status);
        }
        if (search.SubmittedFrom is not null)
        {
            suggestions = suggestions.Where(suggestion => suggestion.SubmittedAt >= search.SubmittedFrom);
        }
        if (search.SubmittedTo is not null)
        {
            suggestions = suggestions.Where(suggestion => suggestion.SubmittedAt <= search.SubmittedTo);
        }
        return suggestions;
    }

    private static IQueryable<SpotSuggestion> Newest(IQueryable<SpotSuggestion> suggestions)
    {
        return suggestions
            .OrderByDescending(suggestion => suggestion.SubmittedAt)
            .ThenBy(suggestion => suggestion.Id);
    }

    // The haversine distance, the same formula as Location.DistanceTo, computed in the database so
    // the circle and the order apply before the page is cut (P6, P7). Without a radius the point
    // only orders the list.
    private static IQueryable<SpotSuggestion> AroundPoint(IQueryable<SpotSuggestion> suggestions,
        SpotSuggestionSearchDto search)
    {
        var latitude = search.Latitude!.Value * RadiansPerDegree;
        var longitude = search.Longitude!.Value * RadiansPerDegree;
        var cosLatitude = Math.Cos(latitude);
        var measured = suggestions.Select(suggestion => new
        {
            Suggestion = suggestion,
            Distance = 2 * EarthRadiusInMeters * Math.Asin(Math.Sqrt(
                Math.Pow(Math.Sin((suggestion.Location.Latitude * RadiansPerDegree - latitude) / 2), 2)
                + cosLatitude * Math.Cos(suggestion.Location.Latitude * RadiansPerDegree)
                * Math.Pow(Math.Sin((suggestion.Location.Longitude * RadiansPerDegree - longitude) / 2), 2)))
        });
        if (search.RadiusInMeters is not null)
        {
            measured = measured.Where(candidate => candidate.Distance <= search.RadiusInMeters);
        }

        var ordered = search.Sort == SpotSuggestionSort.Distance
            ? measured.OrderBy(candidate => candidate.Distance)
            : measured.OrderByDescending(candidate => candidate.Suggestion.SubmittedAt);
        return ordered.ThenBy(candidate => candidate.Suggestion.Id).Select(candidate => candidate.Suggestion);
    }
}
