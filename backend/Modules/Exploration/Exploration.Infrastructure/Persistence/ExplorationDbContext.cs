using Exploration.Application;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.QuestionnaireAnswers;
using Exploration.Domain.Questionnaires;
using Exploration.Domain.RecordedPositions;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.TourPreferences;
using Exploration.Domain.TourReviews;
using Exploration.Domain.Tours;
using Exploration.Infrastructure.Persistence.LocationSearches;
using Exploration.Infrastructure.Persistence.QuestionnaireAnswers;
using Exploration.Infrastructure.Persistence.Questionnaires;
using Exploration.Infrastructure.Persistence.RecordedPositions;
using Exploration.Infrastructure.Persistence.TourExecutions;
using Exploration.Infrastructure.Persistence.TourPreferences;
using Exploration.Infrastructure.Persistence.TourReviews;
using Exploration.Infrastructure.Persistence.Tours;
using Exploration.Infrastructure.Persistence.Conversations;
using Shared.Domain.Conversations;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence;

internal sealed class ExplorationDbContext : DbContext, IUnitOfWork
{
    public ExplorationDbContext(DbContextOptions<ExplorationDbContext> options) : base(options) { }

    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<TourPreference> TourPreferences => Set<TourPreference>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<TourExecution> TourExecutions => Set<TourExecution>();
    public DbSet<RecordedPosition> RecordedPositions => Set<RecordedPosition>();
    public DbSet<TourReview> TourReviews => Set<TourReview>();
    public DbSet<Questionnaire> Questionnaires => Set<Questionnaire>();
    public DbSet<QuestionnaireAnswer> QuestionnaireAnswers => Set<QuestionnaireAnswer>();
    public DbSet<LocationSearch> LocationSearches => Set<LocationSearch>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("exploration");
        builder.ConfigureTours();
        builder.ConfigureTourPreferences();
        builder.ConfigureConversations();
        builder.ConfigureTourExecutions();
        builder.ConfigureRecordedPositions();
        builder.ConfigureTourReviews();
        builder.ConfigureQuestionnaires();
        builder.ConfigureQuestionnaireAnswers();
        builder.ConfigureLocationSearches();
    }
}
