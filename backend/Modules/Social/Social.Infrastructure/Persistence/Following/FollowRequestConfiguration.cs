using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Domain.Following;

namespace Social.Infrastructure.Persistence.Following;

internal static class FollowRequestConfiguration
{
    public static void ConfigureFollowRequests(this ModelBuilder modelBuilder)
    {
        ConfigureFollowRequest(modelBuilder.Entity<FollowRequest>());
    }

    private static void ConfigureFollowRequest(EntityTypeBuilder<FollowRequest> builder)
    {
        builder.ToTable("FollowRequests");
        builder.Property(request => request.Id).ValueGeneratedNever();

        // The unique index leads with SenderId, so it also serves lookups by sender alone.
        builder.HasIndex(request => new { request.SenderId, request.RecipientId })
            .IsUnique()
            .HasDatabaseName("IX_FollowRequests_SenderId_RecipientId");
        builder.HasIndex(request => request.RecipientId);
    }
}
