using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.ActivityProposals;

namespace Social.Infrastructure.Persistence.ActivityProposals;

internal static class ActivityProposalConfiguration
{
    public static void ConfigureActivityProposals(this ModelBuilder modelBuilder)
    {
        ConfigureActivityProposal(modelBuilder.Entity<ActivityProposal>());
    }

    private static void ConfigureActivityProposal(EntityTypeBuilder<ActivityProposal> builder)
    {
        builder.ToTable("ActivityProposals");

        builder.OwnsOne(proposal => proposal.Location, location =>
        {
            location.Property(place => place.Name).HasMaxLength(200);
        });

        builder.OwnsMany(proposal => proposal.Votes, votes =>
        {
            votes.ToJson();
        });

        // The unique index leads with TripId, so it also serves lookups by trip alone. Proposed locations
        // have no TourId, and PostgreSQL does not treat missing values as equal, so they are not limited.
        builder.HasIndex(proposal => new { proposal.TripId, proposal.TourId })
            .IsUnique();
    }
}
