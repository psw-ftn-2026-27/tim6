using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.TravelCollections;
using Xunit;

namespace Social.Tests.Unit.TravelCollections;

public class TravelCollectionTests
{
    private readonly Guid _authorId = Guid.NewGuid();

    [Fact]
    public void Only_the_author_can_edit_a_collection()
    {
        var collection = PublishCollection();

        var act = () => collection.Edit(Guid.NewGuid(), new CollectionContent("Tuđi naziv", [CollectionTag.Culture]));

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Only_the_author_can_unpublish_a_collection()
    {
        var collection = PublishCollection();

        var act = () => collection.Unpublish(Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Only_the_author_can_republish_a_collection()
    {
        var collection = PublishCollection();
        collection.Unpublish(_authorId);

        var act = () => collection.Republish(Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    private TravelCollection PublishCollection()
    {
        return new TravelCollection(_authorId, Guid.NewGuid(), new CollectionContent("Salaši u jesen", [CollectionTag.Gastronomy]));
    }
}
