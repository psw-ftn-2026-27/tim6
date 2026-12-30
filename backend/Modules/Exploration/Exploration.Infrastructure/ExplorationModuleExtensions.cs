using Exploration.Application;
using Exploration.Application.CompletedTourSharing;
using Exploration.Application.DemandInsight;
using Exploration.Application.KeyPointAuthoring;
using Exploration.Application.LocationSearches;
using Exploration.Application.QuestionnaireAnswers;
using Exploration.Application.QuestionnaireAuthoring;
using Exploration.Application.QuestionnaireResponding;
using Exploration.Application.Questionnaires;
using Exploration.Application.RecordedPositions;
using Exploration.Application.TourAuthoring;
using Exploration.Application.TourBrowsing;
using Exploration.Application.TourExecuting;
using Exploration.Application.TourExecutionBrowsing;
using Exploration.Application.TourExecutions;
using Exploration.Application.TourPreferenceEditing;
using Exploration.Application.TourPreferences;
using Exploration.Application.TourReviewing;
using Exploration.Application.TourReviews;
using Exploration.Application.Tours;
using Exploration.Contracts;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.QuestionnaireAnswers;
using Exploration.Domain.RecordedPositions;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.TourReviews;
using Exploration.Infrastructure.Persistence;
using Exploration.Infrastructure.Persistence.LocationSearches;
using Exploration.Infrastructure.Persistence.QuestionnaireAnswers;
using Exploration.Infrastructure.Persistence.Questionnaires;
using Exploration.Infrastructure.Persistence.RecordedPositions;
using Exploration.Infrastructure.Persistence.TourExecutions;
using Exploration.Infrastructure.Persistence.TourPreferences;
using Exploration.Infrastructure.Persistence.TourReviews;
using Exploration.Infrastructure.Persistence.Tours;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure;
using Exploration.Application.Conversations;
using Exploration.Application.TourConversationMessaging;
using Exploration.Infrastructure.Persistence.Conversations;

namespace Exploration.Infrastructure;

public static class ExplorationModuleExtensions
{
    public static IServiceCollection AddExplorationModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<ExplorationDbContext>(configuration, "exploration");
        services.AddHostedService<ExplorationModuleInitializer>();
        services.AddAutoMapper(mapper => mapper.AddProfile<ExplorationMapperProfile>());

        services.AddScoped<ITourRepository, TourRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ExplorationDbContext>());
        services.AddScoped<ITourReadRepository, TourReadRepository>();
        services.AddScoped<ITourPreferenceRepository, TourPreferenceRepository>();
        services.AddScoped<ITourPreferenceReadRepository, TourPreferenceReadRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IChatMessageRepository, ChatMessageRepository>();
        services.AddScoped<IConversationReadRepository, ConversationReadRepository>();
        services.AddScoped<ITourExecutionRepository, TourExecutionRepository>();
        services.AddScoped<ITourExecutionReadRepository, TourExecutionReadRepository>();
        services.AddScoped<IRecordedPositionRepository, RecordedPositionRepository>();
        services.AddScoped<IQuestionnaireRepository, QuestionnaireRepository>();
        services.AddScoped<IQuestionnaireReadRepository, QuestionnaireReadRepository>();
        services.AddScoped<IQuestionnaireAnswerRepository, QuestionnaireAnswerRepository>();
        services.AddScoped<IQuestionnaireAnswerReadRepository, QuestionnaireAnswerReadRepository>();
        services.AddScoped<ITourReviewRepository, TourReviewRepository>();
        services.AddScoped<ITourReviewReadRepository, TourReviewReadRepository>();
        services.AddScoped<ILocationSearchRepository, LocationSearchRepository>();

        services.AddScoped<TourAuthoringService>();
        services.AddScoped<TourAuthoringQueries>();
        services.AddScoped<KeyPointAuthoringService>();
        services.AddScoped<KeyPointAuthoringQueries>();
        services.AddScoped<TourBrowsingService>();
        services.AddScoped<TourBrowsingQueries>();
        services.AddScoped<TourPreferenceEditingService>();
        services.AddScoped<TourPreferenceEditingQueries>();
        services.AddScoped<TourConversationMessagingService>();
        services.AddScoped<TourConversationMessagingQueries>();
        services.AddScoped<TourStarter>();
        services.AddScoped<TourResumer>();
        services.AddScoped<TourProgressTracker>();
        services.AddScoped<TourExecutingService>();
        services.AddScoped<TourExecutingQueries>();
        services.AddScoped<PathDistanceCalculator>();
        services.AddScoped<ExecutionStatisticsCalculator>();
        services.AddScoped<TourExecutionBrowsingQueries>();
        services.AddScoped<QuestionnaireResultsCalculator>();
        services.AddScoped<QuestionnaireAuthoringService>();
        services.AddScoped<QuestionnaireAuthoringQueries>();
        services.AddScoped<QuestionnaireRespondingService>();
        services.AddScoped<QuestionnaireRespondingQueries>();
        services.AddScoped<TourReviewer>();
        services.AddScoped<TourReviewingService>();
        services.AddScoped<TourReviewingQueries>();
        services.AddScoped<CompletedTourSharingQueries>();
        services.AddScoped<DemandAnalyzer>();
        services.AddScoped<DemandInsightQueries>();
        services.AddScoped<IExplorationApi, ExplorationApi>();

        return services;
    }
}
