using Games.Domain.StoryPlays;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.StoryPlays;

internal static class StoryPlayConfiguration
{
    public static void ConfigureStoryPlays(this ModelBuilder modelBuilder)
    {
        ConfigureStoryPlay(modelBuilder.Entity<StoryPlay>());
        ConfigureEpisodePlay(modelBuilder.Entity<EpisodePlay>());
    }

    private static void ConfigureStoryPlay(EntityTypeBuilder<StoryPlay> builder)
    {
        builder.ToTable("StoryPlays");
        // An explorer starts a story once, even when two requests arrive at the same moment (P1).
        builder.HasIndex(play => new { play.StoryId, play.ExplorerId }).IsUnique();

        builder.OwnsOne(play => play.XpAward);

        builder.HasMany(play => play.Episodes)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(play => play.Episodes).AutoInclude();
    }

    private static void ConfigureEpisodePlay(EntityTypeBuilder<EpisodePlay> builder)
    {
        builder.ToTable("StoryEpisodePlays");
        builder.Property(episode => episode.Id).ValueGeneratedNever();
        // An episode is unlocked once in a play. The price is saved in the same transaction, so a
        // rejected duplicate spends nothing (P4).
        builder.HasIndex("StoryPlayId", nameof(EpisodePlay.EpisodeId)).IsUnique();
    }
}
