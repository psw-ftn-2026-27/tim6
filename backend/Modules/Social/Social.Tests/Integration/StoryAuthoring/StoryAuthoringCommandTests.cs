using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.StoryAuthoring;
using Social.Domain.Stories;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.StoryAuthoring;

public class StoryAuthoringCommandTests : BaseIntegrationTest
{
    public StoryAuthoringCommandTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Story_about_a_completed_tour_is_published_with_the_image_author_tour_name_and_publication_time()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new PublishStoryDto("/api/shared/images/velika-terasa.jpg", StoryReferenceType.Tour, TourSeed.PublishedPalic.Id);
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var storyCountBefore = arrangeContext.Stories.Count();

        var response = await client.PostAsJsonAsync("/api/social/stories", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var storyId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Count().Should().Be(storyCountBefore + 1);
        var stored = assertContext.Stories.Single(story => story.Id == storyId);
        stored.AuthorId.Should().Be(WellKnownUsers.Explorer);
        stored.Image.Should().Be("/api/shared/images/velika-terasa.jpg");
        stored.Reference.Should().Be(new StoryReference(StoryReferenceType.Tour, TourSeed.PublishedPalic.Id, TourSeed.PublishedPalic.Name));
        stored.PublishedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task Story_about_a_solved_challenge_is_published_with_the_challenge_name()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var challenge = LocationChallengeSeed.PublishedFortressGate;
        var request = new PublishStoryDto("/api/shared/images/kapija.jpg", StoryReferenceType.Challenge, challenge.Id);

        var response = await client.PostAsJsonAsync("/api/social/stories", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var storyId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.Stories.Single(story => story.Id == storyId);
        stored.Reference.Should().Be(new StoryReference(StoryReferenceType.Challenge, challenge.Id, challenge.Name));
    }

    [Fact]
    public async Task Story_about_the_authors_published_blog_is_published_with_the_blog_title()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var blog = BlogSeed.PublishedRiverbank;
        var request = new PublishStoryDto("/api/shared/images/kej.jpg", StoryReferenceType.Blog, blog.Id);

        var response = await client.PostAsJsonAsync("/api/social/stories", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var storyId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.Stories.Single(story => story.Id == storyId);
        stored.Reference.Should().Be(new StoryReference(StoryReferenceType.Blog, blog.Id, blog.Title));
    }

    [Fact]
    public async Task Story_about_a_blog_that_does_not_exist_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new PublishStoryDto("/api/shared/images/kej.jpg", StoryReferenceType.Blog, Guid.NewGuid());
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var storyCountBefore = arrangeContext.Stories.Count();

        var response = await client.PostAsJsonAsync("/api/social/stories", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Count().Should().Be(storyCountBefore);
    }

    [Fact]
    public async Task Story_about_a_tour_the_author_has_not_completed_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new PublishStoryDto("/api/shared/images/strazilovo.jpg", StoryReferenceType.Tour, TourSeed.PublishedForestTrail.Id);
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var storyCountBefore = arrangeContext.Stories.Count();

        var response = await client.PostAsJsonAsync("/api/social/stories", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Count().Should().Be(storyCountBefore);
    }

    [Fact]
    public async Task Story_with_an_unknown_reference_type_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new { image = "/api/shared/images/strazilovo.jpg", referenceType = 7, referenceId = TourSeed.PublishedMonasteries.Id };
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var storyCountBefore = arrangeContext.Stories.Count();

        var response = await client.PostAsJsonAsync("/api/social/stories", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Count().Should().Be(storyCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_publish_a_story()
    {
        var client = Factory.CreateClient();
        var request = new PublishStoryDto("/api/shared/images/velika-terasa.jpg", StoryReferenceType.Tour, TourSeed.PublishedPalic.Id);

        var response = await client.PostAsJsonAsync("/api/social/stories", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_publish_a_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = new PublishStoryDto("/api/shared/images/velika-terasa.jpg", StoryReferenceType.Tour, TourSeed.PublishedPalic.Id);

        var response = await client.PostAsJsonAsync("/api/social/stories", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Author_deletes_their_story_and_it_no_longer_exists()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var storyId = StorySeed.ExplorersExpiredVineyardsStory.Id;

        var response = await client.DeleteAsync($"/api/social/stories/{storyId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Any(story => story.Id == storyId).Should().BeFalse();
    }

    [Fact]
    public async Task Deleting_the_last_story_of_a_tour_removes_the_collection_of_that_tour()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var storyId = StorySeed.ExplorersOnlyExpiredHighlightedSalashesStory.Id;
        var collectionId = TravelCollectionSeed.ExplorersPublishedSalashes.Id;

        var response = await client.DeleteAsync($"/api/social/stories/{storyId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Any(story => story.Id == storyId).Should().BeFalse();
        assertContext.TravelCollections.Any(collection => collection.Id == collectionId).Should().BeFalse();
    }

    [Fact]
    public async Task Deleting_a_story_that_does_not_exist_is_rejected()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var storyCountBefore = arrangeContext.Stories.Count();

        var response = await client.DeleteAsync($"/api/social/stories/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Count().Should().Be(storyCountBefore);
    }

    [Fact]
    public async Task Deleting_another_authors_story_is_rejected_and_the_story_stays_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var storyId = StorySeed.SecondExplorersActiveVineyardsStory.Id;

        var response = await client.DeleteAsync($"/api/social/stories/{storyId}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.Stories.Any(story => story.Id == storyId).Should().BeTrue();
    }

    [Fact]
    public async Task Anonymous_user_cannot_delete_a_story()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/social/stories/{StorySeed.ExplorersExpiredVineyardsStory.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_delete_a_story()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/social/stories/{StorySeed.ExplorersExpiredVineyardsStory.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
