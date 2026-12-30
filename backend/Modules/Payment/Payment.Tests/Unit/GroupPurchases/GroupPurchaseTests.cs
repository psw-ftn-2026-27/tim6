using FluentAssertions;
using Payment.Domain.GroupPurchases;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.GroupPurchases;

public class GroupPurchaseTests
{
    private static readonly DateTime OpenedAt = new(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Deadline = OpenedAt.AddDays(7);
    private static readonly Guid Organizer = WellKnownUsers.Explorer;
    private static readonly Guid Friend = WellKnownUsers.SecondExplorer;

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Group_purchase_with_a_deadline_that_is_not_in_the_future_cannot_be_opened(int hoursFromNow)
    {
        var open = () => new GroupPurchase(
            Organizer, Guid.NewGuid(), OpenedAt.AddHours(hoursFromNow), new Share(100, null), OpenedAt);

        open.Should().Throw<DomainException>();
    }

    [Fact]
    public void Buyer_who_already_owns_the_tour_cannot_be_added()
    {
        var groupPurchase = CreateGroupPurchase();

        var add = () => groupPurchase.AddParticipant(Organizer, Friend, isAlreadyPurchased: true, OpenedAt);

        add.Should().Throw<DomainException>();
        groupPurchase.Participants.Should().NotContain(participant => participant.UserId == Friend);
    }

    [Fact]
    public void Buyer_whom_the_organizer_did_not_add_cannot_contribute_a_share()
    {
        var groupPurchase = CreateGroupPurchase();

        var contribute = () => groupPurchase.Contribute(Friend, new Share(100, null), OpenedAt);

        contribute.Should().Throw<DomainException>();
        groupPurchase.Participants.Should().NotContain(participant => participant.UserId == Friend);
    }

    [Fact]
    public void Invited_friend_without_a_share_does_not_count_towards_the_group_size()
    {
        var groupPurchase = CreateGroupPurchase();
        groupPurchase.AddParticipant(Organizer, Friend, isAlreadyPurchased: false, OpenedAt);

        var groupSize = groupPurchase.GroupSize();

        groupSize.Should().Be(1);
    }

    [Theory]
    [InlineData(99)]
    [InlineData(101)]
    public void Group_purchase_whose_shares_do_not_add_up_to_the_group_price_cannot_be_completed(int groupPrice)
    {
        var groupPurchase = CreateGroupPurchase();

        var complete = () => groupPurchase.Complete(groupPrice, OpenedAt);

        complete.Should().Throw<DomainException>();
        groupPurchase.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public void Nobody_can_join_after_the_deadline()
    {
        var groupPurchase = CreateGroupPurchase();
        groupPurchase.AddParticipant(Organizer, Friend, isAlreadyPurchased: false, OpenedAt);

        var contribute = () => groupPurchase.Contribute(Friend, new Share(100, null), Deadline.AddSeconds(1));

        contribute.Should().Throw<DomainException>();
        groupPurchase.GroupSize().Should().Be(1);
    }

    [Fact]
    public void Group_purchase_cannot_be_completed_after_the_deadline()
    {
        var groupPurchase = CreateGroupPurchase();

        var complete = () => groupPurchase.Complete(100, Deadline.AddSeconds(1));

        complete.Should().Throw<DomainException>();
        groupPurchase.IsCompleted.Should().BeFalse();
    }

    private static GroupPurchase CreateGroupPurchase()
    {
        return new GroupPurchase(Organizer, Guid.NewGuid(), Deadline, new Share(100, null), OpenedAt);
    }
}
