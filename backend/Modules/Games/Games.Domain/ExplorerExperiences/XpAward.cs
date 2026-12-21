namespace Games.Domain.ExplorerExperiences;

// One award of XP with the player's total XP before and after it, recorded at the moment of the
// award, so a result shows the same award and level up whenever it is opened (P10).
public sealed record XpAward
{
    public int Amount { get; private init; }
    public int TotalBefore { get; private init; }
    public int TotalAfter { get; private init; }

    private XpAward() { }

    public XpAward(int amount, int totalBefore, int totalAfter)
    {
        Amount = amount;
        TotalBefore = totalBefore;
        TotalAfter = totalAfter;
    }

    public bool RaisedLevel()
    {
        return ExplorerLevel.FromTotalXp(TotalAfter).Number > ExplorerLevel.FromTotalXp(TotalBefore).Number;
    }
}
