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
        if (Period.EndDate < today)
        {
            throw new DomainException("A trip that has ended cannot be changed.");
        }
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

    private void EnsureOwner(Guid userId)
    {
        if (userId != OwnerId)
        {
            throw new DomainException("Only the creator of the trip can change or delete it.");
        }
    }

    // A trip without a name is shown by its destination and period (P2), so a blank name is no name.
    private static string? NormalizeName(string? name)
    {
        return string.IsNullOrWhiteSpace(name) ? null : name;
    }
}
