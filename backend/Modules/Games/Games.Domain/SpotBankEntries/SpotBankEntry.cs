using Games.Domain.Challenges;
using Games.Domain.SpotSuggestions;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.SpotBankEntries;

// A hidden spot in the spot bank. It keeps a snapshot of the approved suggestion and knows the
// suggestion and its author only by their IDs, so it lives on without reading the suggestion (P3).
public sealed class SpotBankEntry : AggregateRoot
{
    private readonly List<string> _photos = [];
    private readonly List<Clue> _clues = [];

    public Guid SuggestionId { get; private set; }
    public Guid AuthorId { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public SpotCategory Category { get; private set; }
    public Location Location { get; private set; }
    public IReadOnlyList<string> Photos => _photos;
    public IReadOnlyList<Clue> Clues => _clues;
    public DateTime ApprovedAt { get; private set; }

    private SpotBankEntry()
    {
        Name = null!;
        Description = null!;
        Location = null!;
    }

    // The location and clues are copied into new instances, because an owned value belongs to one row.
    public SpotBankEntry(SpotSuggestion suggestion, DateTime approvedAt)
        : base(Guid.NewGuid())
    {
        if (suggestion.Status != SpotSuggestionStatus.Approved)
        {
            throw new DomainException("Only an approved spot suggestion enters the spot bank.");
        }

        SuggestionId = suggestion.Id;
        AuthorId = suggestion.AuthorId;
        Name = suggestion.Name;
        Description = suggestion.Description;
        Category = suggestion.Category;
        Location = new Location(suggestion.Location.Latitude, suggestion.Location.Longitude);
        _photos.AddRange(suggestion.Photos);
        _clues.AddRange(suggestion.Clues.Select(clue => new Clue(clue.Text, clue.Photo)));
        ApprovedAt = approvedAt;
    }
}
