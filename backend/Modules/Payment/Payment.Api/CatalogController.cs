using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Catalog;
using Shared.Domain;

namespace Payment.Api;

[ApiController]
[Route("api/payment/products")]
[Authorize]
public sealed class CatalogController : ControllerBase
{
    private readonly CatalogQueries _catalogQueries;

    public CatalogController(CatalogQueries catalogQueries)
    {
        _catalogQueries = catalogQueries;
    }

    [HttpGet("offer")]
    public async Task<ActionResult<PageResult<OfferProductDto>>> GetOffer(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool onlyDiscounted = false,
        [FromQuery] bool orderByDiscount = false)
    {
        return await _catalogQueries.GetOfferAsync(page, pageSize, onlyDiscounted, orderByDiscount);
    }
}
