using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.GroupPurchasing;
using Payment.Domain.GroupPurchases;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.GroupPurchasing;

public class GroupPurchasingCommandTests : BaseIntegrationTest
{
    private static readonly GroupPurchase CoveredPurchase = GroupPurchaseSeed.CoveredPurchaseWithJoinedAndInvitedFriend;

    public GroupPurchasingCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Organizer_opens_a_group_purchase_and_becomes_its_first_participant_with_their_share()
    {
        var client = Factory.CreateClientFor(WalletSeed.ReturningBuyer, "explorer");
        var dto = CreateOpenDto();
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var purchaseCountBefore = arrangeContext.GroupPurchases.Count();

        var response = await client.PostAsJsonAsync("/api/payment/group-purchases", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var groupPurchaseId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.GroupPurchases.Count().Should().Be(purchaseCountBefore + 1);
        var stored = assertContext.GroupPurchases.Single(purchase => purchase.Id == groupPurchaseId);
        stored.OrganizerId.Should().Be(WalletSeed.ReturningBuyer);
        stored.ProductId.Should().Be(dto.ProductId);
        stored.Deadline.Should().Be(dto.Deadline);
        stored.IsCompleted.Should().BeFalse();
        var organizer = stored.Participants.Should().ContainSingle().Which;
        organizer.UserId.Should().Be(WalletSeed.ReturningBuyer);
        organizer.Share.Should().Be(new Share(dto.Amount, null));
    }

    [Fact]
    public async Task Added_friend_is_stored_as_a_participant_without_a_share()
    {
        var client = Factory.CreateClientFor(WalletSeed.GroupOrganizer, "explorer");
        var dto = new AddParticipantDto(WalletSeed.IdentityDemoSecondExplorerEmail);

        var response = await client.PostAsJsonAsync(
            $"/api/payment/group-purchases/{CoveredPurchase.Id}/participants", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.GroupPurchases.Single(purchase => purchase.Id == CoveredPurchase.Id);
        stored.Participants.Should().HaveCount(CoveredPurchase.Participants.Count + 1);
        stored.Participants.Single(participant => participant.UserId == WalletSeed.IdentityDemoSecondExplorer)
            .Share.Should().BeNull();
    }

    [Fact]
    public async Task Friend_joins_with_an_amount_and_a_gift_card_while_their_wallet_and_gift_card_stay_untouched()
    {
        var client = Factory.CreateClientFor(WalletSeed.InvitedFriend, "explorer");
        var giftCard = GiftCardSeed.ValidCardReceivedByInvitedFriend;
        var dto = new ContributeDto(120, giftCard.Id);

        var response = await client.PutAsJsonAsync(
            $"/api/payment/group-purchases/{CoveredPurchase.Id}/shares/mine", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.GroupPurchases.Single(purchase => purchase.Id == CoveredPurchase.Id)
            .Participants.Single(participant => participant.UserId == WalletSeed.InvitedFriend)
            .Share.Should().Be(new Share(120, giftCard.Id));
        assertContext.Wallets.Single(wallet => wallet.UserId == WalletSeed.InvitedFriend)
            .Balance().Should().Be(WalletSeed.InvitedFriendsWallet.Balance());
        assertContext.GiftCards.Single(stored => stored.Id == giftCard.Id).IsRedeemed.Should().BeFalse();
    }

    [Fact]
    public async Task Completed_group_purchase_gives_each_joined_participant_the_tour_and_charges_them_and_pays_the_author()
    {
        var client = Factory.CreateClientFor(WalletSeed.GroupOrganizer, "explorer");
        var product = ProductSeed.PaidTourInOffer;
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();
        var authorsBalanceBefore = arrangeContext.Wallets
            .Single(wallet => wallet.UserId == product.OwnerId).Balance();

        var response = await client.PostAsync($"/api/payment/group-purchases/{CoveredPurchase.Id}/complete", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.GroupPurchases.Single(purchase => purchase.Id == CoveredPurchase.Id).IsCompleted.Should().BeTrue();
        assertContext.PurchaseTokens.Count().Should().Be(tokenCountBefore + 2);
        assertContext.PurchaseTokens.Single(token =>
            token.UserId == WalletSeed.GroupOrganizer && token.EntityId == product.EntityId).PriceAfterCoupon.Should().Be(300);
        assertContext.PurchaseTokens.Single(token =>
            token.UserId == WalletSeed.JoinedFriend && token.EntityId == product.EntityId).PriceAfterCoupon.Should().Be(210);
        assertContext.Wallets.Single(wallet => wallet.UserId == WalletSeed.GroupOrganizer)
            .Balance().Should().Be(WalletSeed.GroupOrganizersFundedWallet.Balance() - 300);
        assertContext.Wallets.Single(wallet => wallet.UserId == WalletSeed.JoinedFriend)
            .Balance().Should().Be(WalletSeed.JoinedFriendsWallet.Balance() - 60);
        assertContext.GiftCards.Single(giftCard => giftCard.Id == GiftCardSeed.ValidCardReceivedByJoinedFriend.Id)
            .IsRedeemed.Should().BeTrue();
        assertContext.Wallets.Single(wallet => wallet.UserId == product.OwnerId)
            .Balance().Should().Be(authorsBalanceBefore + 510);
    }

    [Fact]
    public async Task Adding_a_friend_with_an_unknown_email_is_rejected_and_changes_nothing()
    {
        var client = Factory.CreateClientFor(WalletSeed.GroupOrganizer, "explorer");
        var dto = new AddParticipantDto("missing@explorer.dev");

        var response = await client.PostAsJsonAsync(
            $"/api/payment/group-purchases/{CoveredPurchase.Id}/participants", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.GroupPurchases.Single(purchase => purchase.Id == CoveredPurchase.Id)
            .Participants.Should().HaveCount(CoveredPurchase.Participants.Count);
    }

    [Fact]
    public async Task Rejected_completion_changes_nothing_and_the_group_purchase_stays_open()
    {
        var client = Factory.CreateClientFor(WalletSeed.GroupOrganizer, "explorer");
        var groupPurchase = GroupPurchaseSeed.PurchaseWithUnderfundedFriend;
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();
        var authorsBalanceBefore = arrangeContext.Wallets
            .Single(wallet => wallet.UserId == ProductSeed.PaidTourInOffer.OwnerId).Balance();

        var response = await client.PostAsync($"/api/payment/group-purchases/{groupPurchase.Id}/complete", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.GroupPurchases.Single(purchase => purchase.Id == groupPurchase.Id)
            .StatusAt(DateTime.UtcNow).Should().Be(GroupPurchaseStatus.Open);
        assertContext.PurchaseTokens.Count().Should().Be(tokenCountBefore);
        assertContext.Wallets.Single(wallet => wallet.UserId == WalletSeed.GroupOrganizer)
            .Balance().Should().Be(WalletSeed.GroupOrganizersFundedWallet.Balance());
        assertContext.Wallets.Single(wallet => wallet.UserId == WalletSeed.UnderfundedBuyer)
            .Balance().Should().Be(WalletSeed.UnderfundedBuyersWallet.Balance());
        assertContext.Wallets.Single(wallet => wallet.UserId == ProductSeed.PaidTourInOffer.OwnerId)
            .Balance().Should().Be(authorsBalanceBefore);
    }

    [Fact]
    public async Task Group_purchase_of_an_unknown_product_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WalletSeed.ReturningBuyer, "explorer");
        var dto = CreateOpenDto() with { ProductId = Guid.NewGuid() };
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var purchaseCountBefore = arrangeContext.GroupPurchases.Count();

        var response = await client.PostAsJsonAsync("/api/payment/group-purchases", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.GroupPurchases.Count().Should().Be(purchaseCountBefore);
    }

    [Fact]
    public async Task Group_purchase_with_a_past_deadline_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WalletSeed.ReturningBuyer, "explorer");
        var dto = CreateOpenDto() with { Deadline = DateTime.UtcNow.Date.AddDays(-1) };
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var purchaseCountBefore = arrangeContext.GroupPurchases.Count();

        var response = await client.PostAsJsonAsync("/api/payment/group-purchases", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.GroupPurchases.Count().Should().Be(purchaseCountBefore);
    }

    [Fact]
    public async Task Friend_added_by_someone_other_than_the_organizer_is_rejected_and_not_stored()
    {
        var client = Factory.CreateClientFor(WalletSeed.JoinedFriend, "explorer");
        var dto = new AddParticipantDto(WalletSeed.IdentityDemoSecondExplorerEmail);

        var response = await client.PostAsJsonAsync(
            $"/api/payment/group-purchases/{CoveredPurchase.Id}/participants", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.GroupPurchases.Single(purchase => purchase.Id == CoveredPurchase.Id)
            .Participants.Should().HaveCount(CoveredPurchase.Participants.Count);
    }

    [Fact]
    public async Task Share_with_an_unknown_gift_card_is_rejected_and_not_stored()
    {
        var client = Factory.CreateClientFor(WalletSeed.InvitedFriend, "explorer");
        var dto = new ContributeDto(100, Guid.NewGuid());

        var response = await client.PutAsJsonAsync(
            $"/api/payment/group-purchases/{CoveredPurchase.Id}/shares/mine", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.GroupPurchases.Single(purchase => purchase.Id == CoveredPurchase.Id)
            .Participants.Single(participant => participant.UserId == WalletSeed.InvitedFriend)
            .Share.Should().BeNull();
    }

    [Fact]
    public async Task Share_that_is_too_small_is_rejected_and_not_stored()
    {
        var client = Factory.CreateClientFor(WalletSeed.InvitedFriend, "explorer");
        var dto = new ContributeDto(1, null);

        var response = await client.PutAsJsonAsync(
            $"/api/payment/group-purchases/{CoveredPurchase.Id}/shares/mine", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.GroupPurchases.Single(purchase => purchase.Id == CoveredPurchase.Id)
            .Participants.Single(participant => participant.UserId == WalletSeed.InvitedFriend)
            .Share.Should().BeNull();
    }

    [Fact]
    public async Task Completion_of_an_unknown_group_purchase_is_rejected_and_nobody_gets_a_tour()
    {
        var client = Factory.CreateClientFor(WalletSeed.GroupOrganizer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();

        var response = await client.PostAsync($"/api/payment/group-purchases/{Guid.NewGuid()}/complete", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.PurchaseTokens.Count().Should().Be(tokenCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_open_a_group_purchase()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/payment/group-purchases", CreateOpenDto());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_open_a_group_purchase()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync("/api/payment/group-purchases", CreateOpenDto());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_add_a_friend_to_a_group_purchase()
    {
        var client = Factory.CreateClient();
        var dto = new AddParticipantDto(WalletSeed.IdentityDemoSecondExplorerEmail);

        var response = await client.PostAsJsonAsync(
            $"/api/payment/group-purchases/{CoveredPurchase.Id}/participants", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_add_a_friend_to_a_group_purchase()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var dto = new AddParticipantDto(WalletSeed.IdentityDemoSecondExplorerEmail);

        var response = await client.PostAsJsonAsync(
            $"/api/payment/group-purchases/{CoveredPurchase.Id}/participants", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_contribute_a_share()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            $"/api/payment/group-purchases/{CoveredPurchase.Id}/shares/mine", new ContributeDto(100, null));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_contribute_a_share()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PutAsJsonAsync(
            $"/api/payment/group-purchases/{CoveredPurchase.Id}/shares/mine", new ContributeDto(100, null));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_complete_a_group_purchase()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/payment/group-purchases/{CoveredPurchase.Id}/complete", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_complete_a_group_purchase()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/payment/group-purchases/{CoveredPurchase.Id}/complete", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static OpenGroupPurchaseDto CreateOpenDto()
    {
        return new OpenGroupPurchaseDto(ProductSeed.PaidTourInOffer.Id, DateTime.UtcNow.Date.AddDays(5), 100, null);
    }
}
