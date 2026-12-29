using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.ActivityProposals;
using Xunit;

namespace Social.Tests.Unit.ActivityProposals;

public class ActivityProposalTests
{
    private static readonly Guid VoterId = Guid.NewGuid();

    [Fact]
    public void Member_cannot_vote_for_the_same_proposal_twice()
    {
        var proposal = CreateProposalWithVote();

        var secondVote = () => proposal.Vote(VoterId);

        secondVote.Should().Throw<DomainException>();
        proposal.Votes.Should().ContainSingle().Which.UserId.Should().Be(VoterId);
    }

    [Fact]
    public void Member_who_has_not_voted_cannot_withdraw_a_vote()
    {
        var proposal = CreateProposalWithVote();

        var withdrawal = () => proposal.WithdrawVote(Guid.NewGuid());

        withdrawal.Should().Throw<DomainException>();
        proposal.Votes.Should().ContainSingle().Which.UserId.Should().Be(VoterId);
    }

    private static ActivityProposal CreateProposalWithVote()
    {
        var proposal = new ActivityProposal(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        proposal.Vote(VoterId);
        return proposal;
    }
}
