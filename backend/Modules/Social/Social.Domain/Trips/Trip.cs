using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Social.Domain.Trips;

public sealed class Trip : AggregateRoot
{
    public Guid OwnerId { get; private set; }
    public string? Name { get; private set; }
    public Destination Destination { get; private set; }
    public TripPeriod Period { get; private set; }
    private readonly List<TripMember> _members = [];
    public IReadOnlyList<TripMember> Members => _members;
    private readonly List<TripInvitation> _invitations = [];
    public IReadOnlyList<TripInvitation> Invitations => _invitations;

    private Trip()
    {
        Destination = null!;
        Period = null!;
    }

    public Trip(Guid ownerId, string? name, Destination destination, TripPeriod period, DateOnly today)
        : base(Guid.NewGuid())
    {
        if (period.StartDate < today)
        {
            throw new DomainException("A trip cannot start in the past.");
        }

        OwnerId = ownerId;
        Name = NormalizeName(name);
        Destination = destination;
        Period = period;
        _members.Add(new TripMember(ownerId));
    }

    // The destination is not a parameter, so it cannot change after creation (P6).
    // Once a trip has started, its start stays as it is (P11); before that, a new start cannot be in the past (P9).
    // The end can still move, but not into the past (P10).
    public void Update(Guid userId, string? name, TripPeriod period, DateOnly today)
    {
        EnsureOwner(userId);
        EnsureNotEnded(today);
        if (period.StartDate != Period.StartDate)
        {
            if (Period.StartDate <= today)
            {
                throw new DomainException("The start of a trip that has started cannot be changed.");
            }
            if (period.StartDate < today)
            {
                throw new DomainException("A trip cannot be moved to start in the past.");
            }
        }
        if (period.EndDate < today)
        {
            throw new DomainException("A trip cannot be moved to end in the past.");
        }

        Name = NormalizeName(name);
        Period = period;
    }

    public void Delete(Guid userId)
    {
        EnsureOwner(userId);
    }

    public void Invite(Guid userId, Guid inviteeId, DateTime now)
    {
        EnsureOwner(userId);
        EnsureNotEnded(DateOnly.FromDateTime(now));
        if (_members.Any(member => member.UserId == inviteeId))
        {
            throw new DomainException("A member of the trip cannot be invited.");
        }
        if (_invitations.Any(invitation => invitation.UserId == inviteeId))
        {
            throw new DomainException("An invitation to this trip is already pending for this user.");
        }

        _invitations.Add(new TripInvitation(inviteeId, now));
    }

    public void AcceptInvitation(Guid userId, DateOnly today)
    {
        EnsureNotEnded(today);
        RemovePendingInvitation(userId);
        _members.Add(new TripMember(userId));
    }

    // Nothing remains of a declined invitation, so the user can be invited again (P5).
    public void DeclineInvitation(Guid userId)
    {
        RemovePendingInvitation(userId);
    }

    public void Leave(Guid userId)
    {
        if (userId == OwnerId)
        {
            throw new DomainException("The creator cannot leave their own trip.");
        }
        if (_members.RemoveAll(member => member.UserId == userId) == 0)
        {
            throw new DomainException("This user is not a member of the trip.");
        }
    }

    // Proposing activities and voting for them does not change the trip, but only its members can do it,
    // and only until the trip ends.
    public void EnsureCanPlan(Guid userId, DateOnly today)
    {
        if (_members.All(member => member.UserId != userId))
        {
            throw new DomainException("Only a member of the trip can plan its activities.");
        }
        EnsureNotEnded(today);
    }

    private void RemovePendingInvitation(Guid userId)
    {
        if (_invitations.RemoveAll(invitation => invitation.UserId == userId) == 0)
        {
            throw new DomainException("There is no pending invitation to this trip for this user.");
        }
    }

    private void EnsureOwner(Guid userId)
    {
        if (userId != OwnerId)
        {
            throw new DomainException("Only the creator of the trip can change it, delete it, or invite to it.");
        }
    }

    // The end date still belongs to the trip.
    private void EnsureNotEnded(DateOnly today)
    {
        if (Period.EndDate < today)
        {
            throw new DomainException("This is not possible for a trip that has ended.");
        }
    }

    // A trip without a name is shown by its destination and period (P2), so a blank name is no name.
    private static string? NormalizeName(string? name)
    {
        return string.IsNullOrWhiteSpace(name) ? null : name;
    }
}
