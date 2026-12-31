using Games.Domain.ExplorerExperiences;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.ExplorerExperiences;

internal static class ExplorerExperienceConfiguration
{
    public static void ConfigureExplorerExperiences(this ModelBuilder modelBuilder)
    {
        ConfigureExplorerExperience(modelBuilder.Entity<ExplorerExperience>());
    }

    private static void ConfigureExplorerExperience(EntityTypeBuilder<ExplorerExperience> builder)
    {
        builder.ToTable("ExplorerExperiences");
        builder.HasIndex(experience => experience.TouristId).IsUnique();
        // Of two requests that loaded the same total, only the first is saved, so no XP is lost or
        // awarded twice.
        builder.Property(experience => experience.TotalXp).IsConcurrencyToken();
    }
}
