using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.Audiences;

namespace Social.Infrastructure.Persistence.Audiences;

internal static class AudienceMembershipConfiguration
{
    public static void ConfigureAudienceMemberships(this ModelBuilder modelBuilder)
    {
        ConfigureAudienceMembership(modelBuilder.Entity<AudienceMembership>());
    }

    private static void ConfigureAudienceMembership(EntityTypeBuilder<AudienceMembership> builder)
    {
        builder.ToTable("AudienceMemberships");
        builder.Property(membership => membership.Id).ValueGeneratedNever();

        // A tourist who left can join again, so only the active membership is unique.
        builder.HasIndex(membership => new { membership.TouristId, membership.AuthorId })
            .IsUnique()
            .HasFilter("\"LeftAt\" IS NULL");
    }
}
