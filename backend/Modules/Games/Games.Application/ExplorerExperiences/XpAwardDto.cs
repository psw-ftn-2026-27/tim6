using Games.Domain.ExplorerExperiences;

namespace Games.Application.ExplorerExperiences;

// One recorded award as a result shows it: the XP awarded, the total XP, level and title right
// after it, and whether it raised the level. A result from before levels were introduced has no
// recorded award, so it shows none. Coins is zero for an award from before coins were introduced.
public sealed record XpAwardDto(
    int AwardedXp,
    int TotalXp,
    int Level,
    string Title,
    bool RaisedLevel,
    int Coins)
{
    public static XpAwardDto From(int amount, int totalBefore, int totalAfter, int coins)
    {
        var level = ExplorerLevel.FromTotalXp(totalAfter);
        var raisedLevel = new XpAward(amount, totalBefore, totalAfter).RaisedLevel();
        return new XpAwardDto(amount, totalAfter, level.Number, level.Title, raisedLevel, coins);
    }
}
