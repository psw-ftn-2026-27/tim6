using Payment.Domain.Carts;
using Payment.Domain.Wallets;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class WalletSeed
{
    public static readonly Guid IdentityDemoExplorer = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public const string IdentityDemoExplorerEmail = "explorer1@explorer.dev";
    public static readonly Guid IdentityDemoSecondExplorer = Guid.Parse("20000000-0000-0000-0000-000000000002");
    public const string IdentityDemoSecondExplorerEmail = "explorer2@explorer.dev";
    public static readonly Guid ReturningBuyer = Guid.Parse("40000000-0000-0000-0000-000000000001");
    public static readonly Guid UnderfundedBuyer = Guid.Parse("40000000-0000-0000-0000-000000000002");
    public static readonly Guid WalletlessBuyer = Guid.Parse("40000000-0000-0000-0000-000000000003");
    public static readonly Guid ToppingUpExplorer = Guid.Parse("40000000-0000-0000-0000-000000000004");
    public static readonly Guid MultiAuthorBuyer = Guid.Parse("40000000-0000-0000-0000-000000000005");
    public static readonly Guid SellingAuthor = Guid.Parse("40000000-0000-0000-0000-000000000007");
    public static readonly Guid SalesBuyer = Guid.Parse("40000000-0000-0000-0000-000000000009");
    public static readonly Guid SecondSalesBuyer = Guid.Parse("40000000-0000-0000-0000-00000000000a");
    public static readonly Guid SavingBuyer = Guid.Parse("40000000-0000-0000-0000-00000000000c");
    public static readonly Guid GroupOrganizer = Guid.Parse("40000000-0000-0000-0000-00000000000d");
    public static readonly Guid JoinedFriend = Guid.Parse("40000000-0000-0000-0000-00000000000e");
    public static readonly Guid InvitedFriend = Guid.Parse("40000000-0000-0000-0000-00000000000f");
    public static readonly Guid TieredDiscountBuyer = Guid.Parse("40000000-0000-0000-0000-000000000011");
    public static readonly DateTime DemoExplorersPurchaseTime = DateTime.UtcNow.Date.AddDays(-1);
    public static readonly DateTime ReturningBuyersPurchaseTime = DateTime.UtcNow.Date.AddDays(-2);
    public static readonly DateTime SellingAuthorsSaleTime = DateTime.UtcNow.Date.AddDays(-1);
    public static readonly DateTime SalesBuyersPurchaseTime = DateTime.UtcNow.Date.AddDays(-3);
    public static readonly DateTime SavingBuyersPurchaseTime = DateTime.UtcNow.Date.AddDays(-1);

    public static readonly Wallet ExplorersNewWallet = new(WellKnownUsers.Explorer);
    public static readonly Wallet DemoExplorersFundedWallet;
    public static readonly Wallet DemoSecondExplorersWallet = new(IdentityDemoSecondExplorer);
    public static readonly Transaction ExpiredDeposit;
    public static readonly Transaction CancelledDeposit;
    public static readonly Transaction RecentDeposit;
    public static readonly Wallet ReturningBuyersWalletWithPayments;
    public static readonly Wallet UnderfundedBuyersWallet;
    public static readonly Wallet ToppingUpExplorersWalletWithDepositAndTopUp;
    public static readonly Transaction DepositBeforeTopUp;
    public static readonly Transaction TopUp;
    public static readonly Wallet MultiAuthorBuyersFundedWallet;
    public static readonly Wallet SellingAuthorsWalletWithSaleIncome;
    public static readonly Wallet SavingBuyersWalletWithPaymentsAndSentGiftCard;
    public static readonly Wallet GroupOrganizersFundedWallet;
    public static readonly Wallet JoinedFriendsWallet;
    public static readonly Wallet InvitedFriendsWallet;
    public static readonly Wallet TieredDiscountBuyersFundedWallet;

    static WalletSeed()
    {
        DemoExplorersFundedWallet = new(IdentityDemoExplorer);
        DemoExplorersFundedWallet.Deposit(WellKnownUsers.Administrator, 500, DateTime.UtcNow.AddHours(-30));
        ExpiredDeposit = DemoExplorersFundedWallet.Transactions[0];
        DemoExplorersFundedWallet.Deposit(WellKnownUsers.Administrator, 200, DateTime.UtcNow.AddHours(-3));
        CancelledDeposit = DemoExplorersFundedWallet.Transactions[1];
        DemoExplorersFundedWallet.CancelTransaction(CancelledDeposit.Id, "Pogrešno unet iznos.", DateTime.UtcNow.AddHours(-2));
        DemoExplorersFundedWallet.Deposit(WellKnownUsers.Administrator, 100, DateTime.UtcNow.AddHours(-1));
        RecentDeposit = DemoExplorersFundedWallet.Transactions[2];
        DemoExplorersFundedWallet.Pay(
            [new CartItem(ProductSeed.PaidTourInOffer.EntityId, ProductSeed.PaidTourInOffer.Name, ProductSeed.PaidTourInOffer.Price)],
            new Dictionary<Guid, Guid> { [ProductSeed.PaidTourInOffer.EntityId] = ProductSeed.PaidTourInOffer.OwnerId },
            DemoExplorersPurchaseTime);

        ReturningBuyersWalletWithPayments = new(ReturningBuyer);
        ReturningBuyersWalletWithPayments.Deposit(WellKnownUsers.Administrator, 500, DateTime.UtcNow.AddDays(-3));
        ReturningBuyersWalletWithPayments.Pay(
            [
                new CartItem(ProductSeed.WithdrawnTour.EntityId, ProductSeed.WithdrawnTour.Name, ProductSeed.WithdrawnTour.Price),
                new CartItem(ProductSeed.FreeTourInOffer.EntityId, ProductSeed.FreeTourInOffer.Name, ProductSeed.FreeTourInOffer.Price)
            ],
            new Dictionary<Guid, Guid>
            {
                [ProductSeed.WithdrawnTour.EntityId] = ProductSeed.WithdrawnTour.OwnerId,
                [ProductSeed.FreeTourInOffer.EntityId] = ProductSeed.FreeTourInOffer.OwnerId
            },
            ReturningBuyersPurchaseTime);

        UnderfundedBuyersWallet = new(UnderfundedBuyer);
        UnderfundedBuyersWallet.Deposit(WellKnownUsers.Administrator, 100, DateTime.UtcNow.AddHours(-5));

        ToppingUpExplorersWalletWithDepositAndTopUp = new(ToppingUpExplorer);
        ToppingUpExplorersWalletWithDepositAndTopUp.Deposit(WellKnownUsers.Administrator, 150, DateTime.UtcNow.AddHours(-4));
        DepositBeforeTopUp = ToppingUpExplorersWalletWithDepositAndTopUp.Transactions[0];
        ToppingUpExplorersWalletWithDepositAndTopUp.TopUp(80, DateTime.UtcNow.AddHours(-2));
        TopUp = ToppingUpExplorersWalletWithDepositAndTopUp.Transactions[1];

        MultiAuthorBuyersFundedWallet = new(MultiAuthorBuyer);
        MultiAuthorBuyersFundedWallet.Deposit(WellKnownUsers.Administrator, 1000, DateTime.UtcNow.AddHours(-6));

        SellingAuthorsWalletWithSaleIncome = new(SellingAuthor);
        SellingAuthorsWalletWithSaleIncome.ReceiveSaleIncome(250, ["Fruškogorski manastiri", "Bački salaši"], SellingAuthorsSaleTime);

        SavingBuyersWalletWithPaymentsAndSentGiftCard = new(SavingBuyer);
        SavingBuyersWalletWithPaymentsAndSentGiftCard.Deposit(WellKnownUsers.Administrator, 1000, DateTime.UtcNow.AddDays(-4));
        SavingBuyersWalletWithPaymentsAndSentGiftCard.Pay(
            [
                new CartItemPrice(ProductSeed.PaidTourInOffer.EntityId, ProductSeed.PaidTourInOffer.Name, 360, 0, 360, 310, null),
                new CartItemPrice(ProductSeed.SecondExplorersTourInOffer.EntityId, ProductSeed.SecondExplorersTourInOffer.Name, 200, 20, 180, 150, null),
                new CartItemPrice(ProductSeed.FreeTourInOffer.EntityId, ProductSeed.FreeTourInOffer.Name, 0, 0, 0, 0, null)
            ],
            new Dictionary<Guid, Guid>
            {
                [ProductSeed.PaidTourInOffer.EntityId] = ProductSeed.PaidTourInOffer.OwnerId,
                [ProductSeed.SecondExplorersTourInOffer.EntityId] = ProductSeed.SecondExplorersTourInOffer.OwnerId,
                [ProductSeed.FreeTourInOffer.EntityId] = ProductSeed.FreeTourInOffer.OwnerId
            },
            SavingBuyersPurchaseTime);
        SavingBuyersWalletWithPaymentsAndSentGiftCard.Spend(70, DateTime.UtcNow.AddHours(-1));

        GroupOrganizersFundedWallet = new(GroupOrganizer);
        GroupOrganizersFundedWallet.Deposit(WellKnownUsers.Administrator, 1000, DateTime.UtcNow.AddDays(-4));

        JoinedFriendsWallet = new(JoinedFriend);
        JoinedFriendsWallet.Deposit(WellKnownUsers.Administrator, 100, DateTime.UtcNow.AddDays(-4));

        InvitedFriendsWallet = new(InvitedFriend);
        InvitedFriendsWallet.Deposit(WellKnownUsers.Administrator, 100, DateTime.UtcNow.AddDays(-4));

        TieredDiscountBuyersFundedWallet = new(TieredDiscountBuyer);
        TieredDiscountBuyersFundedWallet.Deposit(WellKnownUsers.Administrator, 1000, DateTime.UtcNow.AddDays(-4));
    }

    public static Wallet[] All =>
        [ExplorersNewWallet, DemoExplorersFundedWallet, DemoSecondExplorersWallet, ReturningBuyersWalletWithPayments, UnderfundedBuyersWallet,
            ToppingUpExplorersWalletWithDepositAndTopUp, MultiAuthorBuyersFundedWallet, SellingAuthorsWalletWithSaleIncome,
            SavingBuyersWalletWithPaymentsAndSentGiftCard, GroupOrganizersFundedWallet, JoinedFriendsWallet, InvitedFriendsWallet,
            TieredDiscountBuyersFundedWallet];
}
