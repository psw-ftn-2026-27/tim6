using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.DiscountAuthoring;
using Payment.Application.Products;
using Shared.Api;
using Shared.Domain;

namespace Payment.Api;

[ApiController]
[Route("api/payment/discounts")]
[Authorize(Roles = "explorer")]
public sealed class DiscountAuthoringController : ControllerBase
{
    private readonly DiscountAuthoringService _discountAuthoringService;
    private readonly DiscountAuthoringQueries _discountAuthoringQueries;

    public DiscountAuthoringController(
        DiscountAuthoringService discountAuthoringService,
        DiscountAuthoringQueries discountAuthoringQueries)
    {
        _discountAuthoringService = discountAuthoringService;
        _discountAuthoringQueries = discountAuthoringQueries;
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(SaveDiscountDto dto)
    {
        return await _discountAuthoringService.CreateDiscountAsync(User.GetUserId(), dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Change(Guid id, SaveDiscountDto dto)
    {
        await _discountAuthoringService.ChangeDiscountAsync(User.GetUserId(), id, dto);
        return NoContent();
    }

    [HttpPost("tiered")]
    public async Task<ActionResult<Guid>> CreateTiered(SaveTieredDiscountDto dto)
    {
        return await _discountAuthoringService.CreateTieredDiscountAsync(User.GetUserId(), dto);
    }

    [HttpPut("{id:guid}/tiered")]
    public async Task<ActionResult> ChangeTiered(Guid id, SaveTieredDiscountDto dto)
    {
        await _discountAuthoringService.ChangeTieredDiscountAsync(User.GetUserId(), id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _discountAuthoringService.DeleteDiscountAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpPost("{id:guid}/end-early")]
    public async Task<ActionResult> EndEarly(Guid id)
    {
        await _discountAuthoringService.EndDiscountEarlyAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<PageResult<DiscountDto>>> GetMyDiscounts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return await _discountAuthoringQueries.GetMyDiscountsAsync(User.GetUserId(), page, pageSize);
    }

    [HttpGet("{id:guid}/report")]
    public async Task<ActionResult<DiscountReportDto>> GetReport(Guid id)
    {
        return await _discountAuthoringQueries.GetDiscountReportAsync(User.GetUserId(), id);
    }

    [HttpGet("products")]
    public async Task<ActionResult<List<ProductDto>>> GetMyProductsInOffer()
    {
        return await _discountAuthoringQueries.GetMyProductsInOfferAsync(User.GetUserId());
    }
}
