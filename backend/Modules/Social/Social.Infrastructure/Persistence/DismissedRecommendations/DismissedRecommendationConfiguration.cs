using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.DismissedRecommendations;

namespace Social.Infrastructure.Persistence.DismissedRecommendations;

internal static class DismissedRecommendationConfiguration
{
    public static void ConfigureDismissedRecommendations(this ModelBuilder modelBuilder)
    {
        ConfigureDismissedRecommendation(modelBuilder.Entity<DismissedRecommendation>());
    }

    private static void ConfigureDismissedRecommendation(EntityTypeBuilder<DismissedRecommendation> builder)
    {
        builder.ToTable("DismissedRecommendations");
        builder.Property(dismissed => dismissed.Id).ValueGeneratedNever();

        // The unique index leads with DismisserId, so it also serves lookups by the dismisser alone.
        builder.HasIndex(dismissed => new { dismissed.DismisserId, dismissed.DismissedUserId })
            .IsUnique()
            .HasDatabaseName("IX_DismissedRecommendations_DismisserId_DismissedUserId");
    }
}
