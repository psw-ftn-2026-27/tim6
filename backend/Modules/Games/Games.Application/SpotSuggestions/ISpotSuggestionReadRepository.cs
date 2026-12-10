using Games.Application.SpotSuggesting;
using Games.Application.SpotSuggestionReviewing;
using Shared.Domain;

namespace Games.Application.SpotSuggestions;

public interface ISpotSuggestionReadRepository
{
    Task<List<SpotSuggestionDto>> GetByAuthorAsync(Guid authorId);
    Task<PageResult<SpotSuggestionSummaryDto>> SearchAsync(SpotSuggestionSearchDto search);
    // Without the surroundings, which come from the other aggregates.
    Task<SpotSuggestionDetailDto?> GetDetailAsync(Guid id);
}
