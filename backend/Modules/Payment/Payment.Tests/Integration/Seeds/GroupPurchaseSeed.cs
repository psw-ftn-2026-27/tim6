using Payment.Domain.GroupPurchases;

namespace Payment.Tests.Integration.Seeds;

internal static class GroupPurchaseSeed
{
    private static readonly DateTime OpenedAt = DateTime.UtcNow.Date.AddDays(-3);
    private static readonly DateTime FutureDeadline = DateTime.UtcNow.Date.AddDays(7);
    private static readonly DateTime PastDeadline = DateTime.UtcNow.Date.AddDays(-1);

    // The tour is on an active discount of 15%, so the price per person is 255 EC.
    public static readonly GroupPurchase CoveredPurchaseWithJoinedAndInvitedFriend;
    public static readonly GroupPurchase PurchaseWithUnderfundedFriend;
    public static readonly GroupPurchase PurchaseWithUnderfundedFriendAndTourOwner;
    public static readonly GroupPurchase JoinedFriendsExpiredPurchase;

    static GroupPurchaseSeed()
    {
        CoveredPurchaseWithJoinedAndInvitedFriend = new(
            WalletSeed.GroupOrganizer, ProductSeed.PaidTourInOffer.Id, FutureDeadline, new Share(300, null), OpenedAt);
        CoveredPurchaseWithJoinedAndInvitedFriend.AddParticipant(WalletSeed.GroupOrganizer, WalletSeed.JoinedFriend, false, OpenedAt);
        CoveredPurchaseWithJoinedAndInvitedFriend.AddParticipant(WalletSeed.GroupOrganizer, WalletSeed.InvitedFriend, false, OpenedAt);
        CoveredPurchaseWithJoinedAndInvitedFriend.Contribute(
            WalletSeed.JoinedFriend, new Share(210, GiftCardSeed.ValidCardReceivedByJoinedFriend.Id), OpenedAt);

        PurchaseWithUnderfundedFriend = new(
            WalletSeed.GroupOrganizer, ProductSeed.PaidTourInOffer.Id, FutureDeadline, new Share(255, null), OpenedAt);
        PurchaseWithUnderfundedFriend.AddParticipant(WalletSeed.GroupOrganizer, WalletSeed.UnderfundedBuyer, false, OpenedAt);
        PurchaseWithUnderfundedFriend.Contribute(WalletSeed.UnderfundedBuyer, new Share(255, null), OpenedAt);

        PurchaseWithUnderfundedFriendAndTourOwner = new(
            WalletSeed.GroupOrganizer, ProductSeed.PaidTourInOffer.Id, FutureDeadline, new Share(255, null), OpenedAt);
        PurchaseWithUnderfundedFriendAndTourOwner.AddParticipant(WalletSeed.GroupOrganizer, WalletSeed.UnderfundedBuyer, false, OpenedAt);
        PurchaseWithUnderfundedFriendAndTourOwner.AddParticipant(WalletSeed.GroupOrganizer, WalletSeed.SavingBuyer, false, OpenedAt);
        PurchaseWithUnderfundedFriendAndTourOwner.Contribute(WalletSeed.UnderfundedBuyer, new Share(255, null), OpenedAt);
        PurchaseWithUnderfundedFriendAndTourOwner.Contribute(WalletSeed.SavingBuyer, new Share(255, null), OpenedAt);

        JoinedFriendsExpiredPurchase = new(
            WalletSeed.JoinedFriend, ProductSeed.SecondExplorersTourInOffer.Id, PastDeadline, new Share(100, null), OpenedAt);
    }

    public static GroupPurchase[] All =>
    [
        CoveredPurchaseWithJoinedAndInvitedFriend,
        PurchaseWithUnderfundedFriend,
        PurchaseWithUnderfundedFriendAndTourOwner,
        JoinedFriendsExpiredPurchase
    ];
}
