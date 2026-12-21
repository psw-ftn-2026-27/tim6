using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Social.Domain.DismissedRecommendations;

public sealed class DismissedRecommendation : AggregateRoot
{
    public Guid DismisserId { get; private set; }
    public Guid DismissedUserId { get; private set; }
    public DateTime DismissedAt { get; private set; }

    private DismissedRecommendation() { }

    public DismissedRecommendation(Guid dismisserId, Guid dismissedUserId) : base(Guid.NewGuid())
    {
        if (dismisserId == Guid.Empty || dismissedUserId == Guid.Empty)
        {
            throw new DomainException("Dismissing a recommendation requires both the user and the dismissed person.");
        }
        if (dismisserId == dismissedUserId)
        {
            throw new DomainException("A user cannot dismiss a recommendation of themselves.");
        }

        DismisserId = dismisserId;
        DismissedUserId = dismissedUserId;
        DismissedAt = DateTime.UtcNow;
    }
}
