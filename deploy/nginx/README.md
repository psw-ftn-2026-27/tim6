# HTTPS na explorer6.app

Komande važe za Ubuntu server na kome se ovaj repozitorijum već pokreće kroz Docker Compose. Na Hetzner serveru se zajedno koriste `docker-compose.yml` i lokalni `docker-compose.deploy.local.yml`. Drugi fajl postoji samo na serveru i nije deo ovog repozitorijuma. Nginx i Certbot rade na hostu. Postojeći Compose projekat i imenovani volumeni ostaju isti. Komande se izvršavaju na serveru iz direktorijuma repozitorijuma, uz korisnika koji može da koristi `sudo` i Docker.

## 1. Osloboditi port 80

Sačuvati postojeći `.env`, pa promeniti samo `FRONTEND_PORT`. Ovo premešta frontend sa javnog porta 80 na lokalni port 4200. Komanda za ponovno pokretanje menja samo frontend kontejner, bez gašenja baze ili uklanjanja volumena.

```sh
cp .env .env.before-https
sed -i 's/^FRONTEND_PORT=.*/FRONTEND_PORT=127.0.0.1:4200/' .env
docker compose -f docker-compose.yml -f docker-compose.deploy.local.yml config
docker compose -f docker-compose.yml -f docker-compose.deploy.local.yml up -d --no-deps --build frontend
docker compose -f docker-compose.yml -f docker-compose.deploy.local.yml ps
curl -fI http://127.0.0.1:4200/login
```

Ako prethodni `FRONTEND_PORT` red nije postojao, dodati `FRONTEND_PORT=127.0.0.1:4200` u `.env` pre `docker compose up`. Ne koristiti `docker compose down --volumes`.

## 2. Izdati sertifikat

```sh
sudo apt-get update
sudo apt-get install -y nginx certbot
sudo mkdir -p /var/www/letsencrypt
sudo cp deploy/nginx/explorer-bootstrap.conf.example /etc/nginx/conf.d/explorer.conf
sudo nginx -t
sudo systemctl enable --now nginx
curl -fI http://explorer6.app/login
sudo certbot certonly --webroot -w /var/www/letsencrypt -d explorer6.app
```

Certbot traži kontakt adresu i prihvatanje uslova pri prvom izdavanju. Sertifikat se čuva van Docker volumena, u `/etc/letsencrypt` na serveru.

## 3. Uključiti HTTPS i obnovu sertifikata

```sh
sudo cp deploy/nginx/explorer.conf.example /etc/nginx/conf.d/explorer.conf
sudo nginx -t
sudo systemctl reload nginx
sudo mkdir -p /etc/letsencrypt/renewal-hooks/deploy
printf '#!/bin/sh\nsystemctl reload nginx\n' | sudo tee /etc/letsencrypt/renewal-hooks/deploy/reload-nginx.sh >/dev/null
sudo chmod 755 /etc/letsencrypt/renewal-hooks/deploy/reload-nginx.sh
sudo systemctl enable --now certbot.timer
sudo certbot renew --dry-run
```

## 4. Proveriti javni pristup

```sh
curl -I http://explorer6.app/login
curl -fI https://explorer6.app/login
curl -fI 'https://explorer6.app/api/social/blogs/published?page=1&pageSize=20'
docker compose -f docker-compose.yml -f docker-compose.deploy.local.yml ps
```

Prvi odgovor treba da sadrži `Location: https://explorer6.app/login`. Na HTTPS adresi pregledati prijavu i direktni čet sa dva naloga. U mrežnom panelu pregledača potvrditi `wss://explorer6.app/hubs/social/conversations` i poruke koje stižu bez osvežavanja stranice.

Pri promeni Compose podešavanja na serveru uvek navesti oba fajla istim redosledom. Pre promene proveriti konačno mapiranje komandom `docker compose -f docker-compose.yml -f docker-compose.deploy.local.yml config`. `docker-compose.deploy.local.yml` je lokalno podešavanje servera, pa njegove vrednosti mogu da nadjačaju portove iz `.env`.

## Potvrđeno na Hetzner serveru

Platformski tim je potvrdio da domen pokazuje na server i da Hetzner Cloud Firewall propušta portove 22, 80 i 443. Frontend je prebačen na lokalni port 4200, Nginx reverse proxy je postavljen, Let's Encrypt sertifikat je izdat, a automatsko obnavljanje je konfigurisano i provereno. HTTP zahtev prelazi na HTTPS uz očuvanje putanje. Prijava, API zahtevi i direktni čet preko bezbedne WebSocket veze rade, a postojeći podaci su očuvani. Ove provere su prijavljene nakon primene na serveru.
