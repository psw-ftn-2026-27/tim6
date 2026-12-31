using Payment.Application.Products;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;

namespace Payment.Application.GroupPriceAuthoring;

public sealed class GroupPriceAuthoringService
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GroupPriceAuthoringService(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task SetGroupPriceScaleAsync(Guid userId, Guid productId, SetGroupPriceScaleDto dto)
    {
        var product = await GetProductAsync(productId);
        var scale = new GroupPriceScale(
            dto.Tiers.Select(tier => new GroupPriceTier(tier.MinParticipants, tier.Percentage)).ToList());

        product.SetGroupPriceScale(userId, scale);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveGroupPriceScaleAsync(Guid userId, Guid productId)
    {
        var product = await GetProductAsync(productId);

        product.RemoveGroupPriceScale(userId);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Product> GetProductAsync(Guid id)
    {
        var products = await _productRepository.GetByIdsAsync([id]);
        return products.SingleOrDefault()
            ?? throw new NotFoundException($"Product {id} does not exist.");
    }
}
