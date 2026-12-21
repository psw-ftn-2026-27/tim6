using Payment.Application.DiscountAuthoring;
using Shared.Domain;

namespace Payment.Application.Discounts;

public interface IDiscountReadRepository
{
    Task<PageResult<DiscountDto>> GetOwnedPageAsync(Guid ownerId, DateOnly today, int page, int pageSize);}
