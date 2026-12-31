namespace Games.Domain.ExplorerExperiences;

// One award of XP with the player's total XP before and after it, recorded at the moment of the
// award, so a result shows the same award and level up whenever it is opened (P10).
public sealed record XpAward
{
    public int Amount { get; private init; }
    public int TotalBefore { get; private init; }
    public int TotalAfter { get; private init; }
    // The game coins the award brings. An award from before coins were introduced has none, and neither
    // does the award for a finished story.
    public int Coins { get; private init; }

    private XpAward() { }

    // Every awarded XP brings one coin, unless the award is made without coins, and this is the only
    // place that says so (P1 of coins).
    public XpAward(int amount, int totalBefore, int totalAfter)
    {
        Amount = amount;
        TotalBefore = totalBefore;
        TotalAfter = totalAfter;
        Coins = amount;
    }

    // P10 of playing stories
    public static XpAward WithoutCoins(int amount, int totalBefore, int totalAfter)
    {
        return new XpAward(amount, totalBefore, totalAfter) { Coins = 0 };
    }

    public bool RaisedLevel()
    {
        return ExplorerLevel.FromTotalXp(TotalAfter).Number > ExplorerLevel.FromTotalXp(TotalBefore).Number;
    }
}
