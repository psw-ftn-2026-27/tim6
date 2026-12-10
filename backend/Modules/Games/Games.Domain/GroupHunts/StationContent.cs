using Games.Domain.Challenges;
using Shared.Domain.Exceptions;

namespace Games.Domain.GroupHunts;

// What an administrator enters for one station. A draft may be incomplete, so the location, radius,
// photo and help clue may be missing; whether they are all there is checked when the hunt is
// published (P3). A radius that is given must be positive.
public sealed record StationContent
{
    public Location? Location { get; }
    public int? RadiusInMeters { get; }
    public string? Photo { get; }
    public IReadOnlyList<Clue> Clues { get; }
    public Clue? HelpClue { get; }

    public StationContent(Location? location, int? radiusInMeters, string? photo, List<Clue> clues, Clue? helpClue)
    {
        if (radiusInMeters <= 0)
        {
            throw new DomainException("A station radius is a positive number of meters.");
        }

        Location = location;
        RadiusInMeters = radiusInMeters;
        Photo = string.IsNullOrWhiteSpace(photo) ? null : photo;
        Clues = [.. clues];
        HelpClue = helpClue;
    }
}
