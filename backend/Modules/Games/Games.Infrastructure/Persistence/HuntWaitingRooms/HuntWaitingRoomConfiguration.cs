using Games.Domain.HuntWaitingRooms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.HuntWaitingRooms;

internal static class HuntWaitingRoomConfiguration
{
    public static void ConfigureHuntWaitingRooms(this ModelBuilder modelBuilder)
    {
        ConfigureHuntWaitingRoom(modelBuilder.Entity<HuntWaitingRoom>());
        ConfigureWaiter(modelBuilder.Entity<Waiter>());
    }

    private static void ConfigureHuntWaitingRoom(EntityTypeBuilder<HuntWaitingRoom> builder)
    {
        builder.ToTable("HuntWaitingRooms");
        // One waiting room per group hunt.
        builder.HasIndex(room => room.HuntId).IsUnique();

        builder.OwnsOne(room => room.MeetingPoint);

        builder.HasMany(room => room.Waiters)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(room => room.Waiters).AutoInclude();
    }

    private static void ConfigureWaiter(EntityTypeBuilder<Waiter> builder)
    {
        builder.ToTable("HuntWaiters");
        builder.Property(waiter => waiter.Id).ValueGeneratedNever();
        builder.HasIndex(waiter => waiter.TouristId);
        // An explorer waits in a room at most once, even when two tabs join at the same moment.
        builder.HasIndex("HuntWaitingRoomId", nameof(Waiter.TouristId)).IsUnique();
    }
}
