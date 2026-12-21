using FluentAssertions;
using Social.Domain.Clubs;
using Social.Domain.DismissedRecommendations;
using Xunit;

namespace Social.Tests.Unit.DismissedRecommendations;

public class CompanionRecommenderTests
{
    private readonly Guid _userId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private readonly CompanionRecommender _recommender = new();

    [Fact]
    public void Only_members_of_active_clubs_the_user_belongs_to_are_recommended()
    {
        var sharedActiveMember = Guid.NewGuid();
        var closedClubMember = Guid.NewGuid();
        var foreignClubMember = Guid.NewGuid();
        var clubs = new List<ClubMembers>
        {
            Club(ClubStatus.Active, _userId, sharedActiveMember),
            Club(ClubStatus.Closed, _userId, closedClubMember),
            Club(ClubStatus.Active, foreignClubMember)
        };

        var recommendations = Recommend(clubs);

        recommendations.Select(recommendation => recommendation.UserId).Should().Equal(sharedActiveMember);
    }

    [Fact]
    public void The_user_and_people_they_follow_requested_or_dismissed_are_not_recommended()
    {
        var followed = Guid.NewGuid();
        var requested = Guid.NewGuid();
        var dismissed = Guid.NewGuid();
        var stranger = Guid.NewGuid();
        var clubs = new List<ClubMembers> { Club(ClubStatus.Active, _userId, followed, requested, dismissed, stranger) };

        var exclusions = new RecommendationExclusions([followed], [requested], [dismissed]);

        var recommendations = _recommender.Recommend(_userId, clubs, exclusions);

        recommendations.Select(recommendation => recommendation.UserId).Should().Equal(stranger);
    }

    [Fact]
    public void Recommendations_are_ranked_by_shared_clubs_and_then_by_user_id()
    {
        var inTwoClubs = Guid.Parse("00000000-0000-0000-0000-0000000000c0");
        var lowerId = Guid.Parse("00000000-0000-0000-0000-0000000000a0");
        var higherId = Guid.Parse("00000000-0000-0000-0000-0000000000b0");
        var clubs = new List<ClubMembers>
        {
            Club(ClubStatus.Active, _userId, higherId, inTwoClubs),
            Club(ClubStatus.Active, _userId, inTwoClubs, lowerId)
        };

        var recommendations = Recommend(clubs);

        recommendations.Select(recommendation => recommendation.UserId).Should().Equal(inTwoClubs, lowerId, higherId);
    }

    [Fact]
    public void At_most_ten_people_are_recommended()
    {
        var members = Enumerable.Range(0, 12).Select(_ => Guid.NewGuid()).Append(_userId).ToArray();
        var clubs = new List<ClubMembers> { Club(ClubStatus.Active, members) };

        var recommendations = Recommend(clubs);

        recommendations.Should().HaveCount(10);
    }

    [Fact]
    public void A_user_who_belongs_to_no_active_club_gets_no_recommendations()
    {
        var clubs = new List<ClubMembers>
        {
            Club(ClubStatus.Closed, _userId, Guid.NewGuid()),
            Club(ClubStatus.Active, Guid.NewGuid(), Guid.NewGuid())
        };

        var recommendations = Recommend(clubs);

        recommendations.Should().BeEmpty();
    }

    [Fact]
    public void A_candidate_sharing_one_tag_is_not_recommended_but_one_sharing_two_is()
    {
        var sharingOne = Guid.NewGuid();
        var sharingTwo = Guid.NewGuid();
        var candidates = new Dictionary<Guid, List<CompletedTour>>
        {
            [sharingOne] = [Tour("priroda", "selo")],
            [sharingTwo] = [Tour("priroda"), Tour("vino")]
        };

        var recommendations = RecommendByTags([Tour("priroda", "vino")], candidates);

        recommendations.Select(recommendation => recommendation.UserId).Should().Equal(sharingTwo);
    }

    [Fact]
    public void Tag_recommendations_are_ranked_by_shared_tags_and_then_by_user_id()
    {
        var sharingThree = Guid.Parse("00000000-0000-0000-0000-0000000000c0");
        var lowerId = Guid.Parse("00000000-0000-0000-0000-0000000000a0");
        var higherId = Guid.Parse("00000000-0000-0000-0000-0000000000b0");
        var candidates = new Dictionary<Guid, List<CompletedTour>>
        {
            [higherId] = [Tour("priroda", "vino")],
            [sharingThree] = [Tour("priroda", "vino", "istorija")],
            [lowerId] = [Tour("vino", "istorija")]
        };

        var recommendations = RecommendByTags([Tour("priroda", "vino", "istorija")], candidates);

        recommendations.Select(recommendation => recommendation.UserId).Should().Equal(sharingThree, lowerId, higherId);
    }

    [Fact]
    public void A_tag_the_user_has_in_two_forms_is_shown_in_the_alphabetically_first_form()
    {
        var candidate = Guid.NewGuid();
        var candidates = new Dictionary<Guid, List<CompletedTour>> { [candidate] = [Tour("ŠUMA", "vino")] };

        var recommendations = RecommendByTags([Tour("šuma", "vino"), Tour("Šuma ")], candidates);

        recommendations.Single().SharedTags.Should().BeEquivalentTo(["Šuma", "vino"]);
    }

    [Fact]
    public void When_every_tag_candidate_is_excluded_club_recommendations_are_returned()
    {
        var followed = Guid.NewGuid();
        var requested = Guid.NewGuid();
        var dismissed = Guid.NewGuid();
        var clubMate = Guid.NewGuid();
        var userTours = new List<CompletedTour> { Tour("priroda", "vino") };
        var candidates = new Dictionary<Guid, List<CompletedTour>>
        {
            [_userId] = userTours,
            [followed] = [Tour("priroda", "vino")],
            [requested] = [Tour("priroda", "vino")],
            [dismissed] = [Tour("priroda", "vino")]
        };
        var clubs = new List<ClubMembers> { Club(ClubStatus.Active, _userId, clubMate) };
        var exclusions = new RecommendationExclusions([followed], [requested], [dismissed]);

        var recommendations = _recommender.RecommendCompanions(_userId, userTours, candidates, clubs, exclusions);

        recommendations.Should().ContainSingle()
            .Which.Should().Match<CompanionRecommendation>(recommendation =>
                recommendation.UserId == clubMate && recommendation.Source == RecommendationSource.Clubs);
    }

    [Fact]
    public void When_tags_yield_no_candidate_club_recommendations_are_returned()
    {
        var clubMate = Guid.NewGuid();
        var clubs = new List<ClubMembers> { Club(ClubStatus.Active, _userId, clubMate) };

        var recommendations = _recommender.RecommendCompanions(
            _userId, [Tour("priroda", "vino")], [], clubs, new RecommendationExclusions([], [], []));

        recommendations.Should().ContainSingle()
            .Which.Should().Match<CompanionRecommendation>(recommendation =>
                recommendation.UserId == clubMate && recommendation.Source == RecommendationSource.Clubs);
    }

    private List<CompanionRecommendation> Recommend(List<ClubMembers> clubs)
    {
        return _recommender.Recommend(_userId, clubs, new RecommendationExclusions([], [], []));
    }

    private static ClubMembers Club(ClubStatus status, params Guid[] memberIds)
    {
        var clubId = Guid.NewGuid();
        return new ClubMembers(clubId, $"Club {clubId}", status, memberIds.ToList());
    }

    private List<CompanionRecommendation> RecommendByTags(
        List<CompletedTour> userTours,
        Dictionary<Guid, List<CompletedTour>> candidateTours)
    {
        return _recommender.RecommendByTags(_userId, userTours, candidateTours, new RecommendationExclusions([], [], []));
    }

    private static CompletedTour Tour(params string[] tags)
    {
        return new CompletedTour(Guid.NewGuid(), tags.Select(tag => new Tag(tag)).ToList());
    }
}
