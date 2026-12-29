using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.GroupPurchasing;
using Payment.Domain.GroupPurchases;
using Payment.Tests.Integration.Seeds;
using Xunit;

namespace Payment.Tests.Integration.GroupPurchasing;

public class GroupPurchasingQueryTests : BaseIntegrationTest
{
    public GroupPurchasingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Details_show_which_participant_lacks_coverage_and_who_already_owns_the_tour()
    {
        var client = Factory.CreateClientFor(WalletSeed.GroupOrganizer, "explorer");
        var groupPurchase = GroupPurchaseSeed.PurchaseWithUnderfundedFriendAndTourOwner;

        var details = await client.GetFromJsonAsync<GroupPurchaseDetailsDto>(
            $"/api/payment/group-purchases/{groupPurchase.Id}", JsonOptions);

        details!.Status.Should().Be(GroupPurchaseStatus.Open);
        details.GroupPrice.Should().Be(765);
        details.CoveredAmount.Should().Be(765);
        details.Participants.Should().HaveCount(groupPurchase.Participants.Count);
        details.Participants.Where(participant => participant.LacksCoverage)
            .Should().ContainSingle().Which.UserId.Should().Be(WalletSeed.UnderfundedBuyer);
        details.Participants.Where(participant => participant.AlreadyOwnsTour)
            .Should().ContainSingle().Which.UserId.Should().Be(WalletSeed.SavingBuyer);
    }

    [Fact]
    public async Task Group_purchase_does_not_exist_for_a_user_who_is_not_a_participant()
    {
        var client = Factory.CreateClientFor(WalletSeed.ReturningBuyer, "explorer");

        var response = await client.GetAsync(
            $"/api/payment/group-purchases/{GroupPurchaseSeed.CoveredPurchaseWithJoinedAndInvitedFriend.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task User_sees_only_group_purchases_they_opened_or_were_added_to_with_the_right_role_and_status()
    {
        var client = Factory.CreateClientFor(WalletSeed.JoinedFriend, "explorer");
        var expected = GroupPurchaseSeed.All
            .Where(purchase => purchase.Participants.Any(participant => participant.UserId == WalletSeed.JoinedFriend))
            .Select(purchase => new GroupPurchaseSummaryDto(
                purchase.Id,
                ProductSeed.All.Single(product => product.Id == purchase.ProductId).Name,
                purchase.Deadline,
                purchase.StatusAt(DateTime.UtcNow),
                purchase.OrganizerId == WalletSeed.JoinedFriend));

        var purchases = await client.GetFromJsonAsync<List<GroupPurchaseSummaryDto>>(
            "/api/payment/group-purchases/mine", JsonOptions);

        purchases.Should().BeEquivalentTo(expected);
        purchases.Should().Contain(purchase => purchase.IsOrganizer);
        purchases.Should().Contain(purchase => !purchase.IsOrganizer);
    }
}
