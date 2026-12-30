using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.TripSchedules;

namespace Social.Infrastructure.Persistence.TripSchedules;

internal static class TripScheduleConfiguration
{
    public static void ConfigureTripSchedules(this ModelBuilder modelBuilder)
    {
        ConfigureTripSchedule(modelBuilder.Entity<TripSchedule>());
    }

    private static void ConfigureTripSchedule(EntityTypeBuilder<TripSchedule> builder)
    {
        builder.ToTable("TripSchedules");

        builder.OwnsMany(schedule => schedule.Activities, activities =>
        {
            activities.ToJson();
            activities.OwnsOne(activity => activity.Start);
            activities.Navigation(activity => activity.Start).IsRequired();
        });

        // A trip has at most one schedule.
        builder.HasIndex(schedule => schedule.TripId)
            .IsUnique();
    }
}
