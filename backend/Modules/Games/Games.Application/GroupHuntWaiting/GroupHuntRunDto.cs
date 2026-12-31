namespace Games.Application.GroupHuntWaiting;

public sealed record GroupHuntRunDto(Guid Id, DateTime FormedAt, List<Guid> MemberIds);
