using Games.Domain.Challenges;
using Games.Domain.GroupHunts;

namespace Games.Tests.Integration.Seeds;

internal static class GroupHuntSeed
{
    public static readonly GroupHunt DraftWithoutStationsOldTown;
    public static readonly GroupHunt CompleteDraftFortress;
    public static readonly GroupHunt DraftWithTwoStationsRiverside;
    public static readonly GroupHunt PublishedCityCenter;
    public static readonly GroupHunt RetiredParks;

    static GroupHuntSeed()
    {
        DraftWithoutStationsOldTown = new("Tajne starog grada", "Potraga kroz uske ulice starog grada.",
            "Kod česme na uglu", 2, 4, 60);
        DraftWithoutStationsOldTown.PlaceAt(new Location(45.2551, 19.8452));

        CompleteDraftFortress = new("Tvrđava u troje", "Potraga po bedemima tvrđave.",
            "Ispred sahat kule", 2, 3, 90);
        CompleteDraftFortress.PlaceAt(new Location(45.2517, 19.8619));
        CompleteDraftFortress.AddStation(new StationContent(new Location(45.2522, 19.8628), 20,
            "/api/shared/images/tvrdjava-stanica-1.jpg",
            [new Clue("Kapija sa grbom.", null), new Clue("Prati zidine ka reci.", null), new Clue(null, "/api/shared/images/tvrdjava-trag-1.jpg")],
            new Clue("Kod velikog topa.", null)));
        CompleteDraftFortress.AddStation(new StationContent(new Location(45.2509, 19.8641), 25,
            "/api/shared/images/tvrdjava-stanica-2.jpg",
            [new Clue("Ispod luka.", null), new Clue("Čuje se reka.", null), new Clue("Kamen sa brojem.", null)],
            new Clue("Stepenice nadole.", null)));
        CompleteDraftFortress.AddStation(new StationContent(new Location(45.2530, 19.8601), 15,
            "/api/shared/images/tvrdjava-stanica-3.jpg",
            [new Clue("Najviša tačka.", null), new Clue("Pogled na most.", null), new Clue("Pored klupe.", null)],
            new Clue("Kod jarbola.", null)));

        DraftWithTwoStationsRiverside = new("Kej u paru", "Potraga duž keja.", "Kod spomenika na keju", 2, 2, 40);
        DraftWithTwoStationsRiverside.PlaceAt(new Location(45.2551, 19.8547));
        DraftWithTwoStationsRiverside.AddStation(new StationContent(new Location(45.2548, 19.8552), 20,
            "/api/shared/images/kej-stanica-1.jpg",
            [new Clue("Pored čamaca.", null), new Clue("Ispod vrbe.", null)],
            new Clue("Kod sidra.", null)));
        DraftWithTwoStationsRiverside.AddStation(new StationContent(new Location(45.2556, 19.8560), 20,
            "/api/shared/images/kej-stanica-2.jpg",
            [new Clue("Plava klupa.", null), new Clue("Fenjer.", null)],
            new Clue("Kod mosta.", null)));

        PublishedCityCenter = new("Centar u grupi", "Potraga po trgovima centra.", "Ispred katedrale", 2, 2, 100);
        PublishedCityCenter.PlaceAt(new Location(45.2553, 19.8449));
        PublishedCityCenter.AddStation(new StationContent(new Location(45.2561, 19.8432), 30,
            "/api/shared/images/centar-stanica-1.jpg",
            [new Clue("Zlatni sat.", null), new Clue("Iznad izloga.", null)],
            new Clue("Kod apoteke.", null)));
        PublishedCityCenter.AddStation(new StationContent(new Location(45.2572, 19.8441), 30,
            "/api/shared/images/centar-stanica-2.jpg",
            [new Clue("Arkade.", null), new Clue("Stari natpis.", null)],
            new Clue("Kod pekare.", null)));
        PublishedCityCenter.AddStation(new StationContent(new Location(45.2576, 19.8436), 30,
            "/api/shared/images/centar-stanica-3.jpg",
            [new Clue("Zeleni prozor.", null), new Clue("Golubovi.", null)],
            new Clue("Kod fontane.", null)));
        PublishedCityCenter.Publish();

        RetiredParks = new("Parkovi u grupi", "Potraga kroz gradske parkove.", "Na ulazu u park", 2, 2, 70);
        RetiredParks.PlaceAt(new Location(45.2541, 19.8509));
        RetiredParks.AddStation(new StationContent(new Location(45.2543, 19.8505), 20,
            "/api/shared/images/park-stanica-1.jpg",
            [new Clue("Kod jezerceta.", null), new Clue("Patke.", null)],
            new Clue("Kod mosta.", null)));
        RetiredParks.AddStation(new StationContent(new Location(45.2538, 19.8514), 20,
            "/api/shared/images/park-stanica-2.jpg",
            [new Clue("Stari hrast.", null), new Clue("Klupa sa pločicom.", null)],
            new Clue("Kod skulpture.", null)));
        RetiredParks.AddStation(new StationContent(new Location(45.2535, 19.8520), 20,
            "/api/shared/images/park-stanica-3.jpg",
            [new Clue("Ruže.", null), new Clue("Česma.", null)],
            new Clue("Kod kapije.", null)));
        RetiredParks.Publish();
        RetiredParks.Retire();
    }

    public static GroupHunt[] All => [DraftWithoutStationsOldTown, CompleteDraftFortress, DraftWithTwoStationsRiverside, PublishedCityCenter, RetiredParks];
}
