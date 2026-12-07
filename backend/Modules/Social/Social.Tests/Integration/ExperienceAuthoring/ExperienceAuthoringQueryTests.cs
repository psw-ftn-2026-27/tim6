using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.ExperienceAuthoring;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.ExperienceAuthoring;

public class ExperienceAuthoringQueryTests : BaseIntegrationTest
{
    public ExperienceAuthoringQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task My_experiences_are_only_the_explorers_own_newest_first()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expectedIds = ExperienceSeed.All
            .Where(experience => experience.AuthorId == WellKnownUsers.Explorer)
            .OrderByDescending(experience => experience.CreatedAt)
            .Select(experience => experience.Id);

        var experiences = await client.GetFromJsonAsync<List<MyExperienceDto>>("/api/social/experiences/mine", JsonOptions);

        experiences!.Select(experience => experience.Id).Should().Equal(expectedIds);
    }
}
