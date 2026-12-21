using Games.Domain.SpotSuggestions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.SpotSuggestions;

internal static class SpotSuggestionConfiguration
{
    public static void ConfigureSpotSuggestions(this ModelBuilder modelBuilder)
    {
        ConfigureSpotSuggestion(modelBuilder.Entity<SpotSuggestion>());
    }

    private static void ConfigureSpotSuggestion(EntityTypeBuilder<SpotSuggestion> builder)
    {
        builder.ToTable("SpotSuggestions");
        builder.HasIndex(suggestion => suggestion.AuthorId);
        builder.Property(suggestion => suggestion.Category).HasConversion<string>().HasMaxLength(20);
        builder.Property(suggestion => suggestion.Status).HasConversion<string>().HasMaxLength(20);

        builder.OwnsOne(suggestion => suggestion.Location);
        builder.OwnsOne(suggestion => suggestion.ApprovalAward);
        builder.PrimitiveCollection(suggestion => suggestion.Photos)
            .HasField("_photos");
        builder.OwnsMany(suggestion => suggestion.Clues, clues =>
        {
            clues.ToJson();
        });
    }
}
