using Microsoft.EntityFrameworkCore;
using Shared.Application;
using Shared.Domain.Images;
using Shared.Domain.Positions;
using Shared.Domain.Notifications;
using Shared.Domain.Jobs;
using Shared.Domain.Emails;
using Shared.Infrastructure.Persistence.Images;
using Shared.Infrastructure.Persistence.Positions;
using Shared.Infrastructure.Persistence.Notifications;
using Shared.Infrastructure.Persistence.Jobs;
using Shared.Infrastructure.Persistence.Emails;

namespace Shared.Infrastructure.Persistence;

internal sealed class SharedDbContext : DbContext, IUnitOfWork
{
    public SharedDbContext(DbContextOptions<SharedDbContext> options) : base(options) { }

    public DbSet<Image> Images => Set<Image>();
    public DbSet<ExplorerPosition> ExplorerPositions => Set<ExplorerPosition>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationPreferences> NotificationPreferences => Set<NotificationPreferences>();
    public DbSet<ScheduledJob> ScheduledJobs => Set<ScheduledJob>();
    public DbSet<Email> Emails => Set<Email>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("shared");
        builder.ConfigureImages();
        builder.ConfigureExplorerPositions();
        builder.ConfigureNotifications();
        builder.ConfigureNotificationPreferences();
        builder.ConfigureScheduledJobs();
        builder.ConfigureEmails();
    }
}
