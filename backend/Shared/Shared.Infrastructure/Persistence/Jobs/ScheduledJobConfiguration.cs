using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Domain.Jobs;

namespace Shared.Infrastructure.Persistence.Jobs;

internal static class ScheduledJobConfiguration
{
    public static void ConfigureScheduledJobs(this ModelBuilder modelBuilder)
    {
        ConfigureScheduledJob(modelBuilder.Entity<ScheduledJob>());
    }

    private static void ConfigureScheduledJob(EntityTypeBuilder<ScheduledJob> builder)
    {
        builder.Property(job => job.JobName).HasMaxLength(200);
        builder.Property(job => job.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(job => new { job.JobName, job.EntityId })
            .IsUnique()
            .AreNullsDistinct(false)
            .HasFilter("\"Status\" = 'Scheduled'");

        builder.OwnsMany(job => job.Attempts, attempts => attempts.ToJson());
    }
}
