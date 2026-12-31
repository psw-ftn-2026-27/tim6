namespace Games.Application.TeamInviting;

public sealed record InvitableHuntDto(Guid Id, string Name, int MinGroupSize, int MaxGroupSize);
