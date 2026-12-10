using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.TravelCollections;
using Xunit;

namespace Social.Tests.Unit.TravelCollections;

public class CollectionContentTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void A_collection_without_a_name_is_rejected(string name)
    {
        var act = () => new CollectionContent(name, [CollectionTag.Nature]);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_collection_with_a_tag_outside_the_offered_tags_is_rejected()
    {
        var act = () => new CollectionContent("Salaši u jesen", [(CollectionTag)99]);

        act.Should().Throw<DomainException>();
    }
}
