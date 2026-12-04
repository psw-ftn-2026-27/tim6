using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Domain;
using Shared.Tests;
using Social.Application.Blogs;
using Social.Domain.Blogs;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.BlogReading;

public class BlogReadingQueryTests : BaseIntegrationTest
{
    public BlogReadingQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Only_published_blogs_are_listed()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blogs = await client.GetFromJsonAsync<PageResult<BlogDto>>("/api/social/blogs/published", JsonOptions);

        blogs!.Items.Should().OnlyContain(blog => blog.Status == BlogStatus.Published);
        blogs.Items.Should().Contain(blog => blog.Id == BlogSeed.PublishedRiverbank.Id);
        blogs.Items.Should().NotContain(blog => blog.Id == BlogSeed.FortressImpressions.Id);
        blogs.TotalCount.Should().Be(BlogSeed.All.Count(blog => blog.Status == BlogStatus.Published));
    }

    [Fact]
    public async Task Archived_blog_is_not_listed()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blogs = await client.GetFromJsonAsync<PageResult<BlogDto>>("/api/social/blogs/published", JsonOptions);

        blogs!.Items.Should().NotContain(blog => blog.Id == BlogSeed.ArchivedLakeTrip.Id);
    }

    [Fact]
    public async Task Archived_blog_can_be_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blog = await client.GetFromJsonAsync<BlogDto>(
            $"/api/social/blogs/{BlogSeed.ArchivedLakeTrip.Id}", JsonOptions);

        blog!.Id.Should().Be(BlogSeed.ArchivedLakeTrip.Id);
        blog.Status.Should().Be(BlogStatus.Closed);
    }

    [Fact]
    public async Task Published_blog_is_shown_with_its_comments()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blog = await client.GetFromJsonAsync<BlogDto>(
            $"/api/social/blogs/{BlogSeed.CommentedMuseumVisit.Id}", JsonOptions);

        blog!.Id.Should().Be(BlogSeed.CommentedMuseumVisit.Id);
        blog.Title.Should().Be(BlogSeed.CommentedMuseumVisit.Title);
        blog.Status.Should().Be(BlogStatus.Published);
        var seededComment = BlogSeed.CommentedMuseumVisit.Comments.Single();
        var comment = blog.Comments.Should().ContainSingle(shown => shown.Id == seededComment.Id).Subject;
        comment.UserId.Should().Be(WellKnownUsers.Administrator);
        comment.LastModifiedAt.Should().BeCloseTo(seededComment.LastModifiedAt, TimeSpan.FromMilliseconds(1));
        comment.EditableUntil.Should().BeCloseTo(
            seededComment.CreatedAt.AddMinutes(Comment.EditWindowMinutes), TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Comment_is_shown_with_its_authors_email()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blog = await client.GetFromJsonAsync<BlogDto>(
            $"/api/social/blogs/{BlogSeed.DemoExplorerCommentedBridgeWalk.Id}", JsonOptions);

        var seededComment = BlogSeed.DemoExplorerCommentedBridgeWalk.Comments.Single();
        var comment = blog!.Comments.Should().ContainSingle(shown => shown.Id == seededComment.Id).Subject;
        comment.UserEmail.Should().Be(BlogSeed.IdentityDemoExplorerEmail);
    }

    [Fact]
    public async Task Published_blog_is_shown_with_its_authors_email()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blog = await client.GetFromJsonAsync<BlogDto>(
            $"/api/social/blogs/{BlogSeed.DemoExplorerPublishedParkWalk.Id}", JsonOptions);

        blog!.AuthorEmail.Should().Be(BlogSeed.IdentityDemoExplorerEmail);
    }

    [Fact]
    public async Task Published_blogs_are_listed_with_their_authors_email()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blogs = await client.GetFromJsonAsync<PageResult<BlogDto>>("/api/social/blogs/published", JsonOptions);

        blogs!.Items.Should().ContainSingle(blog => blog.Id == BlogSeed.DemoExplorerPublishedParkWalk.Id)
            .Which.AuthorEmail.Should().Be(BlogSeed.IdentityDemoExplorerEmail);
    }

    [Fact]
    public async Task An_author_without_an_identity_record_is_shown_without_an_email()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blog = await client.GetFromJsonAsync<BlogDto>(
            $"/api/social/blogs/{BlogSeed.PublishedRiverbank.Id}", JsonOptions);

        blog!.AuthorEmail.Should().BeNull();
    }

    [Fact]
    public async Task Draft_blog_cannot_be_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"/api/social/blogs/{BlogSeed.FortressImpressions.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Unknown_blog_cannot_be_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"/api/social/blogs/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Published_blogs_are_listed_with_their_score()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blogs = await client.GetFromJsonAsync<PageResult<BlogDto>>("/api/social/blogs/published", JsonOptions);

        blogs!.Items.Should().Contain(blog => blog.Id == BlogSeed.VotedCastleTour.Id);
        blogs.Items.Should().Contain(blog => blog.Id == BlogSeed.PublishedRiverbank.Id && blog.Score == 0);
        blogs.Items.Should().OnlyContain(blog =>
            blog.Score == ExpectedScore(BlogSeed.All.Single(seeded => seeded.Id == blog.Id)));
    }

    [Fact]
    public async Task Published_blog_is_shown_with_its_score()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blog = await client.GetFromJsonAsync<BlogDto>(
            $"/api/social/blogs/{BlogSeed.VotedCastleTour.Id}", JsonOptions);

        blog!.Score.Should().Be(1);
    }

    private static int ExpectedScore(Blog blog) =>
        blog.Votes.Count(vote => vote.Sign == VoteSign.Up) - blog.Votes.Count(vote => vote.Sign == VoteSign.Down);
}
