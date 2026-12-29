using Exploration.Domain.Tours;
using Shared.Tests;

namespace Social.Tests.Integration.Seeds;

/// <summary>
/// Exploration's tours that the experience tests write about. Social reads them only through
/// Exploration's contract; the tests seed them the way Exploration.Tests seeds Payment's data.
/// </summary>
internal static class TourSeed
{
    public static readonly Tour PublishedMonasteries;
    public static readonly Tour PublishedVineyards;
    public static readonly Tour PublishedSalashes;
    public static readonly Tour PublishedPalic;
    public static readonly Tour PublishedForestTrail;
    public static readonly Tour ArchivedFortressWalk;
    public static readonly Tour PublishedRumaNearTheEdgeOfTheNoviSadArea;
    public static readonly Tour PublishedOldCrafts;
    public static readonly Tour PublishedStreetArt;
    public static readonly Tour PublishedRiverIslands;
    public static readonly Tour PublishedNightSky;
    public static readonly Tour ArchivedOldRailway;

    static TourSeed()
    {
        PublishedMonasteries = new(WellKnownUsers.SecondExplorer, "Fruškogorski manastiri", "Tura obilazi tri fruškogorska manastira: Krušedol, Grgeteg i Novo Hopovo, sa pauzom za ručak u podnožju nacionalnog parka.", TourDifficulty.Hard, ["istorija"], new RecommendedGroupSize(2, 6));
        PublishedMonasteries.AddTransportTime(TransportMode.Car, 45);
        PublishedMonasteries.AddKeyPoint("Krušedol", "Manastir iz šesnaestog veka.", "/api/shared/images/krusedol.jpg", null, new Location(45.1190, 19.9420), true, new TourLength(0));
        PublishedMonasteries.AddKeyPoint("Grgeteg", "Manastir na južnim obroncima Fruške gore.", "/api/shared/images/grgeteg.jpg", null, new Location(45.1390, 19.8780), false, new TourLength(8.7));
        PublishedMonasteries.Publish(new TourPrice(false, 400));

        PublishedVineyards = new(WellKnownUsers.SecondExplorer, "Vinogradi Sremskih Karlovaca", "Tura vodi kroz vinograde na obroncima Fruške gore, uz obilazak dva porodična podruma i degustaciju bermeta u Sremskim Karlovcima.", TourDifficulty.Moderate, ["vino", "priroda"], new RecommendedGroupSize(2, 6));
        PublishedVineyards.AddTransportTime(TransportMode.Bicycle, 60);
        PublishedVineyards.AddKeyPoint("Trg Branka Radičevića", "Početak ture u centru Sremskih Karlovaca.", "/api/shared/images/karlovci-trg.jpg", null, new Location(45.2030, 19.9330), true, new TourLength(0));
        PublishedVineyards.AddKeyPoint("Porodični podrum", "Degustacija bermeta u porodičnom podrumu.", "/api/shared/images/podrum.jpg", null, new Location(45.1980, 19.9280), false, new TourLength(1.5));
        PublishedVineyards.Publish(new TourPrice(false, 300));

        PublishedSalashes = new(WellKnownUsers.SecondExplorer, "Bački salaši", "Tura obilazi tri salaša u okolini Novog Sada, uz razgledanje starih zanata, vožnju fijakerom i ručak od domaćih namirnica na poslednjem salašu.", TourDifficulty.Easy, ["selo", "hrana"], new RecommendedGroupSize(2, 6));
        PublishedSalashes.AddTransportTime(TransportMode.Car, 40);
        PublishedSalashes.AddKeyPoint("Prvi salaš", "Razgledanje starih zanata.", "/api/shared/images/prvi-salas.jpg", null, new Location(45.2950, 19.7800), true, new TourLength(0));
        PublishedSalashes.AddKeyPoint("Poslednji salaš", "Ručak od domaćih namirnica.", "/api/shared/images/poslednji-salas.jpg", null, new Location(45.3100, 19.7500), false, new TourLength(5.6));
        PublishedSalashes.Publish(new TourPrice(false, 150));

        PublishedPalic = new(WellKnownUsers.SecondExplorer, "Palićko jezero", "Tura obilazi obalu Palićkog jezera, od Velike terase i Ženskog štranda do Vile Lujze, uz priču o banjskom letovalištu s početka dvadesetog veka.", TourDifficulty.Easy, ["priroda", "istorija"], new RecommendedGroupSize(1, 10));
        PublishedPalic.AddTransportTime(TransportMode.Walking, 80);
        PublishedPalic.AddKeyPoint("Velika terasa", "Polazna tačka ture, na obali jezera.", "/api/shared/images/velika-terasa.jpg", null, new Location(46.0990, 19.7600), false, new TourLength(0));
        PublishedPalic.AddKeyPoint("Vila Lujza", "Kraj ture, kod Vile Lujze.", "/api/shared/images/vila-lujza.jpg", null, new Location(46.1010, 19.7680), false, new TourLength(1.8));
        PublishedPalic.Publish(new TourPrice(false, 300));

        PublishedForestTrail = new(WellKnownUsers.SecondExplorer, "Staza kroz Stražilovo", "Staza vodi od izletišta Stražilovo kroz listopadnu šumu Fruške gore do Brankovog groba, uz izvor sa pitkom vodom i predah na šumskoj čistini.", TourDifficulty.Moderate, ["priroda"], new RecommendedGroupSize(2, 8));
        PublishedForestTrail.AddTransportTime(TransportMode.Walking, 70);
        PublishedForestTrail.AddKeyPoint("Izletište Stražilovo", "Polazna tačka staze, kod planinarskog doma.", "/api/shared/images/strazilovo.jpg", null, new Location(45.1660, 19.9030), true, new TourLength(0));
        PublishedForestTrail.AddKeyPoint("Brankov grob", "Kraj staze, na vrhu brda.", "/api/shared/images/brankov-grob.jpg", null, new Location(45.1600, 19.9100), false, new TourLength(1.9));
        PublishedForestTrail.Publish(new TourPrice(false, 250));

        ArchivedFortressWalk = new(WellKnownUsers.SecondExplorer, "Šetnja Petrovaradinskom tvrđavom", "Tura vodi kroz Donju tvrđavu do sata na Gornjoj tvrđavi, uz priču o podzemnim hodnicima i pogled na Dunav i Novi Sad.", TourDifficulty.Easy, ["istorija"], new RecommendedGroupSize(1, 8));
        ArchivedFortressWalk.AddTransportTime(TransportMode.Walking, 50);
        ArchivedFortressWalk.AddKeyPoint("Donja tvrđava", "Polazna tačka ture, u podgrađu.", "/api/shared/images/donja-tvrdjava.jpg", null, new Location(45.2540, 19.8640), true, new TourLength(0));
        ArchivedFortressWalk.AddKeyPoint("Sahat kula", "Kraj ture, kod sata na Gornjoj tvrđavi.", "/api/shared/images/sahat-kula.jpg", null, new Location(45.2523, 19.8617), true, new TourLength(0.9));
        ArchivedFortressWalk.Publish(new TourPrice(false, 100));
        ArchivedFortressWalk.Archive();

        // Starts about 27 km from Novi Sad, but about 30.5 km from the rounded point the search uses.
        PublishedRumaNearTheEdgeOfTheNoviSadArea = new(WellKnownUsers.SecondExplorer, "Šetnja kroz Rumu", "Tura vodi kroz centar Rume, od gradskog trga do parka, uz priču o nastanku grada i njegovim zanatlijama.", TourDifficulty.Easy, ["grad"], new RecommendedGroupSize(1, 8));
        PublishedRumaNearTheEdgeOfTheNoviSadArea.AddTransportTime(TransportMode.Walking, 40);
        PublishedRumaNearTheEdgeOfTheNoviSadArea.AddKeyPoint("Gradski trg", "Polazna tačka ture, u centru.", "/api/shared/images/ruma-trg.jpg", null, new Location(45.0280, 19.8500), false, new TourLength(0));
        PublishedRumaNearTheEdgeOfTheNoviSadArea.AddKeyPoint("Gradski park", "Kraj ture, u parku.", "/api/shared/images/ruma-park.jpg", null, new Location(45.0250, 19.8450), true, new TourLength(0.6));
        PublishedRumaNearTheEdgeOfTheNoviSadArea.Publish(new TourPrice(false, 100));

        PublishedOldCrafts = new(FollowSeed.DemoExplorer, "Stari zanati Novog Sada", "Tura obilazi preostale zanatske radionice u centru Novog Sada, od opančara do sajdžije, uz razgovor sa majstorima i kratku priču o esnafima.", TourDifficulty.Easy, ["zanati"], new RecommendedGroupSize(1, 8));
        PublishedOldCrafts.AddTransportTime(TransportMode.Walking, 60);
        PublishedOldCrafts.AddKeyPoint("Opančarska radnja", "Početak ture, kod poslednjeg opančara.", "/api/shared/images/opancar.jpg", null, new Location(45.2550, 19.8450), true, new TourLength(0));
        PublishedOldCrafts.AddKeyPoint("Sajdžija", "Kraj ture, u sajdžijskoj radnji.", "/api/shared/images/sajdzija.jpg", null, new Location(45.2650, 19.8550), false, new TourLength(1.4));
        PublishedOldCrafts.Publish(new TourPrice(false, 200));

        PublishedStreetArt = new(FollowSeed.DemoExplorer, "Murali Novog Sada", "Tura vodi pored najpoznatijih murala u gradu, uz priču o umetnicima koji su ih naslikali i o zgradama koje su dobile novi izgled.", TourDifficulty.Easy, ["umetnost"], new RecommendedGroupSize(1, 8));
        PublishedStreetArt.AddTransportTime(TransportMode.Walking, 60);
        PublishedStreetArt.AddKeyPoint("Prvi mural", "Početak ture, kod prvog murala.", "/api/shared/images/prvi-mural.jpg", null, new Location(45.2500, 19.8300), true, new TourLength(0));
        PublishedStreetArt.AddKeyPoint("Poslednji mural", "Kraj ture, kod poslednjeg murala.", "/api/shared/images/poslednji-mural.jpg", null, new Location(45.2600, 19.8400), false, new TourLength(1.4));
        PublishedStreetArt.Publish(new TourPrice(false, 200));

        PublishedRiverIslands = new(FollowSeed.SecondDemoExplorer, "Dunavske ade", "Tura prati obalu Dunava i obilazi rečne ade kod Novog Sada, uz posmatranje ptica i priču o ribarima koji su na njima živeli.", TourDifficulty.Easy, ["reka"], new RecommendedGroupSize(1, 8));
        PublishedRiverIslands.AddTransportTime(TransportMode.Walking, 60);
        PublishedRiverIslands.AddKeyPoint("Ribarsko ostrvo", "Početak ture, na obali.", "/api/shared/images/ribarsko-ostrvo.jpg", null, new Location(45.2300, 19.8400), true, new TourLength(0));
        PublishedRiverIslands.AddKeyPoint("Vidikovac", "Kraj ture, sa pogledom na ade.", "/api/shared/images/vidikovac-ade.jpg", null, new Location(45.2400, 19.8500), false, new TourLength(1.4));
        PublishedRiverIslands.Publish(new TourPrice(false, 200));

        PublishedNightSky = new(FollowSeed.ThirdExplorer, "Noćno nebo iznad Fruške gore", "Tura vodi do dve čistine daleko od gradskih svetala, sa kojih se golim okom vide sazvežđa, uz uvod u posmatranje noćnog neba.", TourDifficulty.Easy, ["astronomija"], new RecommendedGroupSize(1, 8));
        PublishedNightSky.AddTransportTime(TransportMode.Walking, 60);
        PublishedNightSky.AddKeyPoint("Prva čistina", "Početak ture, na ivici šume.", "/api/shared/images/prva-cistina.jpg", null, new Location(45.1500, 19.8500), true, new TourLength(0));
        PublishedNightSky.AddKeyPoint("Druga čistina", "Kraj ture, na najtamnijem mestu.", "/api/shared/images/druga-cistina.jpg", null, new Location(45.1600, 19.8600), false, new TourLength(1.4));
        PublishedNightSky.Publish(new TourPrice(false, 200));

        ArchivedOldRailway = new(WellKnownUsers.SecondExplorer, "Stara pruga kod Novog Sada", "Tura prati trasu nekadašnje pruge kod Novog Sada, od stare stanice do ostataka mosta, uz priču o železničarima koji su na njoj radili.", TourDifficulty.Easy, ["istorija"], new RecommendedGroupSize(1, 8));
        ArchivedOldRailway.AddTransportTime(TransportMode.Walking, 60);
        ArchivedOldRailway.AddKeyPoint("Stara stanica", "Početak ture, kod stare stanice.", "/api/shared/images/stara-stanica.jpg", null, new Location(45.2700, 19.8200), true, new TourLength(0));
        ArchivedOldRailway.AddKeyPoint("Ostaci mosta", "Kraj ture, kod ostataka mosta.", "/api/shared/images/ostaci-mosta.jpg", null, new Location(45.2800, 19.8300), false, new TourLength(1.4));
        ArchivedOldRailway.Publish(new TourPrice(false, 200));
        ArchivedOldRailway.Archive();
    }

    public static Tour[] All => [PublishedMonasteries, PublishedVineyards, PublishedSalashes, PublishedPalic, PublishedForestTrail,
        ArchivedFortressWalk, PublishedRumaNearTheEdgeOfTheNoviSadArea,
        PublishedOldCrafts, PublishedStreetArt, PublishedRiverIslands, PublishedNightSky, ArchivedOldRailway];
}
