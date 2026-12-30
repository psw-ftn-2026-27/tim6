using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourExecutions;

public class TourResumerTests
{
    private readonly TourResumer _tourResumer = new();

    [Fact]
    public void Abandoned_tour_cannot_be_resumed_while_another_one_is_active()
    {
        var abandonedExecution = new TourExecution(WellKnownUsers.Explorer, Guid.NewGuid(), new Location(45.2530, 19.8620));
        abandonedExecution.Abandon();
        var activeExecution = new TourExecution(WellKnownUsers.Explorer, Guid.NewGuid(), new Location(45.2050, 19.9350));

        var resumption = () => _tourResumer.Resume(abandonedExecution, activeExecution, DateTime.UtcNow);

        resumption.Should().Throw<DomainException>();
        abandonedExecution.Status.Should().Be(TourExecutionStatus.Abandoned);
    }
}
