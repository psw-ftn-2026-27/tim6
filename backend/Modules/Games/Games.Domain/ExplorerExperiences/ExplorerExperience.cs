using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.ExplorerExperiences;

// The total XP one tourist has earned across every challenge. There is no method that lowers it,
// so deleting, retiring or archiving a challenge never takes XP away (P6).
public sealed class ExplorerExperience : AggregateRoot
{
    public Guid TouristId { get; private set; }
    public int TotalXp { get; private set; }

    private ExplorerExperience() { }

    // A tourist who earned XP before levels were introduced starts from the sum of that XP (P7).
    public ExplorerExperience(Guid touristId, int startingXp)
        : base(Guid.NewGuid())
    {
        if (startingXp < 0)
        {
            throw new DomainException("Total XP cannot start from a negative amount.");
        }

        TouristId = touristId;
        TotalXp = startingXp;
    }

    public XpAward Award(int xp)
    {
        var totalBefore = TotalXp;
        Raise(xp);
        return new XpAward(xp, totalBefore, TotalXp);
    }

    // The XP of a finished story brings no coins (P10 of playing stories).
    public XpAward AwardWithoutCoins(int xp)
    {
        var totalBefore = TotalXp;
        Raise(xp);
        return XpAward.WithoutCoins(xp, totalBefore, TotalXp);
    }

    private void Raise(int xp)
    {
        if (xp < 0)
        {
            throw new DomainException("An award of XP cannot be negative.");
        }

        TotalXp += xp;
    }
}
