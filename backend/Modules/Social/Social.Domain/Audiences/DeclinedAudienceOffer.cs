using Shared.Domain;

namespace Social.Domain.Audiences;

public sealed class DeclinedAudienceOffer : AggregateRoot
{
    public Guid TouristId { get; private set; }
    public Guid AuthorId { get; private set; }
    public DateTime TourCompletedAt { get; private set; }

    private DeclinedAudienceOffer() { }

    public DeclinedAudienceOffer(Guid touristId, Guid authorId, DateTime tourCompletedAt) : base(Guid.NewGuid())
    {
        TouristId = touristId;
        AuthorId = authorId;
        TourCompletedAt = tourCompletedAt;
    }
}
