using Games.Domain.ExplorerExperiences;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.StoryPlays;

// One explorer's play of one story. It refers to both only by ID and keeps the episodes the explorer
// unlocked. What needs the story or the coins as well is decided in StoryProgression.
public sealed class StoryPlay : AggregateRoot
{
    private readonly List<EpisodePlay> _episodes = [];

    public Guid StoryId { get; private set; }
    public Guid ExplorerId { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? FinishedAt { get; private set; }
    public XpAward? XpAward { get; private set; }
    // The unlocked episodes, in the order they were unlocked.
    public IReadOnlyList<EpisodePlay> Episodes => _episodes.OrderBy(episode => episode.UnlockedAt).ToList();

    private StoryPlay() { }

    // The first episode is unlocked as soon as the story starts (P2).
    public StoryPlay(Guid storyId, Guid explorerId, Guid firstEpisodeId, DateTime moment)
        : base(Guid.NewGuid())
    {
        StoryId = storyId;
        ExplorerId = explorerId;
        StartedAt = moment;
        _episodes.Add(new EpisodePlay(firstEpisodeId, moment));
    }

    public void UnlockEpisode(Guid episodeId, DateTime moment)
    {
        EnsureCanUnlock(episodeId);

        _episodes.Add(new EpisodePlay(episodeId, moment));
    }

    public void SolveEpisode(Guid episodeId, DateTime moment)
    {
        EnsureCanSolve(episodeId);

        _episodes.Single(episode => episode.EpisodeId == episodeId).Solve(moment);
    }

    // P10: the end and the award are recorded only once.
    public void Finish(XpAward award, DateTime moment)
    {
        if (FinishedAt is not null)
        {
            throw new DomainException("This story is already finished.");
        }

        FinishedAt = moment;
        XpAward = award;
    }

    // P3, P4. Also asked before the price is taken, so a rejected unlocking spends nothing.
    internal void EnsureCanUnlock(Guid episodeId)
    {
        if (_episodes.Any(episode => episode.EpisodeId == episodeId))
        {
            throw new DomainException("This episode is already unlocked.");
        }
        if (_episodes.Any(episode => episode.SolvedAt is null))
        {
            throw new DomainException("Solve the previous episode first.");
        }
    }

    // Also asked before the position and the answer are checked, so the messages tell nothing about
    // a locked episode.
    internal void EnsureCanSolve(Guid episodeId)
    {
        var episode = _episodes.SingleOrDefault(unlocked => unlocked.EpisodeId == episodeId)
            ?? throw new DomainException("This episode is not unlocked.");
        if (episode.SolvedAt is not null)
        {
            throw new DomainException("This episode is already solved.");
        }
    }
}
