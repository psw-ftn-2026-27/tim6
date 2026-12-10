using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.TravelCollections;

namespace Social.Infrastructure.Persistence.TravelCollections;

internal static class TravelCollectionConfiguration
{
    public static void ConfigureTravelCollections(this ModelBuilder modelBuilder)
    {
        ConfigureTravelCollection(modelBuilder.Entity<TravelCollection>());
    }

    private static void ConfigureTravelCollection(EntityTypeBuilder<TravelCollection> builder)
    {
        builder.ToTable("TravelCollections");
        builder.Property(collection => collection.Name).HasMaxLength(200);
        builder.PrimitiveCollection(collection => collection.Tags)
            .HasField("_tags")
            .ElementType(tag => tag.HasConversion<string>());
        builder.Property(collection => collection.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(collection => new { collection.AuthorId, collection.TourId })
            .IsUnique();
    }
}
