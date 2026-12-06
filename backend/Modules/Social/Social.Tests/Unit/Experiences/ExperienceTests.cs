using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Experiences;
using Xunit;

namespace Social.Tests.Unit.Experiences;

public class ExperienceTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void A_rating_outside_one_to_five_is_rejected(int value)
    {
        var act = () => new Rating(value);

        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("", "Pogled sa vidikovca.")]
    [InlineData("/api/shared/images/vidikovac.jpg", "  ")]
    public void A_moment_without_an_image_or_a_description_is_rejected(string image, string description)
    {
        var act = () => new ExperienceMoment(image, description);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_experience_without_a_story_is_rejected()
    {
        var act = () => new Experience(Guid.NewGuid(), Guid.NewGuid(), "Fruškogorski manastiri", "   ", new Rating(4), []);

        act.Should().Throw<DomainException>();
    }
}
