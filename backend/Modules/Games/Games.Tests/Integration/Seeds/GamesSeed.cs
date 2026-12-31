namespace Games.Tests.Integration.Seeds;

internal static class GamesSeed
{
    public static object[] All => [.. SocialChallengeSeed.All, .. QuizSeed.All, .. LocationChallengeSeed.All, .. ChallengeProgressSeed.All, .. QuizAttemptSeed.All, .. LocationChallengeAttemptSeed.All, .. ExplorerExperienceSeed.All, .. SpotSuggestionSeed.All, .. SpotBankEntrySeed.All, .. GroupHuntSeed.All, .. HuntWaitingRoomSeed.All, .. GroupHuntRunSeed.All, .. GamePlanSeed.All, .. CoinAccountSeed.All, .. StorySeed.All, .. StoryPlaySeed.All, .. TeamOfferSeed.All, .. TeamSeed.All, .. TeamInvitationSeed.All];
}
