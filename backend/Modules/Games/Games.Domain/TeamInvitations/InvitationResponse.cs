namespace Games.Domain.TeamInvitations;

// The answer of one invited member, "Going" or "Can't go", and when it was given. It does not change.
public sealed record InvitationResponse
{
    public Guid TouristId { get; private init; }
    public bool IsGoing { get; private init; }
    public DateTime RespondedAt { get; private init; }

    private InvitationResponse() { }

    public InvitationResponse(Guid touristId, bool isGoing, DateTime respondedAt)
    {
        TouristId = touristId;
        IsGoing = isGoing;
        RespondedAt = respondedAt;
    }
}
