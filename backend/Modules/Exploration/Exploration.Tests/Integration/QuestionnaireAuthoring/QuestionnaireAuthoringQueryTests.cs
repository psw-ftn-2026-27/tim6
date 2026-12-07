using System.Net.Http.Json;
using Exploration.Application.QuestionnaireAuthoring;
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

        questionnaires!.Select(questionnaire => questionnaire.Id).Should().BeEquivalentTo(
            QuestionnaireSeed.All
                .Where(questionnaire => questionnaire.AuthorId == WellKnownUsers.Explorer)
                .Select(questionnaire => questionnaire.Id));
        questionnaires.Should().NotContain(questionnaire => questionnaire.Id == QuestionnaireSeed.SecondExplorersDraftFoodWishes.Id);
    }
}
