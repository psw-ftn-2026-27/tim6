using Exploration.Contracts;
using Games.Contracts;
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

    public StoryAuthoringQueries(
        IStoryReadRepository storyReadRepository,
        IBlogReadRepository blogReadRepository,
        IExplorationApi explorationApi,
        IGamesApi gamesApi)
    {
        _storyReadRepository = storyReadRepository;
        _blogReadRepository = blogReadRepository;
        _explorationApi = explorationApi;
        _gamesApi = gamesApi;
    }

    public Task<List<MyStoryDto>> GetMyStoriesAsync(Guid authorId)
    {
        return _storyReadRepository.GetByAuthorAsync(authorId, DateTime.UtcNow - Story.ActiveDuration);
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
