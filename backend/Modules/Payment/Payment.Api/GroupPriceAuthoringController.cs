using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.GroupPriceAuthoring;
using Payment.Application.Products;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/products")]
[Authorize(Roles = "explorer")]
public sealed class GroupPriceAuthoringController : ControllerBase
{
    private readonly GroupPriceAuthoringService _groupPriceAuthoringService;
    private readonly GroupPriceAuthoringQueries _groupPriceAuthoringQueries;

    public GroupPriceAuthoringController(
        GroupPriceAuthoringService groupPriceAuthoringService,
        GroupPriceAuthoringQueries groupPriceAuthoringQueries)
    {
        _groupPriceAuthoringService = groupPriceAuthoringService;
        _groupPriceAuthoringQueries = groupPriceAuthoringQueries;
    }

    [HttpPut("{id:guid}/group-price-scale")]
    public async Task<ActionResult> SetGroupPriceScale(Guid id, SetGroupPriceScaleDto dto)
    {
        await _groupPriceAuthoringService.SetGroupPriceScaleAsync(User.GetUserId(), id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}/group-price-scale")]
    public async Task<ActionResult> RemoveGroupPriceScale(Guid id)
    {
        await _groupPriceAuthoringService.RemoveGroupPriceScaleAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpGet("group-prices")]
    public async Task<ActionResult<List<ProductGroupPricesDto>>> GetMyGroupPrices()
    {
        return await _groupPriceAuthoringQueries.GetMyGroupPricesAsync(User.GetUserId());
    }

    [HttpGet("without-group-price")]
    public async Task<ActionResult<List<ProductDto>>> GetMyProductsWithoutGroupPrice()
    {
        return await _groupPriceAuthoringQueries.GetMyProductsWithoutGroupPriceAsync(User.GetUserId());
    }
}
