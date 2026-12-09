using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.Stories;

namespace Social.Infrastructure.Persistence.Stories;

internal static class StoryConfiguration
{
    public static void ConfigureStories(this ModelBuilder modelBuilder)
    {
        ConfigureStory(modelBuilder.Entity<Story>());
    }

    private static void ConfigureStory(EntityTypeBuilder<Story> builder)
    {
        builder.ToTable("Stories");

        builder.OwnsOne(story => story.Reference, reference =>
        {
            reference.Property(storyReference => storyReference.Type).HasConversion<string>().HasMaxLength(20);
            reference.Property(storyReference => storyReference.Name).HasMaxLength(200);
        });
        builder.Navigation(story => story.Reference).IsRequired();

        builder.OwnsMany(story => story.Views, views =>
        {
            views.ToJson();
        });

        builder.OwnsMany(story => story.Likes, likes =>
        {
            likes.ToJson();
        });
    }
}
