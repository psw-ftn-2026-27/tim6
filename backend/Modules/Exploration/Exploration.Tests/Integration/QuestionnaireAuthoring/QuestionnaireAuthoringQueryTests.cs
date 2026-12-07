using System.Net;
using System.Net.Http.Json;
using Exploration.Application.QuestionnaireAuthoring;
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
}
