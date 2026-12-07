using Microsoft.EntityFrameworkCore;
using Social.Application;
using Social.Domain.Blogs;
using Social.Domain.Clubs;
using Social.Domain.DismissedRecommendations;
using Social.Domain.Experiences;
using Social.Domain.Following;
using Social.Infrastructure.Persistence.Blogs;
using Social.Infrastructure.Persistence.Clubs;
using Social.Infrastructure.Persistence.DismissedRecommendations;
using Social.Infrastructure.Persistence.Experiences;
using Social.Infrastructure.Persistence.Following;
using Social.Infrastructure.Persistence.Conversations;
using Shared.Domain.Conversations;

namespace Social.Infrastructure.Persistence;

internal sealed class SocialDbContext : DbContext, IUnitOfWork
{
    public SocialDbContext(DbContextOptions<SocialDbContext> options) : base(options) { }

    public DbSet<Blog> Blogs => Set<Blog>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Follow> Follows => Set<Follow>();
    public DbSet<FollowRequest> FollowRequests => Set<FollowRequest>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<Experience> Experiences => Set<Experience>();
    public DbSet<DismissedRecommendation> DismissedRecommendations => Set<DismissedRecommendation>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("social");
        builder.ConfigureBlogs();
        builder.ConfigureFollows();
        builder.ConfigureFollowRequests();
        builder.ConfigureClubs();
        builder.ConfigureConversations();
        builder.ConfigureExperiences();
        builder.ConfigureDismissedRecommendations();
    }
}
