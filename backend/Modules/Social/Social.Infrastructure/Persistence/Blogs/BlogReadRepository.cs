using Microsoft.EntityFrameworkCore;
using Shared.Domain;
using Social.Application.Blogs;
using Social.Application.DirectConversationMessaging;
using Social.Domain.Blogs;

namespace Social.Infrastructure.Persistence.Blogs;

internal sealed class BlogReadRepository : IBlogReadRepository
{
    private readonly SocialDbContext _dbContext;

    public BlogReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<BlogDto?> GetByIdAsync(Guid id)
    {
        return ProjectToDtos(_dbContext.Blogs.Where(blog => blog.Id == id)).FirstOrDefaultAsync();
    }

    public Task<List<BlogDto>> GetByAuthorAsync(Guid authorId)
    {
        return ProjectToDtos(_dbContext.Blogs.Where(blog => blog.AuthorId == authorId)).ToListAsync();
    }

    public async Task<PageResult<BlogDto>> GetPublishedAsync(int page, int pageSize)
    {
        var published = _dbContext.Blogs
            .Where(blog => blog.Status == BlogStatus.Published)
            .OrderByDescending(blog => blog.CreatedAt);

        var totalCount = await published.CountAsync();
        var items = await ProjectToDtos(published)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageResult<BlogDto>(items, totalCount);
    }

    public async Task<PageResult<AttachmentOptionDto>> SearchPublishedByTitleAsync(
        string titleFragment, int page, int pageSize)
    {
        var lowerFragment = titleFragment.ToLower();
        var found = _dbContext.Blogs
            .Where(blog => blog.Status == BlogStatus.Published && blog.Title.ToLower().Contains(lowerFragment))
            .OrderBy(blog => blog.Title)
            .ThenBy(blog => blog.Id);

        var totalCount = await found.CountAsync();
        var items = await found
            .Select(blog => new AttachmentOptionDto(blog.Id, blog.Title))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageResult<AttachmentOptionDto>(items, totalCount);
    }

    public Task<List<BlogCardDto>> GetPublishedCardsAsync(List<Guid> blogIds)
    {
        return _dbContext.Blogs
            .Where(blog => blog.Status == BlogStatus.Published && blogIds.Contains(blog.Id))
            .Select(blog => new BlogCardDto(blog.Id, blog.Title, blog.Description))
            .ToListAsync();
    }

    public Task<VoteSign?> GetVoteSignAsync(Guid blogId, Guid userId)
    {
        return _dbContext.Blogs
            .Where(blog => blog.Id == blogId)
            .SelectMany(blog => blog.Votes)
            .Where(vote => vote.UserId == userId)
            .Select(vote => (VoteSign?)vote.Sign)
            .FirstOrDefaultAsync();
    }

    private static IQueryable<BlogDto> ProjectToDtos(IQueryable<Blog> blogs)
    {
        return blogs
            .Select(blog => new BlogDto(
                blog.Id,
                blog.AuthorId,
                null,
                blog.Title,
                blog.Description,
                blog.CreatedAt,
                blog.LastModifiedAt,
                blog.Images,
                blog.Status,
                blog.Comments
                    .Select(comment => new CommentDto(
                        comment.Id,
                        comment.UserId,
                        null,
                        comment.Text,
                        comment.CreatedAt,
                        // Comments created before LastModifiedAt existed hold the migration's
                        // default value; they show their creation time instead.
                        comment.LastModifiedAt == default ? comment.CreatedAt : comment.LastModifiedAt,
                        comment.CreatedAt.AddMinutes(Comment.EditWindowMinutes)))
                    .ToList(),
                blog.Votes.Count(vote => vote.Sign == VoteSign.Up)
                    - blog.Votes.Count(vote => vote.Sign == VoteSign.Down)));
    }
}
