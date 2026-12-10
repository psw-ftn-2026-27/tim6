using FluentAssertions;
using Games.Domain.SpotSuggestions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.SpotSuggestions;

public class ClueTests
{
    [Theory]
    [InlineData("Potraži kapiju.", null)]
    [InlineData(null, "/api/shared/images/trag.jpg")]
    public void Clue_with_either_a_text_or_a_photo_is_accepted(string? text, string? photo)
    {
        var clue = new Clue(text, photo);

        clue.Text.Should().Be(text);
        clue.Photo.Should().Be(photo);
    }

    [Fact]
    public void Clue_with_both_a_text_and_a_photo_is_rejected()
    {
        var creation = () => new Clue("Potraži kapiju.", "/api/shared/images/trag.jpg");

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", "   ")]
    public void Clue_with_neither_a_text_nor_a_photo_is_rejected(string? text, string? photo)
    {
        var creation = () => new Clue(text, photo);

        creation.Should().Throw<DomainException>();
    }
}
