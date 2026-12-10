using System.Net.Http.Json;
using Exploration.Application.TourReviewing;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.TourReviewing;

public class TourReviewingQueryTests : BaseIntegrationTest
{
    public TourReviewingQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tourist_who_has_not_purchased_the_tour_sees_it_is_not_purchased()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var state = await client.GetFromJsonAsync<MyReviewStateDto>($"/api/exploration/tour-reviews/mine/{TourSeed.PublishedMonasteries.Id}", JsonOptions);

        state!.IsPurchased.Should().BeFalse();
        state.Review.Should().BeNull();
        state.CanWriteOrEdit.Should().BeFalse();
    }

    [Fact]
    public async Task Tourist_with_their_review_sees_it_and_may_edit_it()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var seeded = TourReviewSeed.SecondExplorersMonasteriesReview;

        var state = await client.GetFromJsonAsync<MyReviewStateDto>($"/api/exploration/tour-reviews/mine/{TourSeed.PublishedMonasteries.Id}", JsonOptions);

        state!.IsPurchased.Should().BeTrue();
        state.CanWriteOrEdit.Should().BeTrue();
        state.RefusalReason.Should().BeNull();
        state.Review!.Id.Should().Be(seeded.Id);
        state.Review.Rating.Should().Be(seeded.Rating.Value);
        state.Review.Comment.Should().Be(seeded.Comment);
        state.Review.Images.Should().Equal(seeded.Images);
        state.Review.CompletionPercentage.Should().Be(seeded.CompletionPercentage);
        state.Review.LastModifiedAt.Should().BeNull();
    }
}
