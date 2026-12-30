namespace Social.Domain.ActivityProposals;

// A tour is available at the destination when it starts within this area (P3). The start can be hidden
// until purchase, so the area is never centred on the exact destination: moving a destination in small
// steps would otherwise reveal the start. The 30 km limit is therefore approximate.
public sealed record TourSearchArea
{
    public const double RadiusInKilometers = 30;
    private const int CoordinateDecimals = 1;

    public double Latitude { get; }
    public double Longitude { get; }

    public TourSearchArea(double latitude, double longitude)
    {
        Latitude = Math.Round(latitude, CoordinateDecimals);
        Longitude = Math.Round(longitude, CoordinateDecimals);
    }
}
