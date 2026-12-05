using Microsoft.EntityFrameworkCore;
using Shared.Application;
using Shared.Domain.Images;
using Shared.Domain.Positions;
using Shared.Domain.Notifications;
using Shared.Infrastructure.Persistence.Images;
using Shared.Infrastructure.Persistence.Positions;
using Shared.Infrastructure.Persistence.Notifications;

namespace Shared.Infrastructure.Persistence;

internal sealed class SharedDbContext : DbContext, IUnitOfWork
{
    public SharedDbContext(DbContextOptions<SharedDbContext> options) : base(options) { }

    public DbSet<Image> Images => Set<Image>();
    public DbSet<ExplorerPosition> ExplorerPositions => Set<ExplorerPosition>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationPreferences> NotificationPreferences => Set<NotificationPreferences>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("shared");
        builder.ConfigureImages();
        builder.ConfigureExplorerPositions();
        builder.ConfigureNotifications();
        builder.ConfigureNotificationPreferences();
    }
}
