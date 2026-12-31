using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Discounts;

namespace Payment.Infrastructure.Persistence.Discounts;

internal static class DiscountConfiguration
{
    public static void ConfigureDiscounts(this ModelBuilder modelBuilder)
    {
        ConfigureDiscount(modelBuilder.Entity<Discount>());
        ConfigureTakenSeat(modelBuilder.Entity<TakenSeat>());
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

        builder.HasMany(discount => discount.TakenSeats)
            .WithOne()
            .HasForeignKey("DiscountId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(discount => discount.TakenSeats).AutoInclude();
    }

    private static void ConfigureTakenSeat(EntityTypeBuilder<TakenSeat> builder)
    {
        builder.ToTable("DiscountTakenSeats");
        builder.Property(seat => seat.Id).ValueGeneratedNever();

        // Two buyers purchasing at the same time cannot take the same seat.
        builder.HasIndex("DiscountId", nameof(TakenSeat.ProductId), nameof(TakenSeat.Number)).IsUnique();
    }
}
