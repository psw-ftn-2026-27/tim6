using Games.Domain.TeamInvitations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.TeamInvitations;

internal static class TeamInvitationConfiguration
{
    public static void ConfigureTeamInvitations(this ModelBuilder modelBuilder)
    {
        ConfigureTeamInvitation(modelBuilder.Entity<TeamInvitation>());
    }

    private static void ConfigureTeamInvitation(EntityTypeBuilder<TeamInvitation> builder)
    {
        builder.ToTable("TeamInvitations");
        // One active invitation per team, so a second invitation sent at the same moment fails (P1).
        builder.HasIndex(invitation => invitation.TeamId)
            .IsUnique()
            .HasFilter("\"Status\" = 'Active'");
        builder.Property(invitation => invitation.Status).HasConversion<string>().HasMaxLength(30);
        // Of two requests that loaded the same invitation, only the first is saved.
        builder.Property(invitation => invitation.Version).IsConcurrencyToken();
        builder.PrimitiveCollection(invitation => invitation.InvitedIds);
        builder.Ignore(invitation => invitation.ExpiresAt);

        builder.OwnsMany(invitation => invitation.Responses, responses =>
        {
            responses.ToJson();
        });
    }
}
