namespace Games.Application.GroupHuntWaiting;

public sealed record GroupHuntRunDto(DateTime FormedAt, List<Guid> MemberIds);
