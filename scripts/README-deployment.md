# Automatski deployment

Posao `deploy` u `.github/workflows/ci.yml` radi samo posle uspešnih backend i frontend
provera na `main`. Objavljuje obe slike u GHCR sa oznakom SHA commita, zatim preko SSH
pokreće novu verziju u postojećem Compose projektu `/opt/explorer`. GitHub Actions
pokreće jedan deployment u isto vreme.
Izolovani scenariji skripti pokreću se u CI-ju i lokalno komandom
`bash scripts/tests/deploy-test.sh`; koriste zamene za SSH, Docker i HTTP, bez VPS-a.

Pre prvog pokretanja pripremiti na VPS-u:

- postojeći `docker-compose.yml`, serverski `docker-compose.deploy.local.yml` i `.env`
  u `/opt/explorer`, uz pokrenute `backend` i `frontend` servise; projektno ime,
  trajni volumeni i lokalno vezivanje frontend porta za `127.0.0.1:4200` ostaju isti;
- Docker Compose sa podrškom za `up --wait` i `--wait-timeout`;
- SSH nalog koji može da piše u `/opt/explorer` i izvršava Docker komande;
- jednom napravljen namenski nalog i objavljen blog, čiji ID i naslov ostaju isti
  kroz naredna objavljivanja.

U GitHub-u napraviti Environment `production`, ograničiti deployment na granu `main`
i ne uključivati obaveznu ručnu potvrdu. Kao Environment Secrets podesiti
`DEPLOY_SSH_KEY`, `DEPLOY_KNOWN_HOSTS`, `SMOKE_EMAIL` i `SMOKE_PASSWORD`.
`DEPLOY_KNOWN_HOSTS` je provereni SSH host ključ servera u formatu `known_hosts`.
Variables `DEPLOY_HOST`, `DEPLOY_USER`, `SMOKE_BLOG_ID` i `SMOKE_BLOG_TITLE` mogu
stajati u istom okruženju. `GITHUB_TOKEN` obezbeđuje sam GitHub Actions posao.
Nijedna od ovih vrednosti ne ide u repozitorijum.

Posao proverava obavezne vrednosti pre gradnje slika i pre SSH veze. Zatim na server
kopira `docker-compose.deploy.yml` i `deploy-remote.sh`; serverski lokalni Compose fajl
ne prepisuje. Compose fajlovi se čitaju redom: osnovni, lokalni serverski, pa dodatak
sa GHCR slikama. Pre zamene beleži ID stvarnih slika pokrenutih kontejnera i daje im
lokalne oznake za povratak. Zato se i prve lokalno građene slike mogu vratiti bez
preuzimanja iz GHCR-a. Nove slike povlači dok stari kontejneri još rade, a zatim
menja samo backend i frontend, bez pokretanja njihovih zavisnosti. Compose čeka
zdravlje novih servisa najviše 180 sekundi. Završna provera kroz javni
HTTPS domen čita početnu stranicu, prijavljuje namenski nalog i po ID-u čita isti
blog sa očekivanim naslovom.

Pre povlačenja slika skripta proverava da trenutno pokrenuti frontend ima samo vezu
`127.0.0.1:4200` za port `8080`. Ako konfiguracija VPS-a odstupa, deployment se
zaustavlja pre zamene. Lokalni Compose fajl mora i dalje da zadrži to vezivanje.

Ako povlačenje slika ne uspe, pokrenuta verzija ostaje ista. Ako zamena ili završna
provera ne uspe, vraćaju se prethodne slike i završna provera se ponavlja. Posle
proverenog povratka uklanjaju se privremeni zapisi o deploymentu. Posao ostaje
neuspešan i kada povratak uspe. Ako je nova verzija prošla završnu proveru, neuspešno
čišćenje se prijavljuje kao upozorenje i ne pokreće povratak; naredni pokušaj briše
zaostalo privremeno stanje pre rada. Posle uspeha ili proverenog povratka uklanjaju se
samo starije GHCR oznake slika ove aplikacije; pokrenute slike i slike označene za
povratak ostaju. Ne koristi se opšte čišćenje Docker slika. GitHub Actions prikazuje
rezultat i stanje backend i frontend kontejnera kroz `docker compose ps`, bez sirovih
logova. Detaljni logovi se pregledaju direktno na serveru. Pri zameni je moguć kratak
prekid.

Automatski deployment ažurira samo backend i frontend Docker slike. Promene osnovnog
`docker-compose.yml`, serverskog lokalnog dodatka, Nginx/HTTPS podešavanja i druge
serverske infrastrukture zahtevaju poseban postupak objavljivanja. Osnovni Compose
fajl se ne kopira automatski na server. Ovaj postupak polazi od već pokrenutih backend
i frontend kontejnera; oporavak prethodno ugašene aplikacije nije njegov deo.

Migracije se izvršavaju pri pokretanju backend aplikacije. Automatski povratak menja
slike, a ne vraća bazu. Migracije koje nisu kompatibilne sa prethodnom verzijom
zahtevaju poseban plan objavljivanja.
