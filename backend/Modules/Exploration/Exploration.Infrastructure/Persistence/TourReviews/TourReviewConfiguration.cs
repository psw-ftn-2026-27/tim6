using Exploration.Domain.TourReviews;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exploration.Infrastructure.Persistence.TourReviews;

internal static class TourReviewConfiguration
{
    public static void ConfigureTourReviews(this ModelBuilder modelBuilder)
    {
        ConfigureTourReview(modelBuilder.Entity<TourReview>());
    }

    private static void ConfigureTourReview(EntityTypeBuilder<TourReview> builder)
    {
        builder.HasIndex(review => new { review.TourId, review.TouristId }).IsUnique();

        builder.OwnsOne(review => review.Rating);
    }
}
