using Exploration.Domain.LocationSearches;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exploration.Infrastructure.Persistence.LocationSearches;

internal static class LocationSearchConfiguration
{
    public static void ConfigureLocationSearches(this ModelBuilder modelBuilder)
    {
        ConfigureLocationSearch(modelBuilder.Entity<LocationSearch>());
    }

    private static void ConfigureLocationSearch(EntityTypeBuilder<LocationSearch> builder)
    {
        builder.OwnsOne(search => search.Center);
        builder.OwnsOne(search => search.Radius);

        builder.OwnsOne(search => search.Filters, filters =>
        {
            filters.PrimitiveCollection(filter => filter.Difficulties)
                .ElementType(difficulty => difficulty.HasConversion<string>());
            filters.PrimitiveCollection(filter => filter.Tags);
            filters.OwnsOne(filter => filter.PriceRange);
            filters.Navigation(filter => filter.PriceRange).IsRequired();
        });
    }
}
