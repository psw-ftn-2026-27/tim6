using Shared.Domain.Exceptions;

namespace Payment.Domain.Products;

public sealed record GroupPriceTier
{
    public int MinParticipants { get; private init; }
    public int Percentage { get; private init; }

    private GroupPriceTier() { }

    public GroupPriceTier(int minParticipants, int percentage)
    {
        if (minParticipants < 2)
        {
            throw new DomainException("A group price applies to at least two participants.");
        }

        if (percentage is < 1 or > 99)
        {
            throw new DomainException("Enter a group discount between 1% and 99%.");
        }

        MinParticipants = minParticipants;
        Percentage = percentage;
    }
}
