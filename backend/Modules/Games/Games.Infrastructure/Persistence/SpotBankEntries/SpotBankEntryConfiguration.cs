using Games.Domain.SpotBankEntries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.SpotBankEntries;

internal static class SpotBankEntryConfiguration
{
    public static void ConfigureSpotBankEntries(this ModelBuilder modelBuilder)
    {
        ConfigureSpotBankEntry(modelBuilder.Entity<SpotBankEntry>());
    }

    // One suggestion becomes at most one entry in the bank.
    private static void ConfigureSpotBankEntry(EntityTypeBuilder<SpotBankEntry> builder)
    {
        builder.ToTable("SpotBankEntries");
        builder.HasIndex(entry => entry.SuggestionId).IsUnique();
        builder.Property(entry => entry.Category).HasConversion<string>().HasMaxLength(20);

        builder.OwnsOne(entry => entry.Location);
        builder.PrimitiveCollection(entry => entry.Photos)
            .HasField("_photos");
        builder.OwnsMany(entry => entry.Clues, clues =>
        {
            clues.ToJson();
        });
    }
}
