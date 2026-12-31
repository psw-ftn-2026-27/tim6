using Games.Domain.GamePlans;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.GamePlans;

internal static class GamePlanConfiguration
{
    public static void ConfigureGamePlans(this ModelBuilder modelBuilder)
    {
        ConfigureGamePlan(modelBuilder.Entity<GamePlan>());
    }

    private static void ConfigureGamePlan(EntityTypeBuilder<GamePlan> builder)
    {
        builder.ToTable("GamePlans");
        builder.Property(plan => plan.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(plan => plan.ExplorerId)
            .IsUnique()
            .HasFilter("\"Status\" = 'Active'");

        builder.OwnsOne(plan => plan.Start);
        builder.OwnsOne(plan => plan.End);

        builder.OwnsMany(plan => plan.Steps, steps => steps.ToJson());
        // An award stored before coins were introduced brought none, so its column starts from
        // zero; a new award always writes its own number.
        builder.OwnsOne(plan => plan.BonusAward, award =>
            award.Property(value => value.Coins).HasDefaultValue(0).ValueGeneratedNever());
    }
}
