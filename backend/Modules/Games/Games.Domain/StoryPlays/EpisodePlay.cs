using Shared.Domain;

namespace Games.Domain.StoryPlays;

// One unlocked episode of a story play, with the times it was unlocked and solved (P12). It changes
// only through its play.
public sealed class EpisodePlay : Entity
{
    public Guid EpisodeId { get; private set; }
    public DateTime UnlockedAt { get; private set; }
    public DateTime? SolvedAt { get; private set; }

    private EpisodePlay() { }

    internal EpisodePlay(Guid episodeId, DateTime unlockedAt)
        : base(Guid.NewGuid())
    {
        EpisodeId = episodeId;
        UnlockedAt = unlockedAt;
    }

    internal void Solve(DateTime moment)
    {
        SolvedAt = moment;
    }
}
