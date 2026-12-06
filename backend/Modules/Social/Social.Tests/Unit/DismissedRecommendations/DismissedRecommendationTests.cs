using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.DismissedRecommendations;
using Xunit;

namespace Social.Tests.Unit.DismissedRecommendations;

public class DismissedRecommendationTests
{
    [Fact]
    public void A_user_cannot_dismiss_a_recommendation_of_themselves()
    {
        var userId = Guid.NewGuid();

        var act = () => new DismissedRecommendation(userId, userId);

        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000", "00000000-0000-0000-0000-0000000000b1")]
    [InlineData("00000000-0000-0000-0000-0000000000a1", "00000000-0000-0000-0000-000000000000")]
    public void A_dismissal_requires_both_the_user_and_the_dismissed_person(string dismisserId, string dismissedUserId)
    {
        var act = () => new DismissedRecommendation(Guid.Parse(dismisserId), Guid.Parse(dismissedUserId));

        act.Should().Throw<DomainException>();
    }
}
