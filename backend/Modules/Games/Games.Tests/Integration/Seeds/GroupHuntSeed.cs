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
    public static readonly GroupHunt PublishedBridgeForUpToThree;
    public static readonly GroupHunt PublishedDanubeParkWithoutWaitingRoom;
    public static readonly GroupHunt RetiredRiverIslandForUpToThree;
    public static readonly GroupHunt PublishedFortressGateForUpToFour;
    // Played only by the run whose team offer is open, see GroupHuntRunSeed.
    public static readonly GroupHunt PublishedLakeForUpToThree;
    // Played only by the run whose team formed, see GroupHuntRunSeed.
    public static readonly GroupHunt PublishedVineyardForUpToThree;
    // Larger than a team of two, so such a team cannot be invited to it; played only by the run of the
    // explorer who plays a hunt, see GroupHuntRunSeed.
    public static readonly GroupHunt PublishedTowerForThreeToFour;
    // Played only by the run whose team formed while its third member has not accepted yet.
    public static readonly GroupHunt PublishedOrchardForUpToThree;
    // Published, retired, archived and deleted while a team played it, so it is not in All: the run of
    // that team points to a hunt that no longer exists, see GroupHuntRunSeed.
    public static readonly GroupHunt DeletedHarborForUpToThree;
    // Played only by the run whose offer to stay a team one member accepted, see TeamOfferSeed.
    public static readonly GroupHunt PublishedMillForUpToThree;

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

        PublishedBridgeForUpToThree = new("Most u grupi", "Potraga oko mosta.", "Na početku mosta", 2, 3, 80);
        PublishedBridgeForUpToThree.PlaceAt(new Location(45.2496, 19.8662));
        PublishedBridgeForUpToThree.AddStation(new StationContent(new Location(45.2493, 19.8670), 20,
            "/api/shared/images/most-stanica-1.jpg",
            [new Clue("Prvi stub.", null), new Clue("Pogled na tvrđavu.", null), new Clue("Ograda.", null)],
            new Clue("Kod table.", null)));
        PublishedBridgeForUpToThree.AddStation(new StationContent(new Location(45.2489, 19.8679), 20,
            "/api/shared/images/most-stanica-2.jpg",
            [new Clue("Sredina mosta.", null), new Clue("Brodovi.", null), new Clue("Fenjer.", null)],
            new Clue("Kod klupe.", null)));
        PublishedBridgeForUpToThree.AddStation(new StationContent(new Location(45.2485, 19.8688), 20,
            "/api/shared/images/most-stanica-3.jpg",
            [new Clue("Kraj mosta.", null), new Clue("Stepenice.", null), new Clue("Kej.", null)],
            new Clue("Kod kioska.", null)));
        PublishedBridgeForUpToThree.Publish();

        PublishedDanubeParkWithoutWaitingRoom = new("Dunavski park u paru", "Potraga kroz Dunavski park.",
            "Kod fontane u parku", 2, 2, 60);
        PublishedDanubeParkWithoutWaitingRoom.PlaceAt(new Location(45.2550, 19.8510));
        PublishedDanubeParkWithoutWaitingRoom.AddStation(new StationContent(new Location(45.2553, 19.8516), 20,
            "/api/shared/images/dunavski-stanica-1.jpg",
            [new Clue("Ostrvo.", null), new Clue("Labudovi.", null)],
            new Clue("Kod mosta.", null)));
        PublishedDanubeParkWithoutWaitingRoom.AddStation(new StationContent(new Location(45.2547, 19.8521), 20,
            "/api/shared/images/dunavski-stanica-2.jpg",
            [new Clue("Bista.", null), new Clue("Klupa.", null)],
            new Clue("Kod staze.", null)));
        PublishedDanubeParkWithoutWaitingRoom.AddStation(new StationContent(new Location(45.2544, 19.8505), 20,
            "/api/shared/images/dunavski-stanica-3.jpg",
            [new Clue("Platan.", null), new Clue("Česma.", null)],
            new Clue("Kod ulaza.", null)));
        PublishedDanubeParkWithoutWaitingRoom.Publish();

        RetiredRiverIslandForUpToThree = new("Ada u grupi", "Potraga po adi.", "Kod pristaništa na adi", 2, 3, 70);
        RetiredRiverIslandForUpToThree.PlaceAt(new Location(45.2390, 19.8770));
        RetiredRiverIslandForUpToThree.AddStation(new StationContent(new Location(45.2393, 19.8776), 20,
            "/api/shared/images/ada-stanica-1.jpg",
            [new Clue("Čamci.", null), new Clue("Vrbe.", null), new Clue("Mreže.", null)],
            new Clue("Kod sidra.", null)));
        RetiredRiverIslandForUpToThree.AddStation(new StationContent(new Location(45.2387, 19.8782), 20,
            "/api/shared/images/ada-stanica-2.jpg",
            [new Clue("Pesak.", null), new Clue("Plaža.", null), new Clue("Tuš.", null)],
            new Clue("Kod spasioca.", null)));
        RetiredRiverIslandForUpToThree.AddStation(new StationContent(new Location(45.2384, 19.8765), 20,
            "/api/shared/images/ada-stanica-3.jpg",
            [new Clue("Most.", null), new Clue("Brana.", null), new Clue("Kej.", null)],
            new Clue("Kod table.", null)));
        RetiredRiverIslandForUpToThree.Publish();
        RetiredRiverIslandForUpToThree.Retire();

        PublishedFortressGateForUpToFour = new("Kapija u grupi", "Potraga kroz kapije tvrđave.",
            "Ispred Beogradske kapije", 2, 4, 90);
        PublishedFortressGateForUpToFour.PlaceAt(new Location(45.2524, 19.8618));
        PublishedFortressGateForUpToFour.AddStation(new StationContent(new Location(45.2527, 19.8625), 20,
            "/api/shared/images/kapija-stanica-1.jpg",
            [new Clue("Lav.", null), new Clue("Grb.", null), new Clue("Svod.", null), new Clue("Rešetka.", null)],
            new Clue("Kod svoda.", null)));
        PublishedFortressGateForUpToFour.AddStation(new StationContent(new Location(45.2530, 19.8632), 20,
            "/api/shared/images/kapija-stanica-2.jpg",
            [new Clue("Bunar.", null), new Clue("Top.", null), new Clue("Bedem.", null), new Clue("Puškarnica.", null)],
            new Clue("Kod zida.", null)));
        PublishedFortressGateForUpToFour.AddStation(new StationContent(new Location(45.2533, 19.8640), 20,
            "/api/shared/images/kapija-stanica-3.jpg",
            [new Clue("Sat.", null), new Clue("Stepenik.", null), new Clue("Kazaljka.", null), new Clue("Zvono.", null)],
            new Clue("Kod tornja.", null)));
        PublishedFortressGateForUpToFour.Publish();

        PublishedLakeForUpToThree = new("Jezero u grupi", "Potraga oko jezera.", "Kod pristana na jezeru", 2, 3, 50);
        PublishedLakeForUpToThree.PlaceAt(new Location(45.2600, 19.8300));
        PublishedLakeForUpToThree.AddStation(new StationContent(new Location(45.2603, 19.8306), 20,
            "/api/shared/images/jezero-stanica-1.jpg",
            [new Clue("Trska.", null), new Clue("Čamac.", null), new Clue("Pecaroš.", null)],
            new Clue("Kod pristana.", null)));
        PublishedLakeForUpToThree.AddStation(new StationContent(new Location(45.2607, 19.8312), 20,
            "/api/shared/images/jezero-stanica-2.jpg",
            [new Clue("Vrba.", null), new Clue("Klupa.", null), new Clue("Patke.", null)],
            new Clue("Kod staze.", null)));
        PublishedLakeForUpToThree.AddStation(new StationContent(new Location(45.2611, 19.8318), 20,
            "/api/shared/images/jezero-stanica-3.jpg",
            [new Clue("Kula.", null), new Clue("Ograda.", null), new Clue("Tabla.", null)],
            new Clue("Kod osmatračnice.", null)));
        PublishedLakeForUpToThree.Publish();

        PublishedVineyardForUpToThree = new("Vinogradi u grupi", "Potraga kroz vinograde.", "Kod podruma", 2, 3, 50);
        PublishedVineyardForUpToThree.PlaceAt(new Location(45.1600, 19.9300));
        PublishedVineyardForUpToThree.AddStation(new StationContent(new Location(45.1603, 19.9306), 20,
            "/api/shared/images/vinograd-stanica-1.jpg",
            [new Clue("Bure.", null), new Clue("Loza.", null), new Clue("Presa.", null)],
            new Clue("Kod podruma.", null)));
        PublishedVineyardForUpToThree.AddStation(new StationContent(new Location(45.1607, 19.9312), 20,
            "/api/shared/images/vinograd-stanica-2.jpg",
            [new Clue("Kapela.", null), new Clue("Krst.", null), new Clue("Stazica.", null)],
            new Clue("Kod kapele.", null)));
        PublishedVineyardForUpToThree.AddStation(new StationContent(new Location(45.1611, 19.9318), 20,
            "/api/shared/images/vinograd-stanica-3.jpg",
            [new Clue("Vidikovac.", null), new Clue("Klupa.", null), new Clue("Orah.", null)],
            new Clue("Kod vidikovca.", null)));
        PublishedVineyardForUpToThree.Publish();

        PublishedTowerForThreeToFour = new("Kula u grupi", "Potraga oko kule.", "Pod kulom", 3, 4, 90);
        PublishedTowerForThreeToFour.PlaceAt(new Location(45.1700, 19.9400));
        PublishedTowerForThreeToFour.AddStation(new StationContent(new Location(45.1703, 19.9406), 20,
            "/api/shared/images/kula-stanica-1.jpg",
            [new Clue("Zid.", null), new Clue("Kapija.", null), new Clue("Toranj.", null), new Clue("Prozor.", null)],
            new Clue("Kod zida.", null)));
        PublishedTowerForThreeToFour.AddStation(new StationContent(new Location(45.1707, 19.9412), 20,
            "/api/shared/images/kula-stanica-2.jpg",
            [new Clue("Bunar.", null), new Clue("Kamen.", null), new Clue("Lanac.", null), new Clue("Vedro.", null)],
            new Clue("Kod bunara.", null)));
        PublishedTowerForThreeToFour.AddStation(new StationContent(new Location(45.1711, 19.9418), 20,
            "/api/shared/images/kula-stanica-3.jpg",
            [new Clue("Most.", null), new Clue("Jarak.", null), new Clue("Voda.", null), new Clue("Ograda.", null)],
            new Clue("Kod mosta.", null)));
        PublishedTowerForThreeToFour.Publish();

        PublishedOrchardForUpToThree = new("Voćnjak u grupi", "Potraga kroz voćnjak.", "Kod kapije voćnjaka", 2, 3, 60);
        PublishedOrchardForUpToThree.PlaceAt(new Location(45.1800, 19.9500));
        PublishedOrchardForUpToThree.AddStation(new StationContent(new Location(45.1803, 19.9506), 20,
            "/api/shared/images/vocnjak-stanica-1.jpg",
            [new Clue("Jabuka.", null), new Clue("Kruška.", null), new Clue("Šljiva.", null)],
            new Clue("Kod jabuke.", null)));
        PublishedOrchardForUpToThree.AddStation(new StationContent(new Location(45.1807, 19.9512), 20,
            "/api/shared/images/vocnjak-stanica-2.jpg",
            [new Clue("Košnica.", null), new Clue("Pčela.", null), new Clue("Med.", null)],
            new Clue("Kod košnice.", null)));
        PublishedOrchardForUpToThree.AddStation(new StationContent(new Location(45.1811, 19.9518), 20,
            "/api/shared/images/vocnjak-stanica-3.jpg",
            [new Clue("Ljuljaška.", null), new Clue("Hlad.", null), new Clue("Klupa.", null)],
            new Clue("Kod ljuljaške.", null)));
        PublishedOrchardForUpToThree.Publish();

        DeletedHarborForUpToThree = new("Luka u grupi", "Potraga kroz staru luku.", "Kod svetionika", 2, 3, 60);
        DeletedHarborForUpToThree.PlaceAt(new Location(45.1600, 19.9700));
        DeletedHarborForUpToThree.AddStation(new StationContent(new Location(45.1603, 19.9706), 20,
            "/api/shared/images/luka-stanica-1.jpg",
            [new Clue("Sidro.", null), new Clue("Konop.", null), new Clue("Bova.", null)],
            new Clue("Kod sidra.", null)));
        DeletedHarborForUpToThree.AddStation(new StationContent(new Location(45.1607, 19.9712), 20,
            "/api/shared/images/luka-stanica-2.jpg",
            [new Clue("Galeb.", null), new Clue("Mreža.", null), new Clue("Čamac.", null)],
            new Clue("Kod čamca.", null)));
        DeletedHarborForUpToThree.AddStation(new StationContent(new Location(45.1611, 19.9718), 20,
            "/api/shared/images/luka-stanica-3.jpg",
            [new Clue("Kran.", null), new Clue("Sanduk.", null), new Clue("Lanac.", null)],
            new Clue("Kod krana.", null)));
        DeletedHarborForUpToThree.Publish();
        DeletedHarborForUpToThree.Retire();
        DeletedHarborForUpToThree.Archive();
        DeletedHarborForUpToThree.Delete();

        PublishedMillForUpToThree = new("Vodenica u grupi", "Potraga oko stare vodenice.", "Kod mosta", 2, 3, 60);
        PublishedMillForUpToThree.PlaceAt(new Location(45.1400, 19.9900));
        PublishedMillForUpToThree.AddStation(new StationContent(new Location(45.1403, 19.9906), 20,
            "/api/shared/images/vodenica-stanica-1.jpg",
            [new Clue("Točak.", null), new Clue("Brana.", null), new Clue("Žrvanj.", null)],
            new Clue("Kod točka.", null)));
        PublishedMillForUpToThree.AddStation(new StationContent(new Location(45.1407, 19.9912), 20,
            "/api/shared/images/vodenica-stanica-2.jpg",
            [new Clue("Vrba.", null), new Clue("Patka.", null), new Clue("Trska.", null)],
            new Clue("Kod vrbe.", null)));
        PublishedMillForUpToThree.AddStation(new StationContent(new Location(45.1411, 19.9918), 20,
            "/api/shared/images/vodenica-stanica-3.jpg",
            [new Clue("Ambar.", null), new Clue("Džak.", null), new Clue("Brašno.", null)],
            new Clue("Kod ambara.", null)));
        PublishedMillForUpToThree.Publish();
    }

    public static GroupHunt[] All => [DraftWithoutStationsOldTown, CompleteDraftFortress, DraftWithTwoStationsRiverside, PublishedCityCenter, RetiredParks, PublishedBridgeForUpToThree, PublishedDanubeParkWithoutWaitingRoom, RetiredRiverIslandForUpToThree, PublishedFortressGateForUpToFour, PublishedLakeForUpToThree, PublishedVineyardForUpToThree, PublishedTowerForThreeToFour,
        PublishedOrchardForUpToThree, PublishedMillForUpToThree];
}
