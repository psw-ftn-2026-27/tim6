using Exploration.Domain.TourReviews;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourReviews;

public class TourReviewTests
{
    private static TourReview CreateReview(int rating, string comment) =>
        new(Guid.NewGuid(), WellKnownUsers.Explorer, rating, comment, ["/api/shared/images/sahat-kula.jpg"], 80, DateTime.UtcNow);

    private static List<string> CreateImages(int count) =>
        Enumerable.Range(1, count).Select(number => $"/api/shared/images/tvrdjava-{number}.jpg").ToList();

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Rating_outside_one_to_five_is_rejected(int rating)
    {
        var creation = () => CreateReview(rating, "Odlična tura.");

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public void Rating_from_one_to_five_is_accepted(int rating)
    {
        var review = CreateReview(rating, "Odlična tura.");

        review.Rating.Value.Should().Be(rating);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Review_without_a_comment_is_rejected(string comment)
    {
        var creation = () => CreateReview(4, comment);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Review_with_five_images_is_accepted()
    {
        var review = new TourReview(Guid.NewGuid(), WellKnownUsers.Explorer, 4, "Odlična tura.", CreateImages(5), 80, DateTime.UtcNow);

        review.Images.Should().HaveCount(5);
    }

    [Fact]
    public void Review_with_six_images_is_rejected()
    {
        var creation = () => new TourReview(Guid.NewGuid(), WellKnownUsers.Explorer, 4, "Odlična tura.", CreateImages(6), 80, DateTime.UtcNow);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Editing_a_review_to_six_images_is_rejected()
    {
        var review = CreateReview(4, "Odlična tura.");

        var editing = () => review.Edit(4, "Odlična tura.", CreateImages(6), DateTime.UtcNow);

        editing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Editing_changes_the_rating_comment_and_images_and_records_the_edit_time_but_keeps_the_percentage_and_creation_time()
    {
        var review = CreateReview(3, "Solidna tura.");
        var createdAt = review.CreatedAt;
        var editedAt = createdAt.AddDays(1);

        review.Edit(5, "Ipak odlična tura.", ["/api/shared/images/podzemne-galerije.jpg", "/api/shared/images/leopoldova-kapija.jpg"], editedAt);

        review.Rating.Value.Should().Be(5);
        review.Comment.Should().Be("Ipak odlična tura.");
        review.Images.Should().Equal("/api/shared/images/podzemne-galerije.jpg", "/api/shared/images/leopoldova-kapija.jpg");
        review.LastModifiedAt.Should().Be(editedAt);
        review.CompletionPercentage.Should().Be(80);
        review.CreatedAt.Should().Be(createdAt);
    }
}
