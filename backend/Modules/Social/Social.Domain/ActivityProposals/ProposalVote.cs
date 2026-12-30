namespace Social.Domain.ActivityProposals;

public sealed record ProposalVote
{
    public Guid UserId { get; private init; }

    private ProposalVote() { }

    public ProposalVote(Guid userId)
    {
        UserId = userId;
    }
}
