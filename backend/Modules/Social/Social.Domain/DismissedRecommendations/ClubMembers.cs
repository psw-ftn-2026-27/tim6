using Social.Domain.Clubs;

namespace Social.Domain.DismissedRecommendations;

/// <summary>
/// A club as <see cref="CompanionRecommender"/> sees it: its name, its status, and the IDs of its members.
/// </summary>
public sealed record ClubMembers(Guid ClubId, string Name, ClubStatus Status, List<Guid> MemberIds);
