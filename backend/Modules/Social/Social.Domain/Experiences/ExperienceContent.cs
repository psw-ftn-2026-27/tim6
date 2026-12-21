using Shared.Domain.Exceptions;

namespace Social.Domain.Experiences;

public sealed record ExperienceContent
{
    public string Story { get; private init; }
    public Rating Rating { get; private init; }
    public IReadOnlyList<ExperienceMoment> Moments { get; private init; }

    public ExperienceContent(string story, Rating rating, List<ExperienceMoment> moments)
    {
        if (string.IsNullOrWhiteSpace(story))
        {
            throw new DomainException("An experience requires a story.");
        }

        Story = story;
        Rating = rating;
        Moments = moments;
    }
}
