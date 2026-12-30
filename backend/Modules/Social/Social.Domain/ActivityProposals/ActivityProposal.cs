using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Social.Domain.ActivityProposals;

// A proposal is either a tour or an additional location (P2): each constructor sets exactly one of them.
public sealed class ActivityProposal : AggregateRoot
{
    public Guid TripId { get; private set; }
    public Guid ProposerId { get; private set; }
    public Guid? TourId { get; private set; }
    public ProposedLocation? Location { get; private set; }
    private readonly List<ProposalVote> _votes = [];
    public IReadOnlyList<ProposalVote> Votes => _votes;

    private ActivityProposal() { }

    public ActivityProposal(Guid tripId, Guid proposerId, Guid tourId) : base(Guid.NewGuid())
    {
        TripId = tripId;
        ProposerId = proposerId;
        TourId = tourId;
    }

    public ActivityProposal(Guid tripId, Guid proposerId, ProposedLocation location) : base(Guid.NewGuid())
    {
        TripId = tripId;
        ProposerId = proposerId;
        Location = location;
    }

    public void Vote(Guid userId)
    {
        if (_votes.Any(vote => vote.UserId == userId))
        {
            throw new DomainException("A user can vote for a proposal only once.");
        }

        _votes.Add(new ProposalVote(userId));
    }

    public void WithdrawVote(Guid userId)
    {
        if (_votes.RemoveAll(vote => vote.UserId == userId) == 0)
        {
            throw new DomainException("This user has not voted for the proposal.");
        }
    }
}
