using FluentAssertions;
using Social.Domain.DismissedRecommendations;
using Xunit;

namespace Social.Tests.Unit.DismissedRecommendations;

public class TagTests
{
    [Theory]
    [InlineData("Šuma ", "šuma")]
    [InlineData("  PRIRODA", "priroda")]
    [InlineData("Vino", " vino ")]
    public void Tags_are_equal_regardless_of_letter_case_and_surrounding_spaces(string first, string second)
    {
        var tag = new Tag(first);

        var equal = tag.Equals(new Tag(second));

        equal.Should().BeTrue();
    }
}
