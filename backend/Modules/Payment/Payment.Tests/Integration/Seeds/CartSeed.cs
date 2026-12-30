using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class CartSeed
{
    public static readonly Guid DiscountedTourBuyer = Guid.Parse("40000000-0000-0000-0000-00000000000b");

    public static readonly Payment.Domain.Carts.Cart ExplorersCartWithPaidAndWithdrawnTour;
    public static readonly Payment.Domain.Carts.Cart DemoExplorersCartWithFreeTour;
    public static readonly Payment.Domain.Carts.Cart ReturningBuyersCartWithPaidTour;
    public static readonly Payment.Domain.Carts.Cart UnderfundedBuyersCartWithToursOfTwoAuthors;
    public static readonly Payment.Domain.Carts.Cart WalletlessBuyersCartWithFreeTour;
    public static readonly Payment.Domain.Carts.Cart MultiAuthorBuyersCartWithToursOfTwoAuthors;
    public static readonly Payment.Domain.Carts.Cart DiscountedTourBuyersCartWithTourOnActiveDiscount;
    public static readonly Payment.Domain.Carts.Cart TieredDiscountBuyersCartWithTwoTours;

    static CartSeed()
    {
        ExplorersCartWithPaidAndWithdrawnTour = new(WellKnownUsers.Explorer);
        ExplorersCartWithPaidAndWithdrawnTour.AddItem(ProductSeed.PaidTourInOffer.EntityId, ProductSeed.PaidTourInOffer.Name, ProductSeed.PaidTourInOffer.Price);
        ExplorersCartWithPaidAndWithdrawnTour.AddItem(ProductSeed.WithdrawnTour.EntityId, ProductSeed.WithdrawnTour.Name, ProductSeed.WithdrawnTour.Price);

        DemoExplorersCartWithFreeTour = new(WalletSeed.IdentityDemoExplorer);
        DemoExplorersCartWithFreeTour.AddItem(ProductSeed.FreeTourInOffer.EntityId, ProductSeed.FreeTourInOffer.Name, ProductSeed.FreeTourInOffer.Price);

        ReturningBuyersCartWithPaidTour = new(WalletSeed.ReturningBuyer);
        ReturningBuyersCartWithPaidTour.AddItem(ProductSeed.PaidTourInOffer.EntityId, ProductSeed.PaidTourInOffer.Name, ProductSeed.PaidTourInOffer.Price);

        UnderfundedBuyersCartWithToursOfTwoAuthors = new(WalletSeed.UnderfundedBuyer);
        UnderfundedBuyersCartWithToursOfTwoAuthors.AddItem(ProductSeed.PaidTourInOffer.EntityId, ProductSeed.PaidTourInOffer.Name, ProductSeed.PaidTourInOffer.Price);
        UnderfundedBuyersCartWithToursOfTwoAuthors.AddItem(ProductSeed.WalletlessAuthorsTourInOffer.EntityId, ProductSeed.WalletlessAuthorsTourInOffer.Name, ProductSeed.WalletlessAuthorsTourInOffer.Price);

        WalletlessBuyersCartWithFreeTour = new(WalletSeed.WalletlessBuyer);
        WalletlessBuyersCartWithFreeTour.AddItem(ProductSeed.FreeTourInOffer.EntityId, ProductSeed.FreeTourInOffer.Name, ProductSeed.FreeTourInOffer.Price);

        MultiAuthorBuyersCartWithToursOfTwoAuthors = new(WalletSeed.MultiAuthorBuyer);
        MultiAuthorBuyersCartWithToursOfTwoAuthors.AddItem(ProductSeed.PaidTourInOffer.EntityId, ProductSeed.PaidTourInOffer.Name, ProductSeed.PaidTourInOffer.Price);
        MultiAuthorBuyersCartWithToursOfTwoAuthors.AddItem(ProductSeed.WalletlessAuthorsTourInOffer.EntityId, ProductSeed.WalletlessAuthorsTourInOffer.Name, ProductSeed.WalletlessAuthorsTourInOffer.Price);
        MultiAuthorBuyersCartWithToursOfTwoAuthors.AddItem(ProductSeed.WalletlessAuthorsSecondTourInOffer.EntityId, ProductSeed.WalletlessAuthorsSecondTourInOffer.Name, ProductSeed.WalletlessAuthorsSecondTourInOffer.Price);

        DiscountedTourBuyersCartWithTourOnActiveDiscount = new(DiscountedTourBuyer);
        DiscountedTourBuyersCartWithTourOnActiveDiscount.AddItem(ProductSeed.PaidTourInOffer.EntityId, ProductSeed.PaidTourInOffer.Name, DiscountSeed.ExplorersActiveDiscount.PriceFor(ProductSeed.PaidTourInOffer.Id, ProductSeed.PaidTourInOffer.Price));

        // Both tours were added while the first tier (30%) had a free seat.
        TieredDiscountBuyersCartWithTwoTours = new(WalletSeed.TieredDiscountBuyer);
        TieredDiscountBuyersCartWithTwoTours.AddItem(ProductSeed.TourWithFreeSeatsInFirstTier.EntityId, ProductSeed.TourWithFreeSeatsInFirstTier.Name, 140);
        TieredDiscountBuyersCartWithTwoTours.AddItem(ProductSeed.TourWithFullFirstTier.EntityId, ProductSeed.TourWithFullFirstTier.Name, 70);
    }

    public static Payment.Domain.Carts.Cart[] All =>
    [
        ExplorersCartWithPaidAndWithdrawnTour,
        DemoExplorersCartWithFreeTour,
        ReturningBuyersCartWithPaidTour,
        UnderfundedBuyersCartWithToursOfTwoAuthors,
        WalletlessBuyersCartWithFreeTour,
        MultiAuthorBuyersCartWithToursOfTwoAuthors,
        DiscountedTourBuyersCartWithTourOnActiveDiscount,
        TieredDiscountBuyersCartWithTwoTours
    ];
}
