using Payment.Application.Discounts;
using Payment.Application.Products;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;

namespace Payment.Application.DiscountAuthoring;

public sealed class DiscountAuthoringService
{
    private readonly IDiscountRepository _discountRepository;
    private readonly IProductRepository _productRepository;
    private readonly DiscountConflictChecker _conflictChecker;
    private readonly IUnitOfWork _unitOfWork;

    public DiscountAuthoringService(
        IDiscountRepository discountRepository,
        IProductRepository productRepository,
        DiscountConflictChecker conflictChecker,
        IUnitOfWork unitOfWork)
    {
        _discountRepository = discountRepository;
        _productRepository = productRepository;
        _conflictChecker = conflictChecker;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> CreateDiscountAsync(Guid ownerId, SaveDiscountDto dto)
    {
        var ownerProducts = await _productRepository.GetByOwnerIdAsync(ownerId);
        var otherDiscounts = await _discountRepository.GetByAnyProductAsync(dto.ProductIds);

        var discount = new Discount(
            ownerId,
            dto.ProductIds,
            dto.Percentage,
            new DiscountPeriod(dto.Start, dto.End),
            Today());
        _conflictChecker.EnsureProductsAreOwnedAndInOffer(discount, ownerProducts);
        _conflictChecker.EnsureNoOverlap(discount, otherDiscounts);
        _discountRepository.Add(discount);

        await _unitOfWork.SaveChangesAsync();

        return discount.Id;
    }

    public async Task ChangeDiscountAsync(Guid ownerId, Guid discountId, SaveDiscountDto dto)
    {
        var discount = await GetOwnedDiscountAsync(ownerId, discountId);
        var ownerProducts = await _productRepository.GetByOwnerIdAsync(ownerId);
        var otherDiscounts = await _discountRepository.GetByAnyProductAsync(dto.ProductIds);

        discount.Change(
            dto.ProductIds,
            dto.Percentage,
            new DiscountPeriod(dto.Start, dto.End),
            Today());
        _conflictChecker.EnsureProductsAreOwnedAndInOffer(discount, ownerProducts);
        _conflictChecker.EnsureNoOverlap(discount, otherDiscounts);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteDiscountAsync(Guid ownerId, Guid discountId)
    {
        var discount = await GetOwnedDiscountAsync(ownerId, discountId);

        discount.EnsureCanBeDeleted(Today());
        _discountRepository.Remove(discount);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task EndDiscountEarlyAsync(Guid ownerId, Guid discountId)
    {
        var discount = await GetOwnedDiscountAsync(ownerId, discountId);

        discount.EndEarly(Today());

        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Discount> GetOwnedDiscountAsync(Guid ownerId, Guid discountId)
    {
        var discount = await _discountRepository.GetByIdAsync(discountId);
        if (discount is null || discount.OwnerId != ownerId)
        {
            throw new NotFoundException($"Discount {discountId} does not exist.");
        }
        return discount;
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);
}
