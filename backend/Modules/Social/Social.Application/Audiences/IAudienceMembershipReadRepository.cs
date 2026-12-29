using Social.Application.AudienceMembership;

namespace Social.Application.Audiences;

public interface IAudienceMembershipReadRepository
{
    Task<List<MyAudienceDto>> GetActiveByTouristAsync(Guid touristId);
}
