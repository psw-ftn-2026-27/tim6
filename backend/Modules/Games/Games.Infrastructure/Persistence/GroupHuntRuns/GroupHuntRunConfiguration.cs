using Games.Domain.GroupHuntRuns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.GroupHuntRuns;

internal static class GroupHuntRunConfiguration
{
    public static void ConfigureGroupHuntRuns(this ModelBuilder modelBuilder)
    {
        ConfigureGroupHuntRun(modelBuilder.Entity<GroupHuntRun>());
    }

    private static void ConfigureGroupHuntRun(EntityTypeBuilder<GroupHuntRun> builder)
    {
        builder.ToTable("GroupHuntRuns");
        builder.PrimitiveCollection(run => run.Members);
        builder.HasIndex(run => run.HuntId);
        builder.Property(run => run.Status).HasConversion<string>().HasMaxLength(20);

        builder.OwnsMany(run => run.AssignedClues, assignedClues =>
        {
            assignedClues.ToJson();
            assignedClues.OwnsOne(assigned => assigned.Clue);
        });
        builder.OwnsMany(run => run.Arrivals, arrivals =>
        {
            arrivals.ToJson();
        });
        builder.OwnsMany(run => run.FoundStations, foundStations =>
        {
            foundStations.ToJson();
        });
    }
}
