using Identity.Contracts;
using Payment.Application.Discounts;
using Payment.Application.GiftCards;
using Payment.Application.GroupPurchases;
using Payment.Application.Products;
using Payment.Application.PurchaseTokens;
using Payment.Application.Wallets;
using Payment.Domain.Carts;
using Payment.Domain.GroupPurchases;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;

namespace Payment.Application.GroupPurchasing;

public sealed class GroupPurchasingQueries
{
    private readonly IGroupPurchaseReadRepository _groupPurchaseReadRepository;
    private readonly IGroupPurchaseRepository _groupPurchaseRepository;
    private readonly IProductRepository _productRepository;
    private readonly IDiscountRepository _discountRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IGiftCardRepository _giftCardRepository;
    private readonly IPurchaseTokenRepository _purchaseTokenRepository;
    private readonly IIdentityApi _identityApi;
    private readonly CartCheckout _cartCheckout;

    public GroupPurchasingQueries(
        IGroupPurchaseReadRepository groupPurchaseReadRepository,
        IGroupPurchaseRepository groupPurchaseRepository,
        IProductRepository productRepository,
        IDiscountRepository discountRepository,
        IWalletRepository walletRepository,
        IGiftCardRepository giftCardRepository,
        IPurchaseTokenRepository purchaseTokenRepository,
        IIdentityApi identityApi,
        CartCheckout cartCheckout)
    {
        _groupPurchaseReadRepository = groupPurchaseReadRepository;
        _groupPurchaseRepository = groupPurchaseRepository;
        _productRepository = productRepository;
        _discountRepository = discountRepository;
        _walletRepository = walletRepository;
        _giftCardRepository = giftCardRepository;
        _purchaseTokenRepository = purchaseTokenRepository;
        _identityApi = identityApi;
        _cartCheckout = cartCheckout;
    }

    public Task<List<GroupPurchaseSummaryDto>> GetMineAsync(Guid userId)
    {
        return _groupPurchaseReadRepository.GetByParticipantAsync(userId, DateTime.UtcNow);
    }

    public async Task<GroupPurchaseDetailsDto> GetByIdAsync(Guid userId, Guid groupPurchaseId)
    {
        var now = DateTime.UtcNow;
        var groupPurchase = await GetForParticipantAsync(userId, groupPurchaseId);
        var product = (await _productRepository.GetByIdsAsync([groupPurchase.ProductId])).Single();
        var status = groupPurchase.StatusAt(now);
        var coveredAmount = groupPurchase.Participants.Sum(participant => participant.Share?.Amount ?? 0);

        // A completed purchase was paid with shares equal to its group price; a discount that
        // changed since then must not change the price it shows.
        var groupPrice = status == GroupPurchaseStatus.Completed
            ? coveredAmount
            : await CalculateGroupPriceAsync(groupPurchase, product, now);

        // Obstacles to completion mean something only while the purchase can still be completed:
        // afterwards every participant owns the tour and has used the chosen gift card.
        var isOpen = status == GroupPurchaseStatus.Open;
        var userIdsWithoutCoverage = isOpen ? await GetUserIdsWithoutCoverageAsync(groupPurchase, now) : [];
        var userIdsWithTour = isOpen ? await GetUserIdsWithTourAsync(groupPurchase, product) : [];

        var users = await _identityApi.GetUsersByIdsAsync(GetParticipantIds(groupPurchase));
        var participants = groupPurchase.Participants
            .Select(participant => new GroupPurchaseParticipantDto(
                participant.UserId,
                users.GetValueOrDefault(participant.UserId)?.Email,
                participant.Share?.Amount,
                userIdsWithoutCoverage.Contains(participant.UserId),
                userIdsWithTour.Contains(participant.UserId)))
            .ToList();

        return new GroupPurchaseDetailsDto(
            groupPurchase.Id,
            product.Name,
            groupPrice,
            coveredAmount,
            groupPurchase.Deadline,
            status,
            groupPurchase.OrganizerId == userId,
            groupPurchase.Participants.Single(participant => participant.UserId == userId).Share?.GiftCardId,
            participants);
    }

    private async Task<GroupPurchase> GetForParticipantAsync(Guid userId, Guid groupPurchaseId)
    {
        var groupPurchase = await _groupPurchaseRepository.GetByIdAsync(groupPurchaseId);
        if (groupPurchase is null || groupPurchase.Participants.All(participant => participant.UserId != userId))
        {
            throw new NotFoundException($"Group purchase {groupPurchaseId} does not exist.");
        }

        return groupPurchase;
    }

    private async Task<int> CalculateGroupPriceAsync(GroupPurchase groupPurchase, Product product, DateTime now)
    {
        var productDiscounts = await _discountRepository.GetByAnyProductAsync([product.Id]);
        return _cartCheckout
            .CalculateGroupPrice(product, productDiscounts, groupPurchase.GroupSize(), DateOnly.FromDateTime(now))
            .Total;
    }

    private async Task<List<Guid>> GetUserIdsWithoutCoverageAsync(GroupPurchase groupPurchase, DateTime now)
    {
        var wallets = await _walletRepository.GetByUserIdsAsync(GetParticipantIds(groupPurchase));
        var giftCardIds = groupPurchase.Participants
            .Select(participant => participant.Share?.GiftCardId)
            .OfType<Guid>()
            .ToList();
        var giftCards = await _giftCardRepository.GetByIdsAsync(giftCardIds);

        return _cartCheckout.ParticipantsWithoutCoverage(groupPurchase, wallets, giftCards, now)
            .Select(participant => participant.UserId)
            .ToList();
    }

    private async Task<List<Guid>> GetUserIdsWithTourAsync(GroupPurchase groupPurchase, Product product)
    {
        var tokens = await _purchaseTokenRepository.GetByUserIdsAndEntityIdAsync(
            GetParticipantIds(groupPurchase), product.EntityId);
        return tokens.Select(token => token.UserId).ToList();
    }

    private static List<Guid> GetParticipantIds(GroupPurchase groupPurchase)
    {
        return groupPurchase.Participants.Select(participant => participant.UserId).ToList();
    }
}
