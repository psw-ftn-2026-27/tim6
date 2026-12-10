using Shared.Domain.Exceptions;
using Social.Domain.Stories;

namespace Social.Domain.TravelCollections;

/// <summary>
/// Decides when a travel collection comes to be and when it disappears. Both depend on the author's
/// highlights about the tour, which live in other aggregates (P1, P2, P4, P8).
/// </summary>
public sealed class TravelCollectionLifecycle
{
    public TravelCollection Publish(
        Guid authorId,
        Guid tourId,
        string name,
        List<CollectionTag> tags,
        List<Story> highlightsOfTour,
        TravelCollection? existingCollection)
    {
        if (!highlightsOfTour.Any(story => IsHighlightOfTour(story, authorId, tourId)))
        {
            throw new DomainException("A travel collection can be published only for a tour the author has a highlight of.");
        }
        if (existingCollection is not null)
        {
            throw new DomainException("A travel collection for this tour already exists.");
        }

        return new TravelCollection(authorId, tourId, name, tags);
    }

    public bool ShouldDissolve(TravelCollection collection, List<Story> remainingHighlights)
    {
        return !remainingHighlights.Any(story => IsHighlightOfTour(story, collection.AuthorId, collection.TourId));
    }

    private static bool IsHighlightOfTour(Story story, Guid authorId, Guid tourId)
    {
        return story.AuthorId == authorId
            && story.IsHighlight
            && story.Reference.Type == StoryReferenceType.Tour
            && story.Reference.ReferenceId == tourId;
    }
}
