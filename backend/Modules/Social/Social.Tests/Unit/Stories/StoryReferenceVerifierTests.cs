using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Blogs;
using Social.Domain.Stories;
using Xunit;

namespace Social.Tests.Unit.Stories;

public class StoryReferenceVerifierTests
{
    private readonly Guid _authorId = Guid.NewGuid();
    private readonly StoryReferenceVerifier _verifier = new();

    [Fact]
    public void A_story_reference_that_is_not_a_tour_a_challenge_or_a_blog_is_rejected()
    {
        var act = () => _verifier.EnsureSupportedType((StoryReferenceType)7);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_tour_the_author_has_not_completed_cannot_be_a_story_reference()
    {
        var completedTours = new Dictionary<Guid, string> { [Guid.NewGuid()] = "Fruškogorski manastiri" };

        var act = () => _verifier.ReferenceCompletedTour(Guid.NewGuid(), completedTours);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_challenge_the_author_has_not_solved_cannot_be_a_story_reference()
    {
        var solvedChallenges = new Dictionary<Guid, string> { [Guid.NewGuid()] = "Kviz o tvrđavi" };

        var act = () => _verifier.ReferenceSolvedChallenge(Guid.NewGuid(), solvedChallenges);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Another_authors_blog_cannot_be_a_story_reference()
    {
        var blog = CreateBlog(Guid.NewGuid());
        blog.Publish();

        var act = () => _verifier.ReferenceOwnPublishedBlog(_authorId, blog);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void The_authors_unpublished_blog_cannot_be_a_story_reference()
    {
        var blog = CreateBlog(_authorId);

        var act = () => _verifier.ReferenceOwnPublishedBlog(_authorId, blog);

        act.Should().Throw<DomainException>();
    }

    private static Blog CreateBlog(Guid authorId)
    {
        return new Blog(authorId, "Zalasci na keju", "Utisci sa večernje šetnje kejom.", ["/api/shared/images/kej.jpg"]);
    }
}
