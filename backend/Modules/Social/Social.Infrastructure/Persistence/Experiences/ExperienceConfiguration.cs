using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.Experiences;

namespace Social.Infrastructure.Persistence.Experiences;

internal static class ExperienceConfiguration
{
    public static void ConfigureExperiences(this ModelBuilder modelBuilder)
    {
        ConfigureExperience(modelBuilder.Entity<Experience>());
    }

    private static void ConfigureExperience(EntityTypeBuilder<Experience> builder)
    {
        builder.ToTable("Experiences");
        builder.Property(experience => experience.TourName).HasMaxLength(200);

        builder.OwnsOne(experience => experience.Rating);

        builder.OwnsMany(experience => experience.Moments, moments =>
        {
            moments.ToJson();
        });

        builder.HasIndex(experience => new { experience.AuthorId, experience.TourId })
            .IsUnique();
    }
}
