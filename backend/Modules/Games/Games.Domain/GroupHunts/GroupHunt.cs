using Games.Domain.Challenges;
using Shared.Domain.Exceptions;

namespace Games.Domain.GroupHunts;

// A challenge nobody solves alone: a group meets at the meeting point (the challenge's location)
// and the clues of every station are shared among its members. A draft may be incomplete; the
// stations are checked when the hunt is published (P2, P3).
public sealed class GroupHunt : Challenge
{
    // Explorers gather within this distance of the meeting point.
    public const int ActivationRadius = 100;

    private const int MaxNameLength = 200;
    private const int MinGroupSizeLimit = 2;
    private const int MaxGroupSizeLimit = 6;
    private const int MinStations = 3;

    private readonly List<Station> _stations = [];

    public string Name { get; private set; }
    public string Description { get; private set; }
    public string MeetingPointDescription { get; private set; }
    public int MinGroupSize { get; private set; }
    public int MaxGroupSize { get; private set; }
    public int Xp { get; private set; }
    public IReadOnlyList<Station> Stations => _stations.OrderBy(station => station.Number).ToList();

    protected override string KindName => "group hunt";
    public override int ActivationRadiusInMeters => ActivationRadius;

    // Whether a tourist at the position can enter the waiting room of a published hunt with the meeting
    // point, for a read use case that shows hunts without loading them. A solved hunt is not entered
    // again, as joining rejects it.
    public static bool CanBeActivated(Location meetingPoint, Location? position, bool isSolved)
    {
        return !isSolved && IsWithinRadius(meetingPoint, ActivationRadius, position);
    }

    private GroupHunt()
    {
        Name = null!;
        Description = null!;
        MeetingPointDescription = null!;
    }

    public GroupHunt(string name, string description, string meetingPointDescription, int minGroupSize,
        int maxGroupSize, int xp)
        : base(Guid.NewGuid())
    {
        Validate(name, description, meetingPointDescription, minGroupSize, maxGroupSize, xp);

        Name = name;
        Description = description;
        MeetingPointDescription = meetingPointDescription;
        MinGroupSize = minGroupSize;
        MaxGroupSize = maxGroupSize;
        Xp = xp;
    }

    public void EditDetails(string name, string description, string meetingPointDescription, int minGroupSize,
        int maxGroupSize, int xp)
    {
        EnsureDraft();
        Validate(name, description, meetingPointDescription, minGroupSize, maxGroupSize, xp);

        Name = name;
        Description = description;
        MeetingPointDescription = meetingPointDescription;
        MinGroupSize = minGroupSize;
        MaxGroupSize = maxGroupSize;
        Xp = xp;
    }

    // A new station goes to the end, so the numbers stay 1..N without gaps or repeats (P2).
    public Guid AddStation(StationContent content)
    {
        EnsureDraft();

        var station = new Station(_stations.Count + 1, content);
        _stations.Add(station);
        return station.Id;
    }

    public void EditStation(Guid stationId, StationContent content)
    {
        EnsureDraft();

        GetStation(stationId).ReplaceContent(content);
    }

    public void RemoveStation(Guid stationId)
    {
        EnsureDraft();

        _stations.Remove(GetStation(stationId));
        var number = 1;
        foreach (var station in Stations)
        {
            station.Renumber(number++);
        }
    }

    public void MoveStationUp(Guid stationId)
    {
        EnsureDraft();
        var station = GetStation(stationId);
        if (station.Number == 1)
        {
            throw new DomainException("The first station cannot move up.");
        }

        SwapWithStation(station, station.Number - 1);
    }

    public void MoveStationDown(Guid stationId)
    {
        EnsureDraft();
        var station = GetStation(stationId);
        if (station.Number == _stations.Count)
        {
            throw new DomainException("The last station cannot move down.");
        }

        SwapWithStation(station, station.Number + 1);
    }

    // Only a published hunt takes explorers into its waiting room; a retired one no longer counts its
    // waiters (P1).
    public bool AcceptsPlayers()
    {
        return Status == ChallengeStatus.Published;
    }

    public void EnsureAcceptsPlayers()
    {
        if (!AcceptsPlayers())
        {
            throw new DomainException("This group hunt no longer accepts players.");
        }
    }

    // The number of clues depends on MaxGroupSize, which may change after the stations are added,
    // so the clues are counted here and not when a station is added (P2, P3).
    protected override void EnsureReadyToPublish()
    {
        if (_stations.Count < MinStations)
        {
            throw new DomainException($"A group hunt needs at least {MinStations} stations.");
        }
        foreach (var station in Stations)
        {
            station.EnsureComplete(MaxGroupSize);
        }
    }

    private void SwapWithStation(Station station, int neighbourNumber)
    {
        var neighbour = _stations.Single(other => other.Number == neighbourNumber);
        neighbour.Renumber(station.Number);
        station.Renumber(neighbourNumber);
    }

    private Station GetStation(Guid stationId)
    {
        return _stations.SingleOrDefault(station => station.Id == stationId)
            ?? throw new NotFoundException($"Station {stationId} does not exist in group hunt {Id}.");
    }

    // P4: only a draft changes.
    private void EnsureDraft()
    {
        if (Status != ChallengeStatus.Draft)
        {
            throw new DomainException("Only a draft group hunt can be changed.");
        }
    }

    private static void Validate(string name, string description, string meetingPointDescription, int minGroupSize,
        int maxGroupSize, int xp)
    {
        EnsureTexts(name, description, meetingPointDescription);
        EnsureGroupSize(minGroupSize, maxGroupSize);
        EnsureXp(xp);
    }

    private static void EnsureTexts(string name, string description, string meetingPointDescription)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A group hunt requires a name.");
        }
        if (name.Length > MaxNameLength)
        {
            throw new DomainException($"A group hunt name has at most {MaxNameLength} characters.");
        }
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("A group hunt requires a description.");
        }
        if (string.IsNullOrWhiteSpace(meetingPointDescription))
        {
            throw new DomainException("A group hunt requires a description of its meeting point.");
        }
    }

    // P1
    private static void EnsureGroupSize(int minGroupSize, int maxGroupSize)
    {
        if (minGroupSize < MinGroupSizeLimit || maxGroupSize > MaxGroupSizeLimit)
        {
            throw new DomainException(
                $"A group hunt group has between {MinGroupSizeLimit} and {MaxGroupSizeLimit} members.");
        }
        if (minGroupSize > maxGroupSize)
        {
            throw new DomainException("The smallest group of a group hunt is not larger than the largest.");
        }
    }

    // P8
    private static void EnsureXp(int xp)
    {
        if (xp <= 0)
        {
            throw new DomainException("A group hunt rewards a positive amount of XP.");
        }
        if (xp > MaxXp)
        {
            throw new DomainException($"A group hunt rewards at most {MaxXp} XP.");
        }
    }
}
