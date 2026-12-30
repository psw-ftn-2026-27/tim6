# Stavke modula u zaglavlju

Modul prijavljuje svoje stranice kao jednu grupu stavki, a zaglavlje ih prikazuje bez ikakve
izmene. Korisnik vidi stavku ako ima bar jednu od uloga koje ona navodi. Dok modul ne prijavi
grupu, u zaglavlju stoji obična veza ka njegovoj početnoj stranici, samo za prijavljene korisnike.

## Prijava grupe

U svom modulu napravi `navigation/navigation-providers.ts`, sa jednom funkcijom koja poziva
`provideNavigation`. Primer za `modules/exploration/navigation/navigation-providers.ts`:

```ts
import { Provider } from '@angular/core';
import { provideNavigation } from '../../../shared/navigation/navigation-menu';

export function provideExplorationNavigation(): Provider {
  return provideNavigation({
    key: 'exploration',
    startItem: { name: 'All tours', address: '/exploration', roles: ['explorer', 'administrator'] },
    items: [{ name: 'My tours', address: '/exploration/mine', roles: ['explorer'] }],
  });
}
```

- `key` je ime tvog modula. Naziv grupe i njeno mesto u zaglavlju određuje platforma.
- `startItem` je početna stranica modula i uvek je prva. Ostale stavke se prikazuju redom kojim su
  navedene u `items`; ako ih nema, niz je prazan.
- `name` je kratak naziv na engleskom, a `address` puna adresa stranice, sa `/` na početku.
- `roles` navodi bar jednu ulogu. Bez nje `npm run build` ne prolazi.

Datoteka sadrži samo podatke. Ne uvozi stranice ni rute modula: učitava se pri pokretanju
aplikacije, pa bi sa sobom povukla i njih. Prevodilac to ne prijavljuje, zato proveri uvoze.

Kada tim prvi put prijavi grupu, platformski tim dodaje jedan red u `app.config.ts`, npr.
`provideExplorationNavigation(),`. Svaka kasnija izmena stavki menja samo
`navigation-providers.ts` tvog modula.

## Izbor uloga

Uloge su `explorer`, `administrator` i `guest`, a `guest` je korisnik koji nije prijavljen.
Prijavljen korisnik nema ulogu `guest`.

1. Pronađi sve što stranica čita sa servera čim se otvori (`httpResource` u stranici).
2. Na kontroleru, i na samoj metodi ako ga ima, pogledaj ko sme da čita:
   `[Authorize(Roles = "explorer")]` dozvoljava samo ulogu `explorer`, `[Authorize]` svakog
   prijavljenog korisnika, a bez tog atributa ili uz `[AllowAnonymous]` sme i `guest`.
3. Navedi samo uloge kojima su dozvoljena sva ta čitanja. Ako ih je više, izaberi kojima je
   stranica namenjena.

U primeru lista objavljenih tura traži samo `[Authorize]`, pa stavka navodi obe uloge, a `My tours`
čita podatke dozvoljene samo istraživaču. Stranicu za više uloga prijavi jednom, sa svim ulogama, a
ne po jednom za svaku.

## Šta se ne prijavljuje

- Stranica čija adresa traži identifikator, npr. `/exploration/tours/:id`. Do nje se stiže sa druge
  stranice.
- Dve stavke sa istom adresom, ni u različitim grupama, i dve grupe sa istim ključem. Aplikacija se
  tada ne pokreće, a greška je u konzoli pregledača.

## Kada se menja ruta

Adresa je običan tekst, pa niko ne prijavljuje da više ne postoji. Kada promeniš ili ukloniš rutu,
u istoj izmeni promeni i `navigation-providers.ts`, pa klikni stavku i proveri da otvara stranicu.

## Meni ne štiti stranicu

Skrivena stavka ne sprečava korisnika da upiše adresu. Pristup i dalje određuju server i
`roleGuard` na ruti (`frontend/AGENTS.md`, „The Angular subset“).
