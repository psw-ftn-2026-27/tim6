using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Audiences;
using Xunit;

namespace Social.Tests.Unit.Audiences;

public class AudienceOfferProcessorTests
{
    private readonly Guid _touristId = Guid.NewGuid();
    private readonly Guid _authorId = Guid.NewGuid();
    private readonly DateTime _completedAt = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
    private readonly AudienceOfferProcessor _processor = new();

    [Fact]
    public void A_member_gets_no_offer_from_the_author_whose_audience_they_belong_to()
    {
        var membership = new AudienceMembership(_touristId, _authorId, Guid.NewGuid());
        var newCompletion = Completion(_authorId, membership.JoinedAt.AddDays(1));

        var offers = _processor.OpenOffers(new AudienceHistory(_touristId, [newCompletion], [membership], []));

        offers.Should().BeEmpty();
    }

    [Fact]
    public void An_author_gets_no_offer_for_their_own_tour()
    {
        var ownTour = Completion(_touristId, _completedAt);

        var offers = _processor.OpenOffers(new AudienceHistory(_touristId, [ownTour], [], []));

        offers.Should().BeEmpty();
    }

    [Fact]
    public void A_declined_offer_does_not_reappear_for_the_same_completion()
    {
        var completion = Completion(_authorId, _completedAt);
        var declined = new DeclinedAudienceOffer(_touristId, _authorId, _completedAt);

        var offers = _processor.OpenOffers(new AudienceHistory(_touristId, [completion], [], [declined]));

        offers.Should().BeEmpty();
    }

    [Fact]
    public void After_declining_a_new_completion_of_the_same_authors_tour_brings_a_new_offer()
    {
        var newCompletion = Completion(_authorId, _completedAt.AddDays(1));
        var declined = new DeclinedAudienceOffer(_touristId, _authorId, _completedAt);

        var offers = _processor.OpenOffers(new AudienceHistory(_touristId, [newCompletion], [], [declined]));

        offers.Should().Equal(OfferFrom(newCompletion));
    }

    [Fact]
    public void After_leaving_there_is_no_offer_from_a_completion_before_the_leaving()
    {
        var leftMembership = LeftMembership();
        var earlierCompletion = Completion(_authorId, leftMembership.LeftAt!.Value.AddMinutes(-1));

        var offers = _processor.OpenOffers(new AudienceHistory(_touristId, [earlierCompletion], [leftMembership], []));

        offers.Should().BeEmpty();
    }

    [Fact]
    public void After_leaving_a_new_completion_of_the_same_authors_tour_brings_a_new_offer()
    {
        var leftMembership = LeftMembership();
        var newCompletion = Completion(_authorId, leftMembership.LeftAt!.Value.AddMinutes(1));

        var offers = _processor.OpenOffers(new AudienceHistory(_touristId, [newCompletion], [leftMembership], []));

        offers.Should().Equal(OfferFrom(newCompletion));
    }

    [Fact]
    public void Several_completions_of_one_authors_tours_give_one_offer_from_the_latest_completion()
    {
        var first = Completion(_authorId, _completedAt);
        var latest = Completion(_authorId, _completedAt.AddDays(2));
        var second = Completion(_authorId, _completedAt.AddDays(1));

        var offers = _processor.OpenOffers(new AudienceHistory(_touristId, [first, latest, second], [], []));

        offers.Should().Equal(OfferFrom(latest));
    }

    [Fact]
    public void Joining_remembers_the_tour_from_the_offer_and_the_date_of_joining()
    {
        var completion = Completion(_authorId, _completedAt);

        var membership = _processor.Join(new AudienceHistory(_touristId, [completion], [], []), _authorId);

        membership.TouristId.Should().Be(_touristId);
        membership.AuthorId.Should().Be(_authorId);
        membership.OriginTourId.Should().Be(completion.TourId);
        membership.JoinedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public void Joining_without_an_open_offer_is_refused()
    {
        var otherAuthorsTour = Completion(Guid.NewGuid(), _completedAt);

        var act = () => _processor.Join(new AudienceHistory(_touristId, [otherAuthorsTour], [], []), _authorId);

        act.Should().Throw<DomainException>();
    }

    private CompletedTour Completion(Guid authorId, DateTime completedAt)
    {
        return new CompletedTour(_touristId, Guid.NewGuid(), "Fortress walk", authorId, completedAt);
    }

    private AudienceOffer OfferFrom(CompletedTour completion)
    {
        return new AudienceOffer(_touristId, completion.AuthorId, completion.TourId, completion.CompletedAt);
    }

    private AudienceMembership LeftMembership()
    {
        var membership = new AudienceMembership(_touristId, _authorId, Guid.NewGuid());
        membership.Leave();
        return membership;
    }
}
