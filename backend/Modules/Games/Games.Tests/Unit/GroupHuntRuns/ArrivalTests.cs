using FluentAssertions;
using Games.Domain.GroupHuntRuns;
using Xunit;

namespace Games.Tests.Unit.GroupHuntRuns;

public class ArrivalTests
{
    private static readonly DateTime ArrivedAt = new(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(299, true)]
    [InlineData(300, true)]
    [InlineData(301, false)]
    public void Arrival_is_valid_for_five_minutes(int secondsLater, bool isValid)
    {
        var arrival = new Arrival(Guid.NewGuid(), ArrivedAt);

        var valid = arrival.IsValidAt(ArrivedAt.AddSeconds(secondsLater));

        valid.Should().Be(isValid);
    }
}
