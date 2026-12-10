using Exploration.Contracts;
using Games.Contracts;
using Identity.Contracts;
using Shared.Domain.Exceptions;
using Social.Application.Blogs;
using Social.Application.Stories;
using Social.Domain.Blogs;
using Social.Domain.Stories;

namespace Social.Application.StoryAuthoring;

public sealed class StoryAuthoringQueries
{
    private readonly IStoryReadRepository _storyReadRepository;
    private readonly IBlogReadRepository _blogReadRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IGamesApi _gamesApi;
    private readonly IIdentityApi _identityApi;

    public StoryAuthoringQueries(
        IStoryReadRepository storyReadRepository,
        IBlogReadRepository blogReadRepository,
        IExplorationApi explorationApi,
        IGamesApi gamesApi,
        IIdentityApi identityApi)
    {
        _storyReadRepository = storyReadRepository;
        _blogReadRepository = blogReadRepository;
        _explorationApi = explorationApi;
        _gamesApi = gamesApi;
        _identityApi = identityApi;
    }

    public Task<List<MyStoryDto>> GetMyStoriesAsync(Guid authorId)
    {
        return _storyReadRepository.GetByAuthorAsync(authorId, DateTime.UtcNow - Story.ActiveDuration);
    }

    public async Task<StoryInsightsDto> GetStoryInsightsAsync(Guid authorId, Guid storyId)
    {
        var insights = await _storyReadRepository.GetInsightsForAuthorAsync(authorId, storyId)
            ?? throw new NotFoundException($"Story {storyId} does not exist.");

        var users = await _identityApi.GetUsersByIdsAsync(insights.Users.Select(user => user.UserId));
        return insights with
        {
            Users = insights.Users
                .Select(user => user with
                {
                    Email = users.TryGetValue(user.UserId, out var identityUser) ? identityUser.Email : null
                })
                .ToList()
        };
    }

    public async Task<StoryReferenceOptionsDto> GetReferenceOptionsAsync(Guid authorId)
    {
        var completedTours = await _explorationApi.GetCompletedToursByUsersAsync([authorId]);
        var solvedChallenges = await _gamesApi.GetCompletedChallengesByUsersAsync([authorId]);
        var blogs = await _blogReadRepository.GetByAuthorAsync(authorId);

        return new StoryReferenceOptionsDto(
            completedTours.GetValueOrDefault(authorId, [])
                .Select(tour => new StoryReferenceOptionDto(tour.TourId, tour.Name))
                .ToList(),
            solvedChallenges.GetValueOrDefault(authorId, [])
                .Select(challenge => new StoryReferenceOptionDto(challenge.ChallengeId, challenge.Name))
                .ToList(),
            blogs.Where(blog => blog.Status == BlogStatus.Published)
                .Select(blog => new StoryReferenceOptionDto(blog.Id, blog.Title))
                .ToList());
    }
}
