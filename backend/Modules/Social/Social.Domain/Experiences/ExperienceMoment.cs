using Shared.Domain.Exceptions;

namespace Social.Domain.Experiences;

public sealed record ExperienceMoment
{
    public string Image { get; private init; }
    public string Description { get; private init; }

    private ExperienceMoment()
    {
        Image = null!;
        Description = null!;
    }

    public ExperienceMoment(string image, string description)
    {
        if (string.IsNullOrWhiteSpace(image))
        {
            throw new DomainException("A moment requires an image.");
        }
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("A moment requires a description.");
        }

        Image = image;
        Description = description;
    }
}
