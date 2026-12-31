# Analiza kvaliteta testova u modulu Games

Razgovor sa Claude Code agentom, prenet doslovno (bez poziva alata). Analiza je rađena čitanjem koda; nijedna izmena koja „kvari“ pravilo nije isprobana. Kod za priče je bio u izradi i preskočen je.

Brojevi linija važe za granu `games/novcici-i-priprema-price` (commit `396ef4c3` i nekomitovane izmene od 31.12.2026), na kojoj su novčići; oni tada još nisu bili na `development`.

Prateći sadržaj: [`prebroj_provere.py`](prebroj_provere.py), skripta za grubu statistiku provera u testovima.

## 1. Pitanje

> Želim da sprovedemo analizu kvaliteta automatskih testova u ovom rešenju, gde me zanima da li smo nabili code coverage ili stvarno imamo dobre testove koji štite od regresije.
>
> Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
> Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.
>
> Fokus je na modulu Games. Samo čitaj kod, ništa ne menjaj i ne pokreći build ni testove, jer u istom folderu radi druga sesija. Fajlove za priče (Story) preskoči, jer se još pišu.

## 1. Odgovor

Prvo ću pogledati kako testovi u Games stvarno izgledaju i šta baza znanja kaže o testiranju, da kriterijumi budu vezani za vaš kod.

Predlažem da analiza krene od jednog pitanja: **ako neko sutra pokvari ovo pravilo, koji test pada?** „Analiziraj kvalitet testova“ bi me verovatno odvelo u stil, nazive i procente.

Pročitao sam lekcije o testovima, pravila iz `backend/AGENTS.md` i deo testova u Games, ali ne sve. Ništa nisam menjao ni pokretao.

### Zašto pokrivenost ne daje odgovor
CI traži da testovi izvrše bar 70% novih linija. To meri samo da se linija izvršila, ne i da bi neko primetio grešku. Dva primera iz vašeg koda:

- **Pragovi nivoa** (`ExplorerLevel.cs:7`): testovi izvršavaju ovu liniju, ali nisam našao nijedan koji proverava pragove 700, 1000, 1400 i 1900. Ako neko 1000 promeni u 1100, testovi verovatno i dalje prolaze.
- **Otkazivanje roka plana** (`LocationChallengeSolvingService.cs:96`): test završi plan i izvrši liniju, ali ne proverava da je rok otkazan. Isti scenario za kviz to proverava.

### Šta ima smisla analizirati, po prioritetu

1. **Da li test hvata grešku.** Za svako važno pravilo zamislimo malu izmenu, npr. `<=` u `<`, obrisan uslov ili izostavljen poziv, i tražimo test koji bi pao.
   - `Van baze znanja:` ovo je ručna verzija mutacionog testiranja. Zaključci su procena dok se izmena stvarno ne isproba.

2. **Da li su proverene sve bitne posledice.** Rešen izazov menja napredak, XP, novčiće, plan i zakazani rok. Status 204 ne dokazuje ništa od toga. Kod odbijanja proveravamo i da se u bazi ništa nije promenilo.

3. **Koja pravila i slučajevi nemaju test.** Polazimo od pravila u kodu, a ne od postojećih testova, jer se rupa ne vidi čitanjem testova. Tu spadaju granične vrednosti, nedozvoljena stanja, tuđi podaci i filteri u upitima.
   - `Van baze znanja:` tu su i istovremeni zahtevi, npr. dva igrača koja u istom trenutku ulaze u čekaonicu. Pretragom nisam našao test za to.

4. **Da li test može da prođe ili padne iz pogrešnog razloga.** Primeri su očekivana vrednost izračunata istim kodom koji se testira, početni podaci koji ne razlikuju ispravno od pogrešnog i zavisnost od trenutnog vremena. Podaci za društvene izazove koriste pravi sat, što je u kodu označeno kao privremeno.

5. **Da li test smeta pri refaktorisanju.** Tražimo vezanost za detalje implementacije, trivijalne testove i isto pravilo provereno na više mesta. Ovo je manji prioritet: testovi tu ne čuvaju tekst poruka izuzetaka, što je dobro.

### Gde tražiti
Predlažem ovaj redosled, prema šteti koju bi greška napravila:

1. XP, novčići i bonus plana
2. Rešavanje izazova i grupna potraga
3. Čekaonica i rokovi
4. Objavljivanje i povlačenje
5. Unos i izmena sadržaja

Stil, nazive, broj testova i ukupan procenat bih izostavio. Frontend nema nijedan test, pa nalaz važi samo za backend.

### Kako da izgleda rezultat
Tabela sa jednim redom po pravilu:

| Pravilo | Izmena koja ga kvari | Test koji bi pao | Ocena |
|---|---|---|---|
| Prag za nivo 6 je 1000 XP | 1000 → 1100 | nije nađen | rupa |
| Dolazak na stanicu važi 5 minuta | `<=` → `<` | `Arrival_is_valid_for_five_minutes` | zaštićeno |

Ocena je „zaštićeno“, „delimično“ ili „rupa“, uz lokaciju u kodu. Tako svaki nalaz možete sami da proverite.

### Predlog zahteva za analizu
> Za XP, novčiće i bonus plana u modulu Games izdvoji pravila iz domena i servisa. Za svako navedi realnu izmenu koja ga kvari i test koji bi pao, sa lokacijom provere. Proveri sve posledice, granice i odbijanja. Prikaži tabelu, pa najviše pet najvažnijih rupa. Ne ocenjuj stil ni procenat pokrivenosti. Samo čitaj, preskoči Story.

Počeo bih samo od ove oblasti, da vidite da li vam format odgovara pre nego što pređemo na ostale.

Da li da krenem sa ovim zahtevom ili biste prvo promenili prioritete?

## 2. Pitanje

> kreni sa tim zahtevom, prioriteti su dobri, uz dve dopune, za svaku od pet najvaznijih rupa napisi i predlog resenja, koji test dodati ili promeniti, na kom nivou i sta tacno proverava, i ukljuci i cetvrti kriterijum, da li neki test prolazi iz pogresnog razloga, na primer jer je ocekivana vrednost izracunata istim kodom ili pocetni podaci ne razlikuju ispravno od pogresnog, videla sam to na pregledu ekipa gde je pracenje svuda bilo false

## 2. Odgovor

Krećem od pravila u domenu i servisima, pa za svako tražim test koji bi pao.

Tri izlaza su skraćena, pa ih čitam do kraja.

Skoro sve je pročitano. Još proveravam kandidate za rupe, da ne prijavim nešto što neki drugi test ipak hvata.

Testovi za XP, novčiće i bonus plana većinom stvarno štite od regresije: glavne putanje dodele su proverene do baze. Ipak, pet važnih pravila može da se pokvari a da nijedan test ne padne, i tri od njih su baš slučaj koji si opisala.

Ovo su zaključci iz čitanja koda; nijednu izmenu nisam isprobao.

### Pravila i testovi koji ih štite

| Pravilo | Izmena koja ga kvari | Test koji bi pao | Ocena |
|---|---|---|---|
| Ponovljen pokušaj daje samo razliku XP | `xp - EarnedXp` → `xp` | `ChallengeProgressTests:24`, `ExperienceAwardingTests:23` | zaštićeno |
| Rešen izazov ne daje XP ponovo | obrisan uslov (`ChallengeProgress.cs:45`) | `ChallengeProgressTests:36` | zaštićeno |
| 1 XP = 1 novčić | `Coins = amount * 2` | `CoinAccountTests:49`, `ExperienceAwardingTests:23` | zaštićeno |
| Početno stanje ne broji novu nagradu dvaput | nalog učitan posle dodele | `QuizSolvingCommandTests:232` | zaštićeno |
| Svaki član grupe dobija nagradu, osim ko je već rešio | obrisan `continue` (`GroupHuntPlay.cs:36`) | `GroupHuntPlayTests:66` | zaštićeno |
| Odobreno mesto daje 50 XP | 50 → 100 | `SuggestionReviewerTests:24` | zaštićeno |
| Plan uspeva samo pre roka | `<` → `<=` (`GamePlan.cs:83, 138`) | `GamePlanTests:41, 96` | zaštićeno |
| Bonus se daje jednom po planu | obrisan uslov (`GamePlan.cs:73`) | `PlanSettlerTests:50` | zaštićeno |
| Povlačenje izazova završava ili otkazuje aktivan plan | izostavljen `Remove` (`ActivePlanSettlement.cs:71`) | `QuizPublishingCommandTests:200, 215` | zaštićeno |
| **Bonus plana je 20 XP** | 20 → 200 | nije nađen | **rupa 1** |
| **XP za mapu tek kad su nađene sve tačke** | nagrada posle svake tačke | nije nađen | **rupa 2** |
| **Stanje novčića dolazi iz naloga** | vraća se ukupan XP | nije nađen | **rupa 3** |
| **Rezultat na mapi prikazuje bonus plana** | uvek `null` | nije nađen | **rupa 4** |
| **Pragovi i titule nivoa** | 1000 → 1100 | samo za deo nivoa | **rupa 5** |
| Povlačenje ne dira završene planove | obrisan filter `Active` (`GamePlanRepository.cs:30`) | nije nađen | rupa |
| Istorija novčića ide po stranicama | obrisan `Skip` (`CoinAccountReadRepository.cs:34`) | nije nađen | rupa |
| Završen plan otkazuje zakazani rok | obrisan poziv | kviz da; mapa i odustajanje ne | delimično |

Kod otkazivanja roka ispravljam raniji utisak: posledica je mala. I kad se posao ipak pokrene, završen plan ostaje isti, a to čuva `GamePlanTests:144`.

### Pet najvažnijih rupa i rešenja

**1. Iznos bonusa (`PlanSettler.cs:12`)**
- **Problem:** svi testovi očekuju `PlanSettler.BonusXp`, pa se očekivanje menja zajedno sa kodom.
- **Rešenje:** izmeniti jedinični test `PlanSettlerTests:19`.
- **Proverava:** XP je `120`, bonus je `new XpAward(20, 100, 120)`, a stanje novčića `120`. Dovoljno je na tom jednom mestu.

**2. XP pre kraja pronalaženja na mapi (`LocationChallengeSolvingService.cs:80`)**
- **Problem:** svaki uspešan integracioni test otkriva poslednju tačku. Slučaj sa preostalim tačkama nije proveren.
- **Rešenje:** dodati integracioni test u `LocationChallengeSolvingCommandTests`, nad postojećim `ExplorersOpenCityArcadesWithNothingRevealed`.
- **Proverava:** posle prve tačke odgovor je 204, tačka je upisana i `CompletedAt` je `null`. Napredak za taj izazov, ukupan XP i nalog novčića ne postoje u bazi.

**3. Stanje novčića (`CoinsQueries.cs:30`)**
- **Problem:** u početnim podacima stanje uvek odgovara ukupnom XP-u, pa test ne razlikuje ta dva broja. To postaje važno čim novčići počnu da se troše.
- **Rešenje:** dodati istraživača sa 150 XP i 100 novčića i integracioni test u `CoinsQueryTests`. Dok nema trošenja, u početnim podacima se dodeli 50 XP bez novčića. Kad trošenje postoji, koristiti njega.
- **Proverava:** `/coins/balance` vraća tačno `100`.

**4. Bonus na rezultatu mape (`LocationChallengeSolvingQueries.cs:52`)**
- **Problem:** `PlanBonus` je u jedinom testu koji ga proverava `null`. Ceo upit `GetBonusCompletedByAsync` može da vraća `null`.
- **Rešenje:** dodati istraživača kome je izazov „Statue na trgu“ završio plan, sa bonusom od 90 na 110 XP, i integracioni test u `LocationChallengeSolvingQueryTests`.
- **Proverava:** `PlanBonus` je `new XpAwardDto(20, 110, 2, "Wanderer", true, 20)`. U postojeći test na liniji 186 dodati da drugi istraživač za isti izazov dobija `null`, čime se čuva i filter po istraživaču.

**5. Nivoi (`ExplorerLevel.cs:7`)**
- **Problem:** pragovi 700, 1000, 1400 i 1900 i titule nivoa 4–8 nisu provereni.
- **Rešenje:** proširiti jedinični test `ExplorerLevelTests:16`.
- **Proverava:** redove `(450, 4, "Scout", 450, 700)`, `(700, 5, "Explorer", 700, 1000)`, `(1000, 6, "Navigator", 1000, 1400)`, `(1400, 7, "Adventurer", 1400, 1900)` i `(1900, 8, "Trailblazer", 1900, 2500)`.

### Testovi koji prolaze iz pogrešnog razloga

- **Rupe 1, 3 i 4** su glavni nalazi: ista konstanta, podaci koji ne razlikuju dva broja i vrednost koja je svuda `null`.
- **Očekivanje iz istog koda:** `QuizSolvingQueryTests:167` i `GroupHuntPlayingQueryTests:69` računaju očekivanje preko `XpAwardDto.From`. To nije rupa, jer `LocationChallengeSolvingQueryTests:196` proverava konkretne vrednosti, ali bih i ovde upisao konkretne.
- **Novčići u nagradi:** svuda su jednaki XP-u, pa test ne bi primetio zamenu ta dva polja. Stare nagrade imaju 0 novčića, ali se takva ne može napraviti kroz konstruktor, pa ovo za sada samo beležim.
- **Tvoj primer sa ekipama:** potvrđen je na grani `origin/games/nastanak-ekipe`. `IsFollowed` je `false` za sve članove i u `TeamManagingQueryTests` i u `TeamFormingQueryTests`. Potreban je bar jedan član kog istraživač prati.

### Moguća greška u samom kodu
`Van baze znanja:` nisam našao zaštitu od istovremenih izmena napretka i ukupnog XP-a. Ako se odgovori na delimično rešen kviz pošalju dvaput u istom trenutku, oba zahteva mogu da dodele istu razliku. Novčići bi se tada upisali dvaput, a XP jednom. Ovo treba prvo potvrditi, a rešenje dogovoriti sa platformskim timom, jer uvodi nov obrazac.

Počeo bih od rupa 1 i 5, jer traže samo izmenu postojećih jediničnih testova, pa onda 2, za koju podaci već postoje. Rupe 3 i 4 menjaju početne podatke, pa ih uskladi sa sesijom koja radi na pričama.

## 3. Pitanje

> najvise me interesuje rupa 3, jer uskoro radim igranje price gde se novcici trose pa stanje vise nece biti isto kao xp, objasni mi detaljnije koju liniju bih mogla da pokvarim a da svi testovi prodju i sta bi igrac tada video, imam i ideju za resenje, umesto da u pocetnim podacima pravimo nalog koji u stvarnosti ne moze da nastane, da sacekamo Spend pa test otkljuca epizodu kroz api i onda proveri da je stanje manje za njenu cenu a da xp ostaje isti, da li je to bolje od tvog predloga i sta time gubimo dok trosenje ne postoji

## 3. Odgovor

Da, tvoje rešenje je bolje od mog, uz jednu dopunu: test otključavanja sam ne čuva liniju o kojoj govorimo, pa uz njega treba i test upita za stanje.

### Koja linija može da se pokvari
`CoinsQueries.cs:30`, u `GetMyBalanceAsync`:

```cs
// sada
var account = await _accountRepository.GetByTouristAsync(touristId)
    ?? await PreviewStartingAccountAsync(touristId);

// pokvareno: nalog se više ne čita
var account = await PreviewStartingAccountAsync(touristId);
```

`PreviewStartingAccountAsync` pravi privremeni nalog od ukupnog XP-a. Pokvarena verzija zato uvek vraća XP. U `CoinsQueryTests` stanje proveravaju tri testa, i sva tri bi po mom čitanju prošla:

| Test | Zašto prolazi |
|---|---|
| Istraživač sa nalogom (linija 19) | XP je 50 + 80 + 100 = 230, a nalog je takođe 230 |
| Ima XP, a nema nalog (linija 30) | Ionako se računa iz XP-a |
| Samo stari XP (linija 42) | Ionako se računa iz XP-a |

### Šta bi igrač video
Danas ništa, jer svaka dodela XP-a donosi isto toliko novčića. Kad stigne `Spend`, igrač sa 230 novčića otključa epizodu za 45:

- u bazi je stanje ispravno, 185
- na `/games` i na vrhu istorije i dalje piše 230, a u spisku ispod stoji −45
- posle još nekoliko otključavanja „Unlock“ može da izgleda dostupno, a server odbija jer nema dovoljno novčića

### Zašto je tvoja ideja bolja
Moj nalog sa 150 XP i 100 novčića danas ne može da nastane u aplikaciji. Test bi čuvao izmišljeno stanje, a tvoj proverava pravo pravilo: trošenje smanjuje stanje, a ne XP.

Dopuna je potrebna zbog pravila u `backend/AGENTS.md`: test šalje jedan HTTP zahtev, a posledicu komande čita iz baze. Test otključavanja zato ne prolazi kroz `/coins/balance`, pa bi pokvarena linija 30 ostala neprimećena. Predlažem dva integraciona testa:

1. **Komanda, tvoj test.** Otključa epizodu kroz API, pa u bazi proveri:
   - nalog ima jednu novu promenu, tačno −45
   - stanje je manje za 45
   - `TotalXp` je isti kao pre
2. **Upit, u `CoinsQueryTests`.** Početni podaci sadrže nalog koji je već trošio, napravljen kroz `Earn` pa `Spend`. `/coins/balance` vraća konkretan broj, npr. `185`, dok je XP istraživača 230.

Drugi test koristi stanje koje tada stvarno može da nastane, pa rešava tvoju zamerku. Za njega napravi novog istraživača, da ne menjaš podatke na koje se oslanjaju postojeći testovi.

### Šta gubimo dok trošenje ne postoji
Praktično ništa: dok su XP i novčići jednaki, ova greška nema vidljivu posledicu. Zato rupa 3 nije hitna danas, kako je moj redosled mogao da zvuči.

Rizik je da neko u međuvremenu pokvari liniju, a da se to vidi tek kad trošenje proradi. Zato oba testa treba da uđu **u isti PR kao `Spend`**, a ne naknadno.

### Šta dopisati u specifikaciju
U `games-igranje-price.md` već piše da otključavanje „skida tačno njenu cenu“. Nedostaju dve stvari:

- u tom testu: ukupan XP ostaje isti (P6 iz `games-novcici.md`)
- nova stavka: „Istraživač koji je trošio novčiće vidi stanje iz naloga, a ne svoj XP (integracioni; čuva P6 i P7 iz `games-novcici.md`)“

Hoćeš li da dopišem te dve stavke u `.workspace/specs/games-igranje-price.md`?

## 4. Pitanje

> da, dopisi obe stavke u games-igranje-price.md, samo taj fajl menjaj, i jos jedno pitanje, pomenuo si da bi se novcici upisali dvaput ako se odgovori na kviz posalju dva puta u istom trenutku, a xp samo jednom, objasni mi korak po korak kako se to desava i zasto se xp ne duplira a novcici da, i da li se isto moze desiti kad se novcici trose

## 4. Odgovor

Obe stavke su upisane u `.workspace/specs/games-igranje-price.md` (linije 171 i 172), ništa drugo nisam menjao.

### Kako nastaje duplikat
`Van baze znanja:` ovo se zove trka (engl. *race condition*). Do nje sam došao čitanjem koda, nisam je izazvao.

Primer: igrač ima 230 XP i 230 novčića, a na kvizu od 100 XP već ima 50. Tačni odgovori stižu dvaput, npr. iz dva otvorena taba. Dugme se tokom slanja isključuje, ali samo u svom tabu.

| Korak | Zahtev A | Zahtev B |
|---|---|---|
| 1. Čita iz baze | kviz 50, XP 230, nije rešen | isto, jer A još nije sačuvao |
| 2. Računa u memoriji | razlika 50, XP 280, promena +50 | razlika 50, XP 280, promena +50 |
| 3. Čuva | XP = 280, dodaje red +50 | XP = 280, dodaje još jedan red +50 |

Na kraju igrač ima **280 XP i 330 novčića**, uz dva pokušaja kviza. Provera „već rešen“ ne pomaže, jer oba zahteva gledaju stanje iz koraka 1.

### Zašto se XP ne duplira, a novčići da
- **XP je jedan broj koji se prepisuje.** Oba zahteva upisuju gotovu vrednost 280, pa drugi upis ništa ne menja.
- **Novčići su spisak promena.** Svaki zahtev dodaje svoj red, a stanje je njihov zbir.

XP zato nije bezbedniji, samo greši drugačije. Ako u istom trenutku stignu dve *različite* nagrade, +50 i +30, jedna može da se izgubi iz XP-a, dok će novčići biti tačni.

Za duplikat moraju već postojati napredak na kvizu, zapis o XP-u i nalog novčića. Ako neki od njih tek nastaje, jedinstveni indeks u bazi odbija drugi zahtev u celini.

### Da li se isto može desiti pri trošenju
- **Ista epizoda dvaput: ne, ako se dizajn sprovede kako piše.** Specifikacija (linija 113) traži da baza dozvoli samo jedno otključavanje po epizodi i da se cena skida u istoj transakciji. Drugi zahtev tada pada ceo, pa se ni −45 ne upisuje. Bez tog indeksa cena bi se skinula dvaput.
- **Epizode iz dve različite priče: da.** Sa 50 novčića i dve epizode po 45, oba zahteva vide 50 i oba prolaze, pa je stanje −40. To krši P5 („stanje nikad nije negativno“), ali je u specifikaciji već prihvaćeno kao redak slučaj.
- **Zarada i trošenje istovremeno:** stanje ostaje tačno, jer se oba reda samo dodaju.

Najvažnije za tvoj sledeći PR je da jedinstveni indeks za otključanu epizodu zaista postoji i da se sve čuva jednim `SaveChangesAsync`. Kviz nema takvu zaštitu, jer je više pokušaja dozvoljeno. Za njega bi trebalo da baza odbije upis ako se red u međuvremenu promenio, a to je nov obrazac, pa ga prvo dogovorite sa platformskim timom.
