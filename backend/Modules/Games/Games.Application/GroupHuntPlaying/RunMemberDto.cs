namespace Games.Application.GroupHuntPlaying;

// WaitingSecondsLeft is set while the member waits at the active station for another member (P6).
public sealed record RunMemberDto(Guid Id, string Email, int ClueCount, int? WaitingSecondsLeft);
