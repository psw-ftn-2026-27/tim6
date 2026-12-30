# Razgovor: kvalitet testova za grupno putovanje (`Trip`)

Razgovor sa agentom Claude Code, 30. 12. 2026. Analiziran je kod na commitu `e3812573` (grana `social/navigacija`).
Poruke su prenete doslovno. Izostavljeni su pozivi alata, njihovi ispisi i završni zahtev da se ovaj dokument napravi.

Prateći sadržaj:
- [Rezultati mutacija](rezultati-mutacija.md)
- [Skripte](skripte/)
- [Predloženi testovi](predlozeni-testovi/)

---

# Korisnik

Želim da sprovedemo analizu kvaliteta automatskih testova u Social modulu backend aplikacije, gde me zanima da li smo nabili code coverage ili stvarno imamo dobre testove koji štite od regresije.

Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.

Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacija da razumem bez da me preopteretiš sa tekstom.

---

# Agent

Pogledaću prvo šta baza znanja kaže o testiranju i kako izgledaju testovi u Social modulu, da objašnjenje bude vezano za vaš kod.

Pokrivenost pokazuje da je red izvršen, a ne da bi test pao kad bi taj red bio pogrešan. Zato analizu treba voditi pitanjem: **koju realnu grešku mogu da unesem u kod, a da svi testovi i dalje prođu?**

Pogledao sam `Club` i deo njegovih testova da bih imao primere. Ovo još nije analiza modula.

## Šta analizirati, po važnosti

**1. Da li provere hvataju grešku**

Tražimo provere koje ne mogu da padnu ili proveravaju premalo. Na primer, `ClubMembershipCommandTests` šalje zahtev za nepostojeći klub, pa proverava da taj klub ne postoji u bazi. To je gotovo uvek tačno, pa test štiti samo provera statusa 404.

**2. Da li test pada iz pravog razloga**

Skoro sva odbijanja u jediničnim testovima proveravaju samo `Throw<DomainException>()`, a taj tip pokriva mnogo pravila. `Join_request_cannot_be_accepted_in_a_closed_club` bi prošao i bez `EnsureActive()` u `AcceptJoinRequest`: zatvaranje kluba briše zahteve, pa izuzetak baca sledeća provera. Rešenje nije provera teksta poruke (konvencija je zabranjuje), već priprema u kojoj samo jedno pravilo može da odbije akciju.

**3. Koji scenariji nedostaju**

Van baze znanja: pokrivenost ne vidi kod koji nije napisan, pa treba krenuti od pravila domena, a ne od testova. Važne su granice, prelazi stanja i kombinacije akcija.

Primer: korisnik ima i zahtev i pozivnicu za klub. `AcceptInvitation` briše zahtev, ali `AcceptJoinRequest` ne briše pozivnicu. Po kodu, korisnik posle može da prihvati i pozivnicu i postane član dvaput. `ClubTests` pokriva samo prvi smer.

**4. Da li je test na pravom nivou**

Pravila pripadaju jediničnim testovima, a koordinacija, prava pristupa i upis u bazu integracionim. Tražimo pravila zarobljena u servisima, složene upite bez smislene provere i testove trivijalnog koda.

**5. Da li test preživljava refaktorisanje**

Test koji pada iako ponašanje radi uči tim da ignoriše crvene testove.

Brzinu, stil i imenovanje bih ostavio po strani, jer malo govore o zaštiti od regresije.

## Kako doći do dokaza

Van baze znanja: tehnika je **mutaciono testiranje**. Namerno pokvarimo jedan red (obrišemo proveru, `>` postane `>=`), pokrenemo testove i vratimo kod. Ako ništa ne padne, našli smo rupu ili suvišan kod. Možemo ručno, na odabranim pravilima, bez novog alata.

Pokrivenost koristimo samo kao mapu netestiranih delova.

## Predlog zadatka za analizu

> Za [agregat i njegove slučajeve korišćenja] izvuci pravila iz koda i za svako nađi test koji bi pao da se pravilo pokvari. Prijavi pravila bez zaštite, provere koje ne mogu da padnu i testove koji prolaze iz pogrešnog razloga. Sumnje potvrdi privremenom mutacijom. Za svaki nalaz navedi test, grešku koja bi prošla i ozbiljnost. Ne ocenjuj stil i ne predlaži testove radi pokrivenosti.

Modul ima preko 600 testova, pa predlažem jedan agregat po prolazu, počevši od onih gde greška najviše košta. `Club` je dobar početak zbog mnogo pravila, uloga i stanja.

Za teoriju pogledaj `docs/knowledge-base/testovi/2-aspekti-kvaliteta-testa.md` i `3-mapa-testiranja-serverskih-komponenti.md`.

Koje bi greške u Social modulu bile najskuplje za korisnike? Od toga zavisi redosled posle kluba.

---

# Korisnik

Sprovedi analizu za Club agregat po predloženom zadatkuSprovedi analizu za agregat grupnog putovanja prema predloženim kriterijumima, jer sam ja radila na tim funkcionalnostima. Pored identifikovanih problema, želim da mi predložiš i moguća rešenja

---

# Agent

Poruka pominje i `Club` i grupno putovanje. Pošto kažeš da si radila na putovanjima, analiziram `Trip`. Prvo čitam pravila i testove.

Imam listu sumnji. Potvrđujem ih mutacijama u izolovanoj kopiji, jer integracioni testovi brišu lokalni razvojni Neo4j graf. Zato prvo proveravam kako se testovi povezuju na baze.

Python ne postoji na ovoj mašini, pa mutacije još nisu ubačene. Prepisujem skriptu za Node i delim izvršavanje na dva nezavisna para baza.

Obrazac za ograničenje dužine naziva već postoji u tvom `ProposedLocation`. Pišem predložene testove i ispravku u kopiji, pa ih puštam na ispravnom i na pokvarenom kodu.

Sve potvrđeno. Čistim privremene kontejnere i baze koje sam napravio.

Testovi za `Trip` dobro štite osnovna pravila, ali ne i nekoliko važnih putanja. Ubacio sam 11 ciljanih grešaka i **nijednu nisu uhvatili**. Usput sam našao i jednu pravu grešku u kodu.

Greške sam birao tamo gde sam sumnjao na rupu, pa ovo nije ocena celog skupa testova. Radio sam u privremenoj kopiji, pa u tvom repozitorijumu ništa nije promenjeno. `Club` i `TripSchedule` nisam analizirao.

## Greška u kodu
**Naziv putovanja ili destinacije duži od 200 znakova vraća 500 umesto 400.** Baza ima to ograničenje, a domen ga ne proverava.

**Rešenje:** dodaj proveru dužine u `Trip` i `Destination`, kao što već imaš `MaxNameLength` u `ProposedLocation`, i po jedan jedinični test.

## Visoka ozbiljnost

| Greška koja prolazi | Zašto je testovi ne hvataju | Rešenje |
|---|---|---|
| Korisnik vidi i tuđe pozivnice | `Invited_user_sees_the_invitation...` proverava samo da lista sadrži pravu pozivnicu | Uporedi celu listu ID-jeva sa očekivanom iz `TripSeed.All` |
| Član ne vidi putovanja kojima se pridružio | `My_trip_list_contains...` koristi korisnika koji ima samo svoja putovanja | Koristi `ThirdDemoExplorer`, koji ima i svoja i tuđa |
| Svako može da pošalje pozivnicu u ime kreatora, ako servis prosledi `trip.OwnerId` umesto `userId` | HTTP testovi pozivaju prijatelje samo kao kreator | Dodaj HTTP test u kom `DemoExplorer` poziva `ThirdDemoExplorer` na tuđe putovanje |

U poslednjem testu zahtev sada odbija pravilo o međusobnom praćenju, a ne pravilo o kreatoru. Test ipak hvata ovu zamenu, a pravilo o kreatoru već pokriva jedinični test.

Jedan test rešava drugi red, kao i pogrešan `IsCreator` i redosled liste, koji takođe nisu zaštićeni:

```csharp
var expected = TripSeed.All
    .Where(trip => trip.Members.Any(member => member.UserId == FollowSeed.ThirdDemoExplorer))
    .OrderBy(trip => trip.Period.StartDate)
    .Select(trip => (trip.Id, trip.OwnerId == FollowSeed.ThirdDemoExplorer));

trips!.Select(trip => (trip.Id, trip.IsCreator)).Should().Equal(expected);
```

## Srednja i niska ozbiljnost
Za ovo su dovoljni jedinični testovi:

| Nezaštićeno pravilo | Ozbiljnost | Test koji nedostaje |
|---|---|---|
| Geografska dužina ide do 180, a ne do 90 (inače otpada, na primer, Tokio) | srednja | Destinacije (90, 180) i (-90, -180) su ispravne; pokriva i same granice |
| Ko nije član ne može da napusti putovanje | srednja | `Leave` za korisnika koji nije član baca izuzetak |
| Početak može da se pomeri na danas | srednja | `Update` sa početkom danas uspeva |
| Putovanje u toku može da se skrati do danas | srednja | `Update` sa krajem danas uspeva |
| Prazan naziv se čuva kao `null` | niska | `[Theory]` sa `""` i `"   "` |

## Obrazac
Tvoji testovi dobro proveravaju šta se **odbija**, a ređe šta mora da bude **dozvoljeno** na samoj granici. Kod upita podaci često ne razlikuju ispravan kod od pogrešnog. Pre pisanja testa vredi se zapitati: koji bi podatak dao drugačiji rezultat da je uslov pogrešan?

Predložene testove i proveru dužine isprobao sam u kopiji: prolaze na ispravnom kodu, a padaju na svim ubačenim greškama.

Hoćeš li da u repozitorijum dodam proveru dužine u `Trip` i `Destination` i ove testove, ili želiš da ih napišeš sama, a ja da ih pregledam?

---

# Korisnik

Najviše me zanima ovaj problem sa prikazivanjem tuđih pozivnica. Možeš li detaljnije da mi objasniš kako trenutno izgleda taj test, zašto ne bi otkrio grešku i kako bi izgledao ispravljen test? Pokaži mi i koju si konkretnu izmenu napravio prilikom mutacionog testiranja.

---

# Agent

Dok sam proveravao početne podatke za odgovor, primetio sam moguću slabost u testu koji sam predložio: sve pozivnice na čekanju u `TripSeed` pripadaju istom korisniku. Proveravam to u kopiji pre nego što ti pokažem ispravku.

Test ne otkriva grešku jer proverava samo da je prava pozivnica **u listi**, a ne i da u njoj nema tuđih. Tvoj kod sada radi ispravno, ali ga taj test ne bi zaštitio od takve izmene.

**Ispravka prethodnog odgovora:** ni poređenje cele liste, koje sam predložio, nije dovoljno. Dodatna provera je pokazala da propušta jednu realnu grešku, pa ispod predlažem bolji test.

## Trenutni test

Iz `TripMembershipQueryTests`, skraćeno:

```csharp
var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");
var trip = TripSeed.SecondDemoExplorersAthensTripWithThirdDemoExplorersInvitation;

var invitations = await client.GetFromJsonAsync<List<ReceivedTripInvitationDto>>(
    "/api/social/trips/invitations", JsonOptions);

invitations.Should().ContainEquivalentOf(new ReceivedTripInvitationDto(trip.Id, /* ... */));
```

`ContainEquivalentOf` znači „bar jedan element je ovakav“. Ako API vrati Atinu i još deset tuđih putovanja, Atina je i dalje tu i test prolazi.

Test ipak ima vrednost: proverava da pozivnica stiže sa tačnim podacima, pa ga treba zadržati.

## Mutacije

Menjao sam uslov u `TripReadRepository.GetInvitationsForUserAsync` (`TripReadRepository.cs:60`):

```csharp
// Ispravan kod
.Where(trip => trip.Invitations.Any(invitation => invitation.UserId == userId))

// Mutacija 1, iz prve analize: filter ne važi, vraćaju se sva putovanja
.Where(trip => true)

// Mutacija 2, dodata sada: vraća se svako putovanje koje ima bilo čiju pozivnicu
.Where(trip => trip.Invitations.Any())
```

Prikazan je efekat mutacija. U kopiji sam ih uključivao prekidačem, na primer `everyone || trip.Invitations.Any(...)`, da ne prevodim kod svaki put.

| Test | Mutacija 1 | Mutacija 2 |
|---|---|---|
| Trenutni | prolazi | prolazi |
| Moj prvi predlog (cela lista) | pada | **prolazi** |
| Novi predlog | pada | pada |

Moj prvi predlog propušta mutaciju 2 jer sve pozivnice na čekanju u `TripSeed` (Atina i Sofija) pripadaju korisniku `ThirdDemoExplorer`. Za njega su „moje pozivnice“ i „bilo čije pozivnice“ ista lista.

## Ispravljen test

Pitamo kao korisnik koji nema nijednu pozivnicu. Dodaje se pored postojećeg testa, bez izmene početnih podataka:

```csharp
[Fact]
public async Task User_without_invitations_does_not_see_those_sent_to_others()
{
    var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");

    var invitations = await client.GetFromJsonAsync<List<ReceivedTripInvitationDto>>(
        "/api/social/trips/invitations", JsonOptions);

    invitations.Should().BeEmpty();
}
```

`SecondDemoExplorer` je dobar izbor jer je kreator oba putovanja sa pozivnicama. Zato bi test uhvatio i grešku u kojoj kreator vidi pozivnice koje je sam poslao kao da ih je primio.

Dva testa se dopunjuju: postojeći pada ako prava pozivnica **nedostaje**, a novi ako se pojavi **tuđa**. Sam novi test ne bi bio dovoljan, jer bi prošao i kad bi upit uvek vraćao praznu listu.

Isto pitanje važi za svaki upit sa filterom: **postoji li u početnim podacima red koji filter mora da izbaci, i da li bi test pao da ga ne izbaci?**

---

# Korisnik

Ako sam dobro razumela, problem nije samo u tome šta proveravamo u testu, već i u izboru početnih podataka. Znači li to da treba da zadržimo postojeći test i dodamo novi, jer bi i novi test samostalno mogao da propusti grešku ako metoda uvek vraća praznu listu?

---

# Agent

Da, dobro si razumela oba dela: zadrži postojeći test i dodaj novi.

| Greška u upitu | Postojeći test | Novi test |
|---|---|---|
| Uvek vraća praznu listu | **pada** | prolazi |
| Vraća i tuđe pozivnice | prolazi | **pada** |

Prvi red sledi iz samih provera, tu mutaciju nisam pokretao. Drugi sam potvrdio sa obe mutacije.

Jedna dopuna o podacima: sami početni podaci ovde nisu pogrešni, jer tuđe pozivnice u njima već postoje. Presudno je **iz ugla kog korisnika ih posmatramo**. Za `ThirdDemoExplorer` nema nijedne tuđe pozivnice koju bi filter morao da izbaci, a za `SecondDemoExplorer` su sve tuđe. Zato je dovoljno promeniti korisnika, bez diranja `TripSeed`.

Moglo bi i jednim testom: da `ThirdDemoExplorer` ima svoje pozivnice, da u podacima postoji i pozivnica za nekog drugog i da se poredi cela lista. Za to bi trebalo proširiti `TripSeed`, koji koriste i drugi testovi. Ovde su zato dva testa jednostavnija, a iz imena onog koji padne odmah se vidi šta je pokvareno.
