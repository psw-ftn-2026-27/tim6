# Razgovor: analiza performansi modula Payment

Poruke su prenete iz zapisa sesije, zaključno sa zahtevom za arhiviranje. Pozivi i izlazi alata nisu uključeni. Naslovi unutar poruka spušteni su za dva nivoa, a apsolutne putanje do privremenih datoteka zamenjene su vezama ka datotekama u ovom direktorijumu. Skripte i rezultati merenja opisani su u [README.md](README.md).

## Korisnik

Želim da sprovedemo analizu performansi serverske aplikacije u modulu Payment, posebno upita i komandi koje se često pozivaju ili rade sa mnogo podataka, kao što su ponuda, korpa, zajednička kupovina i zakazani poslovi za popuste.

Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.

## Asistent (tok rada)

Prvo ću kratko pogledati kod modula i indeks baze znanja, da objašnjenje bude vezano za vaš konkretan slučaj.

## Asistent

Van baze znanja: osim N+1 problema (`1-takticki-obrasci.md`), lekcije ne pokrivaju performanse.

„Analiziraj performanse“ je preširoko jer ne kaže **šta raste** ni **šta je sporo**. Bez toga analiza lako sklizne u sitnice (`AsNoTracking`, keširanje), a promaši upite čija cena raste sa podacima. Zato za svaku operaciju treba pitati: *koliko posla radi kada podataka bude 100 puta više?*

#### Šta analizirati

Pregledao sam kod da bih pitanja vezao za vaš modul. Primeri su hipoteze iz čitanja koda, ništa nisam merio.

**1. Koliko podataka se učitava u odnosu na to koliko je potrebno?** Ovo je najvažnije pitanje.
- `Wallet` uvek učitava sve transakcije, plaćanja i prihode (`AutoInclude`), a za prikaz korpe treba samo stanje.
- Pošto se tri kolekcije spajaju u jednom upitu, redovi se **množe**: 50 transakcija × 50 plaćanja × 50 prihoda = 125.000 redova.
- Detalji otvorene zajedničke kupovine to rade za svakog učesnika, a kupovina i za novčanik autora, koji raste sa svakom prodajom.

**2. Da li baza može brzo da pronađe redove?** Porede se uslovi u upitima (`Where`, `OrderBy`) sa postojećim indeksima.
- Ponuda za proizvode traži aktivan popust kroz niz `ProductIds`, bez indeksa. Uz to prebrojava celu ponudu za svaku stranicu.
- `PurchaseTokens` ima indeks po kupcu, ali ne i po autoru (`OwnerId`), po kome se računa prodaja.

**3. Koliko puta se ide do baze u jednom zahtevu?** Fiksnih 5–6 upita je obično prihvatljivo. Problem je kada broj raste sa podacima (N+1).
- U Payment kodu koji sam pregledao nisam video upit u petlji.
- Social poziva `HasPurchasedAsync` u petlji (`ExperienceAuthoringQueries.cs:58`), pa vredi gledati i pozivaoce kontrakta.

**4. Koliki je obim jednog posla u pozadini?** Početak ili kraj popusta učitava **sve** korpe sa tim proizvodima i čuva ih odjednom.
- Meri se trajanje, memorija i broj izmenjenih redova.
- Poslovi se izvršavaju jedan po jedan, pa dug posao zadržava i poslove drugih modula.

**5. Šta se dešava pri istovremenom radu?** Na primer, korisnik menja korpu dok joj posao menja cene. Stavke su jedna JSON kolona i nema provere konkurentnosti, pa jedna izmena može da pregazi drugu. To je pre svega pitanje ispravnosti, ali duži poslovi povećavaju rizik.

#### Kako doći do pouzdanog zaključka

1. **Dogovoriti obim podataka**, npr. 10.000 proizvoda, 1.000 popusta, 50.000 korpi i autor sa 5.000 prodaja. Na početnim podacima će sve biti brzo.
2. **Izmeriti** broj upita, broj vraćenih redova, trajanje i plan izvršavanja (`EXPLAIN ANALYZE`).
3. **Rangirati** po učestalosti × ceni × rastu, pa menjati samo ono što merenje potvrdi.

**Van opsega** bih ostavio mikrooptimizaciju C# koda, keširanje i nove biblioteke, kao i opšti kvalitet koda.

#### Predlog zahteva za analizu

> Analiziraj ponudu, prikaz korpe, kupovinu, detalje i završetak zajedničke kupovine i poslove za početak i kraj popusta. Za svaku operaciju utvrdi: broj upita, koje podatke učitava a ne koristi, šta raste sa podacima i koji indeks nedostaje. Proveri hipoteze merenjem na [obim podataka] i priloži SQL i plan izvršavanja. Rangiraj nalaze po uticaju, odvoji izmereno od pretpostavljenog i za svaki predloži najmanju izmenu. Ne menjaj kod.

Dodao sam kupovinu jer učitava novčanike autora, pa je možda skuplja od same korpe.

Pre početka treba da odlučite koji obim podataka je za vas realan i koje vreme odziva je prihvatljivo. Ako nemate svoje brojke, predlažem obim iz koraka 1 i do 200 ms po zahtevu kao polaznu tačku. Da li vam to odgovara?

## Korisnik

Odgovara, sprovedi analizu po tom predlogu

## Asistent (tok rada)

Krećem. Kod u repozitorijumu ne menjam: merim nad zasebnom, privremenom bazom, a skripte držim van projekta. Prvo proveravam šta je dostupno od okruženja.

## Asistent (tok rada)

Radna aplikacija koristi port 5434, pa ću podići sopstveni Postgres kontejner i meriti kopiju koda u scratchpad-u. Treba mi još šema i pravila naplate.

## Asistent (tok rada)

Spor je bio `du` (računanje veličine foldera), koji mi i ne treba, pa ga gasim. Kopiju pravim iz git-a, bez build fajlova, a kontejner dižem paralelno.

## Asistent (tok rada)

Podaci su spremni. Latenciju merim uzastopno, jer bi paralelna merenja jedno drugom kvarila rezultate, ali u kraćim grupama.

## Asistent (tok rada)

Potvrđen je i izgubljen podatak pri istovremenom radu. Poslednje merenje, završetak grupe sa velikim autorom, prekinuo je moj vremenski limit, pa ga ponavljam posebno. Zatim skupljam prave planove izvršavanja.

## Asistent (tok rada)

Plan je opovrgao jednu moju ranije iznetu hipotezu. Ponuda koristi `Id = ANY("ProductIds")`, a taj oblik ne može da iskoristi GIN indeks, pa sam indeks tu verovatno ne pomaže. Zato proveravam i predložene izmene, i dalje samo u privremenoj kopiji i bazi.

## Asistent (tok rada)

Varijanta upita za ponudu je drastično brža, ali to vredi samo ako vraća iste rezultate. To proveravam, pa gasim svoj privremeni kontejner.

## Asistent

Analiza je završena i kod u repozitorijumu nije menjan. Granicu od 200 ms probijaju **novčanik, ponuda i poslovi za popuste**. Uz to sam potvrdio i grešku u ispravnosti: posao za popust može da obriše stavku koju je korisnik upravo dodao u korpu.

Merio sam prave aplikacione servise nad privremenom Postgres 17 bazom sa 10.000 proizvoda, 1.000 popusta, 50.000 korpi i autorima sa po 5.000 prodaja. Vremena su medijane za jednog korisnika, bez HTTP sloja i bez potvrde (commit) transakcije.

#### Izmereno

| # | Operacija | Uobičajen slučaj | Nepovoljan slučaj | Uzrok |
|---|---|---|---|---|
| 1 | Kupovina | 47 ms | **8.950 ms**, 500.026 redova, oko 520 MB | novčanik autora |
| 1 | Završetak zajedničke kupovine | 37 ms | **9.470 ms** | novčanik autora |
| 1 | Prikaz korpe | 10 ms | **2.070 ms**, 125.007 redova | novčanik kupca |
| 1 | Detalji zajedničke kupovine | 25 ms | **750 ms** | novčanici svih učesnika |
| 2 | Ponuda | 26 ms (prva strana) | **2.010 ms** (strana 400) | popust se traži za svaki preskočen proizvod |
| 2 | Ponuda sa filterom ili sortiranjem po popustu | **2.330–2.490 ms** | isto, već na prvoj strani | popust se traži za svih 9.500 proizvoda |
| 3 | Početak popusta | **434 ms** (50 korpi) | **10.720 ms** (25.000 korpi), 786 MB | čita sve korpe i menja ih jednu po jednu |
| 4 | Pregled prodaje | 93 ms | nije mereno | nema indeksa po `OwnerId` |

Nepovoljni slučajevi za novčanik:
- **Kupovina i završetak:** autor ima 10 uplata, 10 plaćanja i 5.000 prihoda.
- **Korpa:** kupac ima po 50 od svake stavke.
- **Detalji:** svaki od pet učesnika ima po 20 od svake stavke.

#### Nalazi i najmanje izmene

Van baze znanja: objašnjenja u nastavku (množenje redova, indeksi, istovremene izmene) nisu pokrivena lekcijama.

**1. Novčanik množi redove** (`WalletConfiguration.cs`, `AutoInclude`). Upit spaja transakcije, plaćanja i prihode, pa baza vraća sve njihove kombinacije.
- **Najmanja izmena:** `AsSplitQuery()` u `WalletRepository`. Korpa pada sa 2.070 na 26 ms, a kupovina sa 8.950 na 251 ms.
- **Cena:** više upita, pa korpa sa malim novčanikom raste sa 10 na 26 ms.
- **Za prikaz korpe je bolje** da baza izračuna samo stanje. Taj upit je trajao 2–7 ms.

**2. Ponuda za svaki proizvod čita celu tabelu popusta** (`ProductReadRepository.GetInOfferPageAsync`).
- **Najmanja izmena:** prvo izdvojiti aktivne popuste, pa ih spojiti sa proizvodima. Sve četiri varijante padaju na 21–38 ms, a svih 7 upoređenih strana dalo je isti rezultat.
- **Ispravka moje ranije pretpostavke:** indeks nad `ProductIds` ne pomaže, jer ga ovaj oblik upita ne koristi. Prebrojavanje obične ponude takođe nije problem (3 ms).

**3. Posao za popust pregleda sve korpe** (`CartRepository.GetWithAnyEntityAsync`). Samo pretraga traje oko 420 ms, čak i za 50 korpi.
- **Predlog, nije meren:** obrađivati korpe u grupama, npr. po 500. To smanjuje memoriju i trajanje zaključavanja, ali ne nužno i ukupno vreme.

**4. Indeks `PurchaseTokens(OwnerId, EntityId)`**: dva upita koja sam proverio padaju na 2–4 ms. Nizak prioritet, jer je pregled već ispod granice.

**5. Izgubljena izmena korpe, potvrđeno testom.** Posao je učitao korpu, korisnik je dodao stavku, a posao je zatim sačuvao staru listu. Stavka je nestala bez greške. Duži posao povećava verovatnoću, a rešenje je provera verzije reda pri čuvanju. Taj obrazac ne postoji u projektu, pa ga treba dogovoriti sa platformskim timom.

#### Šta nije provereno
- Ponašanje sa više istovremenih korisnika.
- Dvostruka naplata pri istovremenim kupovinama. Novčanik takođe nema proveru verzije, pa bih to sledeće testirao.
- Upit kojim se traže dospeli poslovi, jer pripada modulu Shared.

SQL i planovi izvršavanja su u privremenom folderu, pa ih sačuvajte ako vam trebaju:
- [planovi-ponuda-prodaja.txt](rezultati/planovi-ponuda-prodaja.txt) (ponuda i prodaja)
- [planovi-korpa-posao.txt](rezultati/planovi-korpa-posao.txt) (korpa i posao)

Predlažem da krenemo od nalaza 1 i 2: donose najviše, a ne diraju ni `Contracts` ni migracije. `AsSplitQuery()` nije opisan u vašim uputstvima, pa mi za njega treba vaša saglasnost.

Da li da uvedem `AsSplitQuery()` u `WalletRepository` i preuredim upit za ponudu u `ProductReadRepository`?

## Korisnik

Ne menjaj kod još. Objasni mi detaljnije nalaz 1: zašto spajanje tri kolekcije množi redove, na malom primeru. Uporedi tri rešenja: AsSplitQuery, uklanjanje AutoInclude, i upit koji iz baze čita samo stanje novčanika. Za svako reci šta dobijamo, šta gubimo i koje operacije bi se promenile.

## Asistent (tok rada)

Proveravam ko sve učitava novčanik i šta mu od njega treba, da poređenje bude tačno po operacijama.

## Asistent

#### Zašto se redovi množe

Van baze znanja: lekcije ne pokrivaju množenje redova ni `AsSplitQuery`.

Uzmimo novčanik sa 2 transakcije (T1, T2), 2 plaćanja (P1, P2) i 2 prihoda (S1, S2). To je 6 zapisa. Tri kolekcije su povezane samo sa novčanikom, ne i međusobno. Baza zato ne zna koje plaćanje ide uz koju transakciju, pa vraća **sve kombinacije**:

| Transakcija | Plaćanje | Prihod |
|---|---|---|
| T1 | P1 | S1 |
| T1 | P1 | S2 |
| T1 | P2 | S1 |
| T1 | P2 | S2 |
| T2 | P1 | S1 |
| T2 | P1 | S2 |
| T2 | P2 | S1 |
| T2 | P2 | S2 |

Dobijamo 2 × 2 × 2 = **8 redova** umesto 6 zapisa. Kod 50/50/50 to je 125.000 redova umesto 150 zapisa. Prazna kolekcija se računa kao 1, pa autor koji ima samo 5.000 prihoda dobija 5.000 redova.

EF Core posle ukloni duplikate, pa je stanje tačno. Zato se problem ne vidi u testovima, već samo u vremenu i memoriji.

#### Tri rešenja

##### A. `AsSplitQuery`: poseban upit za svaku kolekciju
- **Dobijamo:** zbir umesto proizvoda (50 + 50 + 50). Korpa je pala sa 2.070 na 26 ms, a menjaju se samo tri metode u `WalletRepository`.
- **Gubimo:** ima više odlazaka do baze, pa mala korpa raste sa 10 na 26 ms. Cela istorija se i dalje učitava, pa kupovina kod velikog autora ostaje na 251 ms, malo iznad granice. Ako se novčanik promeni između dva upita, učitano stanje može biti neusklađeno.
- **Menja se:** svaka operacija koja učitava novčanik, bez izmena u servisima.

##### B. Uklanjanje `AutoInclude`: kolekcije se učitavaju samo na zahtev
- **Dobijamo:** operacije kojima istorija ne treba više je ne učitavaju. Najvažniji je **novčanik autora**, jer mu se pri kupovini samo dodaje prihod. Isto važi za otvaranje novčanika, dopunu i uplatu administratora.
- **Gubimo:** sigurnost. Ako neko zaboravi da učita kolekciju, `Balance()` bez greške vraća **pogrešno stanje**. Potrebne su i dve vrste metoda, sa istorijom i bez nje.
- **Važno:** ovo samo po sebi ne rešava množenje. Gde treba stanje, trebaju sve tri kolekcije, pa je i tamo potreban A.
- **Menja se:** `WalletConfiguration`, `WalletRepository` i pozivi u kupovini, završetku grupe, dopuni i uplati. Nisam ga merio.

##### C. Upit koji vraća samo stanje
- **Dobijamo:** baza sabira i vraća jedan broj. Sam upit je trajao 2–7 ms, a prenos podataka ne raste sa istorijom. Obrazac već postoji u `WalletReadRepository.GetPageAsync`.
- **Gubimo:** formula za stanje postoji i u domenu i u upitu, pa se obe moraju menjati zajedno. Ta dupla formula već postoji zbog `GetPageAsync`.
- **Menja se:** prikaz korpe, a može i administratorski prikaz novčanika.
- **Ne odgovara za:** plaćanje, slanje poklon-kartice i otkazivanje transakcije. Tu pravilo o dovoljnom stanju treba da ostane u agregatu `Wallet`. Detalji zajedničke kupovine bi tražili i izmenu `CartCheckout`, jer on prima cele novčanike.

#### Preporuka

| Operacija | Rešenje |
|---|---|
| Prikaz korpe | **C** |
| Naplata kupcu, udeli, detalji i završetak grupe, poklon-kartice | **A** |
| Novčanik autora pri kupovini | **A** sada, **B** samo ako 251 ms nije prihvatljivo |

Krenuo bih sa **A + C**. A uklanja najveći problem malom izmenom, a C vraća brzinu korpi, koja se verovatno najčešće otvara. B bih odložio, jer uvodi mogućnost tihe greške u radu sa novcem.

Za A i dalje treba dogovor sa platformskim timom, jer `AsSplitQuery` nije među obrascima u uputstvima.

## Korisnik

Sačuvaj kao markdown dokument ovu konverzaciju u direktorijum `docs/analysis/matejmilankov`. Ako je usput generisan interesantan propratni sadržaj (npr. prototipovi ili skripte za analizu), sačuvaj njih odvojeno.

Na kraju formiraj commit na grani analysis/matejmilankov i uradi push. Zatim ispiši ovde u konzolu punu adresu commita na centralnom repozitorijumu. Primer: https://github.com/Clean-CaDET/tutor/commit/9d3f671042e91bda63e20dfdbe9c31204f9d6b12
