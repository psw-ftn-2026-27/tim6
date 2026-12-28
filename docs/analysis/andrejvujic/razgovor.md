# Razgovor o analizi performansi servera

Javne poruke iz ove niti, zaključno sa korisničkim zahtevom za arhiviranje. Izlazi alata nisu uključeni. Veze ka datotekama prilagođene su položaju ovog dokumenta u repozitorijumu.

## Korisnik

Želim da sprovedemo analizu performnansi serverske aplikacije.\
\
Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.\
Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.\

## Asistent (tok rada)

Pogledaću indeks nastavnih materijala i izdvojiti konkretne dimenzije analize performansi koje imaju smisla za ovu serversku aplikaciju.

## Asistent

Van baze znanja:

Za dobru analizu performansi prvo treba odrediti **koje korisničke radnje merimo**. Za ovaj projekat to bi, na primer, bili pregled ture, učitavanje izazova, prikaz društvenog sadržaja i kupovina. Svaka može imati drugačiji uzrok usporenja, pa opšta ocena „server je spor” ne bi mnogo pomogla.

Predlažem da analiza obuhvati pet stvari:

1. **Uslove merenja:** broj istovremenih korisnika, količinu podataka u bazama i okruženje u kom server radi. Rezultat bez tih uslova teško je protumačiti ili ponoviti.
2. **Odziv i pouzdanost:** koliko traje tipičan zahtev, koliko traju najsporiji zahtevi, koliko zahteva server obradi i da li pod opterećenjem raste broj grešaka.
3. **Put sporog zahteva:** vreme provedeno u aplikacionom kodu, PostgreSQL upitima, Neo4j upitima i pozivima između modula. Cilj je da se pronađe stvarno usko grlo.
4. **Potrošnju resursa:** procesor, memoriju, niti i konekcije ka bazama. To pomaže da razlikujemo spor upit od servera koji ostaje bez kapaciteta.
5. **Promenu sa rastom opterećenja:** da li odziv raste postepeno ili naglo posle određenog broja korisnika, i gde je ta granica.

Praktičan rezultat analize treba da bude **kratka lista izmerenih uskih grla**, za svako sa scenarijem, dokazom i procenom koliko bi njegovo rešavanje pomoglo. Prvi korak je izbor nekoliko važnih radnji i realističnog opterećenja; tek zatim ima smisla pregledati kod i optimizovati ga.

## Korisnik

Da li mislis da je bolje uraditi test nekog manjeg dijela aplikacije, npr. izabrati par kontrolera ili cak par akcija, ili sagledati kod i identifikovati potencijalno spore dijelove pa ih isprobati?

## Asistent

Van baze znanja:

Najbolji pristup je **kombinacija, tim redosledom**: kratko pregledati kod da se izaberu kandidati, pa ih izmeriti. Sam pregled koda otkriva sumnje, ali ne dokazuje šta je sporo.

Ne bih birao kontrolere samo zato što ih je lako izdvojiti. Izabrao bih **3–5 konkretnih akcija** koje su važne korisnicima ili imaju razlog da budu zahtevne: rade više upita, vraćaju mnogo podataka, koriste Neo4j ili pozivaju drugi modul. Za svaku bih proverio odziv pri realističnoj količini podataka i većem broju istovremenih zahteva.

Zatim bih detaljnije istražio samo akcije kod kojih merenje pokaže problem. Tako analiza ostaje dovoljno mala za studentski projekat, a izbor nije proizvoljan.

## Korisnik

U redu. Ja bih vise volio da se fokusiramo na 2 konkretne stvari: veci broj sekvencijalnih upita ka Postgres-u i ucitavanje/obrada velike kolicine podataka u memoriji.

## Asistent

Van baze znanja:

To je dobar, jasan obuhvat. Analizu bih sveo na ove dve hipoteze:

| Problem | Šta tražimo u kodu | Kako potvrđujemo |
|---|---|---|
| Mnogo sekvencijalnih PostgreSQL upita | Upit unutar petlje, učitavanje povezanih podataka za svaki rezultat ponaosob, više uzastopnih upita za jednu akciju | Broj upita i ukupno vreme rada baze za jedan zahtev, uz rast broja podataka |
| Previše podataka u memoriji | `ToList` pre filtriranja ili straničenja, učitavanje celih agregata za prikaz malog dela, grupisanje i sortiranje velikih kolekcija u aplikaciji | Količina učitanih podataka, potrošnja memorije i vreme obrade za isti zahtev |

Prvo bih pronašao nekoliko akcija sa tim obrascima, pa izmerio kako se ponašaju na malom i većem skupu podataka. **Prioritet bi dobile one kod kojih broj upita ili utrošena memorija rastu zajedno s brojem zapisa.** Nalaz iz samog koda označili bismo kao sumnju dok ga merenje ne potvrdi.

## Korisnik

U redu. Odabrao sam ove dvije kategorije zato sto pretpostavljam da postoje u aplikaciji. Da li postoje jos neke druge, slicne, "greske" koje bi mogle da uticu na performanse aplikacije? Najvise me zanimaju stvari koje su naizgled brze, jer imamo malo podataka.

## Asistent

Van baze znanja:

Da. Pored tvoje dve kategorije, najviše bih pazio na ove probleme koji se često ne vide dok je baza mala:

| Mogući problem | Zašto sada deluje brzo | Šta bi ga otkrilo |
|---|---|---|
| **Filtriranje ili sortiranje bez odgovarajućeg indeksa** | Pregled nekoliko desetina redova je jeftin | Vreme upita naglo raste kad tabela dobije mnogo redova |
| **Lista bez ograničenja veličine** | Trenutno vraća malo rezultata | Odgovor i vreme prenosa rastu sa svim zapisima, čak i ako korisnik vidi samo prvi deo |
| **Ponovljena obrada istih podataka** | Malo ponavljanja se ne primećuje | U jednoj akciji se isti podaci više puta računaju, mapiraju ili čitaju |
| **Spor rad tek pri više korisnika** | Jedan zahtev prolazi brzo | Istovremeni zahtevi čekaju na konekciju, zaključanu bazu ili zauzetu serversku nit |

Za početnu analizu bih zadržao tvoje dve kategorije kao **glavni fokus**, a ove četiri koristio kao kratku kontrolnu listu dok gledamo odabrane akcije. Posebno je važno meriti sa više podataka: brzo izvršavanje nad praznom ili malom bazom nije dokaz da će ista akcija ostati brza.

## Korisnik

Da li je ovo dovoljno da zapocnemo analizu?

## Asistent (tok rada)

Da, dovoljno je da počnemo. Krenuću od serverskih akcija i njihovih upita, pa izdvojiti mesta gde broj PostgreSQL upita ili količina podataka u memoriji mogu da rastu. Zatim ću proveriti koje nalaze možemo potvrditi merenjem.

## Asistent (tok rada)

Prvi pregled već pokazuje jednog jasnog kandidata: upit za ture o kojima autor može da piše proverava kupovinu za svaku završenu turu zasebno. Proveriću da li svaka provera zaista ide do PostgreSQL-a, pa ću izabrati i jedan upit koji učitava veći skup podataka u memoriju.

## Asistent

Da. Već sam započeo pregled koda i našao po jednog konkretnog kandidata za obe kategorije:

- [Ture otvorene za pisanje](../../../backend/Modules/Social/Social.Application/ExperienceAuthoring/ExperienceAuthoringQueries.cs#L50): za svaku završenu turu redom proveravaju kupovinu; [svaka provera izvršava PostgreSQL upit](../../../backend/Modules/Payment/Payment.Infrastructure/Persistence/PurchaseTokens/PurchaseTokenReadRepository.cs#L26).
- [Predlog plana igre](../../../backend/Modules/Games/Games.Application/GamePlanning/PlanSuggestionLoader.cs#L33): učitava sve objavljene kvizove i lokacijske izazove, pa bira kandidate u memoriji. Veličina tog skupa može da raste.

Ovo su **potvrđeni obrasci u kodu, ali još nisu izmerena uska grla**. Lokalno merenje zasad blokira nedostajući `NEO4J_PASSWORD` u Compose konfiguraciji. Nismo menjali kod.

## Korisnik

Oba prijavljena problema imaju smisla. Prvi je prakticno rezultat "lose" dizajniranog API-a za Payment modul. Relativno lako ga je moguce rijesiti. Payment modul bi mogao da ponudi metodu za grupni upit gdje se prosljedjuje lista ID-eva, na taj nacin bi detalji Payment modula ostali sakriveni iza kontrakta, a drugi moduli bi mogli kroz jedan upit ka bazi dobiti sve informacije koji im trebaju. Drugi problem je takodje validan. Jedini problem je to sto nije u pitanju klasicno filtriranje. Postoji nekakva "domenska" logika kojom se vrsi odabir igara koje ce uci u plan. Nisam siguran kako bi ovo moglo da se unaprijedi, a da pri tome domenska logika ostane u domenskom sloju (domenskom servisu).

## Asistent (tok rada)

Slažem se za Payment: grupna provera bi smanjila broj upita, a podaci o kupovinama bi i dalje ostali iza njegovog kontrakta. Za plan igre pogledaću tačno koje uslove domenski servis primenjuje, da razdvojimo šta baza može da suzi od odluke koju mora da zadrži domen.

## Asistent

Da, grupna provera kupovina odgovara granici modula: Social pita Payment kroz njegov kontrakt, a Payment sam odlučuje kako će proveriti listu ID-eva. Pošto je `Contracts` javna površina modula, tu promenu bi trebalo dogovoriti s timom koji ga poseduje pre izmene.

Za plan igre **domenski servis može da zadrži konačnu odluku**. Lekcija o domenskom servisu upravo razdvaja učitavanje podataka od primene pravila: aplikacioni sloj pribavlja kandidate, a [domenski servis](../../../docs/knowledge-base/server/2-arhitektura-modula/1-domenski-sloj/5-domenski-servis.md) odlučuje na osnovu njih.

Van baze znanja:

Ovde bih prvo smanjio *skup kandidata*, bez premeštanja pravila za sastavljanje plana:

- PostgreSQL može da vrati samo izazove traženih tema i da izostavi već rešene ili eksplicitno isključene izazove.
- Može se razmotriti i širi geografski okvir oko rute, ali on mora da obuhvati **svaki** izazov koji bi domen smatrao dovoljno bliskim. Domenski `Route.IsNear` ostaje konačna provera.
- `GamePlanner` i dalje određuje redosled, proverava trajanje i bira izazove koji ulaze u plan.

To nije bezuslovno poboljšanje: dodatni uslovi u upitu donose složenost. Prvo bih izmerio koliko se kandidata danas učita, koliko ih prođe `IsCandidateFor` i koliko traje učitavanje naspram planiranja. Ako je većina kandidata odbačena, sužavanje pri čitanju ima jasan smisao.

## Korisnik

Okej. Fokusirao bih se na detaljnije istrazivanje SuggestAsync metode.

## Asistent (tok rada)

Detaljnije ću ispratiti `SuggestAsync` od HTTP akcije do PostgreSQL upita i domenskog algoritma. Proveriću i druga mesta koja koriste isto učitavanje, jer bi eventualna promena tog metoda mogla da utiče i na njih.

## Asistent (tok rada)

Našao sam važnu razliku: `SuggestAsync` ne pravi upit za svaki izazov. Poziva dva upita koja učitavaju sve objavljene kandidate, a zatim ih domenski servis filtrira i bira plan. Proveravam još koje promene mogu da sačuvaju isti rezultat i gde bi trebalo meriti trošak.

## Asistent

Detaljniji pregled pokazuje da je problem u `SuggestAsync` pre svega **veličina skupa kandidata**, a ne upit za svaki izazov.

[PlanSuggestionLoader](../../../backend/Modules/Games/Games.Application/GamePlanning/PlanSuggestionLoader.cs#L33) učitava sve objavljene kvizove i lokacijske izazove sa trajanjem, pretvara ih u rečnik i listu, pa tek onda poziva [GamePlanner](../../../backend/Modules/Games/Games.Domain/GamePlanning/GamePlanner.cs#L9). Upiti već vraćaju samo polja potrebna za plan; provera da li je izazov rešen nalazi se u projekciji upita, a ne u zasebnoj petlji.

Van baze znanja:

Vidim tri mesta koja vredi meriti odvojeno:

1. **Učitavanje:** koliko redova vrate [upit za kvizove](../../../backend/Modules/Games/Games.Infrastructure/Persistence/Quizzes/QuizReadRepository.cs#L66) i [upit za lokacijske izazove](../../../backend/Modules/Games/Games.Infrastructure/Persistence/LocationChallenges/LocationChallengeReadRepository.cs#L48), i koliko to traje.
2. **Odbacivanje kandidata:** koliko učitanih izazova otpada zbog teme, rešenosti, isključenog ID-a ili udaljenosti od rute.
3. **Sastavljanje plana:** [GamePlanner](../../../backend/Modules/Games/Games.Domain/GamePlanning/GamePlanner.cs#L24) za svakog bliskog kandidata ponovo proverava trajanje cele dotad izabrane rute. Ako mnogo izazova prođe početni filter, i ovaj deo može postati skup.

Najbezbedniji prvi kandidat za poboljšanje je da upiti vrate samo tražene teme i nerešene izazove, dok `GamePlanner` **zadrži iste provere i konačan izbor**. Geografsko sužavanje bih razmatrao tek posle merenja: mora garantovano da zadrži sve izazove koje `Route.IsNear` prihvata. Obično straničenje nije prikladno, jer izazov na kasnijoj strani može da uđe u plan.

Važna granica izmene: `LoadPublishedAsync` koriste i prikaz aktivnog plana i obračun plana. Njegovo globalno sužavanje promenilo bi njihovo ponašanje, pa bi eventualni uži upit trebalo vezati za predlaganje plana.

Ovo je nalaz iz koda, bez merenja trajanja ili memorije. Lokalni Compose se trenutno ne pokreće bez `NEO4J_PASSWORD`, tako da još ne mogu da tvrdim koji od ova tri troška dominira.

## Korisnik

Hajde da probamo. Ubacio sam neo4j password u .env.

## Asistent (tok rada)

Proveriću da li se lokalno okruženje sada pokreće, pa izmeriti `SuggestAsync` na postojećim podacima. Ako je skup premali da pokaže problem, jasno ću odvojiti ono što merenje potvrđuje od onoga što za sada vidimo samo u kodu.

## Asistent (tok rada)

Docker okruženje trenutno nema pokrenutih servisa. Pokrenuću backend i servise od kojih zavisi; frontend nije potreban za ovo merenje.

## Asistent (tok rada)

Neo4j slika se još preuzima, pa backend nije spreman za pozive. Dok čekamo, pripremio sam merenje za dve odvojene faze: koliko kandidata vraćaju upiti i koliko traje ceo zahtev za predlog plana. Kod ne seje veliki broj izazova u razvojnu bazu, pa će rezultat na postojećim podacima biti početna vrednost, ne test rasta.

## Asistent (tok rada)

Neo4j se zaustavio jer je u `.env` postavljena vrednost `neo4j`, koju odbija kao podrazumevanu lozinku. Zameniću samo tu lokalnu vrednost nasumičnom lozinkom i ponovo pokrenuti servis.

## Asistent (tok rada)

Backend sada radi, ali u lokalnoj bazi trenutno nema nijednog kviza ni lokacijskog izazova. Zahtev nad praznim skupom ne bi proverio problem koji istražujemo. Pripremiću izolovan probni skup podataka, kako merenje ne bi menjalo postojeće podatke aplikacije.

## Asistent (tok rada)

Provera šeme je otkrila da pokrenuti backend koristi stariju Docker sliku: tabela još nema polja za temu i trajanje koja postoje u trenutnom kodu. Obnoviću sliku iz ovog repozitorijuma pre merenja, da rezultati zaista važe za `SuggestAsync` koji analiziramo.

## Asistent (tok rada)

Izolovani backend je spreman. Početni zahtev nad praznim skupom traje oko 5 ms. Sada ću dodati probne izazove u odvojenu bazu i ponoviti isti zahtev pri većem broju kandidata; probni podaci neće ući u postojeću razvojnu bazu.

## Asistent (tok rada)

Merenja sa 1.000, 5.000 i 10.000 probnih izazova nisu pokazala jasan rast vremena: vrednosti se preklapaju, što može biti posledica keša i kratkog trajanja zahteva. Uradiću još jednu, znatno veću probu da proverim da li učitavanje svih kandidata tada postaje vidljivo; taj broj neću predstavljati kao očekivano opterećenje aplikacije.

## Asistent (tok rada)

Velika proba pokazala je jasniji obrazac: sa 100.000 kandidata medijana je oko 130 ms. Gotovo isto traje i ruta koja ne prihvata nijedan izazov, pa je u ovom eksperimentu glavni trošak učitavanje i priprema svih kandidata, a ne izbor plana u domenskom servisu. Sada ću ukloniti privremenu bazu i backend i vratiti lokalne servise u prethodno stanje.

## Asistent

Probao sam `SuggestAsync` nad odvojenom bazom sa sintetičkim izazovima. Svako merenje je medijana 12 zahteva, posle tri zagrevanja.

| Broj izazova | Medijana odgovora |
|---:|---:|
| 0 | 4,8 ms |
| 1.000 | 14,9 ms |
| 5.000 | 18,6 ms |
| 10.000 | 13,3 ms |
| 100.000 | 133,6 ms |

Van baze znanja:

Na 100.000 izazova, zahtev za rutu **bez ijednog bliskog izazova** trajao je 123,4 ms. To snažno upućuje da je u ovoj probi glavni trošak učitavanje i priprema svih kandidata, a ne domenski izbor plana. Vrednosti do 10.000 se preklapaju, pa iz njih ne bih izvlačio zaključak o trendu. Potrošnju memorije nisam direktno merio.

Sledeći smislen korak je probati **konzervativno geografsko sužavanje upita**, uz `Route.IsNear` kao konačnu domensku proveru. U probnim podacima svi izazovi su iste teme i nerešeni, a 99% je daleko od rute; filter po temi ovde ne bi smanjio skup.

Privremenu bazu sam uklonio i servise zaustavio. Nema izmena u praćenim datotekama. Lokalnu Neo4j lozinku u `.env` zamenio sam važećom nasumičnom vrednošću; pokretanje obnovljenog backenda je takođe primenilo postojeće migracije na razvojnu bazu.

## Korisnik

`SuggestAsync` učitava sve objavljene kvizove i lokacijske izazove koji imaju temu i trajanje, bez filtriranja po traženoj temi ili ruti. Nad 100.000 sintetičkih izazova medijana celog HTTP zahteva bila je 133,6 ms; za rutu bez bliskih izazova 123,4 ms. Potrošnja memorije i vreme samog `GamePlanner.Suggest` nisu mereni zasebno.

Van baze znanja:

Za očekivani broj izazova nema dovoljno dokaza da je optimizacija sada potrebna. Ako kasnije bude potrebna, repozitorijum može da suzi kandidate po temi i rešenosti, dok `GamePlanner` zadržava konačnu domensku odluku. Postojeći `LoadPublishedAsync` koriste i drugi slučajevi korišćenja, pa bi za predlaganje plana trebalo razmotriti zaseban uži upit.

## Asistent

Da, ovo je precizniji zaključak. Merenje pokazuje rast vremena na velikom sintetičkom skupu, ali ne dokazuje da je optimizacija potrebna pri očekivanom broju izazova niti izdvaja trošak `GamePlanner.Suggest`. Usvajam tvoj tekst kao zaključak ove analize.

## Korisnik

Da li postoji jos nesto sto nismo pogledali?

## Asistent

Da. U okviru `SuggestAsync` ostale su tri važne nepoznanice.

Van baze znanja:

1. **Očekivan broj izazova.** Proba sa 100.000 redova pokazuje šta se dešava pri velikom skupu, ali ne govori koliko je taj scenario verovatan.
2. **Potrošnja memorije i vreme `GamePlanner.Suggest`.** Merili smo ceo HTTP zahtev, pa ne možemo tačno raspodeliti trošak između učitavanja, pravljenja objekata i domenskog algoritma.
3. **Ponašanje pri istovremenim zahtevima.** Jedan zahtev može biti prihvatljiv, a više njih može istovremeno učitavati iste velike skupove.

Najpre bih utvrdio očekivani broj objavljenih izazova. Ako je on relativno mali, sadašnja analiza je verovatno dovoljna i nema razloga da uvodimo složeniji upit.

## Korisnik

Mislio sam na ostatak projekta. Kakvo je stanje sa indeksima? Gdje sve imamo indeks, gdje ga nemamo, a potencijalno bi trebalo da imamo.

## Asistent (tok rada)

Razumem — proširiću pregled na PostgreSQL indekse u celom backendu. Popisaću postojeće indekse po modulima, zatim ih uporediti sa filterima, spajanjima i sortiranjem u upitima, pa izdvojiti samo predloge za koje u kodu postoji konkretan razlog.

## Asistent (tok rada)

Katalog baze potvrđuje da moduli imaju dosta indeksa za jedinstvenost i pristup po ID-u. Sledeće proveravam upite koji polaze od druge kolone ili redovno traže „najnovije“ zapise — tu postojeći složeni indeks često ne pomaže dovoljno.

## Asistent (tok rada)

Lokalna baza potvrđuje 52 dodatna PostgreSQL indeksa uz indekse primarnih ključeva. Našao sam nekoliko konkretnih nepokrivenih obrazaca, ali tabele koje ih koriste trenutno imaju vrlo malo redova ili su prazne. Zato ću ih prikazati kao kandidate za proveru pri rastu podataka, ne kao potvrđene probleme.

## Asistent

Da — pregledao sam indekse u celom backendu, u EF konfiguracijama i u lokalnom PostgreSQL katalogu. Baza ima **52 dodatna indeksa**, uz indekse primarnih ključeva.

Van baze znanja:

| Modul | Postojeći dodatni indeksi |
|---|---|
| Exploration (8) | poruke po razgovoru i vremenu; učesnici razgovora; kontekst razgovora; ključne tačke po turi; odgovori po upitniku i turisti; aktivno izvršavanje po turisti; preference po turisti; recenzije po turi i turisti |
| Games (10) | napredak po izazovu i turisti; iskustvo igrača; aktivni plan; stanice i skrivene tačke po roditeljskom zapisu; učesnici izazova; pokušaji lokacijskog izazova; predlozi mesta po autoru i povezani zapis u banci mesta |
| Identity (7) | uglavnom indeksi koje postavlja ASP.NET Identity, uključujući normalizovane email adrese i korisnička imena |
| Payment (10) | korpa i novčanik po korisniku; kupon po kodu; poklon kartice po pošiljaocu i primaocu; proizvod po ID-u stavke koju prodaje; kupovina po korisniku i stavci; zapisi novčanika po novčaniku |
| Shared (6) | pozicija i podešavanja po korisniku; slika po imenu; obaveštenja po primaocu i vremenu ili statusu čitanja; zakazani posao po nazivu i ID-u stavke |
| Social (11) | poruke i učesnici razgovora; članovi po klubu; komentari i glasovi po blogu; zahtevi za praćenje; iskustva i kolekcije po autoru i turi; odbačene preporuke |

**Najkonkretniji kandidati koji trenutno nemaju odgovarajući indeks:**

| Upit | Šta nedostaje |
|---|---|
| [Shared: dospeli poslovi](../../../backend/Shared/Shared.Infrastructure/Persistence/Jobs/ScheduledJobReadRepository.cs#L18) | Traži i sortira po `Status` i `ScheduledFor`; postojeći indeks počinje sa `JobName` i `EntityId`. |
| [Games: napredak korisnika](../../../backend/Modules/Games/Games.Infrastructure/Persistence/ChallengeProgresses/ChallengeProgressReadRepository.cs#L22) | Upiti polaze od `TouristId`, dok postojeći složeni indeks počinje sa `ChallengeId`. |
| [Payment: prodaja autora i broj prodatih stavki](../../../backend/Modules/Payment/Payment.Infrastructure/Persistence/PurchaseTokens/PurchaseTokenReadRepository.cs#L31) | Postojeći indeks `(UserId, EntityId)` ne pokriva dobro upite po `OwnerId`, odnosno po `EntityId` i datumu kupovine. |
| [Social: priče autora](../../../backend/Modules/Social/Social.Infrastructure/Persistence/Stories/StoryReadRepository.cs#L22) | `Stories` nema dodatni indeks, a više upita filtrira po autoru i sortira ili ograničava po vremenu objave. |
| [Exploration: objavljene ture](../../../backend/Modules/Exploration/Exploration.Infrastructure/Persistence/Tours/TourReadRepository.cs#L19) | `Tours` nema dodatni indeks za listu po autoru niti za objavljene ture poređane po vremenu objave. |

Slični, ali niži prioritet su javne liste [blogova](../../../backend/Modules/Social/Social.Infrastructure/Persistence/Blogs/BlogReadRepository.cs#L22) i [proizvoda](../../../backend/Modules/Payment/Payment.Infrastructure/Persistence/Products/ProductReadRepository.cs#L17), kao i pronalaženje razgovora po [korisniku koji učestvuje](../../../backend/Modules/Social/Social.Infrastructure/Persistence/Conversations/ConversationReadRepository.cs#L13).

Ovo su **kandidati na osnovu oblika upita**, ne potvrđena uska grla. Relevantne lokalne tabele su trenutno uglavnom prazne, pa bi PostgreSQL s pravom mogao da izabere pregled cele tabele. Ne bih dodavao sve navedene indekse unapred: za izabrani slučaj prvo treba imati reprezentativan broj redova i proveriti plan upita. Nisam menjao kod ni migracije; PostgreSQL sam ponovo zaustavio.

## Korisnik

Naredni korak je da za nekoliko najvažnijih upita pripremi reprezentativan broj i raspodelu redova, pa proveri `EXPLAIN (ANALYZE, BUFFERS)` i vreme celog zahteva. Sekvencijalni prolazak sam po sebi nije dokaz problema; indekse treba predlagati tek kada merenje pokaže stvaran trošak. Posebno proveriti `Shared.ScheduledJobs`: pozadinski izvršilac čita dospele poslove svakih pet sekundi, a uspešno izvršeni poslovi se trenutno ne brišu.

## Asistent (tok rada)

Krenuću sa tri upita: čitanjem dospelih `ScheduledJobs`, napretkom igrača u Games i pregledom prodaje u Payment. Pripremiću odvojenu probnu bazu i za svaki zabeležiti plan upita, čitanja stranica i vreme odgovarajućeg HTTP zahteva ili ciklusa pozadinskog izvršioca.

## Asistent

Imate li okvirnu procenu broja redova posle duže upotrebe: zakazani/izvršeni poslovi, napreci igrača i kupovine? Ako nemate, mogu koristiti jasno označene probne scenarije od nekoliko desetina hiljada redova po tabeli.
- Nemamo procenu; koristi probne scenarije
- Imamo procenu; napisaću brojeve

## Korisnik (odgovor na pitanje)

Nemamo procenu; koristi probne scenarije

## Asistent (tok rada)

Pošto nemamo procenu budućeg obima, koristiću jasno označen probni scenario: mnogo završenih poslova uz mali broj zakazanih, napretke raspodeljene među mnogo igrača i kupovine raspodeljene među autorima. To će pokazati kako upiti reaguju na rast, bez tvrdnje da su ti brojevi prognoza za projekat.

## Asistent (tok rada)

Probni skup je definisan ovako: 100.000 završenih i 100 budućih zakazanih poslova; 50.000 napredaka raspodeljenih među igračima; 50.000 kupovina raspodeljenih među autorima. Za mereni nalog to daje oko 50 završenih izazova i 500 prodaja. Svi redovi idu u odvojenu bazu.

## Asistent (tok rada)

HTTP zahtevi su na probnom skupu i dalje kratki: medijana je oko 8 ms za završene izazove i 13 ms za pregled prodaje. Sada proveravam stvarne SQL planove i broj pročitanih stranica, jer samo vreme odgovora još ne govori da li bi indeks doneo merljivu korist.

## Asistent (tok rada)

Planovi su pokazali različite ishode. `ScheduledJobs` već koristi postojeći delimični indeks i pri 100.000 završenih poslova proverava samo 100 zakazanih; ovaj upit je trajao oko 0,1 ms. Games i Payment, međutim, prolaze kroz desetine hiljada redova da izdvoje podatke jednog korisnika ili autora. Probaću dva indeksa samo u odvojenoj bazi i ponoviti i SQL i HTTP merenje.

## Asistent (tok rada)

Sa probnim indeksima PostgreSQL čita znatno manje stranica, a medijane celih zahteva pale su sa 8,3 na 3,0 ms za Games i sa 13,3 na 4,5 ms za Payment. Da proverim da razlika nije samo posledica zagrejanog keša, ukloniću probne indekse u izolovanoj bazi i ponoviti zahteve još jednom.

## Asistent (tok rada)

Kontrolno ponavljanje je vratilo vremena blizu početnih, što podržava da su razliku napravili probni indeksi. Za `ScheduledJobs` postoji još jedno važno čitanje: administratorska lista uspešnih poslova. Pošto se uspešni redovi čuvaju, proveriću i taj zahtev pre završnog zaključka.

## Asistent (tok rada)

`ScheduledJobs` ima važnu razliku: čitanje dospelih poslova ostaje brzo, ali administratorska lista uspešnih poslova sada traje oko 272 ms. Ona za svaki istorijski red proverava datum pokušaja u JSON polju. Proveriću njen SQL plan i da li običan indeks nad statusom i vremenom zaista pomaže, pre nego što ga predložim.

## Asistent (tok rada)

Rezultat za uspešne poslove je drugačiji od rezultata za polling. Administratorski zahtev proverava JSON pokušaje za približno 100.000 redova i traje oko 270 ms; probni indeks nad statusom i vremenom nije uklonio taj trošak. Ne bih predlagao taj indeks. Završavam uklanjanjem probne baze i servisa, pa ću sažeti šta je merenje potvrdilo.

## Asistent

Izmerio sam tri slučaja u **odvojenoj probnoj bazi**. Pošto nemamo procenu budućeg obima, brojevi su stres scenario, ne prognoza. HTTP vremena su medijane 20 zagrejanih zahteva; vremena iz `EXPLAIN (ANALYZE, BUFFERS)` su pojedinačna izvršavanja SQL-a.

Van baze znanja:

| Slučaj i probni podaci | Nalaz |
|---|---|
| [Čitanje dospelih poslova](../../../backend/Shared/Shared.Infrastructure/Persistence/Jobs/ScheduledJobReadRepository.cs#L18): 100.000 uspešnih, 100 budućih | PostgreSQL **već koristi delimični indeks** koji sadrži samo zakazane poslove. Upit je trajao oko **0,1 ms**; u logu pozadinskog izvršioca uglavnom 1–4 ms. Novi indeks za ovaj upit nije opravdan. |
| [Završeni izazovi igrača](../../../backend/Modules/Games/Games.Infrastructure/Persistence/ChallengeProgresses/ChallengeProgressReadRepository.cs#L22): 50.000 napredaka, 50 za merenog igrača | Bez probnog indeksa plan je pregledao 50.000 napredaka; SQL **14,8 ms**, HTTP **8,3 ms**. Sa probnim indeksom po `TouristId` za rešene izazove: SQL **2,6 ms**, HTTP **3,0 ms**. Posle uklanjanja indeksa HTTP se vratio na **8,8 ms**. |
| [Pregled prodaje autora](../../../backend/Modules/Payment/Payment.Application/SalesOverview/SalesOverviewQueries.cs#L19): 50.000 kupovina, 500 za merenog autora | HTTP je pao sa **13,3 na 4,5 ms** uz probni indeks `(OwnerId, EntityId)`; posle uklanjanja vratio se na **13,7 ms**. Indeks je pomogao upitima za prodate stavke, broj kupaca i neprodate proizvode. |

Zadržavanje uspešnih poslova **ne usporava značajno petosekundno čitanje dospelih poslova** u ovom scenariju. Usporava drugi slučaj: [administratorska lista uspešnih poslova](../../../backend/Shared/Shared.Infrastructure/Persistence/Jobs/ScheduledJobReadRepository.cs#L27) trajala je oko **272 ms**, jer proverava datum pokušaja u JSON polju za približno 100.000 redova. Probni indeks nad statusom i vremenom nije uklonio taj trošak, pa ga ne predlažem.

Games i Payment indeksi su **kandidati potkrepljeni merenjem pri navedenom obimu**, ali još ne znamo da li će aplikacija dostići taj obim. Nisam menjao kod ni migracije. Probnu bazu sam uklonio i servise zaustavio.

## Korisnik

Sačuvaj kao markdown dokument ovu konverzaciju u direktorijum \`docs/analysis/MOJ-GITHUB-UNAME\`. Ako je usput generisan interesantan propratni sadržaj (npr. prototipovi ili skripte za analizu), sačuvaj njih odvojeno.\
\
Na kraju formiraj commit na grani analysis/MOJ-GITHUB-UNAME i uradi push. Zatim ispiši ovde u konzolu punu adresu commita na centralnom repozitorijumu. Primer: https\://github.com/Clean-CaDET/tutor/commit/9d3f671042e91bda63e20dfdbe9c31204f9d6b12\
