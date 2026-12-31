using FluentAssertions;
using Games.Domain.Teams;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.Teams;

public class TeamNameTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_name_or_a_name_of_only_spaces_is_rejected(string value)
    {
        var create = () => new TeamName(value);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void Name_of_51_characters_is_rejected()
    {
        var create = () => new TeamName(new string('a', 51));

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void Name_of_50_characters_is_accepted()
    {
        var name = new TeamName(new string('a', 50));

        name.Value.Should().HaveLength(50);
    }

    [Fact]
    public void Team_of_a_hunt_with_a_long_name_gets_a_name_of_50_characters_that_ends_with_an_ellipsis()
    {
        var name = TeamName.ForHunt(new string('a', 60));

        name.Value.Should().Be("Team: " + new string('a', 43) + "…");
    }
}
