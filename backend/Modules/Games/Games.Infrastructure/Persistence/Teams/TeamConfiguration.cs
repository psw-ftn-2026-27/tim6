using Games.Domain.Teams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.Teams;

internal static class TeamConfiguration
{
    public static void ConfigureTeams(this ModelBuilder modelBuilder)
    {
        ConfigureTeam(modelBuilder.Entity<Team>());
        ConfigureTeamMember(modelBuilder.Entity<TeamMember>());
    }

    private static void ConfigureTeam(EntityTypeBuilder<Team> builder)
    {
        builder.ToTable("Teams");

        builder.OwnsOne(team => team.Name, name =>
        {
            name.Property(teamName => teamName.Value).HasColumnName("Name").HasMaxLength(TeamName.MaxLength);
        });

        builder.HasMany(team => team.Members)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(team => team.Members).AutoInclude();
    }

    private static void ConfigureTeamMember(EntityTypeBuilder<TeamMember> builder)
    {
        builder.ToTable("TeamMembers");
        builder.Property(member => member.Id).ValueGeneratedNever();
        builder.HasIndex(member => member.TouristId);
        builder.HasIndex("TeamId", nameof(TeamMember.TouristId)).IsUnique();
    }
}
