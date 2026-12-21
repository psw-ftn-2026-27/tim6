using Social.Domain.Following;

namespace Social.Application.Following;

public sealed record FollowableUserDto(Guid UserId, string? Email, FollowStatus Status);
