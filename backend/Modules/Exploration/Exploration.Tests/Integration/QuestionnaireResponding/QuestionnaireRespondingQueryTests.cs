using System.Net;
using System.Net.Http.Json;
using Exploration.Application.QuestionnaireResponding;
using Exploration.Application.Tours;
using Exploration.Domain.Questionnaires;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.QuestionnaireResponding;

public class QuestionnaireRespondingQueryTests : BaseIntegrationTest
{
    public QuestionnaireRespondingQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tourist_lists_only_published_questionnaires_with_whether_they_answered()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var questionnaires = await client.GetFromJsonAsync<PageResult<PublishedQuestionnaireDto>>("/api/exploration/questionnaires/published", JsonOptions);

        var published = QuestionnaireSeed.All.Where(questionnaire => questionnaire.Status == QuestionnaireStatus.Published).ToList();
        questionnaires!.Items.Select(questionnaire => (questionnaire.Id, questionnaire.Answered)).Should().BeEquivalentTo(
            published.Select(questionnaire => (
                questionnaire.Id,
                QuestionnaireAnswerSeed.All.Any(answer =>
                    answer.QuestionnaireId == questionnaire.Id && answer.TouristId == WellKnownUsers.SecondExplorer))));
        questionnaires.Items.Should().Contain(questionnaire =>
            questionnaire.Id == QuestionnaireSeed.PublishedCityToursWishes.Id && questionnaire.Answered);
        questionnaires.Items.Should().Contain(questionnaire =>
            questionnaire.Id == QuestionnaireSeed.SecondExplorersPublishedMuseumWishes.Id && !questionnaire.Answered);
        questionnaires.TotalCount.Should().Be(published.Count);
    }

    [Fact]
    public async Task Tourist_sees_their_own_answer_on_a_published_questionnaire()
    {
        var answer = QuestionnaireAnswerSeed.SecondExplorersCityToursAnswer;
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var questionnaire = await client.GetFromJsonAsync<OpenQuestionnaireDto>($"/api/exploration/questionnaires/published/{answer.QuestionnaireId}", JsonOptions);

        questionnaire!.Name.Should().Be(QuestionnaireSeed.PublishedCityToursWishes.Name);
        questionnaire.Description.Should().Be(QuestionnaireSeed.PublishedCityToursWishes.Description);
        questionnaire.Answer!.Difficulties.Should().Equal(answer.Difficulties);
        questionnaire.Answer.Tags.Should().Equal(answer.Tags);
        questionnaire.Answer.Location.Should().Be(new LocationDto(answer.Location.Latitude, answer.Location.Longitude));
        questionnaire.Answer.Transport.Should().Be(answer.Transport);
    }

    [Fact]
    public async Task Tourist_does_not_see_another_tourists_answer()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var questionnaire = await client.GetFromJsonAsync<OpenQuestionnaireDto>($"/api/exploration/questionnaires/published/{QuestionnaireSeed.PublishedCityToursWishes.Id}", JsonOptions);

        questionnaire!.Id.Should().Be(QuestionnaireSeed.PublishedCityToursWishes.Id);
        questionnaire.Answer.Should().BeNull();
    }

    [Fact]
    public async Task Tourist_cannot_see_a_questionnaire_that_is_not_published()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync($"/api/exploration/questionnaires/published/{QuestionnaireSeed.ClosedWineToursWishes.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
