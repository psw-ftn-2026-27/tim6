using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.SpotSuggestions;

// A hidden spot an explorer suggests for the spot bank. It is not a HiddenPoint, which belongs to
// a location challenge. A suggestion is born Pending; an administrator then approves or rejects it.
public sealed class SpotSuggestion : AggregateRoot
{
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
    // The XP the author got when the suggestion was approved; only an approved suggestion has it.
    public XpAward? ApprovalAward { get; private set; }

    private SpotSuggestion()
    {
        Name = null!;
        Description = null!;
        Location = null!;
    }

    // The content has already checked itself (P5); the moment of submission comes from the caller.
    public SpotSuggestion(Guid authorId, Location location, SpotContent content, DateTime submittedAt)
        : base(Guid.NewGuid())
    {
        if (location is null)
        {
            throw new DomainException("A spot suggestion requires a location.");
        }

        AuthorId = authorId;
        Location = location;
        Name = null!;
        Description = null!;
        ReplaceContent(content);
        Status = SpotSuggestionStatus.Pending;
        SubmittedAt = submittedAt;
    }

    // The location is not editable, so the 50 m and duplicate rules are not checked again; a wrong
    // location means withdrawing the suggestion and sending a new one.
    public void Edit(Guid explorerId, SpotContent content)
    {
        EnsureAuthorOfPending(explorerId, "Only a pending spot suggestion can be edited.");

        ReplaceContent(content);
    }

    private void ReplaceContent(SpotContent content)
    {
        Name = content.Name;
        Description = content.Description;
        Category = content.Category;
        _photos.Clear();
        _photos.AddRange(content.Photos);
        _clues.Clear();
        _clues.AddRange(content.Clues);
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

    // An approved suggestion always has the award its author got, so both change in one step (P1, P4).
    public void Approve(XpAward award)
    {
        EnsurePending();
        Status = SpotSuggestionStatus.Approved;
        ApprovalAward = award;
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
