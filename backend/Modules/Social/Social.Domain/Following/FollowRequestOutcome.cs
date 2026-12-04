namespace Social.Domain.Following;

/// <summary>
/// The result of sending a follow request: exactly one of the two is set. A new pending
/// <see cref="Request"/>, or a <see cref="Follow"/> when the recipient already follows the sender.
/// </summary>
public sealed record FollowRequestOutcome(FollowRequest? Request, Follow? Follow);
