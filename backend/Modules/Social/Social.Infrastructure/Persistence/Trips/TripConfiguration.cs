using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.Trips;

namespace Social.Infrastructure.Persistence.Trips;

internal static class TripConfiguration
{
    public static void ConfigureTrips(this ModelBuilder modelBuilder)
    {
        ConfigureTrip(modelBuilder.Entity<Trip>());
        ConfigureTripMember(modelBuilder.Entity<TripMember>());
    }

    private static void ConfigureTrip(EntityTypeBuilder<Trip> builder)
    {
        builder.ToTable("Trips");
        builder.Property(trip => trip.Name).HasMaxLength(200);

        builder.OwnsOne(trip => trip.Destination, destination =>
        {
            destination.Property(place => place.Name).HasMaxLength(200);
        });
        builder.Navigation(trip => trip.Destination).IsRequired();

        builder.OwnsOne(trip => trip.Period);
        builder.Navigation(trip => trip.Period).IsRequired();

        builder.HasMany(trip => trip.Members)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(trip => trip.Members).AutoInclude();

        builder.OwnsMany(trip => trip.Invitations, invitations =>
        {
            invitations.ToJson();
        });
    }

    private static void ConfigureTripMember(EntityTypeBuilder<TripMember> builder)
    {
        builder.ToTable("TripMembers");
        builder.Property(member => member.Id).ValueGeneratedNever();
    }
}
