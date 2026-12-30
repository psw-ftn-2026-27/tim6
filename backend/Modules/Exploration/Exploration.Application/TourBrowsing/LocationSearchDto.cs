using Exploration.Domain.Tours;

namespace Exploration.Application.TourBrowsing;

public sealed record LocationSearchDto
{
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public int RadiusKilometers { get; init; }
    public List<TourDifficulty> Difficulties { get; init; } = [];
    public List<string> Tags { get; init; } = [];
    public int? MinPrice { get; init; }
    public int? MaxPrice { get; init; }
}
