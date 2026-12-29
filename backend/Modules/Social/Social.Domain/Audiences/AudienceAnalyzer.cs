using Social.Domain.Experiences;

namespace Social.Domain.Audiences;

/// <summary>
/// Calculates an author's audience overview from the memberships, completed tours and experiences of tourists.
/// </summary>
public sealed class AudienceAnalyzer
{
    private const int ReturningTourCount = 2;
    private const int NewMemberDays = 30;

    public AudienceOverview Analyze(
        Guid authorId,
        List<AudienceMembership> memberships,
        List<CompletedTour> completedTours,
        List<Experience> experiences,
        DateTime now)
    {
        var activeMemberships = memberships
            .Where(membership => membership.AuthorId == authorId && membership.LeftAt is null)
            .ToList();
        var authorsTours = completedTours.Where(tour => tour.AuthorId == authorId).ToList();
        var members = activeMemberships.Select(membership => ToMember(membership, authorsTours)).ToList();

        return new AudienceOverview(
            members.Count,
            members.Count(member => member.Circle == AudienceCircle.Returning),
            members.Count(member => member.Circle == AudienceCircle.OneTour),
            members.Count(member => member.JoinedAt >= now.AddDays(-NewMemberDays)),
            TopOriginTourIds(activeMemberships),
            AverageRating(members, experiences),
            members);
    }

    // A tourist can join only after completing one of the author's tours, and a completion is never undone,
    // so every member has at least one tour here.
    private static AudienceMember ToMember(AudienceMembership membership, List<CompletedTour> authorsTours)
    {
        var differentTours = authorsTours
            .Where(tour => tour.TouristId == membership.TouristId)
            .GroupBy(tour => tour.TourId)
            .Select(completions => completions.MaxBy(tour => tour.CompletedAt)!)
            .ToList();
        var circle = differentTours.Count >= ReturningTourCount ? AudienceCircle.Returning : AudienceCircle.OneTour;

        return new AudienceMember(membership.TouristId, membership.JoinedAt, circle, differentTours);
    }

    private static List<Guid> TopOriginTourIds(List<AudienceMembership> activeMemberships)
    {
        var memberCounts = activeMemberships.CountBy(membership => membership.OriginTourId).ToList();
        if (memberCounts.Count == 0)
        {
            return [];
        }

        var highestCount = memberCounts.Max(tour => tour.Value);
        return memberCounts.Where(tour => tour.Value == highestCount).Select(tour => tour.Key).ToList();
    }

    // An experience does not know the author of its tour. It can be written only about a completed tour,
    // so it is about this author's tour exactly when that tour is among the ones its writer completed.
    private static double? AverageRating(List<AudienceMember> members, List<Experience> experiences)
    {
        var completedTours = members
            .SelectMany(member => member.CompletedTours)
            .Select(tour => (tour.TouristId, tour.TourId))
            .ToHashSet();
        var ratings = experiences
            .Where(experience => completedTours.Contains((experience.AuthorId, experience.TourId)))
            .Select(experience => experience.Rating.Value)
            .ToList();

        return ratings.Count == 0 ? null : ratings.Average();
    }
}
