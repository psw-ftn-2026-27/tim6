namespace Games.Application.TeamManaging;

public sealed record TeamDto(Guid Id, string Name, DateTime FormedAt, List<TeamMemberDto> Members);
