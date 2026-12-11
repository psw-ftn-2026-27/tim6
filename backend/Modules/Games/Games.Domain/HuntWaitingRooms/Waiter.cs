using Shared.Domain;

namespace Games.Domain.HuntWaitingRooms;

// An explorer in the waiting room of a group hunt, recognized by the tourist. It changes only through
// its room.
public sealed class Waiter : Entity
{
    // A waiter whose last signal is this old is treated as if they had left the room (P4).
    private static readonly TimeSpan SignalTimeout = TimeSpan.FromMinutes(2);

    public Guid TouristId { get; private set; }
    // Decides the order in which waiters enter a group (P7).
    public DateTime JoinedAt { get; private set; }
    public DateTime LastSignalAt { get; private set; }

    private Waiter() { }

    internal Waiter(Guid touristId, DateTime joinedAt)
        : base(Guid.NewGuid())
    {
        TouristId = touristId;
        JoinedAt = joinedAt;
        LastSignalAt = joinedAt;
    }

    internal void RecordSignal(DateTime signalledAt)
    {
        LastSignalAt = signalledAt;
    }

    // The only place that decides whether a waiter is counted, so the rules that count waiters
    // cannot drift apart (P2, P4, P5, P6, P9).
    public bool IsCounted(DateTime now)
    {
        return now - LastSignalAt < SignalTimeout;
    }
}
