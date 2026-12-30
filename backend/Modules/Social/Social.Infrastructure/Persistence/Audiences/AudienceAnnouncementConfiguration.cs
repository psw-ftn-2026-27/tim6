using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.Audiences;

namespace Social.Infrastructure.Persistence.Audiences;

internal static class AudienceAnnouncementConfiguration
{
    public static void ConfigureAudienceAnnouncements(this ModelBuilder modelBuilder)
    {
        ConfigureAudienceAnnouncement(modelBuilder.Entity<AudienceAnnouncement>());
    }

    private static void ConfigureAudienceAnnouncement(EntityTypeBuilder<AudienceAnnouncement> builder)
    {
        builder.ToTable("AudienceAnnouncements");
        builder.Property(announcement => announcement.Id).ValueGeneratedNever();

        builder.OwnsOne(announcement => announcement.Text, text =>
            text.Property(value => value.Value).HasColumnName("Text"));
        builder.Navigation(announcement => announcement.Text).IsRequired();

        builder.OwnsMany(announcement => announcement.Recipients, recipients => recipients.ToJson());

        // Two announcements sent at the same moment cannot both announce the same tour.
        builder.HasIndex(announcement => announcement.TourId).IsUnique();
    }
}
