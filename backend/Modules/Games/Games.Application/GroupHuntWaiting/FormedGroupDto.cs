namespace Games.Application.GroupHuntWaiting;

public sealed record FormedGroupDto(DateTime FormedAt, List<GroupMemberDto> Members);
