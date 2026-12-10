using Social.Application.Stories;
using Social.Domain.Stories;
using Social.Domain.TravelCollections;

namespace Social.Application.TravelCollections;

// The one place a story command removes the collection its change left without highlights (P8).
// Deleting a story and removing a highlight both need the same step, so it lives here instead of
// being repeated in each service. It does not save: the calling command saves once, at its end.
public sealed class TravelCollectionDissolver
{
    private readonly ITravelCollectionRepository _collectionRepository;
    private readonly IStoryRepository _storyRepository;
    private readonly TravelCollectionLifecycle _lifecycle;

    public TravelCollectionDissolver(
        ITravelCollectionRepository collectionRepository,
        IStoryRepository storyRepository,
        TravelCollectionLifecycle lifecycle)
    {
        _collectionRepository = collectionRepository;
        _storyRepository = storyRepository;
        _lifecycle = lifecycle;
    }

    // The changed story no longer counts as a highlight of its tour, so only the others remain.
    public async Task DissolveIfLastHighlightAsync(Story story)
    {
        var collection = await _collectionRepository.GetByAuthorAndTourAsync(story.AuthorId, story.Reference.ReferenceId);
        if (collection is null)
        {
            return;
        }

        var remainingHighlights = await _storyRepository.GetOtherHighlightsOfTourAsync(
            story.AuthorId, story.Reference.ReferenceId, story.Id);
        if (_lifecycle.ShouldDissolve(collection, remainingHighlights))
        {
            _collectionRepository.Remove(collection);
        }
    }
}
