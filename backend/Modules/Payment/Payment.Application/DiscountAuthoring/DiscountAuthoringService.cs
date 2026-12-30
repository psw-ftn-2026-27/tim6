using Payment.Application.Carts;
using Payment.Application.Discounts;
using Payment.Application.Products;
using Payment.Domain.Carts;
using Payment.Domain.Discounts;
using Shared.Contracts.Jobs;
using Shared.Domain.Exceptions;

namespace Payment.Application.DiscountAuthoring;

public sealed class DiscountAuthoringService
{
    private readonly IDiscountRepository _discountRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICartRepository _cartRepository;
    private readonly DiscountConflictChecker _conflictChecker;
    private readonly CartRepricer _cartRepricer;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJobScheduler _jobs;

    public DiscountAuthoringService(
        IDiscountRepository discountRepository,
        IProductRepository productRepository,
        ICartRepository cartRepository,
        DiscountConflictChecker conflictChecker,
        CartRepricer cartRepricer,
        IUnitOfWork unitOfWork,
        IJobScheduler jobs)
    {
        _discountRepository = discountRepository;
        _productRepository = productRepository;
        _cartRepository = cartRepository;
        _conflictChecker = conflictChecker;
        _cartRepricer = cartRepricer;
        _unitOfWork = unitOfWork;
        _jobs = jobs;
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
        await ScheduleJobsAsync(discount);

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
        await ScheduleJobsAsync(discount);
    }

    public async Task<Guid> CreateTieredDiscountAsync(Guid ownerId, SaveTieredDiscountDto dto)
    {
        var ownerProducts = await _productRepository.GetByOwnerIdAsync(ownerId);
        var otherDiscounts = await _discountRepository.GetByAnyProductAsync(dto.ProductIds);

        var discount = new Discount(
            ownerId,
            dto.ProductIds,
            CreateTiers(dto.Tiers),
            new DiscountPeriod(dto.Start, dto.End),
            Today());
        _conflictChecker.EnsureProductsAreOwnedAndInOffer(discount, ownerProducts);
        _conflictChecker.EnsureNoOverlap(discount, otherDiscounts);
        _discountRepository.Add(discount);

        await _unitOfWork.SaveChangesAsync();
        await ScheduleJobsAsync(discount);

        return discount.Id;
    }

    public async Task ChangeTieredDiscountAsync(Guid ownerId, Guid discountId, SaveTieredDiscountDto dto)
    {
        var discount = await GetOwnedDiscountAsync(ownerId, discountId);
        var ownerProducts = await _productRepository.GetByOwnerIdAsync(ownerId);
        var otherDiscounts = await _discountRepository.GetByAnyProductAsync(dto.ProductIds);

        discount.Change(
            dto.ProductIds,
            CreateTiers(dto.Tiers),
            new DiscountPeriod(dto.Start, dto.End),
            Today());
        _conflictChecker.EnsureProductsAreOwnedAndInOffer(discount, ownerProducts);
        _conflictChecker.EnsureNoOverlap(discount, otherDiscounts);

        await _unitOfWork.SaveChangesAsync();
        await ScheduleJobsAsync(discount);
    }

    public async Task DeleteDiscountAsync(Guid ownerId, Guid discountId)
    {
        var discount = await GetOwnedDiscountAsync(ownerId, discountId);

        discount.EnsureCanBeDeleted(Today());
        _discountRepository.Remove(discount);

        await _unitOfWork.SaveChangesAsync();
        await _jobs.CancelAsync(DiscountJobs.Start, discountId);
        await _jobs.CancelAsync(DiscountJobs.End, discountId);
    }

    public async Task EndDiscountEarlyAsync(Guid ownerId, Guid discountId)
    {
        var discount = await GetOwnedDiscountAsync(ownerId, discountId);
        var products = await _productRepository.GetByIdsAsync(discount.ProductIds);
        var carts = await _cartRepository.GetWithAnyEntityAsync(products.Select(product => product.EntityId).ToList());

        discount.EndEarly(Today());
        _cartRepricer.EndDiscount(products, carts);

        await _unitOfWork.SaveChangesAsync();
        await _jobs.CancelAsync(DiscountJobs.End, discountId);
    }

    // A discount is valid through its whole end day, so the end job runs at the start of the next day.
    private async Task ScheduleJobsAsync(Discount discount)
    {
        await _jobs.ScheduleAsync(DiscountJobs.Start, discount.Id, StartOfDay(discount.Period.Start));
        await _jobs.ScheduleAsync(DiscountJobs.End, discount.Id, StartOfDay(discount.Period.End.AddDays(1)));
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

    private static DiscountTiers CreateTiers(DiscountTiersDto dto)
    {
        return new DiscountTiers(
            dto.Items.Select(item => new DiscountTier(item.BuyerCount, item.Percentage)).ToList(),
            dto.RemainingPercentage);
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);

    private static DateTime StartOfDay(DateOnly day) => day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
}
