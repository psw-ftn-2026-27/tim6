using Games.Domain.Teams;
using Shared.Domain.Exceptions;

namespace Games.Domain.TeamOffers;

// An acceptance looks at the offer, the teams of everyone who accepted and the number of teams of the
// explorer at once, so the rules that decide whether a team forms live here (P2, P3, P4).
public sealed class TeamFormer
{
    // Returns the team that formed, which the caller adds, or null when none did. The formed team the
    // explorer joins is changed in place.
    public Team? Accept(TeamOffer offer, IReadOnlyCollection<Team> teamsOfAcceptors, Guid touristId, DateTime now)
    {
        EnsureRoomForAnotherTeam(teamsOfAcceptors, touristId);
        if (!offer.Accept(touristId, now))
        {
            return null;
        }
        if (offer.TeamId is { } teamId)
        {
            JoinFormedTeam(teamsOfAcceptors, teamId, touristId, now);
            return null;
        }
        return FormTeam(offer, teamsOfAcceptors, now);
    }

    // P4
    private static void EnsureRoomForAnotherTeam(IReadOnlyCollection<Team> teams, Guid touristId)
    {
        if (CountTeams(teams, touristId) >= Team.MaxTeamsPerTourist)
        {
            throw new DomainException($"An explorer is a member of at most {Team.MaxTeamsPerTourist} teams. Leave one first.");
        }
    }

    // P2: an acceptance after the team formed adds the explorer to it. A team whose members all left
    // stays gone, so the explorers who left on purpose are not brought back.
    private static void JoinFormedTeam(IReadOnlyCollection<Team> teams, Guid teamId, Guid touristId, DateTime now)
    {
        var team = teams.SingleOrDefault(team => team.Id == teamId)
            ?? throw new DomainException("The team from this group hunt no longer exists.");
        team.AddMember(touristId, now);
    }

    // P4: an acceptor who has reached five teams in the meantime is left out. P3: no team forms when the
    // rest are already together in one team. P2: otherwise a team forms from all of them.
    private static Team? FormTeam(TeamOffer offer, IReadOnlyCollection<Team> teams, DateTime now)
    {
        var acceptors = offer.AcceptorIds()
            .Where(acceptorId => CountTeams(teams, acceptorId) < Team.MaxTeamsPerTourist)
            .ToList();
        if (acceptors.Count < 2)
        {
            return null;
        }
        if (teams.Any(team => acceptors.All(team.IsMember)))
        {
            offer.RecordAcceptorsAlreadyTogether();
            return null;
        }

        var formed = new Team(TeamName.ForHunt(offer.HuntName), acceptors, now);
        offer.RecordTeam(formed.Id);
        return formed;
    }

    private static int CountTeams(IReadOnlyCollection<Team> teams, Guid touristId)
    {
        return teams.Count(team => team.IsMember(touristId));
    }
}
