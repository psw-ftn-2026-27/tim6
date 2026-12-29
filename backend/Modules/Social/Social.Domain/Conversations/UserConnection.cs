namespace Social.Domain.Conversations;

/// <summary>
/// The facts about how two users are connected. Whether one may message the other is derived
/// only here.
/// </summary>
public sealed record UserConnection(
    bool SenderFollowsRecipient,
    bool RecipientFollowsSender,
    bool SharesClub,
    bool IsInAudience)
{
    public bool CanMessage => (SenderFollowsRecipient && RecipientFollowsSender) || SharesClub || IsInAudience;
}
