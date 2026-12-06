using Shared.Domain.Exceptions;

namespace Social.Domain.Experiences;

public sealed record Rating
{
    public const int Min = 1;
    public const int Max = 5;

    public int Value { get; private init; }

    private Rating() { }

    public Rating(int value)
    {
        if (value < Min || value > Max)
        {
            throw new DomainException($"A rating must be a whole number from {Min} to {Max}.");
        }

        Value = value;
    }
}
