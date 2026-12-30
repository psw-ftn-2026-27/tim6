# Rezultati mutacija

Analizirano stanje: commit `276218d1`. Svaki kvar je ubačen zasebno, a zatim su pokrenuti testovi modula Payment. Bez kvara prolaze sva 322 postojeća testa, a sa predlogom svih 327.

Kvar je **otkriven** ako bar jedan test padne, a **preživeo** ako svi prođu. Udeo otkrivenih nije ocena kvaliteta, jer su kvarovi A, B i C ciljano birani na mestima koja su pri čitanju delovala nezaštićeno.

## Sumnjiva mesta

Kolona „Tačka“ upućuje na numerisanu listu nezaštićenih ponašanja u [razgovoru](razgovor.md).

| Kvar | Šta je pokvareno | Tačka | Postojeći testovi | Sa predlogom |
|---|---|---|---|---|
| B2 | pravljenje stepenastog popusta ne proverava vlasništvo i ponudu | 1 | preživeo | otkriven |
| B3 | izmena stepenastog popusta ne proverava vlasništvo i ponudu | 1 | preživeo | otkriven |
| C4 | popust menja cenu i turama koje nisu na njemu | 2 | preživeo | otkriven |
| C2 | viđena cena se poredi sa cenom posle kupona | 3 | preživeo | otkriven |
| C1 | prihvata se stavka čiju cenu kupac nije video | 4 | preživeo | otkriven |
| C3 | kupovina pre početka popusta zauzima mesto | 5 | preživeo | preživeo |
| C6 | posle isteklog stepenastog popusta zanemaruje se nov popust sa jednim procentom | 6 | preživeo | preživeo |
| C7 | cena za druge module zanemaruje stepenice | 7 | preživeo | preživeo |
| B1 | zamenjeni broj kupaca i procenat u spisku i izveštaju | 8 | preživeo | otkriven |
| A1 | napomena o starim kupovinama za svakog kupca | 9 | preživeo | preživeo |
| B4 | odbija se stepenica od 100% | 10 | preživeo | preživeo |
| B5 | odbija se stepenica od 1% | 10 | preživeo | preživeo |
| C5 | tura van popusta dobija oznaku stepenice i zauzima mesto | 11 | preživeo | otkriven |
| B6 | poslovi se ne zakazuju pri pravljenju stepenastog popusta | 12 | preživeo | preživeo |
| B7 | poslovi se ne zakazuju pri izmeni stepenastog popusta | 12 | preživeo | preživeo |

## Kontrolni kvarovi

Postojeći testovi su otkrili svih 15.

| Kvar | Šta je pokvareno |
|---|---|
| K1 | popunjena stepenica važi za još jednog kupca |
| K2 | kupovina ne zauzima mesto |
| K3 | ne proverava se da li je cena porasla |
| K4 | zajednička kupovina koristi stepenasti popust |
| K5 | obračun koristi cenu sačuvanu u korpi |
| K6 | kao redovna cena pamti se snižena |
| K7 | zbirovi u novčaniku obuhvataju tuđe kupovine |
| K8 | besplatne ture se ne broje |
| K9 | poslata poklon kartica ulazi u potrošnju |
| K10 | ponuda bira pogrešnu stepenicu |
| K11 | istekao stepenasti popust i dalje snižava cenu |
| K12 | pravljenje stepenastog popusta ne proverava preklapanje |
| K13 | ušteda ne koristi zabeleženu redovnu cenu |
| K14 | izmena stepenastog popusta ne proverava preklapanje |
| K15 | započet popust može da dobije nove stepenice |

## Ponavljanje merenja

```bash
bash docs/analysis/ZoranSarenac/skripte/pokreni-mutacije.sh
bash docs/analysis/ZoranSarenac/skripte/pokreni-mutacije.sh --sa-predlogom
```

Skripta radi nad privremenom kopijom koda i u privremenom PostgreSQL kontejneru, koje na kraju briše. `BEZ` u ispisu je pokretanje bez kvara i treba da bude `PREZIVEO`.

Datoteke u folderu `predlozeni-testovi` su delovi koji se dodaju u istoimene test klase, pa se ne prevode samostalno. Ispravka očekivanih vrednosti u `DiscountAuthoringQueryTests` opisana je u razgovoru, a skripta je primenjuje uz `--sa-predlogom`.
