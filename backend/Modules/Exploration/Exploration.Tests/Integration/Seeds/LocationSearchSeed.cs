using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;

namespace Exploration.Tests.Integration.Seeds;

internal static class LocationSearchSeed
{
    public static readonly LocationSearch FirstSearchInNoviSadCenterZone = new(new Location(45.2480, 19.8530), new SearchRadius(1), new SearchFilters([TourDifficulty.Easy], ["istorija", "tvrđava"], new PriceRange(null, 20)), 0);
    public static readonly LocationSearch SecondSearchInNoviSadCenterZone = new(new Location(45.2480, 19.8530), new SearchRadius(1), new SearchFilters([TourDifficulty.Easy], ["istorija"], new PriceRange(null, null)), 1);
    public static readonly LocationSearch ThirdSearchInNoviSadCenterZone = new(new Location(45.2480, 19.8530), new SearchRadius(1), new SearchFilters([TourDifficulty.Moderate], ["istorija", "muzej"], new PriceRange(null, 20)), 2);
    public static readonly LocationSearch FourthSearchInNoviSadCenterZone = new(new Location(45.2480, 19.8530), new SearchRadius(1), new SearchFilters([], ["tvrđava"], new PriceRange(null, null)), 0);
    public static readonly LocationSearch FifthSearchInNoviSadCenterZone = new(new Location(45.2480, 19.8530), new SearchRadius(1), new SearchFilters([TourDifficulty.Easy], ["istorija"], new PriceRange(10, 30)), 1);
    public static readonly LocationSearch SixthSearchInNoviSadCenterZone = new(new Location(45.2480, 19.8530), new SearchRadius(1), new SearchFilters([TourDifficulty.Hard], [], new PriceRange(null, null)), 2);
    public static readonly LocationSearch SeventhSearchInNoviSadCenterZone = new(new Location(45.2480, 19.8530), new SearchRadius(1), new SearchFilters([TourDifficulty.Easy], ["muzej"], new PriceRange(null, 20)), 0);
    public static readonly LocationSearch EighthSearchInNoviSadCenterZone = new(new Location(45.2480, 19.8530), new SearchRadius(1), new SearchFilters([TourDifficulty.Moderate], ["istorija", "pogled"], new PriceRange(null, null)), 1);
    public static readonly LocationSearch NinthSearchInNoviSadCenterZone = new(new Location(45.2480, 19.8530), new SearchRadius(1), new SearchFilters([], [], new PriceRange(null, null)), 2);
    public static readonly LocationSearch SearchNearNorthEastCornerOfNoviSadCenterZone = new(new Location(45.25224, 19.85955), new SearchRadius(5), new SearchFilters([TourDifficulty.Easy], ["pogled"], new PriceRange(null, null)), 1);
    public static readonly LocationSearch FirstSearchInBelgradeCenterZone = new(new Location(44.8170, 20.4570), new SearchRadius(1), new SearchFilters([TourDifficulty.Moderate], ["reka"], new PriceRange(null, null)), 0);
    public static readonly LocationSearch SecondSearchInBelgradeCenterZone = new(new Location(44.8170, 20.4570), new SearchRadius(1), new SearchFilters([TourDifficulty.Moderate], ["reka"], new PriceRange(null, null)), 1);
    public static readonly LocationSearch ThirdSearchInBelgradeCenterZone = new(new Location(44.8170, 20.4570), new SearchRadius(1), new SearchFilters([TourDifficulty.Moderate], ["reka"], new PriceRange(null, null)), 2);
    public static readonly LocationSearch FourthSearchInBelgradeCenterZone = new(new Location(44.8170, 20.4570), new SearchRadius(1), new SearchFilters([TourDifficulty.Moderate], ["reka"], new PriceRange(null, null)), 0);
    public static readonly LocationSearch FifthSearchInBelgradeCenterZone = new(new Location(44.8170, 20.4570), new SearchRadius(1), new SearchFilters([TourDifficulty.Moderate], ["reka"], new PriceRange(null, null)), 1);
    public static readonly LocationSearch SixthSearchInBelgradeCenterZone = new(new Location(44.8170, 20.4570), new SearchRadius(1), new SearchFilters([TourDifficulty.Moderate], ["reka"], new PriceRange(null, null)), 2);
    public static readonly LocationSearch SeventhSearchInBelgradeCenterZone = new(new Location(44.8170, 20.4570), new SearchRadius(1), new SearchFilters([TourDifficulty.Moderate], ["reka"], new PriceRange(null, null)), 0);
    public static readonly LocationSearch EighthSearchInBelgradeCenterZone = new(new Location(44.8170, 20.4570), new SearchRadius(1), new SearchFilters([TourDifficulty.Moderate], ["reka"], new PriceRange(null, null)), 1);
    public static readonly LocationSearch NinthSearchInBelgradeCenterZone = new(new Location(44.8170, 20.4570), new SearchRadius(1), new SearchFilters([TourDifficulty.Moderate], ["reka"], new PriceRange(null, null)), 2);
    public static readonly LocationSearch TenthSearchInBelgradeCenterZone = new(new Location(44.8170, 20.4570), new SearchRadius(1), new SearchFilters([TourDifficulty.Moderate], ["reka"], new PriceRange(null, null)), 0);
    public static readonly LocationSearch SearchNearNorthernEdgeOfKamenicaArea = new(new Location(45.23899, 19.9000), new SearchRadius(1), new SearchFilters([TourDifficulty.Hard], ["priroda"], new PriceRange(null, null)), 4);

    public static LocationSearch[] All =>
    [
        FirstSearchInNoviSadCenterZone,
        SecondSearchInNoviSadCenterZone,
        ThirdSearchInNoviSadCenterZone,
        FourthSearchInNoviSadCenterZone,
        FifthSearchInNoviSadCenterZone,
        SixthSearchInNoviSadCenterZone,
        SeventhSearchInNoviSadCenterZone,
        EighthSearchInNoviSadCenterZone,
        NinthSearchInNoviSadCenterZone,
        SearchNearNorthEastCornerOfNoviSadCenterZone,
        FirstSearchInBelgradeCenterZone,
        SecondSearchInBelgradeCenterZone,
        ThirdSearchInBelgradeCenterZone,
        FourthSearchInBelgradeCenterZone,
        FifthSearchInBelgradeCenterZone,
        SixthSearchInBelgradeCenterZone,
        SeventhSearchInBelgradeCenterZone,
        EighthSearchInBelgradeCenterZone,
        NinthSearchInBelgradeCenterZone,
        TenthSearchInBelgradeCenterZone,
        SearchNearNorthernEdgeOfKamenicaArea
    ];
}
