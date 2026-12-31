# Deljene komponente i globalne klase

Nova stranica se pravi od ovih delova, da bi izgledala i radila kao ostale. Sopstveni stil
piši samo za ono što ovde ne postoji. Tekstovi u komponentama su na engleskom.

## Delovi stranice sa listom

Ove komponente primaju podatke kroz ulaze, događaje javljaju kroz izlaze i ne koriste servise.
Podatke čita i komande poziva stranica. Uputstvo svake komponente ima primer upotrebe.

| Komponenta | Kada se koristi | Uputstvo |
|---|---|---|
| `<app-confirmation>` | Pre radnje koja ne može da se poništi, na mestu dugmadi elementa | [confirmation](confirmation/README.md) |
| `<app-filter-bar>` | Iznad liste koja može da se pretražuje ili filtrira | [filter-bar](filter-bar/README.md) |
| `<app-list-state>` | Na mestu liste dok se učitava i kada učitavanje ne uspe | [list-state](list-state/README.md) |
| `<app-empty-state>` | Na mestu liste kada nema nijednog elementa | [empty-state](empty-state/README.md) |
| `<app-pagination>` | Ispod liste koju server vraća kao `PageResult` | [pagination](pagination/README.md) |

Stranica ih slaže ovim redom:

```html
<div class="stack">
  <h1>Tours</h1>
  <app-filter-bar ... />

  @if (error(); as error) {
    <p class="notice notice--danger" role="alert">{{ error }}</p>
  }

  @if (displayedTours(); as result) {
    <div class="list-refresh" [class.list-refresh--loading]="tours.isLoading()">
      <div class="list-refresh__status" role="status">
        @if (tours.isLoading()) {
          <span class="list-refresh__label">Loading...</span>
        }
      </div>
      <div class="list-refresh__content stack">
        @if (result.totalCount === 0) {
          <app-empty-state ... />
        } @else {
          @if (result.items.length === 0) {
            <p>Nothing on this page.</p>
          } @else {
            <!-- tabela ili kartice; <app-confirmation> stoji na mestu dugmadi jednog elementa -->
          }
          <app-pagination ... />
        }
      </div>
    </div>
  } @else {
    <app-list-state ... />
  }
</div>
```

Cele primere imaju `core/job-reading/job-list/` (filteri i tabela) i
`shared/notifications/notification-reading/notification-list/` (kartice i potvrda).

## Ostali deljeni delovi

| Deo | Kada se koristi | Uputstvo |
|---|---|---|
| `<app-image-upload>` i `ImageUploading` | Forma prima slike | `frontend/AGENTS.md`, „Shared image upload“ |
| `<app-geographic-map>` | Stranica prikazuje mapu | [geographic-map](geographic-map/README.md) |
| `<app-copy-link>` | Korisnik kopira adresu stranice | [copy-link](copy-link/README.md) |
| `<app-conversation-chat>` | Stranica prikazuje razgovor | primer: `modules/social/direct-conversation-messaging/` |
| `Analytics` | Ključni korak funkcionalnosti se beleži u GA4 | [analytics](analytics/README.md) |
| Handleri notifikacija | Notifikacija vodi na stranicu modula | [notifications](notifications/README.md) |
| `provideNavigation` | Stranica modula dobija stavku u zaglavlju | [navigation](navigation/README.md) |

## Globalne klase

Klase iz `src/styles/_components.scss` i `src/styles/_layout.scss` rade u svakom šablonu, bez
uvoza. Boje, razmaci i veličine fonta dolaze iz `_tokens.scss`.

### Raspored

`stack` daje razmak između delova stranice, `page-header` stavlja naslov levo, a glavnu radnju
desno, `actions` ređa dugmad koja idu zajedno:

```html
<div class="stack">
  <div class="page-header">
    <h1>My tours</h1>
    <div class="actions">
      <a class="button button--primary" routerLink="/exploration/create">Create a tour</a>
    </div>
  </div>
</div>
```

`grid` ređa kartice u kolone, a `narrow` (uz `narrow--small` za kratku formu) drži formu u
uskoj koloni na sredini. Širinu cele stranice (`container`) postavlja `app.html`, pa je
stranica ne dodaje.

```html
<div class="grid"><app-tour-card ... /></div>
<form class="narrow stack">...</form>
```

### Dugmad

`button` je obično dugme. `button--primary` ide na jednu glavnu radnju, a `button--danger`
samo na dugme koje potvrđuje nepovratnu radnju.

```html
<button class="button button--primary" type="button">Save</button>
```

`icon-button` je okruglo dugme koje ima samo ikonicu. Obavezan je `aria-label` koji imenuje
radnju:

```html
<button class="icon-button" type="button" aria-label="Close">
  <span class="material-symbols-outlined" aria-hidden="true">close</span>
</button>
```

### Polja i filteri

`field` povezuje natpis i polje, a `field--invalid` boji okvir kada vrednost nije ispravna.
`choices` je grupa polja za štikliranje:

```html
<div class="field">
  <label for="tour-name">Name</label>
  <input id="tour-name" type="text" [formField]="form.name" />
</div>

<fieldset class="choices">
  <legend>Tags</legend>
  <label><input type="checkbox" [formField]="form.nature" /> Nature</label>
</fieldset>
```

`filters` je red filtera iznad liste. Koristi `<app-filter-bar>`; sama klasa služi kada traka
nema potrebnu vrstu filtera, npr. datum ili polje za štikliranje:

```html
<div class="filters">
  <div class="field">
    <label for="submitted-from">Submitted from</label>
    <input id="submitted-from" type="date" [formField]="filterForm.submittedFrom" />
  </div>
</div>
```

### Lista koja se ponovo učitava

`list-refresh` je okvir liste koja ostaje na ekranu dok nova ne stigne. Uz
`list-refresh--loading` lista izbledi, a `list-refresh__label` iznad nje piše „Loading...“. Ceo
primer je gore, a razlog u uputstvu za [list-state](list-state/README.md).

### Tabela

`table` uvek stoji u `table-wrap`, pa se na telefonu pomera tabela, a ne cela stranica.
`table__cell--nowrap` drži kratku vrednost, npr. datum, u jednom redu:

```html
<div class="table-wrap">
  <table class="table">
    <thead>
      <tr>
        <th scope="col">Name</th>
        <th scope="col">Created</th>
      </tr>
    </thead>
    <tbody>
      <tr>
        <td>{{ tour.name }}</td>
        <td class="table__cell--nowrap">{{ tour.createdAt | date: 'd MMM y' }}</td>
      </tr>
    </tbody>
  </table>
</div>
```

### Kartica i oznaka stanja

`card` je okvir jednog elementa. `card__image` je njegova slika, a `card__placeholder` (za
igre i `card__placeholder--games`) zamena kada slike nema. `badge` imenuje stanje, uz
`badge--success`, `badge--warning`, `badge--danger` ili `badge--accent`:

```html
<article class="card stack">
  <img class="card__image" [src]="tour.image" alt="" />
  <h2>{{ tour.name }}</h2>
  <span class="badge badge--success">Published</span>
</article>
```

### Poruke i pomoćni tekst

`notice` je poruka o celoj radnji, uz `notice--success` ili `notice--danger`. `error` je kratka
greška uz jedno polje, a `meta` sporedan, bleđi tekst:

```html
<p class="notice notice--success" role="status">The tour is published.</p>
<p class="error">Name is required.</p>
<p class="meta">At most 200 characters</p>
```

`empty` je okvir praznog stanja. U novoj stranici koristi `<app-empty-state>`, koji ga već
sadrži; sama klasa ostaje za postojeće stranice i za stavku unutar liste:

```html
<li class="empty">No comments yet.</li>
```

`progress` prikazuje „N od M“:

```html
<div class="progress">
  <p class="meta">2 of 5</p>
  <div class="progress__track">
    <div class="progress__fill" [style.width.%]="40"></div>
  </div>
</div>
```

## Kako se postojeća stranica usklađuje

Radi stranicu po stranicu, a posle svakog koraka je otvori i proveri da radi kao pre.

1. Uporedi stranicu sa primerom iznad i popiši šta sama rešava: učitavanje, grešku, prazno
   stanje, strane, filtere, potvrdu.
2. Uvedi `displayed...` i `loadError` po uputstvu za `list-state` i stavi `<app-list-state>` na
   mesto lokalnih poruka o učitavanju i grešci, a listu stavi u okvir `list-refresh`.
3. Zameni praznu listu sa `<app-empty-state>`, a dugmad za strane sa `<app-pagination>`.
4. Zameni filtere sa `<app-filter-bar>`. Traženi filter prebaci u poseban signal i vrati `page`
   na 1 pri svakoj promeni.
5. Zameni potvrdu sa `<app-confirmation>` i proveri sve četiri obaveze stranice iz njenog
   uputstva.
6. Iz `.scss` fajla stranice obriši stilove koje više ništa ne koristi i lokalne klase koje
   ponavljaju globalne, npr. `.filters` i `.icon-button`. Ako lokalna klasa ima i nešto svoje,
   ostavi samo tu razliku.
7. Proveri stranicu na širini od 360 px: sve mora da se pročita i upotrebi bez vodoravnog
   pomeranja cele stranice.
8. Pokreni `npm run lint` i `npm run build`.

Ako ti treba nešto što komponenta nema, ne pravi svoju verziju i ne menjaj deljenu, nego se
dogovori sa platformskim timom. Nova deljena komponenta ili klasa se dodaje tek kada je
koriste bar dva modula.
