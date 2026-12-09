namespace Social.Domain.Stories;

public sealed record StoryView
{
    public Guid ViewerId { get; private init; }
    public DateTime ViewedAt { get; private init; }

    private StoryView() { }

    public StoryView(Guid viewerId, DateTime viewedAt)
    {
        ViewerId = viewerId;
        ViewedAt = viewedAt;
    }
}
