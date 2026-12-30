namespace Social.Tests.Integration.Seeds;

internal static class SocialSeed
{
    public static object[] All => [.. BlogSeed.All, .. FollowRequestSeed.All, .. ClubSeed.All,
        .. ConversationSeed.All, .. ExperienceSeed.All, .. DismissedRecommendationSeed.All, .. StorySeed.All, .. TravelCollectionSeed.All, .. TripSeed.All,
        .. ActivityProposalSeed.All, .. TripScheduleSeed.All, .. AudienceMembershipSeed.All, .. DeclinedAudienceOfferSeed.All, .. AudienceAnnouncementSeed.All];
}
