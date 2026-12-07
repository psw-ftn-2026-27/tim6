using System.Net;
using System.Text.Json;
using FluentAssertions;
using Social.Application.ExperienceReading;
using Social.Application.Experiences;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.ExperienceReading;

public class ExperienceReadingQueryTests : BaseIntegrationTest
{
    public ExperienceReadingQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Guest_without_an_account_opens_an_experience_that_shows_no_author_email()
    {
        var client = Factory.CreateClient();
        var seeded = ExperienceSeed.ExplorersVineyardsWithMoments;

        var response = await client.GetAsync($"/api/social/experiences/{seeded.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        var experience = JsonSerializer.Deserialize<ExperienceDto>(body, JsonOptions);
        experience!.Id.Should().Be(seeded.Id);
        experience.TourId.Should().Be(seeded.TourId);
        experience.TourName.Should().Be(seeded.TourName);
        experience.Story.Should().Be(seeded.Story);
        experience.Rating.Should().Be(seeded.Rating.Value);
        experience.Moments.Should().Equal(
            seeded.Moments.Select(moment => new ExperienceMomentDto(moment.Image, moment.Description)));
        body.Should().NotContainEquivalentOf("email");
    }
}
