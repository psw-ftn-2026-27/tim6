using Microsoft.EntityFrameworkCore;
using Social.Application;
using Social.Domain.ActivityProposals;
using Social.Domain.Audiences;
using Social.Domain.Blogs;
using Social.Domain.Clubs;
using Social.Domain.DismissedRecommendations;
using Social.Domain.Experiences;
using Social.Domain.Following;
using Social.Domain.Stories;
using Social.Domain.TravelCollections;
using Social.Domain.Trips;
using Social.Domain.TripSchedules;
using Social.Infrastructure.Persistence.ActivityProposals;
using Social.Infrastructure.Persistence.Audiences;
using Social.Infrastructure.Persistence.Blogs;
using Social.Infrastructure.Persistence.Clubs;
using Social.Infrastructure.Persistence.DismissedRecommendations;
using Social.Infrastructure.Persistence.Experiences;
using Social.Infrastructure.Persistence.Following;
using Social.Infrastructure.Persistence.Stories;
using Social.Infrastructure.Persistence.TravelCollections;
using Social.Infrastructure.Persistence.Trips;
using Social.Infrastructure.Persistence.TripSchedules;
using Social.Infrastructure.Persistence.Conversations;
using Shared.Domain.Conversations;

namespace Social.Infrastructure.Persistence;

internal sealed class SocialDbContext : DbContext, IUnitOfWork
{
    public SocialDbContext(DbContextOptions<SocialDbContext> options) : base(options) { }

    public DbSet<Blog> Blogs => Set<Blog>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<FollowRequest> FollowRequests => Set<FollowRequest>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<Experience> Experiences => Set<Experience>();
    public DbSet<DismissedRecommendation> DismissedRecommendations => Set<DismissedRecommendation>();
    public DbSet<Story> Stories => Set<Story>();
    public DbSet<TravelCollection> TravelCollections => Set<TravelCollection>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<ActivityProposal> ActivityProposals => Set<ActivityProposal>();
    public DbSet<TripSchedule> TripSchedules => Set<TripSchedule>();
    public DbSet<AudienceMembership> AudienceMemberships => Set<AudienceMembership>();
    public DbSet<DeclinedAudienceOffer> DeclinedAudienceOffers => Set<DeclinedAudienceOffer>();
    public DbSet<AudienceAnnouncement> AudienceAnnouncements => Set<AudienceAnnouncement>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("social");
        builder.ConfigureBlogs();
        builder.ConfigureFollowRequests();
        builder.ConfigureClubs();
        builder.ConfigureConversations();
        builder.ConfigureExperiences();
        builder.ConfigureDismissedRecommendations();
        builder.ConfigureStories();
        builder.ConfigureTravelCollections();
        builder.ConfigureTrips();
        builder.ConfigureActivityProposals();
        builder.ConfigureTripSchedules();
        builder.ConfigureAudienceMemberships();
        builder.ConfigureDeclinedAudienceOffers();
        builder.ConfigureAudienceAnnouncements();
    }
}
