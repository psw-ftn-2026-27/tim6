using FluentAssertions;
using Shared.Domain.Conversations;
using Shared.Domain.Exceptions;
using Social.Domain.Blogs;
using Social.Domain.Conversations;
using Xunit;

namespace Social.Tests.Unit.Conversations;

public class MessageAttachmentVerifierTests
{
    private readonly MessageAttachmentVerifier _verifier = new();

    [Fact]
    public void An_attachment_that_is_not_a_tour_or_a_blog_is_rejected()
    {
        var act = () => _verifier.EnsureSupportedType((MessageAttachmentType)7);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_unpublished_tour_cannot_be_attached()
    {
        var act = () => _verifier.AttachTour(Guid.NewGuid(), false);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_draft_blog_cannot_be_attached()
    {
        var blog = CreateBlog();

        var act = () => _verifier.AttachBlog(blog);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_archived_blog_cannot_be_attached()
    {
        var blog = CreateBlog();
        blog.Publish();
        blog.Archive();

        var act = () => _verifier.AttachBlog(blog);

        act.Should().Throw<DomainException>();
    }

    private static Blog CreateBlog()
    {
        return new Blog(Guid.NewGuid(), "Zalasci na keju", "Utisci sa večernje šetnje kejom.", ["/api/shared/images/kej.jpg"]);
    }
}
