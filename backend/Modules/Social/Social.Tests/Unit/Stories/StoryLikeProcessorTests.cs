using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Stories;
using Xunit;

namespace Social.Tests.Unit.Stories;

public class StoryLikeProcessorTests
{
    private readonly StoryLikeProcessor _processor = new();

    [Fact]
    public void A_user_who_does_not_follow_the_author_cannot_like_their_story()
    {
        var story = new Story(
            Guid.NewGuid(),
            "/api/shared/images/krusedol.jpg",
            new StoryReference(StoryReferenceType.Tour, Guid.NewGuid(), "Fruškogorski manastiri"),
            DateTime.UtcNow);

        var act = () => _processor.Like(story, Guid.NewGuid(), null, DateTime.UtcNow);

        act.Should().Throw<DomainException>();
    }
}
