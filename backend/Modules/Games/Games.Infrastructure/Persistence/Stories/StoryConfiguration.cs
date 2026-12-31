using Games.Domain.Stories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.Stories;

internal static class StoryConfiguration
{
    public static void ConfigureStories(this ModelBuilder modelBuilder)
    {
        ConfigureStory(modelBuilder.Entity<Story>());
        ConfigureEpisode(modelBuilder.Entity<Episode>());
    }

    private static void ConfigureStory(EntityTypeBuilder<Story> builder)
    {
        builder.ToTable("Stories");
        builder.Property(story => story.Name).HasMaxLength(200);
        builder.Property(story => story.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasMany(story => story.Episodes)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(story => story.Episodes).AutoInclude();
    }

    private static void ConfigureEpisode(EntityTypeBuilder<Episode> builder)
    {
        builder.ToTable("StoryEpisodes");
        builder.Property(episode => episode.Id).ValueGeneratedNever();

        // The content is one JSON column, because EF does not support a JSON question inside an owned
        // object that is itself stored as columns.
        builder.OwnsOne(episode => episode.Content, content =>
        {
            content.ToJson();
            content.OwnsOne(value => value.Location);
            content.OwnsOne(value => value.Question, question =>
            {
                question.OwnsMany(value => value.Options);
            });
        });
        // An episode always has its content, even when every part of it is still missing.
        builder.Navigation(episode => episode.Content).IsRequired();
    }
}
