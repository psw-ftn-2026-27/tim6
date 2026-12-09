using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Stories;
using Xunit;

namespace Social.Tests.Unit.Stories;

public class StoryTests
{
    private readonly Guid _authorId = Guid.NewGuid();

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void A_story_without_an_image_is_rejected(string image)
    {
        var act = () => new Story(_authorId, image, TourReference(), DateTime.UtcNow);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Only_the_author_can_mark_a_story_as_highlight()
    {
        var story = PublishStory(DateTime.UtcNow);

        var act = () => story.MarkAsHighlight(Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_expired_story_can_become_a_highlight()
    {
        var story = PublishStory(DateTime.UtcNow.AddDays(-3));

        story.MarkAsHighlight(_authorId);

        story.IsHighlight.Should().BeTrue();
    }

    [Fact]
    public void Only_the_author_can_remove_a_highlight()
    {
        var story = PublishStory(DateTime.UtcNow);
        story.MarkAsHighlight(_authorId);

        var act = () => story.RemoveHighlight(Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Only_the_author_can_delete_a_story()
    {
        var story = PublishStory(DateTime.UtcNow);

        var act = () => story.EnsureCanBeDeletedBy(Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    private Story PublishStory(DateTime publishedAt)
    {
        return new Story(_authorId, "/api/shared/images/krusedol.jpg", TourReference(), publishedAt);
    }

    private static StoryReference TourReference()
    {
        return new StoryReference(StoryReferenceType.Tour, Guid.NewGuid(), "Fruškogorski manastiri");
    }
}
