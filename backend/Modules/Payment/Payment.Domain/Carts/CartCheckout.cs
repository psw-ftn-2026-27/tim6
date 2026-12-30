using Payment.Domain.Coupons;
using Payment.Domain.Discounts;
using Payment.Domain.GiftCards;
using Payment.Domain.GroupPurchases;
using Payment.Domain.Products;
using Payment.Domain.PurchaseTokens;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Carts;

public sealed class CartCheckout
{
    public CartPrice CalculatePrice(
        Cart cart,
        IReadOnlyList<Product> products,
        IReadOnlyCollection<Discount> discounts,
        Coupon? coupon,
        GiftCard? giftCard,
        DateTime calculatedAt)
    {
        EnsureBenefitsCanBeUsed(cart.UserId, coupon, giftCard, calculatedAt);
        var currentPrices = CalculateCurrentPrices(cart, products, discounts, calculatedAt);
        var discountedProduct = FindDiscountedProduct(cart, products, currentPrices, coupon);
        var itemPrices = CalculateItemPrices(cart, currentPrices, discountedProduct, coupon, giftCard)
            .Select(price => AddValidTier(price, products, discounts, calculatedAt))
            .ToList();
        return CreateCartPrice(itemPrices, giftCard?.Amount ?? 0);
    }

    public List<PurchaseToken> Purchase(
        Cart cart,
        Wallet wallet,
        IReadOnlyList<Wallet> authorWallets,
        IReadOnlyList<Product> products,
        IReadOnlyCollection<Discount> discounts,
        IReadOnlyDictionary<Guid, int> seenPrices,
        Coupon? coupon,
        GiftCard? giftCard,
        DateTime purchasedAt)
    {
        var productsInCart = GetProductsInCart(cart, products);
        EnsureProductsAreInOffer(cart, productsInCart);

        var cartPrice = CalculatePrice(cart, productsInCart, discounts, coupon, giftCard, purchasedAt);
        EnsureNoPriceIsHigherThanSeen(cartPrice.Items, seenPrices);

        var ownerIds = productsInCart.ToDictionary(product => product.EntityId, product => product.OwnerId);
        wallet.Pay(cartPrice.Items, ownerIds, purchasedAt);
        PayAuthors(authorWallets, cartPrice.Items, ownerIds, purchasedAt);

        var regularPrices = productsInCart.ToDictionary(product => product.EntityId, product => product.Price);
        var tokens = CreatePurchaseTokens(cart.UserId, cartPrice.Items, ownerIds, regularPrices, purchasedAt);

        coupon?.Redeem(cart.UserId, purchasedAt);
        giftCard?.Redeem(cart.UserId, purchasedAt);
        TakeSeats(productsInCart, discounts, purchasedAt);
        cart.Checkout();

        return tokens;
    }

    public GroupPrice CalculateGroupPrice(
        Product product,
        IReadOnlyCollection<Discount> productDiscounts,
        int groupSize,
        DateOnly today)
    {
        // A group may be larger than the number of remaining seats, so a tiered discount
        // does not apply to a group purchase.
        var activeDiscount = productDiscounts
            .FirstOrDefault(discount => discount.Tiers is null && discount.StatusOn(today) == DiscountStatus.Active);
        var currentPrice = activeDiscount?.PriceFor(product.Id, product.Price) ?? product.Price;
        var pricePerPerson = product.GroupPriceScale?.PricePerPersonFor(product.Price, currentPrice, groupSize)
            ?? currentPrice;

        return new GroupPrice(pricePerPerson, groupSize * pricePerPerson);
    }

    public List<PurchaseToken> PurchaseForGroup(
        GroupPurchase groupPurchase,
        Guid completedByUserId,
        Product product,
        IReadOnlyCollection<Discount> productDiscounts,
        IReadOnlyList<Wallet> wallets,
        IReadOnlyList<GiftCard> giftCards,
        IReadOnlyList<PurchaseToken> earlierPurchases,
        DateTime purchasedAt)
    {
        EnsureGroupPurchaseCanBePaid(
            groupPurchase, completedByUserId, product, wallets, giftCards, earlierPurchases, purchasedAt);

        var groupPrice = CalculateGroupPrice(
            product, productDiscounts, groupPurchase.GroupSize(), DateOnly.FromDateTime(purchasedAt));
        groupPurchase.Complete(groupPrice.Total, purchasedAt);

        // Nothing is charged before this line, so a rejected completion charges nobody.
        var tokens = JoinedParticipants(groupPurchase)
            .SelectMany(participant => ChargeParticipant(participant, product, wallets, giftCards, purchasedAt))
            .ToList();
        PayAuthorForGroup(product, groupPrice, wallets, purchasedAt);

        return tokens;
    }

    public List<Participant> ParticipantsWithoutCoverage(
        GroupPurchase groupPurchase,
        IReadOnlyList<Wallet> wallets,
        IReadOnlyList<GiftCard> giftCards,
        DateTime now)
    {
        return JoinedParticipants(groupPurchase)
            .Where(participant => !IsShareCovered(participant, wallets, giftCards, now))
            .ToList();
    }

    private static bool IsShareCovered(
        Participant participant,
        IReadOnlyList<Wallet> wallets,
        IReadOnlyList<GiftCard> giftCards,
        DateTime now)
    {
        var giftCard = FindChosenGiftCard(participant, giftCards);
        if (giftCard is not null && giftCard.Status(now) != GiftCardStatus.Valid)
        {
            return false;
        }

        var walletCharge = CalculateWalletCharge(participant.Share!.Amount, giftCard?.Amount ?? 0);
        return walletCharge <= FindWallet(participant, wallets).Balance();
    }

    private void EnsureGroupPurchaseCanBePaid(
        GroupPurchase groupPurchase,
        Guid completedByUserId,
        Product product,
        IReadOnlyList<Wallet> wallets,
        IReadOnlyList<GiftCard> giftCards,
        IReadOnlyList<PurchaseToken> earlierPurchases,
        DateTime purchasedAt)
    {
        if (completedByUserId != groupPurchase.OrganizerId)
        {
            throw new DomainException("Only the organizer can complete the group purchase.");
        }

        if (!product.IsInOffer)
        {
            throw new DomainException("A group purchase of a tour that is not in the offer cannot be completed.");
        }

        var someoneOwnsTheTour = JoinedParticipants(groupPurchase).Any(participant =>
            earlierPurchases.Any(token => token.UserId == participant.UserId && token.EntityId == product.EntityId));
        if (someoneOwnsTheTour)
        {
            throw new DomainException("A participant already owns the tour, so nobody was charged.");
        }

        if (ParticipantsWithoutCoverage(groupPurchase, wallets, giftCards, purchasedAt).Count > 0)
        {
            throw new DomainException("A participant can no longer cover their share, so nobody was charged.");
        }
    }

    private static List<PurchaseToken> ChargeParticipant(
        Participant participant,
        Product product,
        IReadOnlyList<Wallet> wallets,
        IReadOnlyList<GiftCard> giftCards,
        DateTime purchasedAt)
    {
        var giftCard = FindChosenGiftCard(participant, giftCards);
        var walletCharge = CalculateWalletCharge(participant.Share!.Amount, giftCard?.Amount ?? 0);
        var sharePrice = CreatePriceWithoutCoupon(product, participant.Share.Amount, walletCharge);
        var ownerIds = new Dictionary<Guid, Guid> { [product.EntityId] = product.OwnerId };
        var regularPrices = new Dictionary<Guid, int> { [product.EntityId] = product.Price };

        FindWallet(participant, wallets).Pay([sharePrice], ownerIds, purchasedAt);
        giftCard?.Redeem(participant.UserId, purchasedAt);

        return CreatePurchaseTokens(participant.UserId, [sharePrice], ownerIds, regularPrices, purchasedAt);
    }

    // The author gets one income for the whole group, not one per participant.
    private static void PayAuthorForGroup(
        Product product,
        GroupPrice groupPrice,
        IReadOnlyList<Wallet> wallets,
        DateTime paidAt)
    {
        var wholePrice = CreatePriceWithoutCoupon(product, groupPrice.Total, groupPrice.Total);
        PayAuthors(
            wallets,
            [wholePrice],
            new Dictionary<Guid, Guid> { [product.EntityId] = product.OwnerId },
            paidAt);
    }

    private static CartItemPrice CreatePriceWithoutCoupon(Product product, int amount, int walletCharge)
    {
        return new CartItemPrice(product.EntityId, product.Name, amount, 0, amount, walletCharge, null);
    }

    private static IEnumerable<Participant> JoinedParticipants(GroupPurchase groupPurchase)
    {
        return groupPurchase.Participants.Where(participant => participant.Share is not null);
    }

    private static Wallet FindWallet(Participant participant, IReadOnlyList<Wallet> wallets)
    {
        return wallets.Single(wallet => wallet.UserId == participant.UserId);
    }

    private static GiftCard? FindChosenGiftCard(Participant participant, IReadOnlyList<GiftCard> giftCards)
    {
        return participant.Share!.GiftCardId is null
            ? null
            : giftCards.Single(giftCard => giftCard.Id == participant.Share.GiftCardId);
    }

    private static void PayAuthors(
        IReadOnlyList<Wallet> authorWallets,
        IReadOnlyList<CartItemPrice> itemPrices,
        IReadOnlyDictionary<Guid, Guid> ownerIds,
        DateTime paidAt)
    {
        var itemsByOwner = itemPrices.GroupBy(item => ownerIds[item.EntityId]);

        foreach (var ownersItems in itemsByOwner)
        {
            var amount = ownersItems.Sum(item => item.PriceAfterCoupon);
            if (amount == 0) continue;

            var authorWallet = authorWallets.Single(authorWallet => authorWallet.UserId == ownersItems.Key);
            authorWallet.ReceiveSaleIncome(amount, ownersItems.Select(item => item.Name).ToList(), paidAt);
        }
    }

    private static Discount? FindActiveTieredDiscount(
        Product product,
        IReadOnlyCollection<Discount> discounts,
        DateTime now)
    {
        var today = DateOnly.FromDateTime(now);
        return discounts.FirstOrDefault(discount =>
            discount.Tiers is not null
            && discount.ProductIds.Contains(product.Id)
            && discount.StatusOn(today) == DiscountStatus.Active);
    }

    // The price stored in the cart may be the price of a tier that is now full, and it stays there
    // after the discount ends until the scheduled job restores the regular price. So once a tiered
    // discount has started, the price comes from the product and its active discount, if any.
    private static Dictionary<Guid, int> CalculateCurrentPrices(
        Cart cart,
        IReadOnlyList<Product> products,
        IReadOnlyCollection<Discount> discounts,
        DateTime now)
    {
        var today = DateOnly.FromDateTime(now);
        var prices = cart.Items.ToDictionary(item => item.EntityId, item => item.Price);

        foreach (var product in GetProductsInCart(cart, products))
        {
            var startedDiscounts = discounts
                .Where(discount => discount.ProductIds.Contains(product.Id)
                    && discount.StatusOn(today) != DiscountStatus.Scheduled)
                .ToList();

            if (startedDiscounts.Any(discount => discount.Tiers is not null))
            {
                var activeDiscount = startedDiscounts
                    .FirstOrDefault(discount => discount.StatusOn(today) == DiscountStatus.Active);
                prices[product.EntityId] = activeDiscount?.PriceFor(product.Id, product.Price) ?? product.Price;
            }
        }

        return prices;
    }

    private static CartItemPrice AddValidTier(
        CartItemPrice price,
        IReadOnlyList<Product> products,
        IReadOnlyCollection<Discount> discounts,
        DateTime now)
    {
        var product = products.FirstOrDefault(product => product.EntityId == price.EntityId);
        var discount = product is null ? null : FindActiveTieredDiscount(product, discounts, now);
        if (discount is null)
        {
            return price;
        }

        var takenSeatCount = discount.TakenSeatCount(product!.Id);
        return price with
        {
            TierPercentage = discount.Tiers!.PercentageAfter(takenSeatCount),
            RemainingSeats = discount.Tiers.RemainingSeatsAfter(takenSeatCount)
        };
    }

    // A price the buyer has not seen counts as higher, because they could not agree to it.
    private static void EnsureNoPriceIsHigherThanSeen(
        IReadOnlyList<CartItemPrice> itemPrices,
        IReadOnlyDictionary<Guid, int> seenPrices)
    {
        var allPricesWereSeen = itemPrices.All(item =>
            seenPrices.TryGetValue(item.EntityId, out var seenPrice) && item.OriginalPrice <= seenPrice);

        if (!allPricesWereSeen)
        {
            throw new DomainException("The price of an item in the cart has gone up, so nothing was charged.");
        }
    }

    private static void TakeSeats(
        IReadOnlyList<Product> purchasedProducts,
        IReadOnlyCollection<Discount> discounts,
        DateTime purchasedAt)
    {
        foreach (var product in purchasedProducts)
        {
            FindActiveTieredDiscount(product, discounts, purchasedAt)?.TakeSeat(product.Id);
        }
    }

    private static List<CartItemPrice> CalculateItemPrices(
        Cart cart,
        IReadOnlyDictionary<Guid, int> currentPrices,
        Product? discountedProduct,
        Coupon? coupon,
        GiftCard? giftCard)
    {
        var prices = new List<CartItemPrice>();
        var remainingGiftCardAmount = giftCard?.Amount ?? 0;

        foreach (var item in cart.Items)
        {
            var price = CalculateItemPrice(item, currentPrices[item.EntityId], discountedProduct, coupon, remainingGiftCardAmount);
            prices.Add(price);
            remainingGiftCardAmount -= price.PriceAfterCoupon - price.WalletCharge;
        }

        return prices;
    }

    private static CartItemPrice CalculateItemPrice(
        CartItem item,
        int currentPrice,
        Product? discountedProduct,
        Coupon? coupon,
        int remainingGiftCardAmount)
    {
        var isDiscounted = discountedProduct?.EntityId == item.EntityId;
        var couponDiscount = CalculateCouponDiscount(currentPrice, coupon, isDiscounted);

        var priceAfterCoupon = currentPrice - couponDiscount;

        return new CartItemPrice(
            item.EntityId,
            item.Name,
            currentPrice,
            couponDiscount,
            priceAfterCoupon,
            CalculateWalletCharge(priceAfterCoupon, remainingGiftCardAmount),
            isDiscounted && coupon is not null ? coupon.Id : null);
    }

    private static int CalculateWalletCharge(int amount, int giftCardAmount)
    {
        return amount - Math.Min(amount, giftCardAmount);
    }

    private static int CalculateCouponDiscount(int price, Coupon? coupon, bool isDiscounted)
    {
        if (!isDiscounted)
        {
            return 0;
        }

        return (int)Math.Ceiling(price * coupon!.DiscountPercentage / 100m);
    }

    private static CartPrice CreateCartPrice(
        IReadOnlyList<CartItemPrice> itemPrices,
        int giftCardAmount)
    {
        var totalAfterCoupon = itemPrices.Sum(item => item.PriceAfterCoupon);
        var giftCardCoverage = Math.Min(totalAfterCoupon, giftCardAmount);

        return new CartPrice(
            itemPrices,
            totalAfterCoupon,
            giftCardCoverage,
            totalAfterCoupon - giftCardCoverage,
            Math.Max(giftCardAmount - totalAfterCoupon, 0));
    }

    private static void EnsureBenefitsCanBeUsed(
        Guid userId,
        Coupon? coupon,
        GiftCard? giftCard,
        DateTime calculatedAt)
    {
        coupon?.EnsureCanBeRedeemed(userId, calculatedAt);
        giftCard?.EnsureCanBeRedeemed(userId, calculatedAt);
    }

    private static List<Product> GetProductsInCart(Cart cart, IEnumerable<Product> products)
    {
        return products
            .Where(product => cart.Items.Any(item => item.EntityId == product.EntityId))
            .ToList();
    }

    private static void EnsureProductsAreInOffer(Cart cart, IReadOnlyList<Product> productsInCart)
    {
        var allProductsAreInOffer = cart.Items.All(item =>
            productsInCart.Any(product => product.EntityId == item.EntityId && product.IsInOffer));

        if (!allProductsAreInOffer)
            throw new DomainException("A cart with a product that is not in the offer cannot be purchased.");
    }

    private static List<PurchaseToken> CreatePurchaseTokens(
        Guid userId,
        IReadOnlyList<CartItemPrice> itemPrices,
        IReadOnlyDictionary<Guid, Guid> ownerIds,
        IReadOnlyDictionary<Guid, int> regularPrices,
        DateTime purchasedAt)
    {
        return itemPrices
            .Select(item => new PurchaseToken(
                userId,
                item.EntityId,
                item.Name,
                purchasedAt,
                ownerIds[item.EntityId],
                item.PriceAfterCoupon,
                item.CouponId,
                item.CouponDiscount,
                regularPrices[item.EntityId]))
            .ToList();
    }

    private static Product? FindDiscountedProduct(
        Cart cart,
        IReadOnlyList<Product> products,
        IReadOnlyDictionary<Guid, int> currentPrices,
        Coupon? coupon)
    {
        if (coupon is null) return null;

        var applicableProducts = GetProductsInCart(cart, products)
            .Where(coupon.AppliesTo);

        var discountedProduct = coupon.ProductId is null
            ? FindMostExpensiveProduct(currentPrices, applicableProducts)
            : applicableProducts.FirstOrDefault();

        return discountedProduct
            ?? throw new DomainException("This coupon can't be applied to any of the items in the cart.");
    }

    private static Product? FindMostExpensiveProduct(
        IReadOnlyDictionary<Guid, int> currentPrices,
        IEnumerable<Product> products)
    {
        return products
            .OrderByDescending(product => currentPrices[product.EntityId])
            .FirstOrDefault();
    }
}
