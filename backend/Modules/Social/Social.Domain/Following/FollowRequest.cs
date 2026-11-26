using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Social.Domain.Following;

public sealed class FollowRequest : AggregateRoot
{
    public Guid SenderId { get; private set; }
    public Guid RecipientId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private FollowRequest() { }

    public FollowRequest(Guid senderId, Guid recipientId) : base(Guid.NewGuid())
    {
        if (senderId == recipientId)
        {
            throw new DomainException("A user cannot send a follow request to themselves.");
        }

        SenderId = senderId;
        RecipientId = recipientId;
        CreatedAt = DateTime.UtcNow;
    }

    public Follow Accept(Guid actorId)
    {
        EnsureRecipient(actorId);
        return new Follow(SenderId, RecipientId);
    }

    public void EnsureCanBeRejectedBy(Guid actorId)
    {
        EnsureRecipient(actorId);
    }

    public void EnsureCanBeCancelledBy(Guid actorId)
    {
        if (SenderId != actorId)
        {
            throw NotFoundForActor();
        }
    }

    private void EnsureRecipient(Guid actorId)
    {
        if (RecipientId != actorId)
        {
            throw NotFoundForActor();
        }
    }

    private static NotFoundException NotFoundForActor() =>
        new("The follow request does not exist for this user.");
}
