namespace Games.Domain.ExplorerExperiences;

// The level a total XP reaches (P5). It is derived every time and never stored. Level 10 is the
// highest, so it has no next threshold.
public sealed record ExplorerLevel
{
    private static readonly int[] Thresholds = [0, 100, 250, 450, 700, 1000, 1400, 1900, 2500, 3200];
    private static readonly string[] Titles =
        ["Newcomer", "Wanderer", "Pathfinder", "Scout", "Explorer", "Navigator", "Adventurer", "Trailblazer", "Voyager", "Legend"];

    public int Number { get; }
    public string Title { get; }
    public int Threshold { get; }
    public int? NextThreshold { get; }

    private ExplorerLevel(int number, string title, int threshold, int? nextThreshold)
    {
        Number = number;
        Title = title;
        Threshold = threshold;
        NextThreshold = nextThreshold;
    }

    public static ExplorerLevel FromTotalXp(int totalXp)
    {
        var index = Array.FindLastIndex(Thresholds, threshold => threshold <= totalXp);
        var isHighest = index == Thresholds.Length - 1;

        return new ExplorerLevel(index + 1, Titles[index], Thresholds[index], isHighest ? null : Thresholds[index + 1]);
    }
}
