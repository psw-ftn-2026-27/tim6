using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.Audiences;

namespace Social.Infrastructure.Persistence.Audiences;

internal static class DeclinedAudienceOfferConfiguration
{
    public static void ConfigureDeclinedAudienceOffers(this ModelBuilder modelBuilder)
    {
        ConfigureDeclinedAudienceOffer(modelBuilder.Entity<DeclinedAudienceOffer>());
    }

    private static void ConfigureDeclinedAudienceOffer(EntityTypeBuilder<DeclinedAudienceOffer> builder)
    {
        builder.ToTable("DeclinedAudienceOffers");
        builder.Property(declined => declined.Id).ValueGeneratedNever();

        // The unique index leads with TouristId, so it also serves lookups by the tourist alone.
        builder.HasIndex(declined => new { declined.TouristId, declined.AuthorId, declined.TourCompletedAt })
            .IsUnique();
    }
}
