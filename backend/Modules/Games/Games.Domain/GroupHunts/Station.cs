using Games.Domain.Challenges;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.GroupHunts;

// One station of a group hunt: a hidden point with a photo, the clues shared among the group and
// one help clue. It changes only through its hunt, which also keeps its number.
public sealed class Station : Entity
{
    private readonly List<Clue> _clues = [];

    public int Number { get; private set; }
    public Location? Location { get; private set; }
    public int? RadiusInMeters { get; private set; }
    public string? Photo { get; private set; }
    public IReadOnlyList<Clue> Clues => _clues;
    public Clue? HelpClue { get; private set; }

    private Station() { }

    internal Station(int number, StationContent content)
        : base(Guid.NewGuid())
    {
        Number = number;
        ReplaceContent(content);
    }

    internal void ReplaceContent(StationContent content)
    {
        Location = content.Location;
        RadiusInMeters = content.RadiusInMeters;
        Photo = content.Photo;
        _clues.Clear();
        _clues.AddRange(content.Clues);
        HelpClue = content.HelpClue;
    }

    internal void Renumber(int number)
    {
        Number = number;
    }

    // Every member of the largest group gets at least one clue, so a station has at least as many
    // clues as the largest group has members (P3).
    internal void EnsureComplete(int minClues)
    {
        if (Location is null || RadiusInMeters is null)
        {
            throw new DomainException($"Station {Number} needs a location and a radius.");
        }
        if (Photo is null)
        {
            throw new DomainException($"Station {Number} needs a photo.");
        }
        if (_clues.Count < minClues)
        {
            throw new DomainException($"Station {Number} needs at least {minClues} clues.");
        }
        if (HelpClue is null)
        {
            throw new DomainException($"Station {Number} needs a help clue.");
        }
    }
}
