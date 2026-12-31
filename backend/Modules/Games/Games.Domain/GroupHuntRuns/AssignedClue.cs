using Games.Domain.Challenges;

namespace Games.Domain.GroupHuntRuns;

// One clue of the active station and the member who got it (P1).
public sealed record AssignedClue
{
    public Guid TouristId { get; private init; }
    public Clue Clue { get; private init; }

    private AssignedClue()
    {
        Clue = null!;
    }

    public AssignedClue(Guid touristId, Clue clue)
    {
        TouristId = touristId;
        Clue = clue;
    }
}
