using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Domain.Notifications;

namespace Shared.Infrastructure.Persistence.Notifications;

internal static class NotificationPreferencesConfiguration
{
    public static void ConfigureNotificationPreferences(this ModelBuilder modelBuilder)
    {
        ConfigurePreferences(modelBuilder.Entity<NotificationPreferences>());
    }

    private static void ConfigurePreferences(EntityTypeBuilder<NotificationPreferences> builder)
    {
        builder.HasIndex(preferences => preferences.UserId).IsUnique();
        builder.Property<List<string>>("_disabledTypes").HasColumnName("DisabledNotificationTypes");
        builder.Ignore(preferences => preferences.DisabledNotificationTypes);
    }
}
