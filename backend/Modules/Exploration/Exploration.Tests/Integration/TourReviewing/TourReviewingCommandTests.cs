using System.Net;
using System.Net.Http.Json;
using Exploration.Application.TourReviewing;
using Exploration.Infrastructure.Persistence;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.TourReviewing;

public class TourReviewingCommandTests : BaseIntegrationTest
{
    public TourReviewingCommandTests(ExplorationApiFactory factory) : base(factory) { }

    private static SaveTourReviewDto CreateRequest() =>
        new(5, "Podzemne galerije su nezaboravne.", ["/api/shared/images/galerije-1.jpg", "/api/shared/images/galerije-2.jpg"]);

    [Fact]
    public async Task Eligible_tourist_leaves_a_review_with_images_the_highest_percentage_and_a_creation_time()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.ThirdExplorer, "explorer");
        var tourId = TourSeed.PublishedFortressUndergroundWithPreview.Id;
        var request = CreateRequest();

        var response = await client.PostAsJsonAsync($"/api/exploration/tour-reviews/mine/{tourId}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.TourReviews.Single(review =>
            review.TourId == tourId && review.TouristId == TourExecutionSeed.ThirdExplorer);
        stored.Rating.Value.Should().Be(request.Rating);
        stored.Comment.Should().Be(request.Comment);
        stored.Images.Should().Equal(request.Images);
        stored.CompletionPercentage.Should().Be(TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.CompletionPercentage);
        stored.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        stored.LastModifiedAt.Should().BeNull();
    }

    [Fact]
    public async Task Tourist_who_already_reviewed_the_tour_cannot_leave_another_review()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var tourId = TourSeed.PublishedMonasteries.Id;
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var reviewCountBefore = arrangeContext.TourReviews.Count();

        var response = await client.PostAsJsonAsync($"/api/exploration/tour-reviews/mine/{tourId}", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.TourReviews.Count().Should().Be(reviewCountBefore);
        var stored = assertContext.TourReviews.Single(review =>
            review.TourId == tourId && review.TouristId == WellKnownUsers.SecondExplorer);
        stored.Id.Should().Be(TourReviewSeed.SecondExplorersMonasteriesReview.Id);
        stored.Comment.Should().Be(TourReviewSeed.SecondExplorersMonasteriesReview.Comment);
    }

    [Fact]
    public async Task Anonymous_user_cannot_leave_a_review()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/exploration/tour-reviews/mine/{TourSeed.PublishedFortressUndergroundWithPreview.Id}", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_leave_a_review()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync($"/api/exploration/tour-reviews/mine/{TourSeed.PublishedFortressUndergroundWithPreview.Id}", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Tourist_edits_their_review_and_the_percentage_stays_the_same()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var request = CreateRequest();

        var response = await client.PutAsJsonAsync($"/api/exploration/tour-reviews/mine/{TourSeed.PublishedMonasteries.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.TourReviews.Single(review => review.Id == TourReviewSeed.SecondExplorersMonasteriesReview.Id);
        stored.Rating.Value.Should().Be(request.Rating);
        stored.Comment.Should().Be(request.Comment);
        stored.Images.Should().Equal(request.Images);
        stored.CompletionPercentage.Should().Be(TourReviewSeed.SecondExplorersMonasteriesReview.CompletionPercentage);
        stored.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task Tourist_cannot_edit_a_review_on_a_tour_only_another_tourist_reviewed()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync($"/api/exploration/tour-reviews/mine/{TourSeed.PublishedMonasteries.Id}", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var othersReview = assertContext.TourReviews.Single(review => review.Id == TourReviewSeed.SecondExplorersMonasteriesReview.Id);
        othersReview.Rating.Value.Should().Be(TourReviewSeed.SecondExplorersMonasteriesReview.Rating.Value);
        othersReview.Comment.Should().Be(TourReviewSeed.SecondExplorersMonasteriesReview.Comment);
        othersReview.Images.Should().Equal(TourReviewSeed.SecondExplorersMonasteriesReview.Images);
        othersReview.LastModifiedAt.Should().BeNull();
        assertContext.TourReviews.Should().NotContain(review =>
            review.TourId == TourSeed.PublishedMonasteries.Id && review.TouristId == WellKnownUsers.Explorer);
    }

    [Fact]
    public async Task Anonymous_user_cannot_edit_a_review()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync($"/api/exploration/tour-reviews/mine/{TourSeed.PublishedMonasteries.Id}", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_edit_a_review()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PutAsJsonAsync($"/api/exploration/tour-reviews/mine/{TourSeed.PublishedMonasteries.Id}", CreateRequest());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
