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

    private List<CompanionRecommendation> Recommend(List<ClubMembers> clubs)
    {
        return _recommender.Recommend(_userId, clubs, new RecommendationExclusions([], [], []));
    }

    private static ClubMembers Club(ClubStatus status, params Guid[] memberIds)
    {
        var clubId = Guid.NewGuid();
        return new ClubMembers(clubId, $"Club {clubId}", status, memberIds.ToList());
    }
}
