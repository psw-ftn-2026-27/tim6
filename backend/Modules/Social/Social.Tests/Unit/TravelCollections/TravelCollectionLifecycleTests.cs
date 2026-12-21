using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Stories;
using Social.Domain.TravelCollections;
using Xunit;

namespace Social.Tests.Unit.TravelCollections;

public class TravelCollectionLifecycleTests
{
    private readonly Guid _authorId = Guid.NewGuid();
    private readonly Guid _tourId = Guid.NewGuid();
    private readonly TravelCollectionLifecycle _lifecycle = new();

    [Fact]
    public void A_collection_for_a_tour_the_author_has_no_highlight_of_is_rejected()
    {
        var storyThatIsNotAHighlight = new Story(_authorId, "/api/shared/images/salas.jpg", new StoryReference(StoryReferenceType.Tour, _tourId, "Bački salaši"), DateTime.UtcNow);
        var challengeHighlightWithTheSameId = Highlight(new StoryReference(StoryReferenceType.Challenge, _tourId, "Kapija tvrđave"));

        var act = () => _lifecycle.Publish(_authorId, _tourId, new CollectionContent("Salaši u jesen", []), [storyThatIsNotAHighlight, challengeHighlightWithTheSameId], null);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_second_collection_of_the_same_tour_is_rejected()
    {
        var existingCollection = new TravelCollection(_authorId, _tourId, new CollectionContent("Salaši u jesen", []));

        var act = () => _lifecycle.Publish(_authorId, _tourId, new CollectionContent("Opet salaši", []), [TourHighlight()], existingCollection);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_collection_stays_while_its_tour_still_has_a_highlight_of_the_author()
    {
        var collection = new TravelCollection(_authorId, _tourId, new CollectionContent("Salaši u jesen", []));

        var shouldDissolve = _lifecycle.ShouldDissolve(collection, [TourHighlight()]);

        shouldDissolve.Should().BeFalse();
    }

    [Fact]
    public void A_collection_dissolves_once_its_tour_has_no_highlight_of_the_author_left()
    {
        var collection = new TravelCollection(_authorId, _tourId, new CollectionContent("Salaši u jesen", []));

        var shouldDissolve = _lifecycle.ShouldDissolve(collection, []);

        shouldDissolve.Should().BeTrue();
    }

    private Story TourHighlight()
    {
        return Highlight(new StoryReference(StoryReferenceType.Tour, _tourId, "Bački salaši"));
    }

    private Story Highlight(StoryReference reference)
    {
        var story = new Story(_authorId, "/api/shared/images/salas.jpg", reference, DateTime.UtcNow.AddDays(-2));
        story.MarkAsHighlight(_authorId);
        return story;
    }
}
