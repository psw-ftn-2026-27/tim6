using Shared.Domain;

namespace Games.Domain.Teams;

// An explorer in a team, recognized by the tourist. It changes only through its team.
public sealed class TeamMember : Entity
{
    public Guid TouristId { get; private set; }
    public DateTime JoinedAt { get; private set; }

    private TeamMember() { }

    internal TeamMember(Guid touristId, DateTime joinedAt)
        : base(Guid.NewGuid())
    {
        TouristId = touristId;
        JoinedAt = joinedAt;
    }
}
