# Explorer

Explorer je nastavni projekat: platforma za istraživanje turističkih sadržaja koju jedan tim studenata razvija kao modularni monolit (ASP.NET Core, Angular, PostgreSQL, Neo4j). Pre prvog rada pratite protokol [Podešavanje radne stanice](docs/protocols/podesavanje-radne-stanice.md). Gradivo koje pokriva predmet i koje razvijamo kroz rad na projektu je u [bazi znanja](docs/knowledge-base).

## Lokalno pokretanje kroz Docker

Za kompletno lokalno okruženje potreban je Docker sa Docker Compose dodatkom. Posle
kloniranja repozitorijuma kopirajte `.env.example` u `.env` i zamenite primer vrednosti
za `POSTGRES_PASSWORD`, `NEO4J_PASSWORD` i `JWT_KEY` svojim lokalnim tajnim vrednostima. `.env` je
gitignorisan i ne commit-uje se.

```bash
cp .env.example .env
docker compose up --build --wait
```

Na PowerShell-u prvi korak je `Copy-Item .env.example .env`. Ako `.env` ili obavezna
promenljiva nedostaje, Compose prekida pokretanje i poruka upućuje na `.env.example`.
Kada su servisi spremni, frontend je na `http://localhost:<FRONTEND_PORT>`; početna
vrednost iz šablona je `http://localhost:4200`. Mailpit presreće razvojne poruke na
SMTP portu `<MAILPIT_SMTP_PORT>`, a njihov web prikaz je na
`http://localhost:<MAILPIT_UI_PORT>`; početne vrednosti su `1025` i `8025`. Stanje svih
pet servisa proverava se komandom `docker compose ps`.

Za demonstraciju otvorite `/login` i prijavite se nalogom
`explorer1@explorer.dev` / `Password1!`. Na `/social` se nalazi početni blog
„Šta je Explorer“. Novi blog može da se napravi na `/social/create`, a blogovi
prijavljenog autora vide se na `/social/mine`.

Kontejneri se zaustavljaju sa `docker compose down`. Imenovani volumeni čuvaju
PostgreSQL podatke, graf praćenja i otpremljene slike, pa `docker compose up --build --wait` pri
sledećem pokretanju zadržava novi blog i slike i ne dodaje demo podatke ponovo. Komanda
`docker compose down --volumes` namerno briše lokalne podatke i slike i pri narednom
pokretanju pravi i popunjava novu bazu.

Mailpit se otvara na `http://localhost:<MAILPIT_UI_PORT>`. Njegova SMTP i web
dostupnost automatski se proveravaju smoke testom. Ručno slanje probne poruke iz
PowerShell-a izgleda ovako:

```powershell
@'
From: no-reply@explorer.dev
To: explorer1@explorer.dev
Subject: Mailpit provera

Mailpit radi.
'@ | docker compose exec -T mailpit sendmail
```

## Lokalno pokretanje bez Docker-a

Direktno pokretanje backend-a i frontend-a ostaje podržano za fokusiran razvoj.
Konekcioni string i JWT ključ nisu u `appsettings` datotekama, pa se pre `dotnet run`
postavljaju kao promenljive trenutnog PowerShell terminala. Tačne komande i kompletan
postupak nalaze se u protokolu
[Podešavanje radne stanice](docs/protocols/podesavanje-radne-stanice.md#3-prvo-pokretanje).

Svaki modul može da proširi početni skup u svom postojećem infrastrukturnom
inicijalizatoru: migracije se prvo primene, a podaci tog modula dodaju se samo kada je
njegova tabela prazna. Ne menjajte inicijalizatore ni početne podatke drugih modula.

Platformski Docker smoke test može lokalno da se pokrene sa
`bash scripts/docker-smoke.sh`. Test zahteva Docker Compose, `curl` i `jq`; proverava
Mailpit web/SMTP dostupnost i opstanak datoteka u image-storage volumenu nakon restarta.
Koristi izolovan Compose projekat i volumene i po završetku uklanja svoje resurse.

## Moduli

Platforma ima četiri funkcionalna modula. `Exploration` i `Games` su osnovni moduli, jer nude iskustva zbog kojih korisnici dolaze na platformu. `Social` i `Payment` su pomoćni moduli, koji ta iskustva šire i naplaćuju. Svaki zahtev treba da služi cilju svog modula, pa ciljeve opisane u nastavku koristite kao oslonac kada razmatrate zahteve.

### Exploration

Exploration pretvara kretanje kroz prostor u otkrivanje. Korisnik ne obilazi samo lokacije, već ih otkriva, a svako mesto do kog stigne otvara deo priče koji tom mestu daje smisao. Prvi oblik takvog iskustva je tura: niz ključnih tačaka koji je osmislio autor, gde svaka tačka spaja lokaciju sa delom priče. Modul ipak nije određen turom, već spojem mesta i priče, pa mu se vremenom mogu pridružiti i drugi oblici istraživanja. Iskustvo koje modul nudi počiva na prisutnosti, divljenju i doživljaju uzvišenog, odnosno na pažnji nekoga ko želi da razume gde se nalazi. Korisnik dobija bogatiji doživljaj grada, staze ili predela nego što mu pružaju mapa ili turistički vodič. Autor dobija sredstvo da takva iskustva osmisli i objavi. Platforma dobija svoj glavni proizvod, sadržaj zbog kog korisnici dolaze i za koji plaćaju.

### Games

Ako Exploration istraživanje pretvara u priču, Games ga pretvara u igru. I ovaj modul se odvija u prostoru, ali dok Exploration traži pažnju, Games poziva na akciju kroz izazove, susrete i ciljeve. Primeri su kviz na koji se odgovara kod znamenitosti ili skrivena lokacija koja se pronalazi na osnovu tragova. Iskustvo počiva na zabavi, interakciji, nadmetanju i zadovoljstvu rešenog izazova. Dva osnovna modula se namerno preklapaju, jer oba opisuju boravak u prostoru. Razlika među njima je u naglasku: Exploration teži smislu i pripovedanju, a Games igri i izazovu. Korisnik dobija razlog da izađe napolje i da se vraća. Autori dobijaju još jednu vrstu sadržaja koju mogu da osmisle. Platforma dobija drugu liniju proizvoda i sadržaj koji se igra iznova, pa korisnici ostaju aktivni i između tura.

### Social

Social postoji zbog mrežnog efekta: što više ljudi učestvuje, platforma vredi više svakom od njih. Modul gradi angažovanost kroz odnose među ljudima, kao što su blogovi, klubovi, gilde i rang-liste. Podržava dve vrste odnosa. Prvi je odnos autora i ljudi koji kupuju i prate njegov rad. Drugi je odnos među korisnicima koji prolaze iste avanture, pa razmenjuju utiske, nadmeću se ili se udružuju. Social sam ne stvara iskustva, već ih pojačava. Korisnik dobija zajednicu, priznanje i društvo. Autor dobija publiku i povratnu informaciju. Platforma dobija korisnike koji ostaju, preporuke od usta do usta i lakše otkrivanje sadržaja.

### Payment

Payment pretvara sadržaj platforme u prihod, pre svega sadržaj osnovnih modula. Nudi uobičajene funkcionalnosti kupovine: katalog, korpu i plaćanje, istoriju kupovina, pakete, akcije i popuste, a kasnije možda i pretplate. Prodavcu pruža analitiku o tome šta se prodaje i koliko donosi, a kupcu pregled onoga što poseduje i koliko je potrošio. Modul prodaje proizvode kao apstrakciju, pa može da proda turu, igru ili paket koji sadrži oba, a da ne poznaje njihovu unutrašnju strukturu. Modul kome proizvod pripada pita Payment da li je proizvod kupljen. Kupovina je dobro poznat problem, pa je ovde cilj uobičajen i pouzdan dizajn, a ne novina. Platforma ostvaruje prihod, a autori zarađuju, čime se finansira nov sadržaj. Korisnik dobija poznat način kupovine kome može da veruje.

## Veštine za rad sa agentom

Projekat razvijate uz agenta Claude Code i uz pomoć veština koje smo definisali. Veštine u isto vreme razvijaju funkcionalnosti i vas podučavaju, gde je naš glavni cilj da razvijemo vaše sposobnosti.

Jedan student vodi jednu funkcionalnost od zahteva do pull request-a, ovim redom:

| Veština | Šta joj dajete | Šta je rezultat |
|---|---|---|
| `/psw-zahtevi` | Tekst zahteva | Po jednu specifikaciju za svaku funkcionalnost, sa namerom, ponašanjem i pravilima |
| `/psw-dizajn` | Jednu specifikaciju | Istu specifikaciju dopunjenu dizajnom: korisničko iskustvo, domenski model, tok poruka i dizajn testova |
| `/psw-implementacija` | Specifikaciju sa odobrenim dizajnom | Kod na novoj grani, lokalni commit, upućivanje na bezbednosni pregled i siže koji će vam pomoći da formirate opis pull request-a |

Tokom implementacije agent piše kod u pozadini, a vi predviđate kako će taj kod izgledati i zatim predviđanje poredite sa napisanim kodom. Slanje grane i otvaranje pull request-a ostaju vaš posao, po protokolu [Rad sa granama i pull request-ovima](docs/protocols/rad-sa-granama.md).

Ostale veštine pozivate po potrebi:

| Veština | Kada je pozivate |
|---|---|
| `/psw-pitaj` | Kada vam deo koda nije jasan. Agent objašnjava šta kod radi i zašto je tako napisan, pojmovima iz baze znanja. |
| `/psw-odrzavanje` | Kada pregledate tuđi pull request. Agent pokazuje najviše 10 mesta koja otežavaju održavanje koda, jedno po jedno, i objašnjava ih. Uz poziv navedite broj, na primer `/psw-odrzavanje PR #118`. Komentare na PR-u pišete sami. |
| `/psw-ucenje` | Kada se spremate za proveru znanja na vežbama i usmeni ispit na kraju. Agent postavlja pitanja o kodu koji ste sami napisali. Uz poziv možete navesti deo gradiva, na primer `/psw-ucenje klijent` koje želite posebno da obradite. |
| `/psw-izvoz-razgovora` | Ako učestvujete u istraživanju (pratite obaveštenje na Canvasu). Veština pakuje vaše razgovore sa agentom u jednu arhivu. |
| `/psw-bezbednosni-pregled` | Posle commita, pre push-a. Agent pregleda bezbednost izmene i čuva nalaz za taj commit. |

Objašnjenje agenta koje izlazi iz okvira baze znanja počinje oznakom `Van baze znanja:`.
