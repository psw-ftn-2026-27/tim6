namespace Games.Application.GroupHuntWaiting;

// The job runs for the hunt whose waiting room it belongs to, so its entity is the hunt.
public static class WaitingRoomJobs
{
    public const string Deadline = "games.waiting-room-deadline";
}
