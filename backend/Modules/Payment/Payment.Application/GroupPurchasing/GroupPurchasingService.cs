using Identity.Contracts;
using Payment.Application.Discounts;
using Payment.Application.GiftCards;
using Payment.Application.GroupPurchases;
using Payment.Application.Products;
using Payment.Application.PurchaseTokens;
using Payment.Application.Wallets;
using Payment.Domain.Carts;
using Payment.Domain.GiftCards;
using Payment.Domain.GroupPurchases;
using Payment.Domain.Products;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Application.GroupPurchasing;

public sealed class GroupPurchasingService
{
    private readonly IGroupPurchaseRepository _groupPurchaseRepository;
    private readonly IProductRepository _productRepository;
    private readonly IDiscountRepository _discountRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IGiftCardRepository _giftCardRepository;
    private readonly IPurchaseTokenRepository _purchaseTokenRepository;
    private readonly IIdentityApi _identityApi;
    private readonly GroupPurchaseOpener _groupPurchaseOpener;
    private readonly ShareIssuer _shareIssuer;
    private readonly CartCheckout _cartCheckout;
    private readonly IUnitOfWork _unitOfWork;

    public GroupPurchasingService(
        IGroupPurchaseRepository groupPurchaseRepository,
        IProductRepository productRepository,
        IDiscountRepository discountRepository,
        IWalletRepository walletRepository,
        IGiftCardRepository giftCardRepository,
        IPurchaseTokenRepository purchaseTokenRepository,
        IIdentityApi identityApi,
        GroupPurchaseOpener groupPurchaseOpener,
        ShareIssuer shareIssuer,
        CartCheckout cartCheckout,
        IUnitOfWork unitOfWork)
    {
        _groupPurchaseRepository = groupPurchaseRepository;
        _productRepository = productRepository;
        _discountRepository = discountRepository;
        _walletRepository = walletRepository;
        _giftCardRepository = giftCardRepository;
        _purchaseTokenRepository = purchaseTokenRepository;
        _identityApi = identityApi;
        _groupPurchaseOpener = groupPurchaseOpener;
        _shareIssuer = shareIssuer;
        _cartCheckout = cartCheckout;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> OpenAsync(Guid organizerId, OpenGroupPurchaseDto dto)
    {
        var now = DateTime.UtcNow;
        var product = await GetProductAsync(dto.ProductId);
        var isAlreadyPurchased = await _purchaseTokenRepository.ExistsAsync(organizerId, product.EntityId);
        var share = await IssueShareAsync(organizerId, product, dto.Amount, dto.GiftCardId, now);

        var groupPurchase = _groupPurchaseOpener.Open(
            organizerId, product, dto.Deadline, share, isAlreadyPurchased, now);
        _groupPurchaseRepository.Add(groupPurchase);

        await _unitOfWork.SaveChangesAsync();
        return groupPurchase.Id;
    }

    public async Task AddParticipantAsync(Guid userId, Guid groupPurchaseId, AddParticipantDto dto)
    {
        var groupPurchase = await GetGroupPurchaseAsync(groupPurchaseId);
        var friend = await _identityApi.GetUserByEmailAsync(dto.Email)
            ?? throw new NotFoundException("No user exists with that email.");
        var product = await GetProductAsync(groupPurchase.ProductId);
        var isAlreadyPurchased = await _purchaseTokenRepository.ExistsAsync(friend.UserId, product.EntityId);

        groupPurchase.AddParticipant(userId, friend.UserId, isAlreadyPurchased, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ContributeAsync(Guid userId, Guid groupPurchaseId, ContributeDto dto)
    {
        var now = DateTime.UtcNow;
        var groupPurchase = await GetGroupPurchaseAsync(groupPurchaseId);
        var product = await GetProductAsync(groupPurchase.ProductId);
        var share = await IssueShareAsync(userId, product, dto.Amount, dto.GiftCardId, now);

        groupPurchase.Contribute(userId, share, now);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CompleteAsync(Guid userId, Guid groupPurchaseId)
    {
        var groupPurchase = await GetGroupPurchaseAsync(groupPurchaseId);
        var product = await GetProductAsync(groupPurchase.ProductId);
        var productDiscounts = await _discountRepository.GetByAnyProductAsync([product.Id]);
        var participantIds = groupPurchase.Participants.Select(participant => participant.UserId).ToList();
        var wallets = await GetWalletsAsync(participantIds, product.OwnerId);
        var giftCards = await _giftCardRepository.GetByIdsAsync(GetChosenGiftCardIds(groupPurchase));
        var earlierPurchases = await _purchaseTokenRepository.GetByUserIdsAndEntityIdAsync(
            participantIds, product.EntityId);

        var tokens = _cartCheckout.PurchaseForGroup(
            groupPurchase, userId, product, productDiscounts, wallets, giftCards, earlierPurchases, DateTime.UtcNow);
        foreach (var token in tokens)
            _purchaseTokenRepository.Add(token);

        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Share> IssueShareAsync(
        Guid userId,
        Product product,
        int amount,
        Guid? giftCardId,
        DateTime now)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(userId)
            ?? throw new NotFoundException("You must open a wallet before continuing.");
        var giftCard = await GetGiftCardAsync(giftCardId);

        return _shareIssuer.Issue(amount, product, wallet, giftCard, now);
    }

    private async Task<List<Wallet>> GetWalletsAsync(IReadOnlyList<Guid> participantIds, Guid authorId)
    {
        var wallets = await _walletRepository.GetByUserIdsAsync([.. participantIds, authorId]);

        if (wallets.All(wallet => wallet.UserId != authorId))
        {
            var authorWallet = new Wallet(authorId);
            _walletRepository.Add(authorWallet);
            wallets.Add(authorWallet);
        }

        return wallets;
    }

    private async Task<GroupPurchase> GetGroupPurchaseAsync(Guid id)
    {
        return await _groupPurchaseRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Group purchase {id} does not exist.");
    }

    private async Task<Product> GetProductAsync(Guid id)
    {
        var products = await _productRepository.GetByIdsAsync([id]);
        return products.SingleOrDefault()
            ?? throw new NotFoundException($"Product {id} does not exist.");
    }

    private async Task<GiftCard?> GetGiftCardAsync(Guid? id)
    {
        if (id is null) return null;
        return await _giftCardRepository.GetByIdAsync(id.Value)
            ?? throw new NotFoundException("Gift card does not exist.");
    }

    private static List<Guid> GetChosenGiftCardIds(GroupPurchase groupPurchase)
    {
        return groupPurchase.Participants
            .Select(participant => participant.Share?.GiftCardId)
            .OfType<Guid>()
            .ToList();
    }
}
