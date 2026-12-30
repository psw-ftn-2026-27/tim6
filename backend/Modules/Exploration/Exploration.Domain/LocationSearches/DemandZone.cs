using Exploration.Domain.Tours;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.LocationSearches;

public sealed record DemandZone
{
    private const int RowsPerDegree = 111;
    private const double RowHeightInDegrees = 1.0 / RowsPerDegree;
    private const double MinColumnCosine = 0.01;
    private const int MaxLatitude = 90;
    private const double MaxLongitude = 180;
    private const int MinRow = -MaxLatitude * RowsPerDegree;
    private const int MaxRow = MaxLatitude * RowsPerDegree - 1;

    public int Row { get; }
    public int Column { get; }

    public double South => Row * RowHeightInDegrees;
    public double North => (Row + 1) * RowHeightInDegrees;
    public double West => Column * ColumnWidthInDegrees(Row);
    public double East => (Column + 1) * ColumnWidthInDegrees(Row);

    public DemandZone(Location location)
    {
        Row = Math.Min((int)Math.Floor(location.Latitude * RowsPerDegree), MaxRow);
        Column = (int)Math.Floor(location.Longitude / ColumnWidthInDegrees(Row));
    }

    public DemandZone(int row, int column)
    {
        if (row < MinRow || row > MaxRow)
        {
            throw new DomainException($"A zone row must be between {MinRow} and {MaxRow}.");
        }
        var columnWidth = ColumnWidthInDegrees(row);
        if (column < Math.Floor(-MaxLongitude / columnWidth) || column > Math.Floor(MaxLongitude / columnWidth))
        {
            throw new DomainException("A zone column must lie within the longitudes of the map.");
        }

        Row = row;
        Column = column;
    }

    private static double ColumnWidthInDegrees(int row)
    {
        var middleLatitude = (row + 0.5) * RowHeightInDegrees;
        var cosine = Math.Max(Math.Cos(middleLatitude * Math.PI / 180), MinColumnCosine);
        return RowHeightInDegrees / cosine;
    }
}
