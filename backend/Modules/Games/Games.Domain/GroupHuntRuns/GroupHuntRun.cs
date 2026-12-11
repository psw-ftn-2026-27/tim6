using Shared.Domain;

namespace Games.Domain.GroupHuntRuns;

// A group that formed in the waiting room of a group hunt and plays it together. For now it only
// comes into being; the game of the group hunt extends it.
public sealed class GroupHuntRun : AggregateRoot
{
    private readonly List<Guid> _members = [];

    public Guid HuntId { get; private set; }
    // The tourists of the group, in the order they joined the waiting room.
    public IReadOnlyList<Guid> Members => _members;
    public DateTime FormedAt { get; private set; }

    private GroupHuntRun() { }

    public GroupHuntRun(Guid huntId, IEnumerable<Guid> members, DateTime formedAt)
        : base(Guid.NewGuid())
    {
        HuntId = huntId;
        _members.AddRange(members);
        FormedAt = formedAt;
    }
}
