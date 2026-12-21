using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.ExperienceAuthoring;
using Social.Application.Experiences;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.ExperienceAuthoring;

public class ExperienceAuthoringCommandTests : BaseIntegrationTest
{
    public ExperienceAuthoringCommandTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Experience_about_a_purchased_and_completed_tour_is_published_with_the_tour_name_from_exploration()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new PublishExperienceDto(TourSeed.PublishedMonasteries.Id, "Tri manastira u jednom danu.", 5,
            [new ExperienceMomentDto("/api/shared/images/krusedol.jpg", "Krušedol u jutarnjoj magli.")]);
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var experienceCountBefore = arrangeContext.Experiences.Count();

        var response = await client.PostAsJsonAsync("/api/social/experiences", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var experienceId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Experiences.Count().Should().Be(experienceCountBefore + 1);
        var stored = assertContext.Experiences.Single(experience => experience.Id == experienceId);
        stored.AuthorId.Should().Be(WellKnownUsers.Explorer);
        stored.TourId.Should().Be(TourSeed.PublishedMonasteries.Id);
        stored.TourName.Should().Be(TourSeed.PublishedMonasteries.Name);
        stored.Story.Should().Be("Tri manastira u jednom danu.");
        stored.Rating.Value.Should().Be(5);
        var moment = stored.Moments.Should().ContainSingle().Subject;
        moment.Image.Should().Be("/api/shared/images/krusedol.jpg");
        moment.Description.Should().Be("Krušedol u jutarnjoj magli.");
    }

    [Fact]
    public async Task Second_experience_about_the_same_tour_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new PublishExperienceDto(TourSeed.PublishedVineyards.Id, "Još jedna priča o vinogradima.", 4, []);
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var experienceCountBefore = arrangeContext.Experiences.Count();

        var response = await client.PostAsJsonAsync("/api/social/experiences", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Experiences.Count().Should().Be(experienceCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_publish_an_experience()
    {
        var client = Factory.CreateClient();
        var request = new PublishExperienceDto(TourSeed.PublishedMonasteries.Id, "Tri manastira u jednom danu.", 5, []);

        var response = await client.PostAsJsonAsync("/api/social/experiences", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_publish_an_experience()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = new PublishExperienceDto(TourSeed.PublishedMonasteries.Id, "Tri manastira u jednom danu.", 5, []);

        var response = await client.PostAsJsonAsync("/api/social/experiences", request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
