using System.Net;
using System.Net.Http.Json;
using Exploration.Application.QuestionnaireAuthoring;
using Exploration.Application.Tours;
using Exploration.Domain.Questionnaires;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.QuestionnaireAuthoring;

public class QuestionnaireAuthoringQueryTests : BaseIntegrationTest
{
    public QuestionnaireAuthoringQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_lists_only_their_own_questionnaires()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var questionnaires = await client.GetFromJsonAsync<List<QuestionnaireDto>>("/api/exploration/questionnaires/mine", JsonOptions);

        questionnaires!.Select(questionnaire => (questionnaire.Id, questionnaire.Status)).Should().BeEquivalentTo(
            QuestionnaireSeed.All
                .Where(questionnaire => questionnaire.AuthorId == WellKnownUsers.Explorer)
                .Select(questionnaire => (questionnaire.Id, questionnaire.Status)));
        questionnaires!.Select(questionnaire => questionnaire.Status).Should().Contain(
            [QuestionnaireStatus.Draft, QuestionnaireStatus.Published, QuestionnaireStatus.Closed]);
        questionnaires.Should().NotContain(questionnaire => questionnaire.Id == QuestionnaireSeed.SecondExplorersDraftFoodWishes.Id);
    }

    [Fact]
    public async Task Author_without_questionnaires_gets_an_empty_list()
    {
        var authorWithoutQuestionnaires = Guid.NewGuid();
        var client = Factory.CreateClientFor(authorWithoutQuestionnaires, "explorer");

        var response = await client.GetAsync("/api/exploration/questionnaires/mine");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var questionnaires = await response.Content.ReadFromJsonAsync<List<QuestionnaireDto>>(JsonOptions);
        questionnaires.Should().BeEmpty();
    }

    [Fact]
    public async Task Author_sees_the_results_of_their_questionnaire()
    {
        var questionnaire = QuestionnaireSeed.PublishedCityToursWishes;
        var answers = QuestionnaireAnswerSeed.All.Where(answer => answer.QuestionnaireId == questionnaire.Id).ToList();
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var results = await client.GetFromJsonAsync<QuestionnaireResultsDto>($"/api/exploration/questionnaires/{questionnaire.Id}/results", JsonOptions);

        results!.Id.Should().Be(questionnaire.Id);
        results.Name.Should().Be(questionnaire.Name);
        results.Status.Should().Be(questionnaire.Status);
        results.AnswerCount.Should().Be(answers.Count);
        results.DifficultyVotes.Should().BeEquivalentTo(answers
            .SelectMany(answer => answer.Difficulties)
            .GroupBy(difficulty => difficulty)
            .Select(group => new DifficultyVoteDto(group.Key, group.Count())));
        results.TagVotes.Should().BeEquivalentTo(answers
            .SelectMany(answer => answer.Tags)
            .GroupBy(tag => tag)
            .Select(group => new TagVoteDto(group.Key, group.Count())));
        results.WithoutTransportCount.Should().Be(answers.Count(answer => answer.Transport is null));
        results.MostRequestedArea!.Center.Should().BeOneOf(answers.Select(answer =>
            new LocationDto(answer.Location.Latitude, answer.Location.Longitude)));
        results.TourSuggestion.Should().BeNull();
        results.Answers.Should().BeEquivalentTo(answers.Select(answer => new
        {
            answer.Difficulties,
            answer.Tags,
            Location = new LocationDto(answer.Location.Latitude, answer.Location.Longitude),
            answer.Transport
        }));
    }

    [Fact]
    public async Task Results_of_a_questionnaire_with_five_answers_carry_a_tour_suggestion()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var results = await client.GetFromJsonAsync<QuestionnaireResultsDto>($"/api/exploration/questionnaires/{QuestionnaireSeed.ClosedFortressToursWishesWithFiveAnswers.Id}/results", JsonOptions);

        results!.TourSuggestion.Should().NotBeNull();
    }

    [Fact]
    public async Task Author_does_not_see_the_results_of_another_authors_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.SecondExplorersPublishedMuseumWishes.Id}/results");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_questionnaire_results()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/results");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_questionnaire_results()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/results");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Author_gets_a_tour_suggestion_for_their_questionnaire_with_five_answers()
    {
        var questionnaire = QuestionnaireSeed.ClosedFortressToursWishesWithFiveAnswers;
        var answers = QuestionnaireAnswerSeed.All.Where(answer => answer.QuestionnaireId == questionnaire.Id).ToList();
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var suggestion = await client.GetFromJsonAsync<TourSuggestionDto>($"/api/exploration/questionnaires/{questionnaire.Id}/tour-suggestion", JsonOptions);

        suggestion!.Difficulty.Should().Be(answers
            .SelectMany(answer => answer.Difficulties)
            .GroupBy(difficulty => difficulty)
            .MaxBy(group => group.Count())!.Key);
        suggestion.Tags.Should().Equal(answers
            .SelectMany(answer => answer.Tags)
            .GroupBy(tag => tag)
            .OrderByDescending(group => group.Count())
            .Take(3)
            .Select(group => group.Key));
        suggestion.Center.Should().BeOneOf(answers.Select(answer =>
            new LocationDto(answer.Location.Latitude, answer.Location.Longitude)));
    }

    [Fact]
    public async Task Author_does_not_get_a_tour_suggestion_for_a_questionnaire_with_fewer_than_five_answers()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.PublishedCityToursWishes.Id}/tour-suggestion");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Author_does_not_get_a_tour_suggestion_for_another_authors_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.ClosedFortressToursWishesWithFiveAnswers.Id}/tour-suggestion");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Author_does_not_get_a_tour_suggestion_for_a_missing_questionnaire()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"/api/exploration/questionnaires/{Guid.NewGuid()}/tour-suggestion");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_get_a_tour_suggestion()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.ClosedFortressToursWishesWithFiveAnswers.Id}/tour-suggestion");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_get_a_tour_suggestion()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/exploration/questionnaires/{QuestionnaireSeed.ClosedFortressToursWishesWithFiveAnswers.Id}/tour-suggestion");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
