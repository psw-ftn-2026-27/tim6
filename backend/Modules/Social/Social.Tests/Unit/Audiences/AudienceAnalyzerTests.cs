using FluentAssertions;
using Social.Domain.Audiences;
using Social.Domain.Experiences;
using Xunit;

namespace Social.Tests.Unit.Audiences;

public class AudienceAnalyzerTests
{
    private readonly Guid _authorId = Guid.NewGuid();
    private readonly Guid _firstTourId = Guid.NewGuid();
    private readonly Guid _secondTourId = Guid.NewGuid();
    private readonly AudienceAnalyzer _analyzer = new();

    [Fact]
    public void A_member_with_two_different_tours_is_returning_and_a_member_with_one_is_in_the_outer_circle()
    {
        var returning = Membership(_firstTourId);
        var oneTour = Membership(_firstTourId);
        List<CompletedTour> completedTours =
        [
            Completion(returning, _firstTourId),
            Completion(returning, _secondTourId),
            Completion(oneTour, _firstTourId)
        ];

        var overview = _analyzer.Analyze(_authorId, [returning, oneTour], completedTours, [], returning.JoinedAt);

        overview.MemberCount.Should().Be(2);
        overview.ReturningCount.Should().Be(1);
        overview.OneTourCount.Should().Be(1);
        overview.Members.Select(member => (member.TouristId, member.Circle)).Should().BeEquivalentTo([
            (returning.TouristId, AudienceCircle.Returning),
            (oneTour.TouristId, AudienceCircle.OneTour)]);
    }

    [Fact]
    public void Completing_the_same_tour_twice_does_not_make_a_member_returning()
    {
        var membership = Membership(_firstTourId);
        List<CompletedTour> completedTours =
        [
            Completion(membership, _firstTourId),
            Completion(membership, _firstTourId) with { CompletedAt = membership.JoinedAt.AddDays(1) }
        ];

        var overview = _analyzer.Analyze(_authorId, [membership], completedTours, [], membership.JoinedAt);

        var member = overview.Members.Single();
        member.Circle.Should().Be(AudienceCircle.OneTour);
        member.CompletedTours.Should().ContainSingle(tour => tour.TourId == _firstTourId);
    }

    [Fact]
    public void Tours_of_other_authors_are_not_counted_among_a_members_tours()
    {
        var membership = Membership(_firstTourId);
        var ownTour = Completion(membership, _firstTourId);
        var otherAuthorsTour = Completion(membership, _secondTourId) with { AuthorId = Guid.NewGuid() };

        var overview = _analyzer.Analyze(
            _authorId, [membership], [ownTour, otherAuthorsTour], [], membership.JoinedAt);

        var member = overview.Members.Single();
        member.Circle.Should().Be(AudienceCircle.OneTour);
        member.CompletedTours.Should().Equal(ownTour);
    }

    [Fact]
    public void A_tour_completed_before_joining_is_counted()
    {
        var membership = Membership(_secondTourId);
        var beforeJoining = Completion(membership, _firstTourId) with { CompletedAt = membership.JoinedAt.AddYears(-1) };
        var originTour = Completion(membership, _secondTourId);

        var overview = _analyzer.Analyze(
            _authorId, [membership], [beforeJoining, originTour], [], membership.JoinedAt);

        var member = overview.Members.Single();
        member.Circle.Should().Be(AudienceCircle.Returning);
        member.CompletedTours.Should().BeEquivalentTo([beforeJoining, originTour]);
    }

    [Theory]
    [InlineData(30, 1)]
    [InlineData(31, 0)]
    public void A_member_is_new_up_to_exactly_thirty_days_after_joining(int daysSinceJoining, int expectedNewMembers)
    {
        var membership = Membership(_firstTourId);
        var now = membership.JoinedAt.AddDays(daysSinceJoining);

        var overview = _analyzer.Analyze(
            _authorId, [membership], [Completion(membership, _firstTourId)], [], now);

        overview.NewInLast30DaysCount.Should().Be(expectedNewMembers);
    }

    [Fact]
    public void All_tours_that_are_the_origin_of_the_most_memberships_are_returned()
    {
        var leastCommonOrigin = Guid.NewGuid();
        List<AudienceMembership> memberships =
        [
            Membership(_firstTourId),
            Membership(_firstTourId),
            Membership(_secondTourId),
            Membership(_secondTourId),
            Membership(leastCommonOrigin)
        ];
        var completedTours = memberships.Select(membership => Completion(membership, leastCommonOrigin)).ToList();

        var overview = _analyzer.Analyze(_authorId, memberships, completedTours, [], memberships[0].JoinedAt);

        overview.TopOriginTourIds.Should().BeEquivalentTo([_firstTourId, _secondTourId]);
    }

    [Fact]
    public void Average_rating_leaves_out_experiences_about_other_authors_tours()
    {
        var membership = Membership(_firstTourId);
        var otherAuthorsTour = Completion(membership, Guid.NewGuid()) with { AuthorId = Guid.NewGuid() };
        List<CompletedTour> completedTours =
        [
            Completion(membership, _firstTourId),
            Completion(membership, _secondTourId),
            otherAuthorsTour
        ];
        List<Experience> experiences =
        [
            Experience(membership, _firstTourId, rating: 5),
            Experience(membership, _secondTourId, rating: 4),
            Experience(membership, otherAuthorsTour.TourId, rating: 1)
        ];

        var overview = _analyzer.Analyze(_authorId, [membership], completedTours, experiences, membership.JoinedAt);

        overview.AverageRating.Should().Be(4.5);
    }

    [Fact]
    public void A_member_who_left_is_missing_from_the_circles_from_every_count_and_from_the_average_rating()
    {
        var active = Membership(_firstTourId);
        var left = Membership(_secondTourId);
        left.Leave();
        List<CompletedTour> completedTours =
        [
            Completion(active, _firstTourId),
            Completion(left, _firstTourId),
            Completion(left, _secondTourId)
        ];
        List<Experience> experiences =
        [
            Experience(active, _firstTourId, rating: 5),
            Experience(left, _firstTourId, rating: 1)
        ];

        var overview = _analyzer.Analyze(_authorId, [active, left], completedTours, experiences, active.JoinedAt);

        overview.Members.Select(member => member.TouristId).Should().Equal(active.TouristId);
        overview.MemberCount.Should().Be(1);
        overview.ReturningCount.Should().Be(0);
        overview.OneTourCount.Should().Be(1);
        overview.NewInLast30DaysCount.Should().Be(1);
        overview.TopOriginTourIds.Should().Equal(_firstTourId);
        overview.AverageRating.Should().Be(5);
    }

    [Fact]
    public void An_author_without_members_gets_zeros_no_average_rating_and_no_top_origin_tour()
    {
        var overview = _analyzer.Analyze(_authorId, [], [], [], DateTime.UtcNow);

        overview.MemberCount.Should().Be(0);
        overview.ReturningCount.Should().Be(0);
        overview.OneTourCount.Should().Be(0);
        overview.NewInLast30DaysCount.Should().Be(0);
        overview.TopOriginTourIds.Should().BeEmpty();
        overview.AverageRating.Should().BeNull();
        overview.Members.Should().BeEmpty();
    }

    private AudienceMembership Membership(Guid originTourId)
    {
        return new AudienceMembership(Guid.NewGuid(), _authorId, originTourId);
    }

    private CompletedTour Completion(AudienceMembership membership, Guid tourId)
    {
        return new CompletedTour(membership.TouristId, tourId, "Fortress walk", _authorId, membership.JoinedAt);
    }

    private static Experience Experience(AudienceMembership membership, Guid tourId, int rating)
    {
        return new Experience(
            membership.TouristId, tourId, "Fortress walk",
            new ExperienceContent("A walk along the walls.", new Rating(rating), []), membership.JoinedAt);
    }
}
