using Shared.Domain.Exceptions;
using Social.Domain.Blogs;

namespace Social.Domain.Stories;

public sealed class StoryReferenceVerifier
{
    public void EnsureSupportedType(StoryReferenceType type)
    {
        if (!Enum.IsDefined(type))
        {
            throw new DomainException("A story can reference only a tour, a challenge or a blog.");
        }
    }

    public StoryReference ReferenceCompletedTour(Guid tourId, Dictionary<Guid, string> completedTours)
    {
        if (!completedTours.TryGetValue(tourId, out var tourName))
        {
            throw new DomainException("A story can reference only a tour the author has completed.");
        }

        return new StoryReference(StoryReferenceType.Tour, tourId, tourName);
    }

    public StoryReference ReferenceSolvedChallenge(Guid challengeId, Dictionary<Guid, string> solvedChallenges)
    {
        if (!solvedChallenges.TryGetValue(challengeId, out var challengeName))
        {
            throw new DomainException("A story can reference only a challenge the author has solved.");
        }

        return new StoryReference(StoryReferenceType.Challenge, challengeId, challengeName);
    }

    public StoryReference ReferenceOwnPublishedBlog(Guid authorId, Blog blog)
    {
        if (blog.AuthorId != authorId || blog.Status != BlogStatus.Published)
        {
            throw new DomainException("A story can reference only the author's own published blog.");
        }

        return new StoryReference(StoryReferenceType.Blog, blog.Id, blog.Title);
    }
}
