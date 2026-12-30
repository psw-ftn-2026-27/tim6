using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Discounts;

public sealed class Discount : AggregateRoot
{
    public Guid OwnerId { get; private init; }
    // A discount has either one percentage or tiers; the other one is null.
    public int? Percentage { get; private set; }
    public DiscountTiers? Tiers { get; private set; }
    public DiscountPeriod Period { get; private set; } = null!;
    public bool IsEndedEarly { get; private set; }

    private List<Guid> _productIds = [];
    public IReadOnlyList<Guid> ProductIds => _productIds.AsReadOnly();

    private Discount() { }

    public Discount(
        Guid ownerId,
        IReadOnlyCollection<Guid> productIds,
        int percentage,
        DiscountPeriod period,
        DateOnly today) : base(Guid.NewGuid())
    {
        OwnerId = ownerId;
        SetTerms(productIds, percentage, null, period, today);
    }

    public Discount(
        Guid ownerId,
        IReadOnlyCollection<Guid> productIds,
        DiscountTiers tiers,
        DiscountPeriod period,
        DateOnly today) : base(Guid.NewGuid())
    {
        OwnerId = ownerId;
        SetTerms(productIds, null, tiers, period, today);
    }

    public void Change(
        IReadOnlyCollection<Guid> productIds,
        int percentage,
        DiscountPeriod period,
        DateOnly today)
    {
        EnsureIsScheduled(today);
        SetTerms(productIds, percentage, null, period, today);
    }

    public void Change(
        IReadOnlyCollection<Guid> productIds,
        DiscountTiers tiers,
        DiscountPeriod period,
        DateOnly today)
    {
        EnsureIsScheduled(today);
        SetTerms(productIds, null, tiers, period, today);
    }

    public void EnsureCanBeDeleted(DateOnly today)
    {
        EnsureIsScheduled(today);
    }

    public void EnsureCanBeReported(DateOnly today)
    {
        if (StatusOn(today) != DiscountStatus.Ended)
        {
            throw new DomainException("A report exists only for an ended discount.");
        }
    }

    public void EndEarly(DateOnly today)
    {
        if (StatusOn(today) != DiscountStatus.Active)
        {
            throw new DomainException("Only an active discount can be ended early.");
        }

        Period = new DiscountPeriod(Period.Start, today);
        IsEndedEarly = true;
    }

    // The only place that computes a discounted price; rounded down.
    // A tiered discount keeps the regular price until buying with a tiered discount is built.
    public int PriceFor(int regularPrice)
    {
        if (Percentage is null)
        {
            return regularPrice;
        }

        return regularPrice * (100 - Percentage.Value) / 100;
    }

    public DiscountStatus StatusOn(DateOnly today)
    {
        if (IsEndedEarly || today > Period.End)
        {
            return DiscountStatus.Ended;
        }

        if (today < Period.Start)
        {
            return DiscountStatus.Scheduled;
        }

        return DiscountStatus.Active;
    }

    private void SetTerms(
        IReadOnlyCollection<Guid> productIds,
        int? percentage,
        DiscountTiers? tiers,
        DiscountPeriod period,
        DateOnly today)
    {
        if (productIds.Count == 0)
        {
            throw new DomainException("Choose at least one product for the discount.");
        }

        if (percentage is < 1 or > 100)
        {
            throw new DomainException("Enter a discount between 1% and 100%.");
        }

        if (period.Start < today)
        {
            throw new DomainException("A discount cannot start in the past.");
        }

        _productIds = productIds.Distinct().ToList();
        Percentage = percentage;
        Tiers = tiers;
        Period = period;
    }

    private void EnsureIsScheduled(DateOnly today)
    {
        if (StatusOn(today) != DiscountStatus.Scheduled)
        {
            throw new DomainException("A discount can be changed or deleted only before it starts.");
        }
    }
}
