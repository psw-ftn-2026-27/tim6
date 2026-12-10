using Games.Application;
using Games.Application.ChallengeMap;
using Games.Application.ChallengeProgresses;
using Games.Application.CompletedChallenges;
using Games.Application.ExplorerExperiences;
using Games.Application.GamePlanning;
using Games.Application.GamePlans;
using Games.Application.GroupHuntAuthoring;
using Games.Application.GroupHuntPublishing;
using Games.Application.GroupHunts;
using Games.Application.GroupHuntStationAuthoring;
using Games.Application.LocationChallengeAuthoring;
using Games.Application.LocationChallengeAttempts;
using Games.Application.LocationChallengePublishing;
using Games.Application.LocationChallengeSolving;
using Games.Application.LocationChallenges;
using Games.Application.QuizAttempts;
using Games.Application.QuizAuthoring;
using Games.Application.QuizPublishing;
using Games.Application.QuizSolving;
using Games.Application.Quizzes;
using Games.Application.SocialChallengeAuthoring;
using Games.Application.SocialChallengePublishing;
using Games.Application.SocialChallengeSolving;
using Games.Application.SocialChallenges;
using Games.Application.SpotBankEntries;
using Games.Application.SpotSuggesting;
using Games.Application.SpotSuggestionReviewing;
using Games.Application.SpotSuggestions;
using Games.Contracts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.GamePlanning;
using Games.Domain.GamePlans;
using Games.Domain.LocationChallengeAttempts;
using Games.Domain.SpotSuggestions;
using Games.Infrastructure.Persistence;
using Games.Infrastructure.Persistence.ChallengeProgresses;
using Games.Infrastructure.Persistence.ExplorerExperiences;
using Games.Infrastructure.Persistence.GamePlans;
using Games.Infrastructure.Persistence.GroupHunts;
using Games.Infrastructure.Persistence.LocationChallengeAttempts;
using Games.Infrastructure.Persistence.LocationChallenges;
using Games.Infrastructure.Persistence.QuizAttempts;
using Games.Infrastructure.Persistence.Quizzes;
using Games.Infrastructure.Persistence.SocialChallenges;
using Games.Infrastructure.Persistence.SpotBankEntries;
using Games.Infrastructure.Persistence.SpotSuggestions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure;

namespace Games.Infrastructure;

public static class GamesModuleExtensions
{
    public static IServiceCollection AddGamesModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<GamesDbContext>(configuration, "games");
        services.AddHostedService<GamesModuleInitializer>();
        services.AddAutoMapper(mapper => mapper.AddProfile<GamesMapperProfile>());

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<GamesDbContext>());
        services.AddScoped<ISocialChallengeRepository, SocialChallengeRepository>();
        services.AddScoped<ISocialChallengeReadRepository, SocialChallengeReadRepository>();
        services.AddScoped<IQuizRepository, QuizRepository>();
        services.AddScoped<IQuizReadRepository, QuizReadRepository>();
        services.AddScoped<IQuizAttemptRepository, QuizAttemptRepository>();
        services.AddScoped<IQuizAttemptReadRepository, QuizAttemptReadRepository>();
        services.AddScoped<IChallengeProgressRepository, ChallengeProgressRepository>();
        services.AddScoped<IChallengeProgressReadRepository, ChallengeProgressReadRepository>();
        services.AddScoped<ILocationChallengeRepository, LocationChallengeRepository>();
        services.AddScoped<ILocationChallengeReadRepository, LocationChallengeReadRepository>();
        services.AddScoped<ILocationChallengeAttemptRepository, LocationChallengeAttemptRepository>();
        services.AddScoped<ILocationChallengeAttemptReadRepository, LocationChallengeAttemptReadRepository>();
        services.AddScoped<IExplorerExperienceRepository, ExplorerExperienceRepository>();
        services.AddScoped<IExplorerExperienceReadRepository, ExplorerExperienceReadRepository>();
        services.AddScoped<ISpotSuggestionRepository, SpotSuggestionRepository>();
        services.AddScoped<ISpotSuggestionReadRepository, SpotSuggestionReadRepository>();
        services.AddScoped<ISpotBankEntryRepository, SpotBankEntryRepository>();
        services.AddScoped<ISpotBankEntryReadRepository, SpotBankEntryReadRepository>();
        services.AddScoped<IGamePlanRepository, GamePlanRepository>();
        services.AddScoped<IGroupHuntRepository, GroupHuntRepository>();
        services.AddScoped<IGroupHuntReadRepository, GroupHuntReadRepository>();

        services.AddScoped<SocialChallengeAuthoringService>();
        services.AddScoped<SocialChallengeAuthoringQueries>();
        services.AddScoped<SocialChallengePublishingService>();
        services.AddScoped<SocialChallengeSolvingService>();
        services.AddScoped<SocialChallengeSolvingQueries>();
        services.AddScoped<QuizAuthoringService>();
        services.AddScoped<QuizAuthoringQueries>();
        services.AddScoped<QuizPublishingService>();
        services.AddScoped<QuizSolvingService>();
        services.AddScoped<QuizSolvingQueries>();
        services.AddScoped<LocationChallengeAuthoringService>();
        services.AddScoped<LocationChallengeAuthoringQueries>();
        services.AddScoped<LocationChallengePublishingService>();
        services.AddScoped<ChallengeMapQueries>();
        services.AddScoped<LocationChallengeSolver>();
        services.AddScoped<LocationChallengeSolvingService>();
        services.AddScoped<LocationChallengeSolvingQueries>();
        services.AddScoped<CompletedChallengesQueries>();
        services.AddScoped<ExperienceAwarding>();
        services.AddScoped<ExplorerExperienceLoader>();
        services.AddScoped<ExplorerExperiencesQueries>();
        services.AddScoped<SpotSuggester>();
        services.AddScoped<SpotSuggestingService>();
        services.AddScoped<SpotSuggestingQueries>();
        services.AddScoped<GamePlanner>();
        services.AddScoped<PlanSuggestionLoader>();
        services.AddScoped<GamePlanningQueries>();
        services.AddScoped<PlanStarter>();
        services.AddScoped<GamePlanningService>();
        services.AddScoped<SuggestionReviewer>();
        services.AddScoped<SpotSuggestionReviewingService>();
        services.AddScoped<SpotSuggestionReviewingQueries>();
        services.AddScoped<GroupHuntAuthoringService>();
        services.AddScoped<GroupHuntAuthoringQueries>();
        services.AddScoped<GroupHuntStationAuthoringService>();
        services.AddScoped<GroupHuntPublishingService>();
        services.AddScoped<IGamesApi, GamesApi>();

        services.AddGamesNotificationTypes();

        return services;
    }
}
