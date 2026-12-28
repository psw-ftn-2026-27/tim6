# Merenja performansi servera

Ovaj dokument čuva rezultate ogleda opisanih u [razgovoru](razgovor.md). Ogledi su rađeni nad privremenom PostgreSQL bazom i zasebnim backend kontejnerom. Probna baza i kontejner su posle merenja uklonjeni; kod i migracije nisu menjani.

Nije postojala procena budućeg broja redova. Zato su sledeći skupovi **stres scenariji**, a ne prognoza upotrebe aplikacije. HTTP vrednosti su medijane 20 zahteva posle pet zagrevanja. Vremena `EXPLAIN (ANALYZE, BUFFERS)` predstavljaju po jedno izvršavanje SQL upita i ne treba ih direktno sabirati ili porediti s medijanom HTTP zahteva.

## Predlog plana igre

`PlanSuggestionLoader.SuggestAsync` učitava sve objavljene kvizove i lokacijske izazove sa temom i trajanjem pre poziva `GamePlanner.Suggest`. Za probu su svi izazovi bili iste teme i nerešeni, a oko 1% bilo je blizu rute.

| Broj izazova | Medijana HTTP zahteva |
| ---: | ---: |
| 0 | 4,8 ms |
| 1.000 | 14,9 ms |
| 5.000 | 18,6 ms |
| 10.000 | 13,3 ms |
| 100.000 | 133,6 ms |

Pri 100.000 izazova, ruta bez bliskih kandidata trajala je 123,4 ms. To ukazuje na trošak učitavanja i pripreme kandidata, ali potrošnja memorije i vreme samog `GamePlanner.Suggest` nisu mereni zasebno. Vrednosti do 10.000 izazova se preklapaju i ne potvrđuju stabilan trend.

## Proba indeksa

U drugoj, odvojenoj bazi napravljeno je 100.000 uspešnih i 100 budućih zakazanih poslova; 50.000 napredaka raspodeljenih među igračima, od čega 50 za merenog igrača; i 50.000 kupovina raspodeljenih među autorima, od čega 500 za merenog autora. Za Games je napravljeno i 50.000 kvizova, a za Payment 1.000 proizvoda. Podaci su unošeni direktno u probnu bazu samo za ovaj ogled.

| Slučaj | Bez probnog indeksa | Sa probnim indeksom | Ponovo bez indeksa |
| --- | ---: | ---: | ---: |
| `GET /api/games/completed-challenges` | 8,3 ms | 3,0 ms | 8,8 ms |
| `GET /api/payment/sales/mine` | 13,3 ms | 4,5 ms | 13,7 ms |

Games probni indeks bio je na `ChallengeProgresses(TouristId)` sa uslovom `SolvedAt IS NOT NULL`. Plan upita je bez njega pregledao 50.000 napredaka, odbacio 49.950 redova i zabeležio 735 pogodaka u baferu; izvršavanje je trajalo 14,8 ms. Sa indeksom je koristio `Bitmap Index Scan`, oko 208 pročitanih/pogođenih stranica i 2,6 ms. [Izvor upita](../../../backend/Modules/Games/Games.Infrastructure/Persistence/ChallengeProgresses/ChallengeProgressReadRepository.cs#L22).

Payment probni indeks bio je na `PurchaseTokens(OwnerId, EntityId)`. Kod pregleda prodaje upit za prodate proizvode pao je sa 10,0 na 6,3 ms, broj kupaca sa 2,8 na 0,7 ms, a provera neprodatih proizvoda sa 2,8 na 0,2 ms. Indeks je pomogao sva tri SQL upita jednog HTTP zahteva. [Izvor upita](../../../backend/Modules/Payment/Payment.Infrastructure/Persistence/PurchaseTokens/PurchaseTokenReadRepository.cs#L31).

Ova dva indeksa imaju merljiv efekat **pri navedenom probnom obimu**. Odluka o migracijama i dalje zavisi od očekivanog obima i učestalosti tih zahteva.

## Zakazani poslovi

[Pozadinski izvršilac](../../../backend/Shared/Shared.Infrastructure/Jobs/JobRunner.cs#L40) čita dospele poslove svakih pet sekundi. Već postoji delimični indeks na `(JobName, EntityId)` koji obuhvata samo `Status = 'Scheduled'`. Sa 100.000 uspešnih i 100 budućih poslova PostgreSQL je koristio taj indeks, proverio 100 zakazanih redova i završio upit za približno 0,1 ms uz 49 pogodaka u baferu. U logu izvršioca trajanje SQL komande bilo je uglavnom 1–4 ms. Uspešni poslovi nisu usporili ovo čitanje u probnom scenariju. Nije meren ciklus u kom postoji mnogo dospelih poslova za izvršavanje.

Drugi slučaj je [administratorska lista uspešnih poslova](../../../backend/Shared/Shared.Infrastructure/Persistence/Jobs/ScheduledJobReadRepository.cs#L27). Za 100.000 uspešnih poslova sa po jednim zabeleženim pokušajem, oko 8.493 je zadovoljilo uslov poslednjih 30 dana. Medijana celog HTTP zahteva bila je 272 ms. `EXPLAIN` je pokazao da brojanje proverava JSON pokušaje za svih 100.000 redova (oko 180 ms), a čitanje prve strane ponavlja proveru (oko 149 ms).

Probni indeks na `(Status, ScheduledFor, Id)` nije uklonio proveru JSON sadržaja: brojanje je i dalje prolazilo kroz svih 100.000 redova, a prva strana kroz oko 91.500 starih redova pre prvih 20 prikazanih. HTTP medijana sa indeksom bila je 257 ms. Ovaj indeks zato nije opravdan kao rešenje tog problema.

## Granice zaključka

- Distribucije su konstruisane za ogled i nisu potvrđene procene buduće upotrebe.
- HTTP zahtevi su mereni pojedinačno, bez istovremenih korisnika.
- `EXPLAIN` planovi i vremena važe za navedene podatke i lokalno okruženje.
- Probni indeksi postojali su samo u privremenoj bazi. Nisu dodate migracije.

Read-only SQL upiti korišćeni za proveru planova sačuvani su u [explain.sql](explain.sql).
