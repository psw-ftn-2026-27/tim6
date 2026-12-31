namespace Games.Application.TeamManaging;

public sealed record TeamSummaryDto(Guid Id, string Name, int MemberCount, DateTime FormedAt);
