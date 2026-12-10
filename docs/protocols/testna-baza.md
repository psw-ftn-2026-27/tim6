# Testna baza podataka

## Kada se primenjuje

Kada integracioni testovi padaju zbog problema sa bazom podataka: greške sa konekcijom, zauzetošću baze ili zbog tabela ili kolona koje nedostaju. Kako se pišu sami testovi objašnjavaju lekcije [Integracioni testovi](../knowledge-base/testovi/4-integracioni-testovi.md) i [Platformski radni okvir za testove](../knowledge-base/testovi/5-platformski-radni-okvir-za-testove.md), a obavezna pravila navodi odeljak Testing u dokumentu `backend/AGENTS.md`.

## Kako sistem radi

Integracioni testovi ne koriste razvojnu bazu `explorer`. Svaki test projekat kroz `ExplorerApiFactory` dobija sopstvenu bazu po imenu `explorer-test-<modul>` (npr. `explorer-test-exploration`):

- Baza se automatski **obara i ponovo kreira jednom po pokretanju testova**, a migracije primenjuje aplikacija pri podizanju test host-a. Sadržaj baze podataka bi zato uvek trebalo da bude svež.
- **Podaci se vraćaju na početno stanje pre svakog testa** (`Reseed`, sa seed podacima modula), pa testovi ne zavise jedni od drugih. `Reseed` prazni i ponovo puni samo tabele modula čiji su testovi, a tabele ostalih modula ne dira.
- Podrazumevana testna konekcija koristi lokalni PostgreSQL (`localhost:5432`, `postgres`/`admin`), nezavisno od `appsettings.Development.json`; menja se samo ime baze. Ako je lokalna instalacija drugačija, konekcioni string za testove zadaje se promenljivom `EXPLORER_TEST_DATABASE`.

**Graf (Neo4j) je izuzetak.** Neo4j Community ima samo jednu korisničku bazu, pa testovi i lokalni razvoj dele isti graf na `localhost:7687`. Testovi modula Social pre svakog testa pozivaju `ReseedGraph`, koji briše ceo graf i upisuje seed podatke modula. Posle pokretanja testova lokalni razvojni graf zato sadrži samo testne podatke, a praćenja koja ste ručno napravili u razvoju nestaju. To je prihvaćena cena jedne instalacije; podatke iz grafa ne čuvajte kao da su trajni.

Posledica za svakodnevni rad: u testnu bazu se ništa ne dodaje ručno i ništa se iz nje ne čuva. Slobodno je otvorite u pgAdmin-u da pogledate šta je test ostavio, ali računajte da sledeće pokretanje testova briše sve.

## Česti padovi i rešenja

- **`Connection refused` na sve integracione testove** — PostgreSQL servis nije pokrenut. Pokrenite ga (Windows: Services → postgresql), pa ponovo pokrenite testove.
- **Testovi modula Social padaju uz `ServiceUnavailable` ili `AuthenticationError`** — Neo4j instanca nije pokrenuta u Neo4j Desktop-u, ili lozinka korisnika `neo4j` nije `explorer-dev`.
- **`28P01: password authentication failed`** — lozinka korisnika `postgres` nije `admin`. Uskladite lokalnu lozinku kroz pgAdmin ili pre `dotnet test` postavite `$env:EXPLORER_TEST_DATABASE` na konekcioni string svoje testne PostgreSQL instance.
- **Pad pri kreiranju baze, baza „is being accessed by other users"** — obaranje baze prekida i zatečene konekcije (`WITH FORCE`), ali konekciju u kojoj vi držite otvorenu transakciju iz pgAdmin-a ili prethodno zaglavljen test proces ume da nadživi to. Zatvorite pgAdmin konekcije na testnu bazu i proverite da nije ostao zombi `dotnet`/`testhost` proces.
- **Pada samo test predaje mejla u `Shared.Emails.Tests`, sa `SocketException` na portu `1025`** — Mailpit nije pokrenut. Test šalje mejl pravom testnom mail serveru, a ne zameni. Pokrenite Mailpit prema protokolu [Podešavanje radne stanice](podesavanje-radne-stanice.md), pa ponovo pokrenite testove.
- **`relation ... does not exist` ili nedostaje kolona** — kod i migracije nisu usklađeni: izmenili ste model, a niste dodali migraciju, ili je grana koju ste povukli donela model bez svoje migracije. Vidite protokol [Migracije: lokalni rad](migracije-lokalni-rad.md).
- **Test pada samo kada se pokrene ceo skup, pojedinačno prolazi** — neki test je ostavio trag koji `Reseed` ne briše. Prvi mogući uzrok je test koji je upisao redove u tabele drugog modula, npr. pozivom njegove krajnje tačke, jer `Reseed` ne prazni te tabele. Drugi mogući uzrok je test koji poziva domensku metodu direktno nad instancom iz klase početnih podataka (npr. `TourSeed.PublishableRiverside.Publish()`). Instanca je statička i deli je ceo skup testova, pa svaki naredni `Reseed` upisuje izmenjeno stanje. U oba slučaja greška je u testu: podaci koji su testu potrebni dolaze isključivo iz seed-a, a test menja stanje samo kroz krajnju tačku koju ispituje.
