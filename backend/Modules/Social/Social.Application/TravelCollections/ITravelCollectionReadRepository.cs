using Social.Application.TravelCollectionAuthoring;

namespace Social.Application.TravelCollections;

public interface ITravelCollectionReadRepository
{
    Task<List<TravelCollectionGroupDto>> GetGroupsByAuthorAsync(Guid authorId);}
