using Exploration.Contracts;
using Games.Contracts;
using Shared.Domain.Exceptions;
using Social.Application.Blogs;
using Social.Application.Stories;
using Social.Application.TravelCollections;
using Social.Domain.Stories;
using Social.Domain.TravelCollections;

namespace Social.Application.StoryAuthoring;

public sealed class StoryAuthoringService
{
    private readonly IStoryRepository _storyRepository;
    private readonly IBlogRepository _blogRepository;
    private readonly StoryReferenceVerifier _referenceVerifier;
    private readonly IExplorationApi _explorationApi;
    private readonly IGamesApi _gamesApi;
    private readonly ITravelCollectionRepository _collectionRepository;
    private readonly TravelCollectionLifecycle _collectionLifecycle;
    private readonly IUnitOfWork _unitOfWork;

    public StoryAuthoringService(
        IStoryRepository storyRepository,
        IBlogRepository blogRepository,
        StoryReferenceVerifier referenceVerifier,
        IExplorationApi explorationApi,
        IGamesApi gamesApi,
        ITravelCollectionRepository collectionRepository,
        TravelCollectionLifecycle collectionLifecycle,
        IUnitOfWork unitOfWork)
    {
        _storyRepository = storyRepository;
        _blogRepository = blogRepository;
        _referenceVerifier = referenceVerifier;
        _explorationApi = explorationApi;
        _gamesApi = gamesApi;
        _collectionRepository = collectionRepository;
        _collectionLifecycle = collectionLifecycle;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> PublishStoryAsync(Guid authorId, PublishStoryDto dto)
    {
        var reference = await ReferenceAsync(authorId, dto);

        var story = new Story(authorId, dto.Image, reference, DateTime.UtcNow);
        _storyRepository.Add(story);
        await _unitOfWork.SaveChangesAsync();

        return story.Id;
    }

    public async Task DeleteStoryAsync(Guid storyId, Guid userId)
    {
        var story = await GetStoryAsync(storyId);

        story.EnsureCanBeDeletedBy(userId);
        _storyRepository.Remove(story);
        await RemoveCollectionLeftWithoutHighlightsAsync(story);
        await _unitOfWork.SaveChangesAsync();
    }

    // A collection disappears together with the last highlight of its tour (P8).
    private async Task RemoveCollectionLeftWithoutHighlightsAsync(Story story)
    {
        var collection = await _collectionRepository.GetByAuthorAndTourAsync(story.AuthorId, story.Reference.ReferenceId);
        if (collection is null)
        {
            return;
        }

        var remainingHighlights = await _storyRepository.GetOtherHighlightsOfTourAsync(
            story.AuthorId, story.Reference.ReferenceId, story.Id);
        if (_collectionLifecycle.ShouldDissolve(collection, remainingHighlights))
        {
            _collectionRepository.Remove(collection);
        }
    }

    private Task<StoryReference> ReferenceAsync(Guid authorId, PublishStoryDto dto)
    {
        _referenceVerifier.EnsureSupportedType(dto.ReferenceType);

        return dto.ReferenceType switch
        {
            StoryReferenceType.Tour => ReferenceCompletedTourAsync(authorId, dto.ReferenceId),
            StoryReferenceType.Challenge => ReferenceSolvedChallengeAsync(authorId, dto.ReferenceId),
            StoryReferenceType.Blog => ReferenceOwnPublishedBlogAsync(authorId, dto.ReferenceId),
            _ => throw new ArgumentOutOfRangeException(nameof(dto))
        };
    }

    private async Task<StoryReference> ReferenceCompletedTourAsync(Guid authorId, Guid tourId)
    {
        var completedTours = await _explorationApi.GetCompletedToursByUsersAsync([authorId]);
        var tourNames = completedTours.GetValueOrDefault(authorId, [])
            .ToDictionary(tour => tour.TourId, tour => tour.Name);

        return _referenceVerifier.ReferenceCompletedTour(tourId, tourNames);
    }

    private async Task<StoryReference> ReferenceSolvedChallengeAsync(Guid authorId, Guid challengeId)
    {
        var solvedChallenges = await _gamesApi.GetCompletedChallengesByUsersAsync([authorId]);
        var challengeNames = solvedChallenges.GetValueOrDefault(authorId, [])
            .ToDictionary(challenge => challenge.ChallengeId, challenge => challenge.Name);

        return _referenceVerifier.ReferenceSolvedChallenge(challengeId, challengeNames);
    }

    private async Task<StoryReference> ReferenceOwnPublishedBlogAsync(Guid authorId, Guid blogId)
    {
        var blog = await _blogRepository.GetByIdAsync(blogId)
            ?? throw new NotFoundException($"Blog {blogId} does not exist.");

        return _referenceVerifier.ReferenceOwnPublishedBlog(authorId, blog);
    }

    private async Task<Story> GetStoryAsync(Guid storyId)
    {
        return await _storyRepository.GetByIdAsync(storyId)
            ?? throw new NotFoundException($"Story {storyId} does not exist.");
    }
}
