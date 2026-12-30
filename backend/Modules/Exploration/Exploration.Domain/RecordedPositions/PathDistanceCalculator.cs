namespace Exploration.Domain.RecordedPositions;

public sealed class PathDistanceCalculator
{
    public double? Calculate(IReadOnlyList<RecordedPosition> positions)
    {
        if (positions.Count == 0)
        {
            return null;
        }

        var path = positions
            .OrderBy(position => position.Segment)
            .ThenBy(position => position.RecordedAt)
            .ToList();
        var distance = 0.0;
        for (var i = 1; i < path.Count; i++)
        {
            if (path[i - 1].Segment == path[i].Segment)
            {
                distance += path[i - 1].Location.DistanceTo(path[i].Location);
            }
        }
        return distance;
    }
}
