using Exploration.Domain.TourExecutions;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourReviews;

public sealed class TourReviewer
{
    private const double MinimumCompletionPercentage = 35;
    private static readonly TimeSpan MaximumTimeSinceLastActivity = TimeSpan.FromDays(7);

    public string? GetRefusalReason(bool isPurchased, List<TourExecution> executions, DateTime now)
    {
        if (!isPurchased)
        {
            return "You haven't purchased this tour.";
        }
        if (HighestCompletionPercentage(executions) <= MinimumCompletionPercentage)
        {
            return $"You have completed {MinimumCompletionPercentage}% of this tour or less.";
        }
        var latestExecution = executions.MaxBy(execution => execution.StartedAt)!;
        if (now - latestExecution.LastActivityAt > MaximumTimeSinceLastActivity)
        {
            return "More than a week has passed since your last activity on this tour.";
        }

        return null;
    }

    public TourReview Write(Guid tourId, Guid touristId, bool isPurchased, List<TourExecution> executions,
        TourReview? existingReview, DateTime now, int rating, string comment, List<string> images)
    {
        EnsureAllowed(isPurchased, executions, now);
        if (existingReview is not null)
        {
            throw new DomainException("You have already reviewed this tour.");
        }

        return new TourReview(tourId, touristId, rating, comment, images, HighestCompletionPercentage(executions), now);
    }

    public void Edit(TourReview review, bool isPurchased, List<TourExecution> executions, DateTime now,
        int rating, string comment, List<string> images)
    {
        EnsureAllowed(isPurchased, executions, now);

        review.Edit(rating, comment, images, now);
    }

    private void EnsureAllowed(bool isPurchased, List<TourExecution> executions, DateTime now)
    {
        var refusalReason = GetRefusalReason(isPurchased, executions, now);
        if (refusalReason is not null)
        {
            throw new DomainException(refusalReason);
        }
    }

    private static double HighestCompletionPercentage(List<TourExecution> executions)
    {
        return executions.Select(execution => execution.CompletionPercentage).DefaultIfEmpty(0).Max();
    }
}
