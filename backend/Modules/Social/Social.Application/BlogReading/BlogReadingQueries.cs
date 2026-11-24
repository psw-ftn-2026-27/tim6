using Identity.Contracts;
using Shared.Domain;
using Shared.Domain.Exceptions;
using Social.Application.Blogs;
using Social.Domain.Blogs;

namespace Social.Application.BlogReading;

public sealed class BlogReadingQueries
{
    private readonly IBlogReadRepository _blogReadRepository;
    private readonly IIdentityApi _identityApi;

    public BlogReadingQueries(IBlogReadRepository blogReadRepository, IIdentityApi identityApi)
    {
        _blogReadRepository = blogReadRepository;
        _identityApi = identityApi;
    }

    public async Task<BlogDto> GetByIdAsync(Guid id)
    {
        var blog = await _blogReadRepository.GetByIdAsync(id);
        if (blog is null || blog.Status == BlogStatus.Draft)
        {
            throw new NotFoundException($"Blog {id} does not exist.");
        }

        var blogs = await AddEmailsAsync([blog]);
        return blogs.Single();
    }

    public async Task<PageResult<BlogDto>> GetPublishedAsync(int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var blogs = await _blogReadRepository.GetPublishedAsync(page, pageSize);
        var items = await AddEmailsAsync(blogs.Items);
        return new PageResult<BlogDto>(items, blogs.TotalCount);
    }

    private async Task<List<BlogDto>> AddEmailsAsync(IEnumerable<BlogDto> blogs)
    {
        var dtos = blogs.ToList();
        var users = await _identityApi.GetUsersByIdsAsync(
            dtos.Select(blog => blog.AuthorId)
                .Concat(dtos.SelectMany(blog => blog.Comments).Select(comment => comment.UserId))
        );

        return dtos
            .Select(blog => blog with
            {
                AuthorEmail = users.TryGetValue(blog.AuthorId, out var author) ? author.Email : null,
                Comments = blog.Comments
                    .Select(comment => comment with
                    {
                        UserEmail = users.TryGetValue(comment.UserId, out var user)
                        ? user.Email
                        : null
                    })
                    .ToList()
            })
            .ToList();
    }
}
