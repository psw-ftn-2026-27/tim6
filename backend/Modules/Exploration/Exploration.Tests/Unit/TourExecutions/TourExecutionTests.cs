using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourExecutions;

public class TourExecutionTests
{
    private const int TourKeyPointCount = 4;

    private static TourExecution CreateActiveExecution() =>
        new(WellKnownUsers.Explorer, Guid.NewGuid(), new Location(45.2530, 19.8620));

    private static TourExecution CreateAbandonedExecution()
    {
        var execution = CreateActiveExecution();
        execution.CompleteKeyPoint(Guid.NewGuid(), TourKeyPointCount);
        execution.Abandon();
        return execution;
    }

    [Fact]
    public void Abandoned_session_is_abandoned_with_an_end_time()
    {
        var execution = CreateActiveExecution();

        execution.Abandon();

        execution.Status.Should().Be(TourExecutionStatus.Abandoned);
        execution.EndedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public void Session_that_is_not_active_cannot_be_abandoned()
    {
        var execution = CreateActiveExecution();
        execution.Abandon();

        var abandonment = () => execution.Abandon();

        abandonment.Should().Throw<DomainException>();
    }

    [Fact]
    public void Key_point_that_is_already_completed_cannot_be_completed_again()
    {
        var execution = CreateActiveExecution();
        var keyPointId = Guid.NewGuid();
        execution.CompleteKeyPoint(keyPointId, TourKeyPointCount);

        var completion = () => execution.CompleteKeyPoint(keyPointId, TourKeyPointCount);

        completion.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(1, 25)]
    [InlineData(2, 50)]
    public void Completion_percentage_is_the_share_of_completed_key_points_in_the_tour(int completedKeyPoints, double expectedPercentage)
    {
        var execution = CreateActiveExecution();
        for (var completed = 1; completed < completedKeyPoints; completed++)
        {
            execution.CompleteKeyPoint(Guid.NewGuid(), TourKeyPointCount);
        }

        execution.CompleteKeyPoint(Guid.NewGuid(), TourKeyPointCount);

        execution.CompletionPercentage.Should().Be(expectedPercentage);
    }

    [Theory]
    [InlineData(true, false, KeyPointStatus.Reached)]
    [InlineData(true, true, KeyPointStatus.Reached)]
    [InlineData(false, false, KeyPointStatus.Remaining)]
    [InlineData(false, true, KeyPointStatus.Remaining)]
    public void Key_point_is_reached_once_completed_and_otherwise_remaining_while_the_session_is_active_or_can_be_resumed(bool isCompleted, bool isAbandoned, KeyPointStatus expectedStatus)
    {
        var execution = CreateActiveExecution();
        var keyPointId = Guid.NewGuid();
        execution.CompleteKeyPoint(isCompleted ? keyPointId : Guid.NewGuid(), TourKeyPointCount);
        if (isAbandoned)
        {
            execution.Abandon();
        }

        var status = execution.GetKeyPointStatus(keyPointId, execution.LastActivityAt, true);

        status.Should().Be(expectedStatus);
    }

    [Theory]
    [InlineData(8, true)]
    [InlineData(1, false)]
    public void Unreached_key_point_is_missed_once_the_abandoned_session_can_no_longer_be_resumed(int daysSinceLastActivity, bool isLatestForTour)
    {
        var execution = CreateAbandonedExecution();

        var status = execution.GetKeyPointStatus(Guid.NewGuid(), execution.LastActivityAt.AddDays(daysSinceLastActivity), isLatestForTour);

        status.Should().Be(KeyPointStatus.Missed);
    }

    [Theory]
    [InlineData(0, true, true)]
    [InlineData(0, false, false)]
    [InlineData(1, true, false)]
    public void Abandoned_session_can_be_resumed_up_to_seven_days_after_the_last_activity_when_it_is_the_latest_of_its_tour(
        int secondsPastTheDeadline, bool isLatestForTour, bool expected)
    {
        var execution = CreateAbandonedExecution();
        var now = execution.LastActivityAt.AddDays(7).AddSeconds(secondsPastTheDeadline);

        var canBeResumed = execution.CanBeResumed(now, isLatestForTour);

        canBeResumed.Should().Be(expected);
    }

    [Fact]
    public void Active_session_cannot_be_resumed()
    {
        var execution = CreateActiveExecution();

        var resumption = () => execution.Resume(execution.LastActivityAt, true);

        resumption.Should().Throw<DomainException>();
    }

    [Fact]
    public void Completed_session_cannot_be_resumed()
    {
        var execution = CreateActiveExecution();
        execution.Complete();

        var resumption = () => execution.Resume(execution.LastActivityAt, true);

        resumption.Should().Throw<DomainException>();
    }

    [Fact]
    public void Resumed_session_is_active_in_a_new_period_and_keeps_its_progress()
    {
        var execution = CreateAbandonedExecution();
        var completedBefore = execution.CompletedKeyPoints.ToList();
        var abandonedAt = execution.EndedAt;
        var now = execution.LastActivityAt.AddDays(2);

        execution.Resume(now, true);

        execution.Status.Should().Be(TourExecutionStatus.Active);
        execution.EndedAt.Should().BeNull();
        execution.LastActivityAt.Should().Be(now);
        execution.CompletedKeyPoints.Should().Equal(completedBefore);
        execution.CompletionPercentage.Should().Be(25);
        execution.ActivePeriods.Should().Equal(
            new ActivePeriod(execution.StartedAt, abandonedAt),
            new ActivePeriod(now, null));
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(1, 3)]
    public void Session_enters_the_next_segment_each_time_it_is_abandoned_and_resumed(int earlierResumptions, int expectedSegment)
    {
        var execution = CreateActiveExecution();
        execution.Abandon();
        for (var resumed = 0; resumed < earlierResumptions; resumed++)
        {
            execution.Resume(DateTime.UtcNow, true);
            execution.Abandon();
        }

        execution.Resume(DateTime.UtcNow, true);

        execution.CurrentSegment.Should().Be(expectedSegment);
        execution.ActivePeriods.SkipLast(1).Should().OnlyContain(period => period.End != null);
        execution.ActivePeriods[^1].End.Should().BeNull();
    }

    [Fact]
    public void Duration_covers_only_the_active_periods_and_the_open_one_lasts_until_now()
    {
        var execution = CreateActiveExecution();
        execution.Abandon();
        execution.Resume(DateTime.UtcNow.AddHours(-2), true);
        execution.Abandon();
        var resumedAt = execution.EndedAt!.Value.AddDays(1);
        execution.Resume(resumedAt, true);

        var duration = execution.GetDuration(resumedAt.AddMinutes(30));

        duration.Should().BeCloseTo(TimeSpan.FromMinutes(150), TimeSpan.FromMinutes(1));
    }

    [Fact]
    public void Newly_started_session_is_in_the_first_segment()
    {
        var execution = CreateActiveExecution();

        execution.CurrentSegment.Should().Be(1);
        execution.ActivePeriods.Should().Equal(new ActivePeriod(execution.StartedAt, null));
    }

    [Fact]
    public void Completing_the_session_closes_its_open_period()
    {
        var execution = CreateActiveExecution();

        execution.Complete();

        execution.ActivePeriods.Should().Equal(new ActivePeriod(execution.StartedAt, execution.EndedAt));
    }
}
