using Exploration.Domain.RecordedPositions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exploration.Infrastructure.Persistence.RecordedPositions;

internal static class RecordedPositionConfiguration
{
    public static void ConfigureRecordedPositions(this ModelBuilder modelBuilder)
    {
        ConfigureRecordedPosition(modelBuilder.Entity<RecordedPosition>());
    }

    private static void ConfigureRecordedPosition(EntityTypeBuilder<RecordedPosition> builder)
    {
        builder.HasIndex(position => position.ExecutionId);

        // Positions recorded before segments existed belong to the first one.
        builder.Property(position => position.Segment).HasDefaultValue(1);

        builder.OwnsOne(position => position.Location);
    }
}
