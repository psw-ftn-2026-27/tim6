using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Social.Domain.Audiences;

public sealed class AudienceMembership : AggregateRoot
{
    public Guid TouristId { get; private set; }
    public Guid AuthorId { get; private set; }
    public Guid OriginTourId { get; private set; }
    public DateTime JoinedAt { get; private set; }
    public DateTime? LeftAt { get; private set; }

    private AudienceMembership() { }

    public AudienceMembership(Guid touristId, Guid authorId, Guid originTourId) : base(Guid.NewGuid())
    {
        TouristId = touristId;
        AuthorId = authorId;
        OriginTourId = originTourId;
        JoinedAt = DateTime.UtcNow;
    }

    public void Leave()
    {
        if (LeftAt is not null)
        {
            throw new DomainException("The tourist has already left this audience.");
        }

        LeftAt = DateTime.UtcNow;
    }
}
