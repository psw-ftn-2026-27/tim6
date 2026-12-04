using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Domain.Notifications;

namespace Shared.Infrastructure.Persistence.Notifications;

internal static class NotificationConfiguration
{
    public static void ConfigureNotifications(this ModelBuilder modelBuilder) =>
        ConfigureNotification(modelBuilder.Entity<Notification>());

    private static void ConfigureNotification(EntityTypeBuilder<Notification> builder)
    {
        builder.Property(notification => notification.Type).HasMaxLength(120);
        builder.Property(notification => notification.Title).HasMaxLength(200);
        builder.HasIndex(notification => new { notification.RecipientId, notification.CreatedAt });
        builder.HasIndex(notification => new { notification.RecipientId, notification.IsRead });
    }
}
