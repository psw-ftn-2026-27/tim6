namespace Exploration.Domain.RecordedPositions;

public sealed class PathDistanceCalculator
{
    public double? Calculate(IReadOnlyList<RecordedPosition> positions)
    {
        if (positions.Count == 0)
        {
            return null;
        }

        var path = positions.OrderBy(position => position.RecordedAt).ToList();
        var distance = 0.0;
        for (var i = 1; i < path.Count; i++)
        {
            distance += path[i - 1].Location.DistanceTo(path[i].Location);
        }
        return distance;
    }
}
