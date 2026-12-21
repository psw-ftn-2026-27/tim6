using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.TravelCollectionAuthoring;
using Social.Domain.TravelCollections;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.TravelCollectionAuthoring;

public class TravelCollectionAuthoringCommandTests : BaseIntegrationTest
{
    public TravelCollectionAuthoringCommandTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_publishes_a_collection_and_it_is_stored_with_its_name_tags_and_published_state()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new PublishCollectionDto(TourSeed.PublishedVineyards.Id, "Bermet i vinogradi", [CollectionTag.Gastronomy, CollectionTag.Nature]);

        var response = await client.PostAsJsonAsync("/api/social/collections", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var collectionId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.TravelCollections.Single(collection => collection.Id == collectionId);
        stored.AuthorId.Should().Be(WellKnownUsers.Explorer);
        stored.TourId.Should().Be(TourSeed.PublishedVineyards.Id);
        stored.Name.Should().Be("Bermet i vinogradi");
        stored.Tags.Should().Equal(CollectionTag.Gastronomy, CollectionTag.Nature);
        stored.Status.Should().Be(CollectionStatus.Published);
    }

    [Fact]
    public async Task Publishing_a_collection_for_a_tour_that_already_has_one_is_rejected_and_no_new_collection_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var request = new PublishCollectionDto(TourSeed.PublishedSalashes.Id, "Opet salaši", []);
        using var arrangeContext = Factory.CreateContext<SocialDbContext>();
        var collectionCountBefore = arrangeContext.TravelCollections.Count();

        var response = await client.PostAsJsonAsync("/api/social/collections", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.TravelCollections.Count().Should().Be(collectionCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_publish_a_collection()
    {
        var client = Factory.CreateClient();
        var request = new PublishCollectionDto(TourSeed.PublishedVineyards.Id, "Bermet i vinogradi", []);

        var response = await client.PostAsJsonAsync("/api/social/collections", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_publish_a_collection()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = new PublishCollectionDto(TourSeed.PublishedVineyards.Id, "Bermet i vinogradi", []);

        var response = await client.PostAsJsonAsync("/api/social/collections", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Author_edits_the_name_and_tags_of_a_collection_and_the_new_values_are_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var collectionId = TravelCollectionSeed.ExplorersPublishedSalashes.Id;
        var request = new EditCollectionDto("Salaši i fijaker", [CollectionTag.FamilyTravel]);

        var response = await client.PutAsJsonAsync($"/api/social/collections/{collectionId}", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.TravelCollections.Single(collection => collection.Id == collectionId);
        stored.Name.Should().Be("Salaši i fijaker");
        stored.Tags.Should().Equal(CollectionTag.FamilyTravel);
    }

    [Fact]
    public async Task Anonymous_user_cannot_edit_a_collection()
    {
        var client = Factory.CreateClient();
        var request = new EditCollectionDto("Salaši i fijaker", []);

        var response = await client.PutAsJsonAsync($"/api/social/collections/{TravelCollectionSeed.ExplorersPublishedSalashes.Id}", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_edit_a_collection()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = new EditCollectionDto("Salaši i fijaker", []);

        var response = await client.PutAsJsonAsync($"/api/social/collections/{TravelCollectionSeed.ExplorersPublishedSalashes.Id}", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Author_unpublishes_a_collection_and_it_is_stored_as_withdrawn_with_the_same_name_and_tags()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = TravelCollectionSeed.ExplorersPublishedSalashes;

        var response = await client.PostAsync($"/api/social/collections/{seeded.Id}/unpublish", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        var stored = assertContext.TravelCollections.Single(collection => collection.Id == seeded.Id);
        stored.Status.Should().Be(CollectionStatus.Withdrawn);
        stored.Name.Should().Be(seeded.Name);
        stored.Tags.Should().Equal(seeded.Tags);
    }

    [Fact]
    public async Task Anonymous_user_cannot_unpublish_a_collection()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/social/collections/{TravelCollectionSeed.ExplorersPublishedSalashes.Id}/unpublish", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_unpublish_a_collection()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/social/collections/{TravelCollectionSeed.ExplorersPublishedSalashes.Id}/unpublish", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Author_republishes_a_withdrawn_collection_and_it_is_stored_as_published()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var collectionId = TravelCollectionSeed.ExplorersWithdrawnPalic.Id;

        var response = await client.PostAsync($"/api/social/collections/{collectionId}/republish", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<SocialDbContext>();
        assertContext.TravelCollections.Single(collection => collection.Id == collectionId)
            .Status.Should().Be(CollectionStatus.Published);
    }

    [Fact]
    public async Task Anonymous_user_cannot_republish_a_collection()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/social/collections/{TravelCollectionSeed.ExplorersWithdrawnPalic.Id}/republish", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_republish_a_collection()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/social/collections/{TravelCollectionSeed.ExplorersWithdrawnPalic.Id}/republish", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
