using Games.Domain.TeamOffers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.TeamOffers;

internal static class TeamOfferConfiguration
{
    public static void ConfigureTeamOffers(this ModelBuilder modelBuilder)
    {
        ConfigureTeamOffer(modelBuilder.Entity<TeamOffer>());
    }

    private static void ConfigureTeamOffer(EntityTypeBuilder<TeamOffer> builder)
    {
        builder.ToTable("TeamOffers");
        // One offer per run, so a second first acceptance at the same moment fails.
        builder.HasIndex(offer => offer.RunId).IsUnique();
        builder.Property(offer => offer.HuntName).HasMaxLength(200);
        // Of two requests that loaded the same offer, only the first is saved.
        builder.Property(offer => offer.Version).IsConcurrencyToken();
        builder.PrimitiveCollection(offer => offer.RunMembers);
        builder.Ignore(offer => offer.ClosesAt);

        builder.OwnsMany(offer => offer.Acceptances, acceptances =>
        {
            acceptances.ToJson();
        });
    }
}
