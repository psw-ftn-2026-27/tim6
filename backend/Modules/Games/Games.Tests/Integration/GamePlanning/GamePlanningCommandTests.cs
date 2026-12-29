using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.GamePlanning;
using Games.Domain.Challenges;
using Games.Domain.GamePlans;
using Games.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Shared.Contracts.Jobs;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.GamePlanning;

public class GamePlanningCommandTests : BaseIntegrationTest
{
    public GamePlanningCommandTests(GamesApiFactory factory) : base(factory) { }

    // A walk from the old town to the fortress with time for every challenge along the way.
    private static readonly PlanSuggestionQuery Walk = new(45.2560, 19.8420, 45.2520, 19.8650, 480,
        [ChallengeTheme.Action, ChallengeTheme.Calm, ChallengeTheme.Food, ChallengeTheme.Sights], null);

    [Fact]
    public async Task Explorer_starts_a_plan_that_is_stored_as_active_with_its_steps()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.PostAsJsonAsync("/api/games/game-plan", Walk, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var planId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.GamePlans.Single(plan => plan.Id == planId);
        stored.ExplorerId.Should().Be(WellKnownUsers.SecondExplorer);
        stored.Status.Should().Be(GamePlanStatus.Active);
        stored.Deadline.Should().Be(stored.StartedAt.AddMinutes(Walk.AvailableMinutes));
        stored.Steps.Select(step => step.ChallengeId).Should().Contain(QuizSeed.PublishedOldTown.Id);
        stored.Steps.Select(step => step.Position).Should().Equal(Enumerable.Range(1, stored.Steps.Count));
        var job = Factory.Jobs.Scheduled.Should()
            .ContainSingle(scheduled => scheduled.JobName == PlanDeadlineJobHandler.Name && scheduled.EntityId == planId)
            .Subject;
        job.ScheduledFor.Should().BeCloseTo(stored.Deadline, TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Explorer_with_an_active_plan_cannot_start_another()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var countBefore = arrangeContext.GamePlans.Count();

        var response = await client.PostAsJsonAsync("/api/games/game-plan", Walk, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.GamePlans.Count().Should().Be(countBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_start_a_plan()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/games/game-plan", Walk, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_start_a_plan()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync("/api/games/game-plan", Walk, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Explorer_abandons_the_active_plan()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync("/api/games/game-plan/active/abandon", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.GamePlans.Single(plan => plan.Id == GamePlanSeed.ExplorerActivePlan.Id);
        stored.Status.Should().Be(GamePlanStatus.Abandoned);
        stored.EndedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Explorer_without_an_active_plan_cannot_abandon_one()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var abandonedBefore = arrangeContext.GamePlans.Count(plan => plan.Status == GamePlanStatus.Abandoned);

        var response = await client.PostAsync("/api/games/game-plan/active/abandon", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.GamePlans.Count(plan => plan.Status == GamePlanStatus.Abandoned).Should().Be(abandonedBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_abandon_a_plan()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync("/api/games/game-plan/active/abandon", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_abandon_a_plan()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync("/api/games/game-plan/active/abandon", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // The job is not run through JobRunningService.RunAsync, which runs a job stored on the shared
    // schema: the module's tests can neither seed that job nor read it, because the shared DbContext
    // is internal to Shared. So the test calls the plan's handler the way the runner would.
    [Fact]
    public async Task Deadline_job_ends_the_active_plan_as_failed_at_its_deadline()
    {
        var plan = GamePlanSeed.ExplorerActivePlan;
        using var scope = Factory.Services.CreateScope();
        var handler = scope.ServiceProvider.GetServices<IJobHandler>()
            .Single(registered => registered.JobName == PlanDeadlineJobHandler.Name);

        await handler.HandleAsync(plan.Id, plan.Deadline);

        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.GamePlans.Single(candidate => candidate.Id == plan.Id);
        stored.Status.Should().Be(GamePlanStatus.Failed);
        stored.EndedAt.Should().Be(plan.Deadline);
    }
}
