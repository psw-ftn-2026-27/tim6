using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.GroupPurchases;

public sealed class GroupPurchase : AggregateRoot
{
    public Guid OrganizerId { get; private set; }
    public Guid ProductId { get; private set; }
    public DateTime Deadline { get; private set; }
    public bool IsCompleted { get; private set; }

    private readonly List<Participant> _participants = [];
    public IReadOnlyList<Participant> Participants => _participants;

    private GroupPurchase() { }

    public GroupPurchase(Guid organizerId, Guid productId, DateTime deadline, Share organizersShare, DateTime now)
        : base(Guid.NewGuid())
    {
        if (deadline <= now)
        {
            throw new DomainException("Choose a group purchase deadline in the future.");
        }

        OrganizerId = organizerId;
        ProductId = productId;
        Deadline = deadline;

        var organizer = new Participant(organizerId);
        organizer.Contribute(organizersShare);
        _participants.Add(organizer);
    }

    public GroupPurchaseStatus StatusAt(DateTime now)
    {
        if (IsCompleted)
        {
            return GroupPurchaseStatus.Completed;
        }

        return now > Deadline ? GroupPurchaseStatus.Expired : GroupPurchaseStatus.Open;
    }

    public void AddParticipant(Guid addedByUserId, Guid userId, bool isAlreadyPurchased, DateTime now)
    {
        EnsureIsOpen(now);

        if (addedByUserId != OrganizerId)
        {
            throw new DomainException("Only the organizer can add a friend to the group purchase.");
        }

        if (_participants.Any(participant => participant.UserId == userId))
        {
            throw new DomainException("This friend is already in the group purchase.");
        }

        if (isAlreadyPurchased)
        {
            throw new DomainException("A friend who already owns the tour cannot be added to the group purchase.");
        }

        _participants.Add(new Participant(userId));
    }

    public void Contribute(Guid userId, Share share, DateTime now)
    {
        EnsureIsOpen(now);

        var participant = _participants.FirstOrDefault(participant => participant.UserId == userId)
            ?? throw new DomainException("Only a friend added by the organizer can join the group purchase.");

        participant.Contribute(share);
    }

    // An invited friend who has not joined does not count.
    public int GroupSize()
    {
        return _participants.Count(participant => participant.Share is not null);
    }

    public void Complete(int groupPrice, DateTime now)
    {
        EnsureIsOpen(now);

        if (_participants.Sum(participant => participant.Share?.Amount ?? 0) != groupPrice)
        {
            throw new DomainException("The shares must add up to exactly the group price.");
        }

        IsCompleted = true;
    }

    private void EnsureIsOpen(DateTime now)
    {
        var status = StatusAt(now);
        if (status == GroupPurchaseStatus.Completed)
        {
            throw new DomainException("The group purchase is already completed.");
        }

        if (status == GroupPurchaseStatus.Expired)
        {
            throw new DomainException("The group purchase has expired.");
        }
    }
}
