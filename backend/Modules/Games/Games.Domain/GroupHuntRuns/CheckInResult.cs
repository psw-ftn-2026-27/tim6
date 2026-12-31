namespace Games.Domain.GroupHuntRuns;

// What a member's "I'm here" caused: they wait for another member, the active station is found, or
// the last station is found and the hunt is completed.
public enum CheckInResult
{
    Waiting,
    StationFound,
    HuntCompleted
}
