# Podešavanje radne stanice

## Kada se primenjuje

Jednom, pre prvog rada na projektu. Protokol se završava proverom koja potvrđuje da je radna stanica ispravno podešena — ne prijavljujte da ste spremni dok poslednji korak ne prođe.

## 1. Alati

Instalirajte sledeće, redom kojim su navedeni:

1. **Git** — [git-scm.com](https://git-scm.com/). Podesite ime i adresu koje će stajati uz vaše commit-ove:
   ```
   git config --global user.name "Ime Prezime"
   git config --global user.email "adresa@uns.ac.rs"
   ```
2. **.NET 10 SDK** — [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/10.0). Instalirajte SDK, ne samo runtime. Provera: `dotnet --version` ispisuje verziju koja počinje sa `10.`.
3. **Razvojno okruženje** — Visual Studio 2026 (Community je dovoljan) sa paketom „ASP.NET and web development", ili Rider. Za rad na klijentskoj aplikaciji dovoljan je VS Code.
4. **Docker Desktop sa Docker Compose dodatkom** — [docker.com](https://www.docker.com/products/docker-desktop/). Potreban je za pokretanje kompletnog lokalnog okruženja i Docker smoke testa. Provera: `docker compose version` ispisuje verziju bez greške.
5. **PostgreSQL 17** — [postgresql.org](https://www.postgresql.org/download/). Potreban je za pokretanje backend-a i integracionih testova bez Docker-a. Tokom instalacije:
   - lozinka korisnika `postgres` mora biti `admin`,
   - port ostaje podrazumevani `5432`.

   Ove vrednosti koristi primer konekcionog stringa za pokretanje bez Docker-a u odeljku „Prvo pokretanje". Konekcioni string se ne čuva u `appsettings.Development.json`. Provera: pgAdmin (instaliran uz PostgreSQL) uspešno se povezuje na lokalni server.
6. **Neo4j 5.26** — preko aplikacije [Neo4j Desktop](https://neo4j.com/download/). Potreban je za pokretanje backend-a i integracionih testova bez Docker-a; Docker Compose ga pokreće automatski. U Neo4j Desktop-u napravite lokalnu instancu:
   - verzija `5.26`,
   - lozinka korisnika `neo4j` mora biti `explorer-dev`,
   - port ostaje podrazumevani `7687` (Bolt).

   Pokrenite instancu (Start). Adresu i korisnika očekuje `appsettings.Development.json`, lozinku koriste testovi i primer za pokretanje bez Docker-a u odeljku „Prvo pokretanje". Provera: Neo4j Browser (dugme Open u Neo4j Desktop-u) izvršava upit `RETURN 1`. Graf koristi samo modul Social, za praćenja između korisnika.
7. **Node.js 22 LTS** — [nodejs.org](https://nodejs.org/). Istu verziju koristi CI. Provera: `node --version` ispisuje verziju koja počinje sa `v22.`.
8. **Angular CLI** — `npm install -g @angular/cli`. Provera: `ng --version`.
9. **Mailpit** — testni mail server potreban za native pokretanje i backend testove; Docker Compose ga pokreće automatski za kontejnerizovano okruženje. Mailpit mejl aplikacije zadržava kod sebe umesto da ga isporuči primaocu. Sa [stranice izdanja](https://github.com/axllent/mailpit/releases) preuzmite `mailpit-windows-amd64.zip` i raspakujte ga u direktorijum van projekta. Pokrećete ga iz PowerShell-a, sa putanjom do raspakovanog direktorijuma:
   ```
   & "<putanja>\mailpit.exe" --smtp 127.0.0.1:1025 --listen 127.0.0.1:8025
   ```
   Mailpit radi dok je taj prozor otvoren, pa ga ostavite otvorenim dok radite i dok pokrećete testove. Provera: `http://localhost:8025` prikazuje sanduče Mailpit-a.

## 2. Projekat

Iz direktorijuma u kom držite projekte:

```
git clone <adresa-repozitorijuma>
cd ftn-psw-start
dotnet tool restore
cd backend
dotnet build
cd ../frontend
npm install
```

`dotnet tool restore` instalira lokalne alate projekta (trenutno `dotnet-ef`, potreban za migracije) prema spisku u `.config/`. Verzija alata je zajednička za ceo tim.

`dotnet build` mora proći bez grešaka. Upozorenja se u ovom projektu tretiraju kao greške.

`npm install` preuzima biblioteke klijentske aplikacije u direktorijum `frontend/node_modules/`, koji se ne commit-uje. Komandu ponavljate posle svakog povlačenja tuđih izmena, jer su one možda donele novu biblioteku.

## 3. Prvo pokretanje

Za kompletno okruženje kroz Docker, iz korena repozitorijuma kopirajte šablon
konfiguracije i pokrenite Compose:

```powershell
Copy-Item .env.example .env
docker compose up --build --wait
docker compose ps
```

U `.env` pre pokretanja zamenite primer vrednosti za `POSTGRES_PASSWORD`, `NEO4J_PASSWORD` i `JWT_KEY`.
Servisi `db`, `neo4j`, `mailpit`, `backend` i `frontend` treba da budu zdravi. Frontend je na
`http://localhost:4200`, a Mailpit na `http://localhost:8025`, osim ako ste promenili
portove u `.env`.

Za fokusiran rad bez Docker-a prvo pokrenite lokalni PostgreSQL, Neo4j i Mailpit. Zatim iz
direktorijuma `backend` u istom PowerShell terminalu postavite obaveznu konfiguraciju i
pokrenite host:

```powershell
$env:ConnectionStrings__Database = "Host=localhost;Port=5432;Database=explorer;Username=postgres;Password=admin"
$env:Jwt__Key = ([guid]::NewGuid().ToString("N") + [guid]::NewGuid().ToString("N"))
$env:Neo4j__Password = "explorer-dev"
dotnet run --project Host.Api
```

Promenljive postavljene sa `$env:` važe samo u tom terminalu i ne upisuju se u kod.
Ako otvorite novi terminal, ponovite prve tri komande.

Pri prvom pokretanju aplikacija sama kreira potrebne strukture u bazi `explorer` (o tome detaljnije u protokolu [Migracije: lokalni rad](migracije-lokalni-rad.md)). Zatim u pregledaču otvorite `http://localhost:5000/scalar`: prikazuje se Scalar, interaktivni pregled svih endpoint-a. Kroz njega pozovite `POST /api/identity/register` sa proizvoljnom e-adresom i lozinkom koja ima bar šest znakova, veliko i malo slovo, cifru i specijalni znak (npr. `Lozinka1!`). Primer koji Scalar sam popuni (`"string"`) ne zadovoljava ta pravila i vraća odgovor 400. Odgovor sa JWT tokenom potvrđuje da aplikacija i baza rade zajedno.

Ne zaustavljajući serversku aplikaciju, u drugom terminalu iz direktorijuma `frontend` pokrenite:

```
npm start
```

U pregledaču otvorite `http://localhost:4200` i prijavite se nalogom koji ste upravo registrovali. Uspešna prijava potvrđuje da klijentska aplikacija stiže do servera — razvojni server zahteve ka `/api` prosleđuje na `localhost:5000` prema datoteci `proxy.conf.json`.

## 4. Završna provera

Zaustavite obe aplikacije, proverite da Mailpit radi, pa iz direktorijuma `backend` pokrenite:

```
dotnet test
```

Testovi kreiraju sopstvene testne PostgreSQL baze i ne diraju bazu `explorer`. Graf je izuzetak: Neo4j instanca je jedna, pa testovi modula Social prazne i lokalni razvojni graf (vidi [Testna baza podataka](testna-baza.md)). Zatim iz direktorijuma `frontend` pokrenite iste provere klijenta koje izvršava CI:

```
npm run lint
npm run build
```

Kada svi testovi i obe provere klijenta prođu, radna stanica je spremna.

## Česti problemi

- **`dotnet ef` ne postoji kao komanda** — niste pokrenuli `dotnet tool restore`, ili komandu pokrećete izvan repozitorijuma (alat je lokalan za projekat).
- **Aplikacija prijavljuje da nedostaje `ConnectionStrings__Database` ili `Jwt__Key`** — pokretanje bez Docker-a zahteva da u istom terminalu postavite obe promenljive komandama iz odeljka „Prvo pokretanje". Root `.env` automatski učitava Docker Compose, ali ga `dotnet run` ne učitava.
- **Aplikacija pada pri povezivanju sa bazom** — PostgreSQL servis nije pokrenut ili se vrednosti u `ConnectionStrings__Database` ne poklapaju sa lokalnom instalacijom. Ispravite promenljivu okruženja; konekcioni string se ne upisuje u `appsettings.Development.json`.
- **Aplikacija pada pri pokretanju uz grešku `ServiceUnavailable` ili `Unauthorized` od Neo4j-a** — Neo4j instanca nije pokrenuta u Neo4j Desktop-u, u terminalu nije postavljena promenljiva `Neo4j__Password`, ili lozinka korisnika `neo4j` nije `explorer-dev`. Ispravite promenljivu ili lozinku instance; lozinka se ne upisuje u `appsettings.Development.json`.
- **Testovi padaju uz grešku o konekciji, a aplikacija radi** — vidite protokol [Testna baza podataka](testna-baza.md).
- **Klijentska aplikacija se učitava, ali prijava i registracija ne rade** — serverska aplikacija nije pokrenuta. Klijent zahteve šalje serveru na `localhost:5000`, pa oba moraju raditi istovremeno.
- **`ng` ili `npm` ne postoji kao komanda** — Node.js nije instaliran ili terminal je otvoren pre instalacije; otvorite nov terminal.
