using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.SpotSuggestions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.SpotSuggestions;

public class SpotContentTests
{
    private static List<string> Photos(int count) =>
        Enumerable.Range(1, count).Select(index => $"/api/shared/images/tacka-{index}.jpg").ToList();

    private static List<Clue> Clues(int count) =>
        Enumerable.Range(1, count).Select(index => new Clue($"Trag {index}", null)).ToList();

    private static SpotContent Create(string name, string description, int photoCount, int clueCount) =>
        new(name, description, SpotCategory.Courtyard, Photos(photoCount), Clues(clueCount));

    [Theory]
    [InlineData(1, 0)]
    [InlineData(3, 6)]
    public void Content_with_one_to_three_photos_and_up_to_six_clues_is_valid(int photoCount, int clueCount)
    {
        var content = Create("Dvorište sa lozom", "Skriveno dvorište.", photoCount, clueCount);

        content.Photos.Should().HaveCount(photoCount);
        content.Clues.Should().HaveCount(clueCount);
    }

    [Theory]
    [InlineData("", "Skriveno dvorište.")]
    [InlineData("   ", "Skriveno dvorište.")]
    [InlineData("Dvorište sa lozom", "")]
    [InlineData("Dvorište sa lozom", "   ")]
    public void Content_without_a_name_or_a_description_is_rejected(string name, string description)
    {
        var creation = () => Create(name, description, 1, 2);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void Content_with_no_photo_or_more_than_three_photos_is_rejected(int photoCount)
    {
        var creation = () => Create("Dvorište sa lozom", "Skriveno dvorište.", photoCount, 2);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Content_with_more_than_six_clues_is_rejected()
    {
        var creation = () => Create("Dvorište sa lozom", "Skriveno dvorište.", 1, 7);

        creation.Should().Throw<DomainException>();
    }
}
