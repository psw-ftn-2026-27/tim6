namespace Games.Application.TeamManaging;

// A team as the database holds it; the queries add the emails and the follows of the members.
public sealed record TeamWithMemberIdsDto(Guid Id, string Name, DateTime FormedAt, List<Guid> MemberIds);
