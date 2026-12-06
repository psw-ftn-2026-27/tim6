using Shared.Domain;
using Shared.Domain.Exceptions;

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

    public Experience(Guid authorId, Guid tourId, string tourName, string story, Rating rating, List<ExperienceMoment> moments)
        : base(Guid.NewGuid())
    {
        if (string.IsNullOrWhiteSpace(story))
        {
            throw new DomainException("An experience requires a story.");
        }

        AuthorId = authorId;
        TourId = tourId;
        TourName = tourName;
        Story = story;
        Rating = rating;
        _moments.AddRange(moments);
        CreatedAt = DateTime.UtcNow;
    }
}
