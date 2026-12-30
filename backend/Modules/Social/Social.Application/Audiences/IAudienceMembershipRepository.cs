namespace Social.Application.Audiences;

/// <summary>
/// The aggregate is written as <c>Domain.Audiences.AudienceMembership</c> because inside
/// <c>Social.Application</c> its simple name means the use-case group's namespace.
/// </summary>
public interface IAudienceMembershipRepository
{
    Task<List<Domain.Audiences.AudienceMembership>> GetByTouristAsync(Guid touristId);
    Task<List<Domain.Audiences.AudienceMembership>> GetActiveByAuthorAsync(Guid authorId);
    Task<Domain.Audiences.AudienceMembership?> GetActiveAsync(Guid touristId, Guid authorId);
    void Add(Domain.Audiences.AudienceMembership membership);
}
