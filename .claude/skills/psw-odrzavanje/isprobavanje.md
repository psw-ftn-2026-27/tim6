# Isprobavanje veštine psw-odrzavanje

Svaki PR je pregledan u stanju pre ispravki koje su usledile posle revizije. Primedbe je na
kodu proverio AI agent i predložio ocene. Član platformskog tima je lično odlučio o
primedbi 1 u #96 i primedbi 9 u #118, a ostale ocene je prihvatio bez detaljnog pregleda.

## Prva proba

**PR #96, commit `e432daa`: 6 primedbi, sve korisne**

1. Isto pravilo za poređenje tagova postoji i u Exploration-u (agent: obavezno, odluka: predlog)
2. Nejasno ime metode `Recommend`
3. Ponovljeno rangiranje u `CompanionRecommender`
4. Teško čitljivo grupisanje tagova
5. `CompletedTour.TourId` niko ne čita
6. Ponovljen stil za ocenu

Propust: duga metoda `GetRecommendationsAsync`.

**PR #118, commit `cc272cd`: 9 primedbi, sve korisne**

1. Ista petlja za otkazivanje posla u četiri servisa
2. Isto učitavanje stanja plana na tri mesta
3. Dva upita za isti bonus plana
4. Obrnut redosled parametara u `GetBonusCompletedByAsync`
5. Nedostaje komentar uz proveru roka u `GamePlan.Settle`
6. Ista kartica poslednjeg plana na dve stranice
7. Isti blok „Plan completed“ na dva ekrana
8. Ponovljeno pravljenje `XpAwardDto`
9. Magični broj 190 u `GamePlanSeed`

Propust: istorija planova se vraća cela, bez `PageResult<T>`.

**PR #69, commit `ba1303d`: 10 primedbi, 9 korisnih i 1 lažno upozorenje**

1. Ime polja `_disabledTypes` kao tekst (agent: obavezno, ocena: predlog)
2. Isti blok za podešavanja u dve metode
3. Nejasna linija u `SharedInitializer` (agent: obavezno, ocena: predlog)
4. Neobjašnjeno sortiranje u testu (agent: obavezno, ocena: predlog)
5. `NotificationManagementService` radi dva posla
6. **Lažno upozorenje:** `payment.gift-card-received` na dva mesta. `README.md` za
   notifikacije to propisuje.
7. Testovi pripremaju i proveravaju stanje preko drugog endpoint-a
8. `Toggle` niko ne poziva
9. `setTypeEnabled` zapravo obrće vrednost
10. Stil ponavlja `.card` i `.page-header`

## Poređenje sa revizijom

Primedbe su poređene sa izmenama koje su autori napravili posle revizije, a ne sa samim
tekstom komentara.

| PR | Izmena posle revizije | Prva proba | Ponovna proba |
|---|---|---|---|
| #96 | podeljena `GetRecommendationsAsync` | propuštena | nađena |
| #96 | izdvojeno grupisanje tagova | nađena | nađena |
| #118 | otkazivanje posla na jednom mestu | nađena | nađena |
| #118 | učitavanje stanja plana na jednom mestu | nađena | nađena |
| #118 | zajednička komponenta za poslednji plan | nađena | nađena |
| #118 | istorija planova po stranama | propuštena | nađena |
| #69 | komentar uz sortiranje u testu | nađena | nađena, ali nije stala među deset |

Ostale izmene nisu tema ove veštine: brži upit za poslednje iskustvo (#96), novi testovi
(#118) i imenovani argumenti u dokumentaciji (#69). Ponovljeno pravljenje `PlanRequest` u
#118 postojalo je i pre tog PR-a.

## Dorade uputstva

- Za svaku novu ili produženu metodu agent nabraja poslove koje radi (propust u #96).
- Nove upite, liste, komande i testove poredi sa pravilima iz `AGENTS.md` (propust u #118).
- Čita i `README.md` dela iz `Shared` koji kod koristi (lažno upozorenje u #69).
- „Obavezno“ je samo ono što ne bi uhvatili kompajler ni postojeći test. Komentar koji
  nedostaje je uvek predlog (#96 i #69).

## Ponovna proba na istim commit-ima

| PR | Nađeno | Prikazano | Lažna upozorenja | Novo |
|---|---|---|---|---|
| #96 | 11 | 10 | 0 | duga metoda `GetRecommendationsAsync`, metoda javna samo zbog testova, velika kartica u stranici, tagovi u testu upisani kao tekst |
| #118 | 13 | 10 | 0 | istorija bez strana, dva značenja imena `PlanOutcome`, neprecizno ime `SettleAfterSolvingAsync`, duga metoda `CheckLocationAsync`, test zaobilazi `JobRunningService` (sporno) |
| #69 | 16 | 10 | 0 | pravilo „da li je tip uključen“ na dva mesta, neusklađeno ime polja `_preferences` |

Sporna primedba u #118: `backend/AGENTS.md` traži da test posao pokrene kroz
`JobRunningService`, pa odstupanje postoji. Posle revizije je direktan poziv ipak zadržan, uz
komentar da testovi modula ne vide bazu poslova iz `Shared`.

## Ograničenja

- Agent ne nađe svaki put isto. Tri korisne primedbe iz prve probe nisu ponovljene (#118: 4
  i 5, #69: 9), a tri nisu stale među prvih deset (#118: 8 i 9, #69: 4).
- Oznaka može da se razlikuje između dve probe: primedba 2 u #69 prvo je bila obavezna, a
  zatim predlog.
- Dorade su proverene na istim PR-ovima iz kojih su nastale, pa to nije dokaz za druge
  PR-ove.
- U probama su sve primedbe ispisane odjednom, a u ponovnoj je preskočen `git fetch`.
  Prikaz jednu po jednu proveren je posebno, na #96.
