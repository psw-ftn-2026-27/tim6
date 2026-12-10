using Games.Domain.GroupHunts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.GroupHunts;

internal static class GroupHuntConfiguration
{
    public static void ConfigureGroupHunts(this ModelBuilder modelBuilder)
    {
        ConfigureGroupHunt(modelBuilder.Entity<GroupHunt>());
        ConfigureStation(modelBuilder.Entity<Station>());
    }

    private static void ConfigureGroupHunt(EntityTypeBuilder<GroupHunt> builder)
    {
        builder.ToTable("GroupHunts");
        builder.Property(hunt => hunt.Name).HasMaxLength(200);
        builder.Property(hunt => hunt.Status).HasConversion<string>().HasMaxLength(20);

        builder.OwnsOne(hunt => hunt.Location);

        builder.HasMany(hunt => hunt.Stations)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(hunt => hunt.Stations).AutoInclude();
    }

    private static void ConfigureStation(EntityTypeBuilder<Station> builder)
    {
        builder.ToTable("GroupHuntStations");
        builder.Property(station => station.Id).ValueGeneratedNever();

        builder.OwnsOne(station => station.Location);
        builder.OwnsMany(station => station.Clues, clues =>
        {
            clues.ToJson();
        });
        builder.OwnsOne(station => station.HelpClue, helpClue =>
        {
            helpClue.ToJson();
        });
    }
}
