# Analiza kvaliteta automatskih testova: modul Exploration

Razgovor sa agentom (Claude Code) o tome da li serverski testovi modula Exploration
stvarno štite od regresije ili samo podižu pokrivenost koda. Poruke studenta su
prenete doslovno, a odgovori agenta u skraćenom, ali vernom obliku.

Propratni sadržaj u istom direktorijumu:

- `mutate.sh`: skripta koja primenjuje jednu po jednu mutaciju domenskog pravila,
  pokreće sve testove modula i vraća fajl;
- `mutate.log`: izlaz prvog pokretanja skripte (vidi napomenu o M2 u odeljku 3).

---

## 1. Šta ima smisla analizirati

**Student:**

> Želim da sprovedemo analizu kvaliteta automatskih testova u ovom rešenju, gde me
> zanima da li smo nabili code coverage ili stvarno imamo dobre testove koji štite od
> regresije.
>
> Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da
> se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr.
> analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji. Objasni šta
> sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno
> informacije da razumem bez da me preopteretiš sa tekstom.

**Agent:**

Visoka pokrivenost kaže samo da su redovi izvršeni, ne da bi test pao kada se nešto
pokvari. Zato analizu ne treba voditi po pokrivenosti, nego po pitanju: da li bi ijedan
test pao kada bi neko pokvario pravilo? Konkretno ima smisla proveriti šest stvari.

1. **Da li je testirano ono što je bitno, i samo to.** Svako pravilo iz agregata i
   domenskih servisa ima jedinični test. Svaka komanda ima integracioni test sa uspehom
   i po jednim odbijanjem po sloju. Obrnuto se traže testovi trivijalnog koda (svojstva,
   DTO-i, maper), koji dižu pokrivenost bez zaštite.
2. **Snaga provera.** Traže se testovi bez provere, sa samo `NotBeNull`, sa samo
   statusnim kodom ili sa samo „ne baca izuzetak“. Test komande treba da proverava i
   bazu: upisanu posledicu kod uspeha, a njen izostanak kod odbijanja.
3. **Granične vrednosti.** Treba proveriti obe strane granice (9 i 10, `<` i `>=`).
4. **Otpornost na refaktorisanje.** Traže se provere teksta poruke izuzetka, privatnog
   stanja, redosleda poziva i doslovnih brojeva iz seed-a.
5. **Pouzdanost.** Traže se zavisnosti od `DateTime.UtcNow`, od redosleda pravljenja
   objekata i od stanja koje dele testovi.
6. **Praktičan dokaz, mutaciono testiranje.** U pravilo se namerno uvede mala greška i
   gleda se da li ijedan test padne. Ako nijedan ne padne, kod je pokriven, ali nije
   zaštićen.

Teorija za tačke 1–4 je u `docs/knowledge-base/testovi/2-aspekti-kvaliteta-testa.md` i
`3-mapa-testiranja-serverskih-komponenti.md`. Mutaciono testiranje baza znanja ne
pokriva.

---

## 2. Pokretanje analize

**Student:**

> Opseg je samo modul Exploration i samo serverski testovi. Pokreni analizu po svih
> sest kriterijuma. Za mutaciono testiranje uzmi uzorak od pet do sest pravila iz
> domena, ukljucujuci i pravila iz mojih funkcionalnosti (upitnici, predlog ture,
> pretraga po lokaciji, uvid u potraznju), namerno pokvari svako pravilo i proveri da
> li ijedan test padne, a posle vrati kod kako je bio. Za svaki pronadjeni problem
> navedi gde je (fajl i test), zasto je problem i predlog kako bi trebalo da izgleda
> bolje. Na kraju izdvoji tri problema koja su najvaznija za zastitu od regresije.

**Agent, rezultat analize (454 testa u `Exploration.Tests`):**

Testovi su uglavnom pravi, a ne nabijeni. Od šest mutacija pet je oboreno, a jedna je
preživela.

### Kriterijum 1: testirano ono što je bitno

- Skoro svako pravilo iz `Tour`, `Questionnaire`, `QuestionnaireResults` i
  `DemandAnalyzer` ima jedinični test. Nema testova trivijalnog koda.
- **`SearchRadius.Covers` nema nijedan test.** `Unit/LocationSearches/SearchRadiusTests.cs`
  testira samo konstruktor. Predlog: `[Theory]` za tačku tačno na ivici i za tačku
  metar dalje.
- **`PriceRange.Includes` nema jedinični test.** Pravilo „tura bez cene nije rezultat
  kada je opseg zadat“ čuva samo jedan slučaj integracionog `[Theory]`-a u
  `TourBrowsingQueryTests`. Predlog: jedinični `[Theory]` sa svim slučajevima:
  - bez granica i bez cene;
  - sa granicama i bez cene;
  - cena tačno na granici;
  - cena jedan ispod ili iznad granice.

### Kriterijum 2: snaga provera

- `Integration/QuestionnaireAuthoring/QuestionnaireAuthoringQueryTests.cs`, test
  `Results_of_a_questionnaire_with_five_answers_carry_a_tour_suggestion`: ima samo
  `NotBeNull` i ponavlja drugi test. Predlog: obrisati ga ili proveriti težinu i tagove
  iz seed-a.
- `Integration/TourConversationMessaging/TourConversationMessagingCommandTests.cs`, tri
  testa odbijanja (utišavanje, ukidanje utišavanja, brisanje tuđe poruke): proveravaju
  samo status 400, a ne i da se stanje u bazi nije promenilo. Predlog: proveriti bazu
  preko `CreateContext`.

### Kriterijum 3: granične vrednosti

- Granice su testirane sa obe strane za:
  - 5 odgovora za predlog ture;
  - 10 upita i prosek 3 za istaknutu zonu;
  - period od godinu dana;
  - trenutak objave kod pokrivenosti.
- Ivica kruga pretrage nije testirana nigde.

### Kriterijum 4: otpornost na refaktorisanje

- Nijedan test ne proverava tekst poruke izuzetka ni privatno stanje.
- `Integration/TourExecutionBrowsing/TourExecutionBrowsingQueryTests.cs`: statistika se
  proverava doslovnim brojevima (`Be(1)`, `Be(50)`). Predlog: očekivanja izvesti iz
  `TourExecutionSeed.All`.

### Kriterijum 5: pouzdanost

- Jedinični testovi primaju vreme kao parametar.
- Manji rizik ima `DemandInsightQueryTests`: `Today` se računa pri učitavanju klase, pa
  test može da padne ako testovi pređu ponoć po UTC-u.

### Kriterijum 6: mutaciono testiranje

| # | Pravilo (fajl) | Mutacija | Rezultat |
|---|---|---|---|
| M1 | Predlog ture tek od 5 odgovora (`QuestionnaireResults.cs`) | `>=` → `>` | oboreno, 6 testova |
| M2 | Tura bez cene nije rezultat kada je opseg zadat (`PriceRange.cs`) | `return false` → `true` | oboreno, samo 1 integracioni slučaj |
| M3 | Tura tačno na ivici kruga je u rezultatu (`SearchRadius.cs`) | `<=` → `<` | **preživelo** |
| M4 | Kod izjednačenih oblasti pobeđuje bliža (`QuestionnaireResultsCalculator.cs`) | `<` → `>` | oboreno, 1 test |
| M5 | Zona istaknuta samo uz prosek manji od 3 (`DemandAnalyzer.cs`) | `<` → `<=` | oboreno, 1 test |
| M6 | Upitnik iz kog je nastala tura ne može da se obriše (`Questionnaire.cs`) | uklonjena provera | oboreno, 2 testa |

Napomena o M2: u prvom pokretanju (`mutate.log`) mutacija nije primenjena, jer fajl ima
CRLF krajeve redova, pa je njen „Passed“ nevažeći. Ponovljena je ručno, i tada je pao
jedan slučaj `TourBrowsingQueryTests.Tour_that_does_not_match_the_chosen_difficulty_tag_or_price_range_is_not_found`.
Skripta u ovom direktorijumu je posle toga ispravljena da radi i sa CRLF fajlovima.
Posle svake mutacije kod je vraćen.

### Tri najvažnija problema

1. `SearchRadius.Covers` je potpuno netestiran (M3 je preživela).
2. `PriceRange.Includes` čuva samo jedan integracioni slučaj.
3. Odbijanja u razgovoru ture ne proveravaju bazu.

---

## 3. Fokus: zašto je M3 preživela

**Student:**

> Najvise me zanima problem sa SearchRadius.Covers, jer je mutacija M3 prezivela.
> Objasni mi detaljnije zasto nijedan test nije pao kad je <= promenjeno u <, sta bi
> turista primetio da se ta greska stvarno desi, i pokazi kako bi izgledao ispravljen
> jedinicni test.

**Agent:**

```cs
public bool Covers(double distanceInMeters)
{
    return distanceInMeters <= Kilometers * MetersInKilometer;
}
```

`<=` i `<` daju različit rezultat samo kada je udaljenost tačno jednaka poluprečniku.
Nijedan test to ne proverava:

- `SearchRadiusTests` testira samo konstruktor.
- Integracioni test kruga pretrage koristi ture duboko unutar kruga ili daleko van
  njega.
- Test u uvidu u potražnju koristi pretragu na 999,6 m od centra kruga od 1 km, gde su
  i `<` i `<=` tačni.

Turista praktično ne bi primetio ništa. Udaljenost se računa iz koordinata kao `double`,
pa tačno 5000,000 m gotovo nikada ne nastaje. Test ipak treba, jer fiksira ugovor
pravila (ivica pripada krugu, metri prema kilometrima poluprečnika). Bez njega gore
izmene ne hvata nijedan brz test, na primer:

- pogrešna jedinica;
- poluprečnik shvaćen kao prečnik;
- zamenjen znak.

Predloženi testovi:

```cs
[Theory]
[InlineData(1)]
[InlineData(5)]
[InlineData(10)]
public void Place_exactly_on_the_edge_of_the_search_circle_is_inside_it(int kilometers)
{
    var radius = new SearchRadius(kilometers);

    var covered = radius.Covers(kilometers * 1000);

    covered.Should().BeTrue();
}

[Theory]
[InlineData(1)]
[InlineData(5)]
[InlineData(10)]
public void Place_one_meter_beyond_the_edge_of_the_search_circle_is_outside_it(int kilometers)
{
    var radius = new SearchRadius(kilometers);

    var covered = radius.Covers(kilometers * 1000 + 1);

    covered.Should().BeFalse();
}
```

**Student:**

> Dodaj ova dva testa u SearchRadiusTests na novoj grani sa sveg development-a, pokreni
> ih, pa privremeno primeni mutaciju M3 i proveri da sada pada bar jedan test. Posle
> toga vrati mutaciju i napravi commit samo sa testovima.

**Agent:** testovi su dodati na granu `exploration/test-ivice-kruga-pretrage`.

- Bez mutacije prolazi svih 13 slučajeva.
- Sa mutacijom M3 padaju tri slučaja testa „tačno na ivici“ (1, 5 i 10 km).
- Posle vraćanja mutacije svi testovi ponovo prolaze.
- Commit `6fea802` sadrži samo testove.

**Student:**

> Zanimljivo je da test metar iza ivice ne pada na mutaciju M3. Da li bi onda bio
> potreban i kad imamo test za tacno na ivici, ili on stiti od neke druge greske, na
> primer pogresne jedinice ili poluprecnika shvacenog kao precnik?

**Agent:** potreban je. Dva testa čuvaju granicu sa dve strane:

- test „na ivici“ pada kada je krug **manji** nego što treba;
- test „metar iza“ pada kada je krug **veći** nego što treba, ili kada pravilo prestane
  da isključuje bilo šta.

| Pogrešan kod (krug 5 km) | `Covers(5000)` | `Covers(5001)` | Koji test pada |
|---|---|---|---|
| `< Kilometers * 1000` (M3) | false | false | na ivici |
| `<= Kilometers * 1000 / 2` (prečnik) | false | false | na ivici |
| `<= Kilometers * 100` | false | false | na ivici |
| `<= Kilometers * 10_000` | true | true | metar iza |
| `>= Kilometers * 1000` | true | true | metar iza |
| `return true` | true | true | metar iza |

Sam test „na ivici“ prolazi i kada pravilo kaže da je sve unutar kruga. Granica se zato
testira parom vrednosti, po jednom sa svake strane.

**Student:**

> Analiza je pokazala da DemandInsightQueryTests vec ima test sa pretragom blizu ivice
> kruga, na 999,6 m, a ipak nije oborio mutaciju. Kako da ubuduce prepoznam da test
> koji izgleda kao granicni zapravo ne proverava granicu?

**Agent:** taj test čuva drugu granicu: grubi pravougaonik koji upit u bazi učitava oko
kruga (111 km po stepenu), a ne `SearchRadius.Covers`. Pravi granični test se prepoznaje
po tri pitanja:

1. **Koje dve verzije koda test razlikuje?** Napiše se najbliža pogrešna verzija pravila
   i izračuna ishod testa za obe. Ako je ishod isti, test ne čuva tu granicu.
2. **Da li je vrednost na granici ili samo blizu nje?** „Blizu ivice“ je i dalje unutra.
   Pravi test koristi samu granicu i prvu vrednost preko nje.
3. **Na kom nivou se broj može tačno zadati?** U jediničnom testu vrednosnog objekta, a
   ne u integracionom, gde udaljenost nastaje iz koordinata.

**Student:**

> Rekla si da ime testa Search_inside_the_circle_near_its_edge_counts_in_the_area_demand
> ne kaze tacno koju granicu cuva. Kako bi to ime trebalo da glasi, i da li je ovo nesto
> sto bih trebalo da promenim zajedno sa novim testovima, ili posebno?

**Agent:** ime mora da ostane rečenica o domenu, bez pominjanja pravougaonika u upitu.
Treba da kaže da je pretraga tik unutar severne ivice:
`Search_just_inside_the_northern_edge_of_the_area_circle_counts_in_the_area_demand`.
Preporuka je bila ista grana, poseban commit: tema je ista, ali je razlog drugačiji
(čitljivost, a ne zaštita).

**Student:**

> Da, preimenuj test i napravi poseban commit na istoj grani.

**Agent:** test je preimenovan u commit-u `4a9b272`, i svih 20 testova u
`DemandInsightQueryTests` prolazi. Bezbednosni pregled za `4a9b272` nema nalaza.

---

## 4. Sažetak za odbranu

1. **Analiza:** kvalitet serverskih testova modula Exploration po šest kriterijuma, uz
   ručno mutaciono testiranje šest domenskih pravila. Pet mutacija je oboreno, a jedna
   je preživela.
2. **Problem:** mutacija M3 (`<=` → `<` u `SearchRadius.Covers`) je preživela, jer
   nijedan test ne proverava udaljenost tačno na ivici kruga pretrage. Test na 999,6 m
   je samo izgledao granično.
3. **Rešenje:** par jediničnih testova, „tačno na ivici je unutar“ i „metar iza ivice je
   van“, za 1, 5 i 10 km. Prvi hvata M3 i premali krug, a drugi prevelik krug, zamenjen
   znak i pravilo koje uvek kaže „da“. Uz to je preimenovan integracioni test, da ime
   kaže koju ivicu čuva.
