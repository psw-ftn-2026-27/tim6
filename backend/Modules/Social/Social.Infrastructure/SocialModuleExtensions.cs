using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Neo4j.Driver;
using Shared.Domain.Conversations;
using Shared.Infrastructure;
using Social.Application;
using Social.Application.AudienceAnalytics;
using Social.Application.AudienceMembership;
using Social.Application.Audiences;
using Social.Application.BlogAuthoring;
using Social.Application.BlogCommenting;
using Social.Application.BlogReading;
using Social.Application.BlogVoting;
using Social.Application.Blogs;
using Social.Application.Following;
using Social.Application.FollowStatusSharing;
using Social.Application.ClubAuthoring;
using Social.Application.ClubInvitations;
using Social.Application.ClubMembership;
using Social.Application.ClubModeration;
using Social.Application.ClubReading;
using Social.Application.Clubs;
using Social.Application.CompanionRecommendations;
using Social.Application.DismissedRecommendations;
using Social.Application.ExperienceAuthoring;
using Social.Application.ExperienceReading;
using Social.Application.Experiences;
using Social.Application.Stories;
using Social.Application.StoryAuthoring;
using Social.Application.StoryHighlighting;
using Social.Application.StoryViewing;
using Social.Application.TravelCollectionAuthoring;
using Social.Application.TravelCollectionReading;
using Social.Application.TravelCollections;
using Social.Application.TripAuthoring;
using Social.Application.TripInvitations;
using Social.Application.TripMembership;
using Social.Application.TripReading;
using Social.Application.Trips;
using Social.Contracts;
using Social.Domain.Audiences;
using Social.Domain.DismissedRecommendations;
using Social.Domain.Experiences;
using Social.Domain.Following;
using Social.Domain.Stories;
using Social.Domain.TravelCollections;
using Social.Domain.Trips;
using Social.Infrastructure.Persistence;
using Social.Infrastructure.Persistence.Audiences;
using Social.Infrastructure.Persistence.Blogs;
using Social.Infrastructure.Persistence.Following;
using Social.Infrastructure.Persistence.Stories;
using Social.Infrastructure.Persistence.TravelCollections;
using Social.Infrastructure.Persistence.Trips;
using Social.Infrastructure.Persistence.Clubs;
using Social.Infrastructure.Persistence.Experiences;
using Social.Application.Conversations;
using Social.Application.DirectConversationMessaging;
using Social.Infrastructure.Persistence.Conversations;
using Social.Infrastructure.Persistence.DismissedRecommendations;

namespace Social.Infrastructure;

public static class SocialModuleExtensions
{
    public static IServiceCollection AddSocialModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<SocialDbContext>(configuration, "social");
        services.AddSingleton(_ => CreateGraphDriver(configuration));
        services.AddScoped<GraphOperations>();
        services.AddScoped<GraphOperationsInterceptor>();
        services.ConfigureDbContext<SocialDbContext>((provider, options) =>
            options.AddInterceptors(provider.GetRequiredService<GraphOperationsInterceptor>()));
        services.AddHostedService<SocialModuleInitializer>();
        services.AddAutoMapper(mapper => mapper.AddProfile<SocialMapperProfile>());

        services.AddScoped<IBlogRepository, BlogRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<SocialDbContext>());
        services.AddScoped<IBlogReadRepository, BlogReadRepository>();
        services.AddScoped<IFollowRepository, FollowRepository>();
        services.AddScoped<IFollowRequestRepository, FollowRequestRepository>();
        services.AddScoped<IFollowReadRepository, FollowReadRepository>();
        services.AddScoped<IClubRepository, ClubRepository>();
        services.AddScoped<IClubReadRepository, ClubReadRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IChatMessageRepository, ChatMessageRepository>();
        services.AddScoped<IConversationReadRepository, ConversationReadRepository>();
        services.AddScoped<IExperienceRepository, ExperienceRepository>();
        services.AddScoped<IExperienceReadRepository, ExperienceReadRepository>();
        services.AddScoped<IDismissedRecommendationRepository, DismissedRecommendationRepository>();
        services.AddScoped<IDismissedRecommendationReadRepository, DismissedRecommendationReadRepository>();
        services.AddScoped<IStoryRepository, StoryRepository>();
        services.AddScoped<IStoryReadRepository, StoryReadRepository>();
        services.AddScoped<ITravelCollectionRepository, TravelCollectionRepository>();
        services.AddScoped<ITravelCollectionReadRepository, TravelCollectionReadRepository>();
        services.AddScoped<ITripRepository, TripRepository>();
        services.AddScoped<ITripReadRepository, TripReadRepository>();
        services.AddScoped<IAudienceMembershipRepository, AudienceMembershipRepository>();
        services.AddScoped<IAudienceMembershipReadRepository, AudienceMembershipReadRepository>();
        services.AddScoped<IDeclinedAudienceOfferRepository, DeclinedAudienceOfferRepository>();

        services.AddScoped<BlogAuthoringService>();
        services.AddScoped<BlogAuthoringQueries>();
        services.AddScoped<BlogReadingQueries>();
        services.AddScoped<BlogCommentingService>();
        services.AddScoped<BlogVotingService>();
        services.AddScoped<BlogVotingQueries>();
        services.AddScoped<FollowRequestProcessor>();
        services.AddScoped<FollowingService>();
        services.AddScoped<FollowingQueries>();
        services.AddScoped<ClubAuthoringService>();
        services.AddScoped<ClubAuthoringQueries>();
        services.AddScoped<ClubReadingQueries>();
        services.AddScoped<ClubMembershipService>();
        services.AddScoped<ClubMembershipQueries>();
        services.AddScoped<ClubModerationService>();
        services.AddScoped<ClubModerationQueries>();
        services.AddScoped<ConversationReader>();
        services.AddScoped<DirectConversationMessagingService>();
        services.AddScoped<DirectConversationMessagingQueries>();
        services.AddScoped<ClubInvitationsService>();
        services.AddScoped<ClubInvitationsQueries>();
        services.AddScoped<ExperiencePublisher>();
        services.AddScoped<ExperienceStatisticsCalculator>();
        services.AddScoped<ExperienceAuthoringService>();
        services.AddScoped<ExperienceAuthoringQueries>();
        services.AddScoped<ExperienceReadingQueries>();
        services.AddScoped<CompanionRecommender>();
        services.AddScoped<CompanionRecommendationsService>();
        services.AddScoped<CompanionRecommendationsQueries>();
        services.AddScoped<StoryReferenceVerifier>();
        services.AddScoped<StoryAuthoringService>();
        services.AddScoped<StoryAuthoringQueries>();
        services.AddScoped<StoryHighlightingService>();
        services.AddScoped<StoryLikeProcessor>();
        services.AddScoped<StoryViewingService>();
        services.AddScoped<StoryViewingQueries>();
        services.AddScoped<TravelCollectionLifecycle>();
        services.AddScoped<TravelCollectionDissolver>();
        services.AddScoped<TravelCollectionAuthoringService>();
        services.AddScoped<TravelCollectionAuthoringQueries>();
        services.AddScoped<TravelCollectionReadingQueries>();
        services.AddScoped<TripInviter>();
        services.AddScoped<TripFriendInviter>();
        services.AddScoped<TripAuthoringService>();
        services.AddScoped<TripReadingQueries>();
        services.AddScoped<TripInvitationsService>();
        services.AddScoped<TripInvitationsQueries>();
        services.AddScoped<TripMembershipService>();
        services.AddScoped<TripMembershipQueries>();
        services.AddScoped<AudienceOfferProcessor>();
        services.AddScoped<AudienceHistoryLoader>();
        services.AddScoped<AudienceMembershipService>();
        services.AddScoped<AudienceMembershipQueries>();
        services.AddScoped<AudienceAnalyzer>();
        services.AddScoped<AudienceAnalyticsQueries>();
        services.AddScoped<FollowStatusSharingQueries>();
        services.AddScoped<ISocialApi, SocialApi>();

        return services;
    }

    private static IDriver CreateGraphDriver(IConfiguration configuration)
    {
        var neo4j = configuration.GetSection("Neo4j");
        return GraphDatabase.Driver(neo4j["Uri"], AuthTokens.Basic(neo4j["Username"], neo4j["Password"]));
    }
}
