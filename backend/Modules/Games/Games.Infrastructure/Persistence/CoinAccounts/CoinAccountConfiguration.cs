using Games.Domain.CoinAccounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.CoinAccounts;

internal static class CoinAccountConfiguration
{
    public static void ConfigureCoinAccounts(this ModelBuilder modelBuilder)
    {
        ConfigureCoinAccount(modelBuilder.Entity<CoinAccount>());
        ConfigureCoinChange(modelBuilder.Entity<CoinChange>());
    }

    private static void ConfigureCoinAccount(EntityTypeBuilder<CoinAccount> builder)
    {
        builder.ToTable("CoinAccounts");
        // One account per tourist, even when two awards arrive at the same moment (P4).
        builder.HasIndex(account => account.TouristId).IsUnique();
        // Of two requests that loaded the same account, only the first is saved.
        builder.Property(account => account.Version).IsConcurrencyToken();

        builder.HasMany(account => account.Changes)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(account => account.Changes).AutoInclude();
    }

    private static void ConfigureCoinChange(EntityTypeBuilder<CoinChange> builder)
    {
        builder.ToTable("CoinChanges");
        builder.Property(change => change.Id).ValueGeneratedNever();

        builder.OwnsOne(change => change.Reason, reason =>
            reason.Property(value => value.Kind).HasConversion<string>().HasMaxLength(20));
    }
}
