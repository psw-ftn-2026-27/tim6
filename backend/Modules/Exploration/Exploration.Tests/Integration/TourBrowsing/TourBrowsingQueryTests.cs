using System.Net;
using System.Net.Http.Json;
using Exploration.Application.TourBrowsing;
using Exploration.Application.Tours;
using Exploration.Domain.Tours;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.TourBrowsing;

public class TourBrowsingQueryTests : BaseIntegrationTest
{
    public TourBrowsingQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Only_published_tours_are_listed()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var tours = await client.GetFromJsonAsync<PageResult<TourDto>>("/api/exploration/tours/published", JsonOptions);

        tours!.Items.Should().OnlyContain(tour => tour.Status == TourStatus.Published);
        tours.Items.Should().Contain(tour => tour.Id == TourSeed.PublishedVineyards.Id);
        tours.Items.Should().NotContain(tour => tour.Id == TourSeed.FortressWalk.Id);
        tours.Items.Should().NotContain(tour => tour.Id == TourSeed.ArchivedSalashes.Id);
        tours.TotalCount.Should().Be(TourSeed.All.Count(tour => tour.Status == TourStatus.Published));
    }

    [Fact]
    public async Task Published_tours_are_listed_page_by_page()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var tours = await client.GetFromJsonAsync<PageResult<TourDto>>("/api/exploration/tours/published?page=2&pageSize=1", JsonOptions);

        tours!.Items.Should().ContainSingle();
        tours.TotalCount.Should().Be(TourSeed.All.Count(tour => tour.Status == TourStatus.Published));
    }

    [Fact]
    public async Task Explorer_who_is_not_the_author_previews_a_published_tour_with_only_its_preview_key_points_in_order()
    {
        var tour = TourSeed.PublishedFortressUndergroundWithPreview;
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var preview = await client.GetFromJsonAsync<TourPreviewDto>($"/api/exploration/tours/{tour.Id}/preview", JsonOptions);

        preview!.Id.Should().Be(tour.Id);
        preview.Name.Should().Be(tour.Name);
        preview.Description.Should().Be(tour.Description);
        preview.Difficulty.Should().Be(tour.Difficulty);
        preview.Tags.Should().Equal(tour.Tags);
        preview.RecommendedGroupSize.Should().Be(new RecommendedGroupSizeDto(tour.RecommendedGroupSize.Min, tour.RecommendedGroupSize.Max));
        preview.LengthInKilometers.Should().Be(tour.Length.Kilometers);
        preview.TransportTimes.Should().BeEquivalentTo(
            tour.TransportTimes.Select(time => new TransportTimeDto(time.Transport, time.Minutes)));
        preview.KeyPoints.Select(keyPoint => keyPoint.Id).Should().Equal(
            tour.KeyPoints
                .Where(keyPoint => keyPoint.IsVisibleWithoutPurchase)
                .OrderBy(keyPoint => keyPoint.Order)
                .Select(keyPoint => keyPoint.Id));
    }

    [Fact]
    public async Task Preview_does_not_reveal_the_secret_of_any_key_point()
    {
        var tour = TourSeed.PublishedFortressUndergroundWithPreview;
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var body = await client.GetStringAsync($"/api/exploration/tours/{tour.Id}/preview");

        foreach (var secret in tour.KeyPoints.Select(keyPoint => keyPoint.Secret).OfType<string>())
        {
            body.Should().NotContain(secret);
        }
    }

    [Fact]
    public async Task Published_tour_without_preview_key_points_is_previewed_with_no_key_points()
    {
        var tour = TourSeed.PublishedPalicWithoutPreview;
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var preview = await client.GetFromJsonAsync<TourPreviewDto>($"/api/exploration/tours/{tour.Id}/preview", JsonOptions);

        preview!.Id.Should().Be(tour.Id);
        preview.LengthInKilometers.Should().Be(tour.Length.Kilometers);
        preview.TransportTimes.Should().NotBeEmpty();
        preview.KeyPoints.Should().BeEmpty();
    }

    public static TheoryData<Guid> ToursThatAreNotPublished => new()
    {
        TourSeed.PublishableRiverside.Id,
        TourSeed.ArchivedSalashes.Id,
        Guid.Parse("7c1e2a4b-0000-4000-8000-000000000404")
    };

    [Theory]
    [MemberData(nameof(ToursThatAreNotPublished))]
    public async Task Tour_that_is_not_published_cannot_be_previewed(Guid tourId)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync($"/api/exploration/tours/{tourId}/preview");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Theory]
    [MemberData(nameof(ToursThatAreNotPublished))]
    public async Task Reviews_of_a_tour_that_is_not_published_cannot_be_seen(Guid tourId)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync($"/api/exploration/tours/{tourId}/reviews");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Review_summary_of_a_tour_is_computed_only_from_the_reviews_of_that_tour()
    {
        var tourId = TourSeed.PublishedMonasteries.Id;
        var seeded = TourReviewSeed.All.Where(review => review.TourId == tourId).ToList();
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var summary = await client.GetFromJsonAsync<TourReviewSummaryDto>($"/api/exploration/tours/{tourId}/reviews/summary", JsonOptions);

        summary!.AverageRating.Should().BeApproximately(seeded.Average(review => review.Rating.Value), 0.0001);
        summary.AverageRating.Should().NotBe(Math.Round(summary.AverageRating!.Value));
        summary.TotalCount.Should().Be(seeded.Count);
        summary.Distribution.Should().Equal(
            Enumerable.Range(1, 5).Select(rating => new RatingCountDto(rating, seeded.Count(review => review.Rating.Value == rating))));
        summary.Distribution.Should().Contain(count => count.Count == 0);
    }

    [Fact]
    public async Task Review_summary_of_a_tour_without_reviews_has_no_average_and_only_zero_counts()
    {
        var tourId = TourSeed.PublishedPalicWithoutPreview.Id;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var summary = await client.GetFromJsonAsync<TourReviewSummaryDto>($"/api/exploration/tours/{tourId}/reviews/summary", JsonOptions);

        summary!.AverageRating.Should().BeNull();
        summary.TotalCount.Should().Be(0);
        summary.Distribution.Select(count => count.Rating).Should().Equal(1, 2, 3, 4, 5);
        summary.Distribution.Should().OnlyContain(count => count.Count == 0);
    }

    [Fact]
    public async Task First_page_of_reviews_holds_only_reviews_of_the_tour_up_to_the_page_size()
    {
        var tourId = TourSeed.PublishedMonasteries.Id;
        var seededIds = TourReviewSeed.All.Where(review => review.TourId == tourId).Select(review => review.Id).ToList();
        var pageSize = seededIds.Count - 1;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var firstPage = await client.GetFromJsonAsync<PageResult<PublicTourReviewDto>>(
            $"/api/exploration/tours/{tourId}/reviews?page=1&pageSize={pageSize}", JsonOptions);

        firstPage!.Items.Should().HaveCount(pageSize);
        firstPage.Items.Select(review => review.Id).Should().BeSubsetOf(seededIds);
        firstPage.TotalCount.Should().Be(seededIds.Count);
    }

    [Fact]
    public async Task Second_page_of_reviews_holds_the_remaining_reviews_of_the_tour()
    {
        var tourId = TourSeed.PublishedMonasteries.Id;
        var seededIds = TourReviewSeed.All.Where(review => review.TourId == tourId).Select(review => review.Id).ToList();
        var pageSize = seededIds.Count - 1;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var secondPage = await client.GetFromJsonAsync<PageResult<PublicTourReviewDto>>(
            $"/api/exploration/tours/{tourId}/reviews?page=2&pageSize={pageSize}", JsonOptions);

        secondPage!.Items.Should().ContainSingle();
        secondPage.Items.Select(review => review.Id).Should().BeSubsetOf(seededIds);
        secondPage.TotalCount.Should().Be(seededIds.Count);
    }

    [Fact]
    public async Task Reviews_from_the_newest_come_in_descending_order_of_creation()
    {
        var tourId = TourSeed.PublishedMonasteries.Id;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var reviews = await client.GetFromJsonAsync<PageResult<PublicTourReviewDto>>(
            $"/api/exploration/tours/{tourId}/reviews?sort=Newest&pageSize=100", JsonOptions);

        reviews!.Items.Should().BeInDescendingOrder(review => review.CreatedAt);
    }

    [Fact]
    public async Task Reviews_from_the_oldest_come_in_ascending_order_of_creation()
    {
        var tourId = TourSeed.PublishedMonasteries.Id;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var reviews = await client.GetFromJsonAsync<PageResult<PublicTourReviewDto>>(
            $"/api/exploration/tours/{tourId}/reviews?sort=Oldest&pageSize=100", JsonOptions);

        reviews!.Items.Should().BeInAscendingOrder(review => review.CreatedAt);
    }

    [Fact]
    public async Task Reviews_from_the_highest_rating_with_the_same_rating_come_from_the_newest()
    {
        var tourId = TourSeed.PublishedMonasteries.Id;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var reviews = await client.GetFromJsonAsync<PageResult<PublicTourReviewDto>>(
            $"/api/exploration/tours/{tourId}/reviews?sort=HighestRating&pageSize=100", JsonOptions);

        var ids = reviews!.Items.Select(review => review.Id).ToList();
        reviews.Items.Should().BeInDescendingOrder(review => review.Rating);
        ids.IndexOf(TourReviewSeed.RepeatingExplorersMonasteriesReview.Id).Should()
            .BeLessThan(ids.IndexOf(TourReviewSeed.SecondExplorersMonasteriesReview.Id));
    }

    [Fact]
    public async Task Review_of_the_demo_tourist_comes_with_their_email()
    {
        var tourId = TourSeed.PublishedMonasteries.Id;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var reviews = await client.GetFromJsonAsync<PageResult<PublicTourReviewDto>>(
            $"/api/exploration/tours/{tourId}/reviews?pageSize=100", JsonOptions);

        reviews!.Items.Should().ContainSingle(review => review.Id == TourReviewSeed.IdentityDemoExplorersMonasteriesReview.Id)
            .Which.AuthorEmail.Should().Be(TourReviewSeed.IdentityDemoExplorerEmail);
    }

    [Fact]
    public async Task Review_of_an_author_unknown_to_the_system_comes_without_an_email()
    {
        var tourId = TourSeed.PublishedMonasteries.Id;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var reviews = await client.GetFromJsonAsync<PageResult<PublicTourReviewDto>>(
            $"/api/exploration/tours/{tourId}/reviews?pageSize=100", JsonOptions);

        reviews!.Items.Should().ContainSingle(review => review.Id == TourReviewSeed.SecondExplorersMonasteriesReview.Id)
            .Which.AuthorEmail.Should().BeNull();
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_the_review_summary_of_a_tour()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/tours/{TourSeed.PublishedMonasteries.Id}/reviews/summary");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_the_reviews_of_a_tour()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/tours/{TourSeed.PublishedMonasteries.Id}/reviews");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Only_published_tours_with_a_key_point_inside_the_circle_are_found()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var tours = await client.GetFromJsonAsync<PageResult<TourNearLocationDto>>(
            "/api/exploration/tours/published/by-location?latitude=45.2520&longitude=19.8640&radiusKilometers=5", JsonOptions);

        tours!.Items.Should().Contain(tour => tour.Id == TourSeed.PublishedFortressUndergroundWithPreview.Id);
        tours.Items.Should().NotContain(tour => tour.Id == TourSeed.PublishableRiverside.Id);
        tours.Items.Should().NotContain(tour => tour.Id == TourSeed.PublishedVineyards.Id);
    }

    [Fact]
    public async Task Found_tours_are_ordered_by_the_distance_of_their_nearest_key_point_from_the_chosen_place()
    {
        var center = new Location(45.1900, 19.9200);
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var expectedOrder = TourSeed.All
            .Where(tour => tour.Status == TourStatus.Published)
            .Select(tour => new { tour.Id, Distance = tour.KeyPoints.Min(keyPoint => center.DistanceTo(keyPoint.Location)) })
            .Where(tour => tour.Distance <= 10_000)
            .OrderBy(tour => tour.Distance)
            .Select(tour => tour.Id);

        var tours = await client.GetFromJsonAsync<PageResult<TourNearLocationDto>>(
            "/api/exploration/tours/published/by-location?latitude=45.1900&longitude=19.9200&radiusKilometers=10", JsonOptions);

        tours!.Items.Select(tour => tour.Id).Should().Equal(expectedOrder);
        tours.Items.Select(tour => tour.DistanceInMeters).Should().BeInAscendingOrder();
    }

    public static TheoryData<string, Guid, Guid> FiltersWithExcludedAndIncludedTour => new()
    {
        { "difficulties=Hard", TourSeed.PublishedVineyards.Id, TourSeed.PublishedMonasteries.Id },
        { "tags=istorija", TourSeed.PublishedVineyards.Id, TourSeed.PublishedFortressUndergroundWithPreview.Id },
        { "minPrice=100&maxPrice=1000", TourSeed.PublishedVineyards.Id, TourSeed.PublishedForestTrailWithUntrimmedTag.Id },
        { "minPrice=0&maxPrice=1000", TourSeed.PublishedKovilMissingFromOffer.Id, TourSeed.PublishedVineyards.Id }
    };

    [Theory]
    [MemberData(nameof(FiltersWithExcludedAndIncludedTour))]
    public async Task Tour_that_does_not_match_the_chosen_difficulty_tag_or_price_range_is_not_found(
        string filter, Guid excludedTourId, Guid includedTourId)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var tours = await client.GetFromJsonAsync<PageResult<TourNearLocationDto>>(
            $"/api/exploration/tours/published/by-location?latitude=45.1900&longitude=19.9200&radiusKilometers=10&{filter}", JsonOptions);

        tours!.Items.Should().NotContain(tour => tour.Id == excludedTourId);
        tours.Items.Should().Contain(tour => tour.Id == includedTourId);
    }
}
