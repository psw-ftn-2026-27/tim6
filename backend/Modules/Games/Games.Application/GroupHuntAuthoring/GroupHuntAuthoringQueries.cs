using Games.Application.GroupHunts;
using Shared.Domain.Exceptions;

namespace Games.Application.GroupHuntAuthoring;

public sealed class GroupHuntAuthoringQueries
{
    private readonly IGroupHuntReadRepository _huntReadRepository;

    public GroupHuntAuthoringQueries(IGroupHuntReadRepository huntReadRepository)
    {
        _huntReadRepository = huntReadRepository;
    }

    // Unpaged: administrators create the hunts, so the list stays small, like the other administrator lists.
    public Task<List<GroupHuntSummaryDto>> GetAllAsync()
    {
        return _huntReadRepository.GetAllAsync();
    }

    public async Task<GroupHuntDto> GetAsync(Guid huntId)
    {
        return await _huntReadRepository.GetAsync(huntId)
            ?? throw new NotFoundException($"Group hunt {huntId} does not exist.");
    }
}
