namespace Games.Application.GroupHuntWaiting;

// RunId leads "Go to your group" straight to the run of the group.
public sealed record FormedGroupDto(Guid RunId, DateTime FormedAt, List<GroupMemberDto> Members);
