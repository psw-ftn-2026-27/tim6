using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Discounts;

namespace Payment.Infrastructure.Persistence.Discounts;

internal static class DiscountConfiguration
{
    public static void ConfigureDiscounts(this ModelBuilder modelBuilder)
    {
        ConfigureDiscount(modelBuilder.Entity<Discount>());
    }

    private static void ConfigureDiscount(EntityTypeBuilder<Discount> builder)
    {
        builder.PrimitiveCollection(discount => discount.ProductIds);
        builder.OwnsOne(discount => discount.Period);
        builder.OwnsOne(discount => discount.Tiers, tiers =>
        {
            tiers.ToJson();
            tiers.OwnsMany(discountTiers => discountTiers.Items);
        });
    }
}
