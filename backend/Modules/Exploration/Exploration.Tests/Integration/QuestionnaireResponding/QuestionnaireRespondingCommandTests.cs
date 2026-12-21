using System.Net;
using System.Net.Http.Json;
using Exploration.Application.QuestionnaireResponding;
using Exploration.Application.Tours;
using Exploration.Domain.Tours;
using Exploration.Infrastructure.Persistence;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.QuestionnaireResponding;

public class QuestionnaireRespondingCommandTests : BaseIntegrationTest
{
    public QuestionnaireRespondingCommandTests(ExplorationApiFactory factory) : base(factory) { }

    private static SaveQuestionnaireAnswerDto CreateRequest() =>
        new([TourDifficulty.Moderate, TourDifficulty.Easy], ["tvrđava", "istorija"], new LocationDto(45.2528, 19.8628), null);

    [Fact]
    public async Task Tourist_submits_an_answer_to_a_published_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = CreateRequest();
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var answerCountBefore = arrangeContext.QuestionnaireAnswers.Count();

        var response = await client.PostAsJsonAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/answer", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var createdId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.QuestionnaireAnswers.Count().Should().Be(answerCountBefore + 1);
        var stored = assertContext.QuestionnaireAnswers.Single(answer => answer.Id == createdId);
        stored.QuestionnaireId.Should().Be(QuestionnaireSeed.PublishedCityToursWishes.Id);
        stored.TouristId.Should().Be(WellKnownUsers.Explorer);
        stored.Difficulties.Should().Equal(request.Difficulties);
        stored.Tags.Should().Equal(request.Tags);
        stored.Location.Should().Be(new Location(45.2528, 19.8628));
        stored.Transport.Should().BeNull();
    }

    [Fact]
    public async Task Tourist_cannot_answer_a_questionnaire_that_does_not_exist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var answerCountBefore = arrangeContext.QuestionnaireAnswers.Count();

        var response = await client.PostAsJsonAsync($"/api/exploration/questionnaires/{Guid.NewGuid()}/answer", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.QuestionnaireAnswers.Count().Should().Be(answerCountBefore);
    }

    [Fact]
    public async Task Tourist_cannot_answer_the_same_questionnaire_twice()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var answerCountBefore = arrangeContext.QuestionnaireAnswers.Count();

        var response = await client.PostAsJsonAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/answer", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.QuestionnaireAnswers.Count().Should().Be(answerCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_answer_a_questionnaire()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/answer", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_answer_a_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/answer", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Tourist_updates_their_answer_without_changing_when_it_was_first_submitted()
    {
        var answer = QuestionnaireAnswerSeed.SecondExplorersCityToursAnswer;
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var request = CreateRequest();
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var submittedAtBefore = arrangeContext.QuestionnaireAnswers.Single(stored => stored.Id == answer.Id).SubmittedAt;

        var response = await client.PutAsJsonAsync($"/api/exploration/questionnaires/{answer.QuestionnaireId}/answer", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.QuestionnaireAnswers.Single(stored => stored.Id == answer.Id);
        stored.Difficulties.Should().Equal(request.Difficulties);
        stored.Tags.Should().Equal(request.Tags);
        stored.Location.Should().Be(new Location(45.2528, 19.8628));
        stored.Transport.Should().BeNull();
        stored.SubmittedAt.Should().Be(submittedAtBefore);
    }

    [Fact]
    public async Task Tourist_without_an_answer_cannot_update_it()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/answer", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.QuestionnaireAnswers.Should().NotContain(answer =>
            answer.QuestionnaireId == QuestionnaireSeed.PublishedCityToursWishes.Id && answer.TouristId == WellKnownUsers.Explorer);
    }

    [Fact]
    public async Task Answer_to_a_closed_questionnaire_stays_unchanged()
    {
        var answer = QuestionnaireAnswerSeed.SecondExplorersWineToursAnswer;
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.PutAsJsonAsync($"/api/exploration/questionnaires/{answer.QuestionnaireId}/answer", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.QuestionnaireAnswers.Single(stored => stored.Id == answer.Id);
        stored.Difficulties.Should().Equal(answer.Difficulties);
        stored.Tags.Should().Equal(answer.Tags);
        stored.Location.Should().Be(answer.Location);
        stored.Transport.Should().Be(answer.Transport);
    }

    [Fact]
    public async Task Anonymous_user_cannot_update_an_answer()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/answer", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_update_an_answer()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PutAsJsonAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/answer", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Tourist_deletes_their_answer()
    {
        var answer = QuestionnaireAnswerSeed.SecondExplorersCityToursAnswer;
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var answerCountBefore = arrangeContext.QuestionnaireAnswers.Count();

        var response = await client.DeleteAsync($"/api/exploration/questionnaires/{answer.QuestionnaireId}/answer");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.QuestionnaireAnswers.Count().Should().Be(answerCountBefore - 1);
        assertContext.QuestionnaireAnswers.Should().NotContain(stored => stored.Id == answer.Id);
    }

    [Fact]
    public async Task Tourist_without_an_answer_cannot_delete_it()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var answerCountBefore = arrangeContext.QuestionnaireAnswers.Count();

        var response = await client.DeleteAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/answer");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.QuestionnaireAnswers.Count().Should().Be(answerCountBefore);
    }

    [Fact]
    public async Task Answer_to_a_closed_questionnaire_cannot_be_deleted()
    {
        var answer = QuestionnaireAnswerSeed.SecondExplorersWineToursAnswer;
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.DeleteAsync($"/api/exploration/questionnaires/{answer.QuestionnaireId}/answer");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.QuestionnaireAnswers.Should().Contain(stored => stored.Id == answer.Id);
    }

    [Fact]
    public async Task Anonymous_user_cannot_delete_an_answer()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/answer");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_delete_an_answer()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/answer");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
