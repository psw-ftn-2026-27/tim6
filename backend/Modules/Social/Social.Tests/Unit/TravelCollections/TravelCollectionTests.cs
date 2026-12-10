using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.TravelCollections;
using Xunit;

namespace Social.Tests.Unit.TravelCollections;

public class TravelCollectionTests
{
    private readonly Guid _authorId = Guid.NewGuid();

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void A_collection_without_a_name_cannot_be_published(string name)
    {
        var act = () => new TravelCollection(_authorId, Guid.NewGuid(), name, [CollectionTag.Nature]);

        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void A_collection_cannot_be_edited_to_have_no_name(string name)
    {
        var collection = PublishCollection();

        var act = () => collection.Edit(_authorId, name, [CollectionTag.Nature]);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_collection_with_a_tag_outside_the_offered_tags_cannot_be_published()
    {
        var act = () => new TravelCollection(_authorId, Guid.NewGuid(), "Salaši u jesen", [(CollectionTag)99]);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_collection_cannot_be_edited_to_have_a_tag_outside_the_offered_tags()
    {
        var collection = PublishCollection();

        var act = () => collection.Edit(_authorId, "Salaši u jesen", [(CollectionTag)99]);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Only_the_author_can_edit_a_collection()
    {
        var collection = PublishCollection();

        var act = () => collection.Edit(Guid.NewGuid(), "Tuđi naziv", [CollectionTag.Culture]);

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
        return new TravelCollection(_authorId, Guid.NewGuid(), "Salaši u jesen", [CollectionTag.Gastronomy]);
    }
}
