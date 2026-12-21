using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Stories;
using Xunit;

namespace Social.Tests.Unit.Stories;

public class StoryTests
{
    private readonly Guid _authorId = Guid.NewGuid();
    private readonly Guid _viewerId = Guid.NewGuid();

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

    [Fact]
    public void A_repeated_view_of_the_same_story_by_the_same_user_is_not_recorded_again()
    {
        var story = PublishStory(DateTime.UtcNow);
        story.RecordView(_viewerId, DateTime.UtcNow);

        story.RecordView(_viewerId, DateTime.UtcNow);

        story.Views.Should().ContainSingle(view => view.ViewerId == _viewerId);
    }

    [Fact]
    public void The_authors_view_of_their_own_story_is_not_recorded()
    {
        var story = PublishStory(DateTime.UtcNow);

        story.RecordView(_authorId, DateTime.UtcNow);

        story.Views.Should().BeEmpty();
    }

    [Fact]
    public void A_view_of_an_expired_story_that_is_not_a_highlight_is_rejected()
    {
        var story = PublishStory(DateTime.UtcNow.AddDays(-2));

        var act = () => story.RecordView(_viewerId, DateTime.UtcNow);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_expired_highlight_can_be_viewed()
    {
        var story = PublishExpiredHighlight();

        story.RecordView(_viewerId, DateTime.UtcNow);

        story.Views.Should().ContainSingle(view => view.ViewerId == _viewerId);
    }

    [Fact]
    public void A_like_of_an_expired_story_that_is_not_a_highlight_is_rejected()
    {
        var story = PublishStory(DateTime.UtcNow.AddDays(-2));

        var act = () => story.Like(_viewerId, DateTime.UtcNow);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_expired_highlight_can_be_liked()
    {
        var story = PublishExpiredHighlight();

        story.Like(_viewerId, DateTime.UtcNow);

        story.Likes.Should().ContainSingle(like => like.UserId == _viewerId);
    }

    [Fact]
    public void The_same_user_cannot_like_the_same_story_twice()
    {
        var story = PublishStory(DateTime.UtcNow);
        story.Like(_viewerId, DateTime.UtcNow);

        var act = () => story.Like(_viewerId, DateTime.UtcNow);

        act.Should().Throw<DomainException>();
    }

    private Story PublishStory(DateTime publishedAt)
    {
        return new Story(_authorId, "/api/shared/images/krusedol.jpg", TourReference(), publishedAt);
    }

    private Story PublishExpiredHighlight()
    {
        var story = PublishStory(DateTime.UtcNow.AddDays(-2));
        story.MarkAsHighlight(_authorId);
        return story;
    }

    private static StoryReference TourReference()
    {
        return new StoryReference(StoryReferenceType.Tour, Guid.NewGuid(), "Fruškogorski manastiri");
    }
}
