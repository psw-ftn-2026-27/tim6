using Shared.Domain;

namespace Social.Domain.Experiences;

public sealed class Experience : AggregateRoot
{
    public Guid AuthorId { get; private set; }
    public Guid TourId { get; private set; }
    public string TourName { get; private set; }
    public string Story { get; private set; }
    public Rating Rating { get; private set; }
    private readonly List<ExperienceMoment> _moments = [];
    public IReadOnlyList<ExperienceMoment> Moments => _moments;
    public DateTime CreatedAt { get; private set; }

    private Experience()
    {
        TourName = null!;
        Story = null!;
        Rating = null!;
    }

    public Experience(Guid authorId, Guid tourId, string tourName, ExperienceContent content, DateTime createdAt)
        : base(Guid.NewGuid())
    {
        AuthorId = authorId;
        TourId = tourId;
        TourName = tourName;
        Story = content.Story;
        Rating = content.Rating;
        _moments.AddRange(content.Moments);
        CreatedAt = createdAt;
    }
}
