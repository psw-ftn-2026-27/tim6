# Analiza kvaliteta testova: izvođenje ture (modul Exploration)

Zapis razgovora sa Claude Code-om od 30. decembra 2026, na grani `analysis/sarapopovicbm-oss` (komit `81de2600`).

Poruke su prenete doslovno, samo su naslovi unutar odgovora spušteni za jedan nivo. Izostavljeni su pozivi alata i njihov ispis, a putanja privremenog foldera je skraćena. Mutacije su rađene u kopiji koda, pa kod u repozitorijumu nije menjan.

Propratni sadržaj:

- [`rezultati-mutacija.txt`](rezultati-mutacija.txt): ispis svih 10 mutacija, sa testovima koji su pali
- [`skripte/mutacije.py`](skripte/mutacije.py): pokreće mutacije nad celim skupom testova modula
- [`skripte/provera-predlozenog-testa.py`](skripte/provera-predlozenog-testa.py): proverava predloženi test za nalaz 2

---

## Sara

Želim da sprovedemo analizu kvaliteta automatskih testova u ovom rešenju, fokusirano na modul Exploration (backend testovi). Zanima me da li samo imamo visok code coverage ili stvarno imamo dobre testove koji štite od regresije.

Pre analize mi treba tvoja pomoć da razumem šta konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš tekstom. Ništa ne menjaj u kodu.

## Claude

Pogledaću prvo kako testovi u Exploration modulu zaista izgledaju i šta baza znanja pokriva, da kriterijumi budu konkretni za ovaj kod.

## Claude

Analizu treba voditi pitanjem: **„Ako neko sutra pokvari ovo pravilo, koji test će pasti?“** Pokrivenost na njega ne odgovara, jer beleži samo da se red izvršio. Pregledao sam deo testova i koda, ali ništa nisam pokretao niti menjao.

### Zašto pokrivenost nije dovoljna: dva primera

| Pravilo | Šta test proverava | Izmena koja bi verovatno prošla neopaženo |
|---|---|---|
| Opis za objavu ima bar 100 karaktera (`Tour.cs:180`) | Odbija opis od 12 karaktera, prihvata opis od 100 | Granica se spusti sa 100 na 50 |
| Lista objavljenih tura ide po stranicama, od najnovije (`TourReadRepository.cs:25`) | Strana 2 ima jednu stavku i ukupan broj je tačan (`TourBrowsingQueryTests.cs:33`) | Obriše se `Skip` ili se obrne redosled |

U oba slučaja kod je pokriven, a pravilo je zaštićeno samo delimično.

### Šta analizirati, po važnosti

1. **Zaštićenost pravila.** Krenuti od pravila u kodu, pa tražiti test, a ne obrnuto. Ako se čitaju samo testovi, ne vidi se ono što nedostaje. Za svako pravilo gledati granice (99/100), svaku granu uslova i nedozvoljene prelaze stanja.
2. **Snaga provera.** Da li bi provera pala za pogrešan rezultat? Sumnjivo je kada test:
   - proverava samo statusni kod ili broj stavki
   - ne proverava redosled koji je deo pravila
   - očekivanu vrednost računa istom formulom kao kod
   - očekuje `DomainException`, a izuzetak može da baci i neko drugo pravilo
3. **Spojevi između delova.** Upis u bazu, EF upiti, prava pristupa (tuđa tura, neulogovan korisnik) i saradnja sa modulom Payment. Kod komandi proveriti i da odbijen zahtev ne ostavlja trag u bazi.
4. **Podaci u seed-u.** Test filtera vredi samo ako postoji red koji filter treba da izbaci. Test sortiranja vredi samo ako bi pogrešan redosled dao drugačiji rezultat.
5. **Lažni padovi.** Vezanost za detalje implementacije, zavisnost od trenutnog vremena i deljeno stanje. Tim prestaje da veruje testovima koji padaju bez razloga.

**Prioritet po riziku:** prvo objava i ponuda ture, izvođenje ture, prava pristupa i skrivanje tajni ključnih tačaka, pa pretraga i statistike. Rupa u obračunu napretka nije isto što i rupa u prikazu.

**Šta ne računati kao manu:** nedostatak testova za DTO-ove, mapiranje i kontrolere, kao ni to što servisi nemaju jedinične testove sa mock-ovima. To su pravila projekta (`backend/AGENTS.md`, „Testing“).

### Kako dokazati nalaz

Van baze znanja:
Najjači dokaz je **mutaciono testiranje**: namerno se unese mala greška (`<` u `<=`, obrisan `Skip`) i pokrenu se testovi. Ako svi prođu, rupa je dokazana. Alat poput Stryker.NET bi bio nova zavisnost, pa predlažem 15 do 20 ručno biranih mutacija u privremenoj kopiji, van repozitorijuma.

### Predlog toka

1. Popisati pravila i rizike za odabrane oblasti.
2. Povezati svako pravilo sa testom i oceniti ga kao zaštićeno, delimično zaštićeno ili nezaštićeno.
3. Mutacijama proveriti sumnjiva mesta, ali i nekoliko naizgled dobrih, da procena ne bude pristrasna.
4. Izvesti kratak zaključak: najvažnije rupe, testovi male vrednosti i primeri dobrih testova. Svaki nalaz navodi **konkretnu izmenu koja bi prošla neopaženo**, inače je samo utisak.

Za osnovu pročitaj `docs/knowledge-base/testovi/2-aspekti-kvaliteta-testa.md`.

Predlažem da prvo dubinski obradimo **objavu i izvođenje ture**, pa da isti postupak proširimo na ostatak modula. Da li ti odgovara taj obim i da mutacije pokrećem u privremenoj kopiji van repozitorijuma?

## Sara

Obim neka bude izvođenje ture, i to delovi koje poznajem: nastavak napuštene izvedbe (rok od 7 dana, samo poslednja izvedba, nema druge aktivne), segmenti putanje i razdaljina, trajanje bez pauze i statistika izvedbi (tura se broji jednom, omiljeni tagovi). Objavu ture preskačemo.

Kriterijumi: zaštićenost pravila (granice i grane uslova), snaga provera i podaci u seed-u.

Može mutaciono testiranje u privremenoj kopiji van repozitorijuma. Dovoljno je 8 do 10 mutacija: nekoliko na sumnjivim mestima i 2 do 3 na mestima koja izgledaju dobro testirana. Za svaki nalaz navedi pravilo, test koji bi trebalo da ga štiti, mutaciju i da li je neki test pao, i predlog kako da se test popravi. U repozitorijumu ništa ne menjaj.

## Claude

Radiću u kopiji komita `HEAD`, sa sopstvenim privremenim PostgreSQL i Neo4j kontejnerima, da ne diram tvoje baze. Prvo polazno stanje bez mutacija.

## Sara (poruka tokom rada)

pitanje kada ce ovo biti gotovo

## Sara (poruka tokom rada)

oces li mi odgovoriti

## Claude

Izvini na čekanju. Biće gotovo za **oko 15 do 20 minuta**. Polazno stanje je provereno: svih 430 testova prolazi, dva puta zaredom. Ostaje 10 mutacija, a svaka traži build i ceo skup testova (oko minut i po), pa zatim izveštaj. Puštam ih sada u pozadini.

## Claude

Mutacije se izvršavaju u pozadini. Čim se završe, čistim privremene kontejnere i šaljem ti izveštaj. Ne moraš ništa da radiš, a u repozitorijumu se ništa ne menja.

## Sara

javi mi dokle si stigao

## Claude

Završena je **1 od 10 mutacija**, a druga je u toku. Ostalo je još oko 12 do 15 minuta, pa zatim izveštaj.

Prvi rezultat već pokazuje rupu:

- **Pravilo:** nastavlja se samo *poslednja* izvedba ture.
- **Mutacija:** `TourExecutionRepository.GetLatestAsync` vraća najstariju izvedbu umesto najnovije (`OrderByDescending` → `OrderBy`).
- **Ishod:** svih 430 testova je prošlo, dakle nijedan test ne hvata ovu grešku.

Verovatan uzrok je seed: testovi za nastavak i za prikaz trenutne izvedbe koriste turiste sa samo jednom izvedbom te ture, pa su najstarija i najnovija ista. Predlog popravke dajem u izveštaju, uz ostale nalaze.

## Sara

javi mi dokle si stigao sa mutacijama

## Claude

Završene su **3 od 10 mutacija**, a četvrta je u toku. Ostalo je još oko 10 minuta, pa zatim izveštaj.

| # | Pravilo | Mutacija | Ishod |
|---|---|---|---|
| 1 | Nastavlja se samo poslednja izvedba | Uzima se najstarija umesto najnovije | **Preživela**, svih 430 testova prolazi |
| 2 | Nastavak je moguć najviše 7 dana | `Resume` više ne proverava rok | **Preživela**, svih 430 testova prolazi |
| 3 | Rok se računa od poslednje aktivnosti | Računa se od trenutka napuštanja | **Uhvaćena**, pao je 1 test |

- **Mutacija 2:** rok je testiran kroz `CanBeResumed` i prikaz trenutne izvedbe, ali nijedan test ne pokušava sam nastavak posle isteka roka. Server bi tako mogao da dozvoli nastavak i posle 7 dana, a da testovi to ne primete.
- **Mutacija 3:** uhvatio ju je samo integracioni test `Tourist_sees_nothing_once_their_abandoned_session_can_no_longer_be_resumed`, zahvaljujući dobrom seed-u: poslednja aktivnost je bila pre 8 dana, a napuštanje sada.

Trenutno se izvršava mutacija procenta završenosti. Slede još dve za statistiku, jedna za trajanje i tri na mestima koja izgledaju dobro testirana.

## Sara

Imam pitanje hoce li ovo kvariti nesto kod testiranja mog na frontu funkcionalnosit?

## Claude

**Ne, možeš slobodno da testiraš front.** Mutacije rade odvojeno od tvog okruženja:

- **Kod:** menja se samo kopija u privremenom folderu. Tvoj repozitorijum i aplikacija koju pokrećeš iz njega ostaju isti.
- **Baze:** koristim zasebne PostgreSQL i Neo4j kontejnere na portovima 55432 i 57687, pa se tvoji podaci (ture, korisnici, praćenja) ne diraju.
- **Portovi aplikacije:** testovi pokreću server u memoriji, pa ne zauzimaju port tvog backenda ni fronta.

Jedino što možeš da primetiš je **sporiji računar** dok traju build i testovi, još desetak minuta. Ako ti front ili backend u tom periodu sporije odgovara, to je verovatno zbog opterećenja, a ne zbog greške u tvojoj funkcionalnosti.

Samo nemoj da gasiš kontejnere `mut-pg-892802` i `mut-neo-892802` dok ne završim. Uklanjam ih sam na kraju.

## Sara

javi mi dokle si stigao sa mutacijama

## Claude

Završeno je **6 od 10 mutacija**, a sedma je u toku. Ostalo je još oko 6 do 8 minuta, pa zatim izveštaj.

Novo od prošlog javljanja (sve tri su **preživele**, svih 430 testova prolazi):

| # | Pravilo | Mutacija | Zašto je testovi ne vide |
|---|---|---|---|
| 4 | Procenat završenosti je udeo završenih tura | Računa se udeo *napuštenih* | Testovi imaju po jednu završenu i jednu napuštenu turu, pa je rezultat 50% u oba slučaja |
| 5 | Tura je završena ako je bar jednom završena | Odlučuje samo poslednja izvedba | Nijedan test statistike nema turu koja je završena, pa kasnije napuštena |
| 6 | Tag se broji jednom po turi | Uklonjen `Distinct` | Nijedna tura u testovima nema isti tag dva puta |

**Ukupno do sada:** 5 preživelih, 1 uhvaćena. To nije ocena celog skupa testova, jer sam prvo birao sumnjiva mesta. Poslednje tri mutacije ciljaju mesta koja izgledaju dobro testirana i pokazaće drugu stranu slike.

## Sara

javi mi dokle si stigao sa mutacijama

## Claude

Završeno je **9 od 10 mutacija**, a poslednja je u toku. Ostalo je još oko 1 do 2 minuta, pa čišćenje i izveštaj.

| # | Pravilo | Mutacija | Ishod |
|---|---|---|---|
| 7 | Trajanje starih izvedbi, sačuvanih pre uvođenja perioda | Vraća se 0 umesto stvarnog trajanja | **Preživela**, svih 430 testova prolazi |
| 8 (kontrolna) | Trajanje ne uključuje pauzu | Računa se od početka do kraja, sa pauzom | **Uhvaćena**, pala su 2 testa |
| 9 (kontrolna) | Razdaljina ne spaja segmente | Dodaje se i deo između napuštanja i nastavka | **Uhvaćena**, pala su 3 testa |

**Ukupno do sada:** 6 preživelih, 3 uhvaćene. Obe dosadašnje kontrolne mutacije su uhvaćene, pa su trajanje bez pauze i segmenti putanje zaista dobro zaštićeni u osnovnom slučaju.

Poslednja mutacija proverava pravilo da nema nastavka dok je druga tura aktivna.

## Sara

javi mi kad izveštaj bude gotov

## Claude

Izveštaj je gotov. **Od 10 mutacija, testovi su uhvatili 4, a 6 je prošlo neopaženo.** To nije ocena celog skupa, jer sam namerno birao sumnjiva mesta. Sve 3 kontrolne mutacije, na mestima koja su izgledala dobro testirana, uhvaćene su.

Osnovna pravila su dobro zaštićena. Rupe nastaju uglavnom zato što **podaci u testu ne razlikuju ispravan rezultat od pogrešnog**.

### Rupe, po važnosti

**1. Nastavlja se samo poslednja izvedba**
- **Test koji bi trebalo da štiti:** `Tourist_resumes_an_abandoned_tour_and_continues…`
- **Mutacija:** `TourExecutionRepository.GetLatestAsync` vraća najstariju izvedbu. **Nijedan test nije pao.**
- **Uzrok:** turisti u testovima nastavka i trenutne izvedbe imaju samo po jednu izvedbu te ture.
- **Popravka:** novi seed nije potreban.
  - `ExplorerWhoAbandonedATourAfterCompletingIt` nastavlja turu `PublishedMonasteries`: kasnija izvedba treba da postane aktivna, a završena da ostane završena.
  - `ExplorerWhoStartedATourOver` traži trenutnu izvedbu: treba da dobije noviju, aktivnu.

**2. Nastavak je moguć najviše 7 dana**
- **Test koji bi trebalo da štiti:** `Abandoned_session_can_be_resumed_up_to_seven_days…`
- **Mutacija:** `Resume` (`TourExecution.cs:89`) ne proverava rok. **Nijedan test nije pao.**
- **Uzrok:** test proverava samo `CanBeResumed`, a ne i da `Resume` odbija zahtev.
- **Popravka:** jedinični test koji poziva `Resume` na 7 dana i 1 sekundu, očekuje `DomainException` i status `Abandoned`. Dodati i slučaj kada izvedba nije poslednja.

**3. Procenat završenosti je udeo završenih tura**
- **Test koji bi trebalo da štiti:** `Completion_percentage_is_the_share_of_completed_tours…`
- **Mutacija:** računa se udeo napuštenih (`ExecutionStatisticsCalculator.cs:44`). **Nijedan test nije pao.**
- **Uzrok:** odnos je 1 : 1, pa je rezultat uvek 50%.
- **Popravka:** tri završene i jedna napuštena tura, očekivano 75%. Zadržati turu završenu dvaput i aktivnu turu.

**4. Tura završena bar jednom broji se kao završena**
- **Test koji bi trebalo da štiti:** `Abandoned_tour_counts_once…`
- **Mutacija:** odlučuje samo poslednja izvedba (`ExecutionStatisticsCalculator.cs:26`). **Nijedan test nije pao.**
- **Uzrok:** testiran je redosled napuštena pa završena, i to samo kroz broj napuštenih.
- **Popravka:** dodati turu koja je završena, pa napuštena. Očekivati `CompletedTourCount` 1 i `AbandonedTourCount` 0.

**5. Tag se broji jednom po turi**
- **Test koji bi trebalo da štiti:** testovi omiljenih tagova u `ExecutionStatisticsCalculatorTests`
- **Mutacija:** uklonjen `Distinct` (`ExecutionStatisticsCalculator.cs:67`). **Nijedan test nije pao.**
- **Uzrok:** nijedna tura nema ponovljen tag, iako ga `Tour` dozvoljava.
- **Popravka:** jedna završena tura sa `"vino", "Vino", "vino"` i dve sa `"grad"`. Očekivati `"grad", "vino"`.

**6. Trajanje starih izvedbi bez zabeleženih perioda**
- **Test koji bi trebalo da štiti:** ne postoji.
- **Mutacija:** `GetDuration` za njih vraća 0. **Nijedan test nije pao.**
- **Uzrok:** takva izvedba ne može da se napravi kroz konstruktor. Migracija `AddedTourResuming` ne popunjava periode, pa stari redovi mogu da postoje.
- **Popravka:** ovo je odluka tima. Ako takvi podaci postoje, predlažem migraciju koja popunjava periode, pa brisanje posebne grane. Ako ne postoje, grana može odmah da se obriše. Isto važi za sličnu granu u `Resume`.

### Šta je dobro zaštićeno

| Pravilo | Mutacija | Testovi koji su pali |
|---|---|---|
| Rok teče od poslednje aktivnosti | Računa se od napuštanja | 1: `Tourist_sees_nothing_once…` |
| Trajanje ne uključuje pauzu (kontrolna) | Računa se od početka do kraja | 2: `Duration_covers_only…`, `Average_duration_covers…` |
| Razdaljina ne spaja segmente (kontrolna) | Spajaju se segmenti | 3: `Distance_leaves_out…`, `Kilometers_are_the_sum…`, `Tourist_sees_the_path…` |
| Nema nastavka dok je druga tura aktivna (kontrolna) | Druga aktivna tura se dozvoljava | 2: `Abandoned_tour_cannot_be_resumed…`, `Tourist_cannot_resume…` |

Kod prvog reda grešku hvata samo integracioni test. Zaslužan je dobar seed: aktivnost je bila pre 8 dana, a napuštanje sada.

### Napomene

- Predložene popravke nisam pisao ni pokretao. Prava potvrda je da novi test prolazi na sadašnjem kodu, a pada na mutaciji.
- Bez mutacija je svih 430 testova prošlo dva puta zaredom.
- Repozitorijum je nepromenjen, a privremeni kontejneri su uklonjeni. Kopija koda je ostala u `<privremeni folder>/mut` i slobodno je obriši.

Predlažem da kreneš od nalaza 1 i 2, jer tu greška menja ponašanje za turistu, a ne samo prikaz statistike.

## Sara

Zanima me nalaz 2, rok od 7 dana u Resume. Objasni mi na konkretnom kodu: šta tačno proverava postojeći test Abandoned_session_can_be_resumed_up_to_seven_days, zašto ne pada kad se iz Resume ukloni provera roka, i kako bi ta greška izgledala za turistu u aplikaciji. Ništa ne menjaj u kodu.

## Claude

Test proverava **odgovor na pitanje** „sme li da se nastavi?“, a ne **radnju** nastavljanja. Mutacija je pokvarila radnju, a odgovor je ostao tačan.

### Šta test proverava

`TourExecutionTests.cs:111` poziva samo `CanBeResumed`:

```csharp
var canBeResumed = execution.CanBeResumed(now, isLatestForTour);
canBeResumed.Should().Be(expected);
```

| Trenutak | Poslednja izvedba? | Očekivano |
|---|---|---|
| tačno 7 dana | da | `true` |
| tačno 7 dana | ne | `false` |
| 7 dana i 1 sekunda | da | `false` |

To je dobar test granice: pao bi, na primer, kad bi neko rok promenio na 8 dana. Ali `Resume` nigde ne poziva.

### Zašto ne pada

Pravilo se primenjuje na početku metode `Resume` (`TourExecution.cs:89`):

```csharp
if (!CanBeResumed(now, isLatestForTour))
    throw new DomainException("This tour can no longer be resumed.");
```

Mutacija je taj uslov zamenila ovim, bez roka:

```csharp
if (Status != TourExecutionStatus.Abandoned || !isLatestForTour)
```

`CanBeResumed` je ostao netaknut, pa test i dalje prolazi. Ni ostali testovi ne pomažu:

- `Active_session_cannot_be_resumed` i `Completed_session_cannot_be_resumed` jesu pozivi `Resume`, ali njih odbija **status**, a ne rok.
- `Tourist_sees_nothing_once_their_abandoned_session_can_no_longer_be_resumed` ima isteklu izvedbu, ali samo je **čita** (`GET current`), a to opet ide kroz `CanBeResumed`.

Nedostaje test koji zove `Resume` posle isteka roka i očekuje `DomainException`.

### Kako bi to izgledalo za turistu

**Uglavnom se ne bi videlo**, pa bi se greška teško primetila. Kad turista otvori stranicu posle 8 dana, `GET current` ne vraća izvedbu, pa vidi samo **Start**, bez dugmeta **Resume tour**.

Videla bi se kad je stranica otvorena pre isteka roka:

1. Šestog dana turista otvori turu i vidi **Resume tour** i **Start over**.
2. Tab ostane otvoren, a osmog dana klikne **Resume tour**.
3. **Ispravno:** server odbija zahtev, a stranica prikazuje grešku.
4. **Sa greškom:** izvedba ponovo postaje aktivna, sa starim napretkom, novim segmentom i pomerenom poslednjom aktivnošću, od koje teče novi rok od 7 dana.

Isto važi za zahtev poslat direktno na API. Front samo sakriva dugme, a `Resume` je mesto koje rok zaista sprovodi.

Zato ispravljam utisak iz izveštaja: rupa u testovima je stvarna, ali bi ova greška pogodila ređi slučaj. **Nalaz 1 je hitniji**, jer bi pogodio svakog turistu sa više izvedbi iste ture. Napominjem i da je greška samo u mutaciji: tvoj sadašnji kod ispravno proverava rok.

## Sara

Kako bi izgledao test koji zatvara ovu rupu? Moja ideja je da se isti parametrizovani slučajevi iz Abandoned_session_can_be_resumed_up_to_seven_days (tačno 7 dana, 7 dana i 1 sekunda, nije poslednja izvedba) iskoriste i za Resume: kad je očekivano false, Resume baca DomainException i status ostaje Abandoned, a kad je true, izvedba postaje Active. Da li je to bolje od jednog posebnog testa, i da li je dovoljan jedinični test ili treba i integracioni kroz HTTP? Napiši mi kako bi test izgledao, ali ga ne dodaj u kod.

## Claude

Proveriću predlog u privremenoj kopiji, da ti ne dam test koji samo na papiru hvata grešku.

## Claude

Ideja je dobra: isti slučajevi treba da važe i za `Resume`. Izmenio bih jedno: **u parametrizovani test stavi samo odbijanja, a uspeh proveri u postojećem testu.** Ako su `true` i `false` zajedno, test mora da ima `if` (jednom očekuje izuzetak, drugi put status `Active`), pa zapravo krije dva testa i teže se čita.

### Predlog

**1. Novi test za odbijanja**, u `TourExecutionTests.cs`:

```csharp
[Theory]
[InlineData(1, true)]
[InlineData(0, false)]
public void Abandoned_session_stays_abandoned_when_resumed_after_seven_days_or_when_it_is_not_the_latest_of_its_tour(
    int secondsPastTheDeadline, bool isLatestForTour)
{
    var execution = CreateAbandonedExecution();
    var now = execution.LastActivityAt.AddDays(7).AddSeconds(secondsPastTheDeadline);

    var resumption = () => execution.Resume(now, isLatestForTour);

    resumption.Should().Throw<DomainException>();
    execution.Status.Should().Be(TourExecutionStatus.Abandoned);
}
```

U svakom redu postoji **samo jedan razlog za odbijanje**: u prvom istekao rok, u drugom to što izvedba nije poslednja. Tako se zna koje je pravilo test uhvatio.

**2. Uspeh na granici**, bez novog testa. U `Resumed_session_is_active_in_a_new_period_and_keeps_its_progress` promeni jedan broj:

```csharp
var now = execution.LastActivityAt.AddDays(7);   // bilo je AddDays(2)
```

Taj test već proverava status `Active`, nov period i sačuvan napredak, pa sada usput štiti i slučaj „tačno 7 dana“.

Postojeći test za `CanBeResumed` zadrži, jer tu metodu koriste i prikaz trenutne izvedbe i statusi ključnih tačaka.

### Provera

Obe izmene sam isprobao u privremenoj kopiji, na klasi `TourExecutionTests`:

| Kod | Ishod |
|---|---|
| Sadašnji | prolaze sva 24 testa |
| `Resume` bez provere roka | pada 1 test |
| `Resume` ne gleda da li je izvedba poslednja | pada 1 test |
| `Resume` odbija već na tačno 7 dana | pada 1 test |

### Da li treba i integracioni test?

**Za rok ne, dovoljan je jedinični.** Pravilo živi u agregatu, a `backend/AGENTS.md` traži da se svako pravilo testira jednom, na najnižem nivou, uz po jedno odbijanje po sloju kroz HTTP. Odbijanje iz domena za ovu komandu već pokriva `Tourist_cannot_resume_a_tour_while_another_one_is_active`: odgovor je 400, a baza ostaje nepromenjena.

**Za „samo poslednja izvedba“ treba i integracioni.** Jedinični test dobija `isLatestForTour` kao gotov podatak, a `TourResumer` uvek prosleđuje `true`. Koja je izvedba zaista poslednja određuje upit u bazi, a to je nalaz 1. Ovaj test zato zatvara nalaz 2, ali ne i nalaz 1.

U repozitorijumu ništa nije promenjeno.
