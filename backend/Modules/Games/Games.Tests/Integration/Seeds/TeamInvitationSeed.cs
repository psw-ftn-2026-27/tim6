using Games.Domain.TeamInvitations;

namespace Games.Tests.Integration.Seeds;

internal static class TeamInvitationSeed
{
    // Sent a minute ago and not answered yet; one of the invited plays a hunt.
    public static readonly TeamInvitation ActiveInvitationWithoutAnswers;

    // One invited member accepted, so the last one's "Going" fills the largest group of three.
    public static readonly TeamInvitation InvitationOneAnswerFromSettingOff;

    // One invited member declined, so the last one's "Can't go" leaves only the inviter.
    public static readonly TeamInvitation InvitationOneDeclineFromEnding;

    // Sent twenty minutes ago, so its fifteen minutes ran out; one invited member accepted in time.
    public static readonly TeamInvitation ExpiredInvitationWithEnoughAccepted;

    // The invitation of a team of two, which stops existing when a member leaves it.
    public static readonly TeamInvitation ActiveInvitationOfTeamOfTwo;

    // Set off half an hour ago as HarborGroupOfDeletedHunt, on a hunt that was deleted afterwards.
    public static readonly TeamInvitation InvitationThatSetOffOnDeletedHunt;

    // The inviter and one member go, so either last "Going" fills the largest group of three alone.
    public static readonly TeamInvitation InvitationOfTeamOfFourOneAnswerFromFull;

    static TeamInvitationSeed()
    {
        // Temporary, like the waiting rooms: the active invitations are sent just before the test run, so
        // their fifteen minutes do not run out during it.
        var now = DateTime.UtcNow;
        var vineyard = GroupHuntSeed.PublishedVineyardForUpToThree;

        ActiveInvitationWithoutAnswers = new(TeamSeed.TeamWithActiveInvitation, vineyard, TeamSeed.InviterOfActiveInvitation,
            now.AddMinutes(-1));

        InvitationOneAnswerFromSettingOff = new(TeamSeed.TeamOneAnswerFromSettingOff, vineyard,
            TeamSeed.InviterOneAnswerFromSettingOff, now.AddMinutes(-2));
        InvitationOneAnswerFromSettingOff.Accept(TeamSeed.InviteeWhoAccepted, now.AddMinutes(-1));

        InvitationOneDeclineFromEnding = new(TeamSeed.TeamOneDeclineFromEnding, vineyard,
            TeamSeed.InviterOneDeclineFromEnding, now.AddMinutes(-2));
        InvitationOneDeclineFromEnding.Decline(TeamSeed.InviteeWhoDeclined, now.AddMinutes(-1));

        ExpiredInvitationWithEnoughAccepted = new(TeamSeed.TeamWithExpiredInvitation, vineyard,
            TeamSeed.InviterOfExpiredInvitation, now.AddMinutes(-20));
        ExpiredInvitationWithEnoughAccepted.Accept(TeamSeed.InviteeWhoAcceptedBeforeTheDeadline, now.AddMinutes(-19));

        ActiveInvitationOfTeamOfTwo = new(TeamSeed.TeamOfTwoWithActiveInvitation, vineyard, TeamSeed.InviterInTeamOfTwo,
            now.AddMinutes(-1));

        InvitationThatSetOffOnDeletedHunt = new(TeamSeed.TeamThatSetOffOnDeletedHunt, GroupHuntSeed.DeletedHarborForUpToThree,
            GroupHuntRunSeed.HarborInviter, now.AddMinutes(-30));
        InvitationThatSetOffOnDeletedHunt.Accept(GroupHuntRunSeed.HarborInvitee, now.AddMinutes(-29));
        InvitationThatSetOffOnDeletedHunt.CheckDeparture([], true, now.AddMinutes(-29));
        InvitationThatSetOffOnDeletedHunt.RecordRun(GroupHuntRunSeed.HarborGroupOfDeletedHunt.Id);

        InvitationOfTeamOfFourOneAnswerFromFull = new(TeamSeed.TeamOfFourTwoAnswersFromFull, vineyard,
            TeamSeed.InviterTwoAnswersFromFull, now.AddMinutes(-2));
        InvitationOfTeamOfFourOneAnswerFromFull.Accept(TeamSeed.InviteeWhoAcceptedInTeamOfFour, now.AddMinutes(-1));
    }

    public static TeamInvitation[] All =>
        [ActiveInvitationWithoutAnswers, InvitationOneAnswerFromSettingOff, InvitationOneDeclineFromEnding,
        ExpiredInvitationWithEnoughAccepted, ActiveInvitationOfTeamOfTwo, InvitationThatSetOffOnDeletedHunt,
        InvitationOfTeamOfFourOneAnswerFromFull];
}
