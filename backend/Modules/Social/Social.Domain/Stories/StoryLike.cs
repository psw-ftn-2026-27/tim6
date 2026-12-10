namespace Social.Domain.Stories;

public sealed record StoryLike
{
    public Guid UserId { get; private init; }
    public DateTime LikedAt { get; private init; }

    private StoryLike() { }

    public StoryLike(Guid userId, DateTime likedAt)
    {
        UserId = userId;
        LikedAt = likedAt;
    }
}
