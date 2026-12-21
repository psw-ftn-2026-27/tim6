using System.Net;
using System.Net.Http.Json;
using Exploration.Application.QuestionnaireAuthoring;
using Exploration.Domain.Questionnaires;
using Exploration.Infrastructure.Persistence;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.QuestionnaireAuthoring;

public class QuestionnaireAuthoringCommandTests : BaseIntegrationTest
{
    public QuestionnaireAuthoringCommandTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_creates_a_draft_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new CreateQuestionnaireDto("Želje za biciklističke ture", "Kojim stazama biste voleli da vozite bicikl?");
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var questionnaireCountBefore = arrangeContext.Questionnaires.Count();

        var response = await client.PostAsJsonAsync("/api/exploration/questionnaires", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var createdId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Questionnaires.Count().Should().Be(questionnaireCountBefore + 1);
        var stored = assertContext.Questionnaires.Single(questionnaire => questionnaire.Id == createdId);
        stored.AuthorId.Should().Be(WellKnownUsers.Explorer);
        stored.Name.Should().Be(request.Name);
        stored.Description.Should().Be(request.Description);
        stored.Status.Should().Be(QuestionnaireStatus.Draft);
    }

    [Fact]
    public async Task Author_cannot_create_a_questionnaire_without_a_name()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new CreateQuestionnaireDto("   ", "Kojim stazama biste voleli da vozite bicikl?");
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var questionnaireCountBefore = arrangeContext.Questionnaires.Count();

        var response = await client.PostAsJsonAsync("/api/exploration/questionnaires", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Questionnaires.Count().Should().Be(questionnaireCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_create_a_questionnaire()
    {
        var client = Factory.CreateClient();
        var request = new CreateQuestionnaireDto("Želje za biciklističke ture", "Kojim stazama biste voleli da vozite bicikl?");

        var response = await client.PostAsJsonAsync("/api/exploration/questionnaires", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_create_a_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = new CreateQuestionnaireDto("Želje za biciklističke ture", "Kojim stazama biste voleli da vozite bicikl?");

        var response = await client.PostAsJsonAsync("/api/exploration/questionnaires", request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Author_publishes_their_draft_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.DraftHikingWishes.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.Questionnaires.Single(questionnaire => questionnaire.Id == QuestionnaireSeed.DraftHikingWishes.Id);
        stored.Status.Should().Be(QuestionnaireStatus.Published);
    }

    [Fact]
    public async Task Explorer_cannot_publish_another_authors_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.PostAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.DraftHikingWishes.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.Questionnaires.Single(questionnaire => questionnaire.Id == QuestionnaireSeed.DraftHikingWishes.Id);
        stored.Status.Should().Be(QuestionnaireStatus.Draft);
    }

    [Fact]
    public async Task Author_cannot_publish_an_already_published_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.Questionnaires.Single(questionnaire => questionnaire.Id == QuestionnaireSeed.PublishedCityToursWishes.Id);
        stored.Status.Should().Be(QuestionnaireStatus.Published);
    }

    [Fact]
    public async Task Anonymous_user_cannot_publish_a_questionnaire()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.DraftHikingWishes.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_publish_a_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.DraftHikingWishes.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Author_closes_their_published_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/close", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.Questionnaires.Single(questionnaire => questionnaire.Id == QuestionnaireSeed.PublishedCityToursWishes.Id);
        stored.Status.Should().Be(QuestionnaireStatus.Closed);
    }

    [Fact]
    public async Task Explorer_cannot_close_another_authors_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.PostAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/close", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.Questionnaires.Single(questionnaire => questionnaire.Id == QuestionnaireSeed.PublishedCityToursWishes.Id);
        stored.Status.Should().Be(QuestionnaireStatus.Published);
    }

    [Fact]
    public async Task Anonymous_user_cannot_close_a_questionnaire()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/close", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_close_a_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/close", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Author_deletes_their_closed_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var questionnaireCountBefore = arrangeContext.Questionnaires.Count();

        var response = await client.DeleteAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.ClosedWineToursWishes.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Questionnaires.Count().Should().Be(questionnaireCountBefore - 1);
        assertContext.Questionnaires.Should().NotContain(questionnaire => questionnaire.Id == QuestionnaireSeed.ClosedWineToursWishes.Id);
    }

    [Fact]
    public async Task Deleting_a_questionnaire_also_deletes_its_answers()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.ClosedWineToursWishes.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.QuestionnaireAnswers.Should().NotContain(answer => answer.QuestionnaireId == QuestionnaireSeed.ClosedWineToursWishes.Id);
    }

    [Fact]
    public async Task Explorer_cannot_delete_another_authors_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.DeleteAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.ClosedWineToursWishes.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Questionnaires.Should().Contain(questionnaire => questionnaire.Id == QuestionnaireSeed.ClosedWineToursWishes.Id);
    }

    [Fact]
    public async Task Author_cannot_delete_a_published_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Questionnaires.Should().Contain(questionnaire => questionnaire.Id == QuestionnaireSeed.PublishedCityToursWishes.Id);
    }

    [Fact]
    public async Task Author_cannot_delete_a_closed_questionnaire_from_which_a_tour_was_created()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.ClosedFortressToursWishesWithFiveAnswers.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.Questionnaires.Should().Contain(questionnaire => questionnaire.Id == QuestionnaireSeed.ClosedFortressToursWishesWithFiveAnswers.Id);
    }

    [Fact]
    public async Task Anonymous_user_cannot_delete_a_questionnaire()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.ClosedWineToursWishes.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_delete_a_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.ClosedWineToursWishes.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
