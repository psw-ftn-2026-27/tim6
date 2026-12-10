using Exploration.Domain.TourExecutions;
using Exploration.Domain.TourReviews;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourReviews;

public class TourReviewerTests
{
    private static readonly Guid TourId = Guid.NewGuid();

    private readonly TourReviewer _tourReviewer = new();

    private static TourExecution CreateExecution(int completedKeyPoints, int tourKeyPointCount)
    {
        var execution = new TourExecution(WellKnownUsers.Explorer, TourId, new Location(45.2530, 19.8620));
        for (var completed = 0; completed < completedKeyPoints; completed++)
        {
            execution.CompleteKeyPoint(Guid.NewGuid(), tourKeyPointCount);
        }
        return execution;
    }

    private TourReview Write(bool isPurchased, List<TourExecution> executions, TourReview? existingReview, DateTime now) =>
        _tourReviewer.Write(TourId, WellKnownUsers.Explorer, isPurchased, executions, existingReview, now,
            4, "Odlična tura.", ["/api/shared/images/sahat-kula.jpg"]);

    [Fact]
    public void Tourist_with_executions_of_eighty_and_ten_percent_writes_a_review_with_eighty_percent()
    {
        var executions = new List<TourExecution> { CreateExecution(4, 5), CreateExecution(1, 10) };

        var review = Write(true, executions, null, DateTime.UtcNow);

        review.CompletionPercentage.Should().Be(80);
        review.TourId.Should().Be(TourId);
        review.TouristId.Should().Be(WellKnownUsers.Explorer);
    }

    [Fact]
    public void Tourist_whose_highest_percentage_is_exactly_thirty_five_cannot_write_a_review()
    {
        var executions = new List<TourExecution> { CreateExecution(7, 20) };

        var writing = () => Write(true, executions, null, DateTime.UtcNow);

        writing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Tourist_whose_last_execution_was_last_active_more_than_a_week_ago_cannot_write_a_review()
    {
        var executions = new List<TourExecution> { CreateExecution(4, 5) };

        var writing = () => Write(true, executions, null, DateTime.UtcNow.AddDays(7).AddMinutes(1));

        writing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Tourist_last_active_six_days_ago_writes_a_review()
    {
        var executions = new List<TourExecution> { CreateExecution(4, 5) };

        var review = Write(true, executions, null, DateTime.UtcNow.AddDays(6));

        review.CompletionPercentage.Should().Be(80);
    }

    [Fact]
    public void Tourist_who_has_not_purchased_the_tour_cannot_write_a_review()
    {
        var executions = new List<TourExecution> { CreateExecution(4, 5) };

        var writing = () => Write(false, executions, null, DateTime.UtcNow);

        writing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Tourist_who_already_reviewed_the_tour_cannot_write_another_review()
    {
        var executions = new List<TourExecution> { CreateExecution(4, 5) };
        var existingReview = new TourReview(TourId, WellKnownUsers.Explorer, 3, "Solidna tura.", [], 80, DateTime.UtcNow);

        var writing = () => Write(true, executions, existingReview, DateTime.UtcNow);

        writing.Should().Throw<DomainException>();
    }
}
