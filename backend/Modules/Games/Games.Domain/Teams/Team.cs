using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.Teams;

// Explorers who agreed after a group hunt to stay together. A team lives on after the hunt, so it is a
// root of its own and not a part of the offer it formed from.
public sealed class Team : AggregateRoot
{
    // An explorer is a member of at most this many teams (P4).
    public const int MaxTeamsPerTourist = 5;
    private const int MinMembers = 2;

    private readonly List<TeamMember> _members = [];

    public TeamName Name { get; private set; }
    public IReadOnlyList<TeamMember> Members => _members;
    public DateTime FormedAt { get; private set; }

    private Team()
    {
        Name = null!;
    }

    // P2: a team forms only from at least two explorers.
    public Team(TeamName name, IEnumerable<Guid> touristIds, DateTime formedAt)
        : base(Guid.NewGuid())
    {
        Name = name;
        FormedAt = formedAt;
        _members.AddRange(touristIds.Distinct().Select(touristId => new TeamMember(touristId, formedAt)));
        if (_members.Count < MinMembers)
        {
            throw new DomainException($"A team has at least {MinMembers} members.");
        }
    }

    public bool IsMember(Guid touristId)
    {
        return _members.Any(member => member.TouristId == touristId);
    }

    // P2: the offer the team formed from decides whether the explorer accepted in time.
    public void AddMember(Guid touristId, DateTime now)
    {
        if (IsMember(touristId))
        {
            throw new DomainException("The explorer is already a member of this team.");
        }
        _members.Add(new TeamMember(touristId, now));
    }

    // P5
    public void Rename(Guid touristId, TeamName name)
    {
        EnsureMember(touristId);
        Name = name;
    }

    // P6: tells whether the team is left with fewer than two members, so the caller removes it.
    public bool Leave(Guid touristId)
    {
        EnsureMember(touristId);
        _members.RemoveAll(member => member.TouristId == touristId);
        return _members.Count < MinMembers;
    }

    private void EnsureMember(Guid touristId)
    {
        if (!IsMember(touristId))
        {
            throw new DomainException("Only a member of the team can do this.");
        }
    }
}
