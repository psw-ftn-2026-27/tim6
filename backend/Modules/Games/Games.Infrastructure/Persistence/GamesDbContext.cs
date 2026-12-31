using Games.Application;
using Games.Domain.ChallengeProgresses;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.GamePlans;
using Games.Domain.GroupHuntRuns;
using Games.Domain.GroupHunts;
using Games.Domain.HuntWaitingRooms;
using Games.Domain.LocationChallengeAttempts;
using Games.Domain.LocationChallenges;
using Games.Domain.QuizAttempts;
using Games.Domain.Quizzes;
using Games.Domain.SocialChallenges;
using Games.Domain.SpotBankEntries;
using Games.Domain.SpotSuggestions;
using Games.Domain.Stories;
using Games.Domain.StoryPlays;
using Games.Domain.TeamInvitations;
using Games.Domain.TeamOffers;
using Games.Domain.Teams;
using Games.Infrastructure.Persistence.ChallengeProgresses;
using Games.Infrastructure.Persistence.CoinAccounts;
using Games.Infrastructure.Persistence.ExplorerExperiences;
using Games.Infrastructure.Persistence.GamePlans;
using Games.Infrastructure.Persistence.GroupHuntRuns;
using Games.Infrastructure.Persistence.GroupHunts;
using Games.Infrastructure.Persistence.HuntWaitingRooms;
using Games.Infrastructure.Persistence.LocationChallengeAttempts;
using Games.Infrastructure.Persistence.LocationChallenges;
using Games.Infrastructure.Persistence.QuizAttempts;
using Games.Infrastructure.Persistence.Quizzes;
using Games.Infrastructure.Persistence.SocialChallenges;
using Games.Infrastructure.Persistence.SpotBankEntries;
using Games.Infrastructure.Persistence.SpotSuggestions;
using Games.Infrastructure.Persistence.Stories;
using Games.Infrastructure.Persistence.StoryPlays;
using Games.Infrastructure.Persistence.TeamInvitations;
using Games.Infrastructure.Persistence.TeamOffers;
using Games.Infrastructure.Persistence.Teams;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shared.Domain.Exceptions;

namespace Games.Infrastructure.Persistence;

internal sealed class GamesDbContext : DbContext, IUnitOfWork
{
    public GamesDbContext(DbContextOptions<GamesDbContext> options) : base(options) { }

    public DbSet<SocialChallenge> SocialChallenges => Set<SocialChallenge>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
    public DbSet<ChallengeProgress> ChallengeProgresses => Set<ChallengeProgress>();
    public DbSet<LocationChallenge> LocationChallenges => Set<LocationChallenge>();
    public DbSet<LocationChallengeAttempt> LocationChallengeAttempts => Set<LocationChallengeAttempt>();
    public DbSet<ExplorerExperience> ExplorerExperiences => Set<ExplorerExperience>();
    public DbSet<SpotSuggestion> SpotSuggestions => Set<SpotSuggestion>();
    public DbSet<SpotBankEntry> SpotBankEntries => Set<SpotBankEntry>();
    public DbSet<GamePlan> GamePlans => Set<GamePlan>();
    public DbSet<GroupHunt> GroupHunts => Set<GroupHunt>();
    public DbSet<HuntWaitingRoom> HuntWaitingRooms => Set<HuntWaitingRoom>();
    public DbSet<GroupHuntRun> GroupHuntRuns => Set<GroupHuntRun>();
    public DbSet<CoinAccount> CoinAccounts => Set<CoinAccount>();
    public DbSet<Story> Stories => Set<Story>();
    public DbSet<StoryPlay> StoryPlays => Set<StoryPlay>();
    public DbSet<TeamOffer> TeamOffers => Set<TeamOffer>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamInvitation> TeamInvitations => Set<TeamInvitation>();

    // Another request changed the same data first, or added the same row first. The whole save is
    // rejected, so nothing of it is stored, and the explorer is asked to try again.
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception is DbUpdateConcurrencyException
            || exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new DomainException("Something changed at the same moment, so nothing was saved. Please try again.");
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("games");
        builder.ConfigureSocialChallenges();
        builder.ConfigureQuizzes();
        builder.ConfigureQuizAttempts();
        builder.ConfigureChallengeProgresses();
        builder.ConfigureLocationChallenges();
        builder.ConfigureLocationChallengeAttempts();
        builder.ConfigureExplorerExperiences();
        builder.ConfigureSpotSuggestions();
        builder.ConfigureSpotBankEntries();
        builder.ConfigureGamePlans();
        builder.ConfigureGroupHunts();
        builder.ConfigureHuntWaitingRooms();
        builder.ConfigureGroupHuntRuns();
        builder.ConfigureCoinAccounts();
        builder.ConfigureStories();
        builder.ConfigureStoryPlays();
        builder.ConfigureTeamOffers();
        builder.ConfigureTeams();
        builder.ConfigureTeamInvitations();
    }
}
