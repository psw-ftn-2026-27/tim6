namespace Games.Domain.TeamInvitations;

// Why an explorer cannot go on a hunt with their team now (P5, P6).
public enum NotFreeReason
{
    PlayingHunt,
    WaitingInRoom,
    AcceptedAnotherInvitation,
    SolvedHunt
}
