using Games.Domain.Challenges;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.SpotSuggestions;

// A hidden spot an explorer suggests for the spot bank. It is not a HiddenPoint, which belongs to
// a location challenge. Here a suggestion is only born Pending; Approve and Reject are the
// transitions the deciding feature will call.
public sealed class SpotSuggestion : AggregateRoot
{
    public const int MinPhotos = 1;
    public const int MaxPhotos = 3;
    public const int MaxClues = 6;
    public const double BlockingDistanceInMeters = 30;

    private readonly List<string> _photos = [];
    private readonly List<Clue> _clues = [];

    public Guid AuthorId { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public SpotCategory Category { get; private set; }
    public Location Location { get; private set; }
    public IReadOnlyList<string> Photos => _photos;
    public IReadOnlyList<Clue> Clues => _clues;
    public SpotSuggestionStatus Status { get; private set; }
    public DateTime SubmittedAt { get; private set; }
    public string? RejectionReason { get; private set; }

    private SpotSuggestion()
    {
        Name = null!;
        Description = null!;
        Location = null!;
    }

    // P5: the required fields, 1 to 3 photos and at most 6 clues.
    public SpotSuggestion(Guid authorId, string name, string description, SpotCategory category, Location location,
        List<string> photos, List<Clue> clues)
        : base(Guid.NewGuid())
    {
        if (location is null)
        {
            throw new DomainException("A spot suggestion requires a location.");
        }
        EnsureValidContent(name, description, category, photos, clues);

        AuthorId = authorId;
        Name = name;
        Description = description;
        Category = category;
        Location = location;
        _photos.AddRange(photos);
        _clues.AddRange(clues);
        Status = SpotSuggestionStatus.Pending;
        SubmittedAt = DateTime.UtcNow;
    }

    // The location is not editable, so the 50 m and duplicate rules are not checked again; a wrong
    // location means withdrawing the suggestion and sending a new one. The content follows P5.
    public void Edit(Guid explorerId, string name, string description, SpotCategory category,
        List<string> photos, List<Clue> clues)
    {
        EnsureAuthorOfPending(explorerId, "Only a pending spot suggestion can be edited.");
        EnsureValidContent(name, description, category, photos, clues);

        Name = name;
        Description = description;
        Category = category;
        _photos.Clear();
        _photos.AddRange(photos);
        _clues.Clear();
        _clues.AddRange(clues);
    }

    private static void EnsureValidContent(string name, string description, SpotCategory category,
        List<string> photos, List<Clue> clues)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A spot suggestion requires a name.");
        }
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("A spot suggestion requires a description.");
        }
        if (!Enum.IsDefined(category))
        {
            throw new DomainException("A spot suggestion requires a known category.");
        }
        if (photos.Count < MinPhotos || photos.Count > MaxPhotos)
        {
            throw new DomainException($"A spot suggestion has {MinPhotos} to {MaxPhotos} photos.");
        }
        if (photos.Any(string.IsNullOrWhiteSpace))
        {
            throw new DomainException("Every photo of a spot suggestion requires an image.");
        }
        // Clues are optional, because the administrator adds them when the spot becomes a stop of a hunt.
        if (clues.Count > MaxClues)
        {
            throw new DomainException($"A spot suggestion has at most {MaxClues} clues.");
        }
    }

    public bool IsPending()
    {
        return Status == SpotSuggestionStatus.Pending;
    }

    // A rejected suggestion never reaches the spot bank, so only a pending or approved one keeps
    // another spot away from its location (P4).
    public bool BlocksLocation(Location location)
    {
        return Status != SpotSuggestionStatus.Rejected && Location.DistanceTo(location) <= BlockingDistanceInMeters;
    }

    public void EnsureCanBeWithdrawnBy(Guid explorerId)
    {
        EnsureAuthorOfPending(explorerId, "Only a pending spot suggestion can be withdrawn.");
    }

    public void Approve()
    {
        EnsurePending();
        Status = SpotSuggestionStatus.Approved;
    }

    public void Reject(string reason)
    {
        EnsurePending();
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException("A rejection requires a reason.");
        }

        Status = SpotSuggestionStatus.Rejected;
        RejectionReason = reason;
    }

    // Another explorer's suggestion is reported as missing, so its existence is not revealed (P6).
    private void EnsureAuthorOfPending(Guid explorerId, string notPendingMessage)
    {
        if (AuthorId != explorerId)
        {
            throw new NotFoundException("The spot suggestion does not exist for this explorer.");
        }
        if (!IsPending())
        {
            throw new DomainException(notPendingMessage);
        }
    }

    private void EnsurePending()
    {
        if (!IsPending())
        {
            throw new DomainException("This spot suggestion has already been decided.");
        }
    }
}
