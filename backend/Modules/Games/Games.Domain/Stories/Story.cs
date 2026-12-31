using Games.Domain.Challenges;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.Stories;

// A story told in episodes that come out one release gap after another. It is not a Challenge,
// because it has no location of its own: every episode has one. A draft may be incomplete; the
// story is checked when it is published (P1).
public sealed class Story : AggregateRoot
{
    private const int MaxNameLength = 200;
    private const int MaxReleaseGapInDays = 30;
    private const int MinEpisodes = 3;

    private readonly List<Episode> _episodes = [];

    public string Name { get; private set; }
    public int Xp { get; private set; }
    public int ReleaseGapInDays { get; private set; }
    public string? FinalText { get; private set; }
    public ChallengeStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? FirstPublishedAt { get; private set; }
    public IReadOnlyList<Episode> Episodes => _episodes.OrderBy(episode => episode.Number).ToList();

    private Story()
    {
        Name = null!;
    }

    public Story(string name, int xp, int releaseGapInDays, string? finalText)
        : base(Guid.NewGuid())
    {
        Validate(name, xp, releaseGapInDays);

        Name = name;
        Xp = xp;
        ReleaseGapInDays = releaseGapInDays;
        FinalText = string.IsNullOrWhiteSpace(finalText) ? null : finalText;
        Status = ChallengeStatus.Draft;
        CreatedAt = DateTime.UtcNow;
    }

    public void EditDetails(string name, int xp, int releaseGapInDays, string? finalText)
    {
        EnsureDraft();
        Validate(name, xp, releaseGapInDays);

        Name = name;
        Xp = xp;
        ReleaseGapInDays = releaseGapInDays;
        FinalText = string.IsNullOrWhiteSpace(finalText) ? null : finalText;
    }

    // A new episode goes to the end, so the numbers stay 1..N without gaps or repeats.
    public Guid AddEpisode(EpisodeContent content)
    {
        EnsureDraft();

        var episode = new Episode(_episodes.Count + 1, content);
        _episodes.Add(episode);
        return episode.Id;
    }

    public void EditEpisode(Guid episodeId, EpisodeContent content)
    {
        EnsureDraft();

        GetEpisode(episodeId).ReplaceContent(content);
    }

    public void RemoveEpisode(Guid episodeId)
    {
        EnsureDraft();

        _episodes.Remove(GetEpisode(episodeId));
        var number = 1;
        foreach (var episode in Episodes)
        {
            episode.Renumber(number++);
        }
    }

    public void MoveEpisodeUp(Guid episodeId)
    {
        EnsureDraft();
        var episode = GetEpisode(episodeId);
        if (episode.Number == 1)
        {
            throw new DomainException("The first episode cannot move up.");
        }

        SwapWithEpisode(episode, episode.Number - 1);
    }

    public void MoveEpisodeDown(Guid episodeId)
    {
        EnsureDraft();
        var episode = GetEpisode(episodeId);
        if (episode.Number == _episodes.Count)
        {
            throw new DomainException("The last episode cannot move down.");
        }

        SwapWithEpisode(episode, episode.Number + 1);
    }

    // Everything the story still lacks before it can be published; an empty list means it is
    // ready (P1). Publishing and the story page read the same list.
    public List<string> MissingForPublishing()
    {
        var missing = new List<string>();
        if (_episodes.Count < MinEpisodes)
        {
            missing.Add($"The story needs at least {MinEpisodes} episodes.");
        }
        if (FinalText is null)
        {
            missing.Add("The story needs a final text.");
        }
        foreach (var episode in Episodes)
        {
            missing.AddRange(episode.MissingParts().Select(part => $"Episode {episode.Number} needs a {part}."));
        }
        return missing;
    }

    // Publishing again after retiring keeps the first time, so the schedule does not move (P6).
    public void Publish(DateTime now)
    {
        if (Status != ChallengeStatus.Draft && Status != ChallengeStatus.Retired)
        {
            throw new DomainException("Only a draft or retired story can be published.");
        }
        var missing = MissingForPublishing();
        if (missing.Count > 0)
        {
            throw new DomainException(string.Join(" ", missing));
        }

        Status = ChallengeStatus.Published;
        FirstPublishedAt ??= now;
    }

    public void Retire()
    {
        if (Status != ChallengeStatus.Published)
        {
            throw new DomainException("Only a published story can be retired.");
        }

        Status = ChallengeStatus.Retired;
    }

    public void Archive()
    {
        if (Status != ChallengeStatus.Retired)
        {
            throw new DomainException("Only a retired story can be archived.");
        }

        Status = ChallengeStatus.Archived;
    }

    // A story that somebody started stays, so they can finish it (P10).
    public void Delete(bool hasPlays)
    {
        if (Status != ChallengeStatus.Draft && Status != ChallengeStatus.Archived)
        {
            throw new DomainException("Only a draft or archived story can be deleted.");
        }
        if (hasPlays)
        {
            throw new DomainException("A story that somebody started cannot be deleted.");
        }
    }

    // How many days after the first publishing the episode comes out; the first one is day 0 (P5).
    public int ReleaseDay(Guid episodeId)
    {
        return (GetEpisode(episodeId).Number - 1) * ReleaseGapInDays;
    }

    // The exact time the episode comes out, or null while the story has never been published. It
    // counts from the first publishing, so retiring does not change it (P5, P6).
    public DateTime? ReleaseMoment(Guid episodeId)
    {
        return FirstPublishedAt?.AddDays(ReleaseDay(episodeId));
    }

    public int TotalPrice()
    {
        return _episodes.Sum(episode => episode.Content.Price ?? 0);
    }

    private void SwapWithEpisode(Episode episode, int neighbourNumber)
    {
        var neighbour = _episodes.Single(other => other.Number == neighbourNumber);
        neighbour.Renumber(episode.Number);
        episode.Renumber(neighbourNumber);
    }

    internal Episode GetEpisode(Guid episodeId)
    {
        return _episodes.SingleOrDefault(episode => episode.Id == episodeId)
            ?? throw new NotFoundException($"Episode {episodeId} does not exist in story {Id}.");
    }

    // P7: only a draft changes.
    private void EnsureDraft()
    {
        if (Status != ChallengeStatus.Draft)
        {
            throw new DomainException("Only a draft story can be changed.");
        }
    }

    private static void Validate(string name, int xp, int releaseGapInDays)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("A story requires a name.");
        }
        if (name.Length > MaxNameLength)
        {
            throw new DomainException($"A story name has at most {MaxNameLength} characters.");
        }
        if (xp <= 0)
        {
            throw new DomainException("A story rewards a positive amount of XP.");
        }
        if (xp > Challenge.MaxXp)
        {
            throw new DomainException($"A story rewards at most {Challenge.MaxXp} XP.");
        }
        // P4
        if (releaseGapInDays < 0 || releaseGapInDays > MaxReleaseGapInDays)
        {
            throw new DomainException($"The release gap of a story is between 0 and {MaxReleaseGapInDays} days.");
        }
    }
}
