using Exploration.Domain.Tours;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.QuestionnaireAnswers;

public sealed class QuestionnaireAnswer : AggregateRoot
{
    public Guid QuestionnaireId { get; private set; }
    public Guid TouristId { get; private set; }
    public List<TourDifficulty> Difficulties { get; private set; }
    public List<string> Tags { get; private set; }
    public Location Location { get; private set; }
    public TransportMode? Transport { get; private set; }
    public DateTime SubmittedAt { get; private set; }

    private QuestionnaireAnswer()
    {
        Difficulties = null!;
        Tags = null!;
        Location = null!;
    }

    public QuestionnaireAnswer(Guid questionnaireId, Guid touristId, List<TourDifficulty> difficulties, List<string> tags, Location location, TransportMode? transport)
        : base(Guid.NewGuid())
    {
        Validate(difficulties, tags, location);

        QuestionnaireId = questionnaireId;
        TouristId = touristId;
        Difficulties = difficulties;
        Tags = tags;
        Location = location;
        Transport = transport;
        SubmittedAt = DateTime.UtcNow;
    }

    public void Update(List<TourDifficulty> difficulties, List<string> tags, Location location, TransportMode? transport)
    {
        Validate(difficulties, tags, location);

        Difficulties = difficulties;
        Tags = tags;
        Location = location;
        Transport = transport;
    }

    private static void Validate(List<TourDifficulty> difficulties, List<string> tags, Location location)
    {
        if (difficulties is null || difficulties.Count == 0)
        {
            throw new DomainException("A tour survey answer requires at least one difficulty.");
        }
        if (tags is null || tags.Count == 0)
        {
            throw new DomainException("A tour survey answer requires at least one tag.");
        }
        if (location is null)
        {
            throw new DomainException("A tour survey answer requires a location.");
        }
    }
}
