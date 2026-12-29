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
    [InlineData(false, true, KeyPointStatus.Missed)]
    public void Key_point_is_reached_once_completed_and_otherwise_remaining_until_the_session_is_abandoned(bool isCompleted, bool isAbandoned, KeyPointStatus expectedStatus)
    {
        var execution = CreateActiveExecution();
        var keyPointId = Guid.NewGuid();
        execution.CompleteKeyPoint(isCompleted ? keyPointId : Guid.NewGuid(), TourKeyPointCount);
        if (isAbandoned)
        {
            execution.Abandon();
        }

        var status = execution.GetKeyPointStatus(keyPointId);

        status.Should().Be(expectedStatus);
    }
}
