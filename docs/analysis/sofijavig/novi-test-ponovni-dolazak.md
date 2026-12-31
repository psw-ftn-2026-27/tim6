# Primer testa: ponovni dolazak člana ostavlja samo noviji dolazak

Test je napisan tokom mutacione analize modula Games (vidi `mutaciona-analiza-games.md`) da ubije
mutanta 1: obrisan `_arrivals.RemoveAll(...)` u `GroupHuntRun.CheckIn`. Čuva se ovde kao primer, u
Markdown fajlu, da se ne prevodi; nije dodat u `Games.Tests`.

Mesto u projektu bi bilo `backend/Modules/Games/Games.Tests/Unit/GroupHuntRuns/GroupHuntRunTests.cs`,
odmah posle testa `Newer_arrival_of_a_member_replaces_the_earlier_one_and_still_finds_the_station_with_another_member`.

```cs
// Both arrivals are within five minutes, so a kept earlier one would still be shown as waiting.
[Fact]
public void Member_who_arrives_again_waits_only_with_the_newer_arrival()
{
    var hunt = CreatePublishedHunt();
    var run = CreateRun(hunt);
    run.CheckIn(new CheckInRequest(First, PointNear(1, 0), FormedAt.AddMinutes(10)), hunt, new Random(7));

    run.CheckIn(new CheckInRequest(First, PointNear(1, 0), FormedAt.AddMinutes(14)), hunt, new Random(7));

    run.WaitingArrivals(FormedAt.AddMinutes(14)).Should().Equal(new Arrival(First, FormedAt.AddMinutes(14)));
}
```

## Rezultati (klasa `GroupHuntRunTests`, `origin/development` na `20bb2db9`)

Ispravan kod:

```
Passed!  - Failed: 0, Passed: 17, Skipped: 0, Total: 17
```

Sa obrisanim `_arrivals.RemoveAll(arrival => arrival.TouristId == touristId);`:

```
Failed Games.Tests.Unit.GroupHuntRuns.GroupHuntRunTests.Member_who_arrives_again_waits_only_with_the_newer_arrival
  Expected run.WaitingArrivals(FormedAt.AddMinutes(14)) to be equal to ...
Failed!  - Failed: 1, Passed: 16, Skipped: 0, Total: 17
```

## Zašto baš ovako

- Provera ide kroz `WaitingArrivals(now)`, jer to prikazuje stranica prolaza; dupli dolazak tamo
  ruši `SingleOrDefault` u `GroupHuntPlayingQueries`. Test je vezan za posledicu, ne za unutrašnju listu.
- Oba dolaska i provera su unutar pet minuta. U 16. minutu bi stari dolazak (10. minut) već istekao,
  `WaitingArrivals` bi ga sakrio i test bi prošao i sa mutantom.
- `Arrival` je `record`, pa `Equal` poredi po vrednosti: jednim redom se proverava i „tačno jedan” i
  „to noviji”.
