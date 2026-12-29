using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.GroupPurchases;

namespace Payment.Infrastructure.Persistence.GroupPurchases;

internal static class GroupPurchaseConfiguration
{
    public static void ConfigureGroupPurchases(this ModelBuilder modelBuilder)
    {
        ConfigureGroupPurchase(modelBuilder.Entity<GroupPurchase>());
        ConfigureParticipant(modelBuilder.Entity<Participant>());
    }

    private static void ConfigureGroupPurchase(EntityTypeBuilder<GroupPurchase> builder)
    {
        builder.HasMany(groupPurchase => groupPurchase.Participants)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(groupPurchase => groupPurchase.Participants).AutoInclude();
    }

    private static void ConfigureParticipant(EntityTypeBuilder<Participant> builder)
    {
        builder.ToTable("GroupPurchaseParticipants");
        builder.Property(participant => participant.Id).ValueGeneratedNever();
        builder.HasIndex(participant => participant.UserId);
        builder.OwnsOne(participant => participant.Share);
    }
}
