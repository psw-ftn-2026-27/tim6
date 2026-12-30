# Filter traka

`FilterBar` je prezentaciona komponenta sa filterima iznad liste: polje za pretragu (opciono),
padajuće liste i dugme `Reset filters`. Formu drži stranica, a traci prosleđuje njena polja.
Na jednoj stranici stoji najviše jedna filter traka.

- `searchField` (podrazumevano `null`): polje forme za pretragu. Bez njega se pretraga ne
  prikazuje.
- `searchLabel` (podrazumevano `Search`): natpis polja za pretragu.
- `dropdowns`: niz `FilterDropdown`, svaki sa natpisom `label`, poljem forme `field` i opcijama
  `options` (`value` i `label`). Natpisi u jednoj traci moraju da budu različiti.
- `resetDisabled` (podrazumevano `false`): onemogućava samo `Reset filters`, dok su svi filteri
  na početnim vrednostima.
- `disabled` (podrazumevano `false`): onemogućava celu traku dok traje komanda. Dok se lista
  učitava, traka ostaje omogućena; vidi „Zašto traka radi i tokom učitavanja“.
- Izlaz `filtersChanged` javlja da je korisnik izabrao vrednost. Kod pretrage stiže na Enter
  ili kada korisnik napusti polje, a ne na svako slovo.
- Izlaz `filtersReset` javlja klik na `Reset filters`. Traka ne zna početne vrednosti, pa ih
  vraća stranica.

## Primer

```ts
import { form } from '@angular/forms/signals';
import { FilterBar, FilterDropdown } from '../../../../shared/filter-bar/filter-bar';

const INITIAL_FILTER = { name: '', difficulty: '' };

protected readonly filterForm = form(signal(INITIAL_FILTER));
protected readonly dropdowns: FilterDropdown[] = [
  {
    label: 'Difficulty',
    field: this.filterForm.difficulty,
    options: [
      { value: '', label: 'All' },
      { value: 'Easy', label: 'Easy' },
      { value: 'Hard', label: 'Hard' },
    ],
  },
];
protected readonly filterIsInitial = computed(
  () => this.filterForm.name().value() === '' && this.filterForm.difficulty().value() === '',
);

// Filter za koji je lista tražena. Adresa zahteva čita njega, a ne formu.
private readonly requestedFilter = signal(INITIAL_FILTER);

protected changeFilter(): void {
  this.rememberTours(); // vidi shared/list-state/README.md
  this.requestedFilter.set(this.filterForm().value());
  this.page.set(1);
}

protected resetFilter(): void {
  this.filterForm().reset(INITIAL_FILTER);
  this.changeFilter();
}
```

```html
<app-filter-bar
  [searchField]="filterForm.name"
  searchLabel="Search by name"
  [dropdowns]="dropdowns"
  [resetDisabled]="filterIsInitial()"
  [disabled]="pending()"
  (filtersChanged)="changeFilter()"
  (filtersReset)="resetFilter()"
/>
```

Forma se promeni pre nego što stigne `filtersChanged`. Kada bi adresa zahteva čitala formu,
resurs bi već obrisao listu i stranica ne bi imala šta da zapamti. Zato traženi filter stoji
u posebnom signalu, koji se menja tek posle `rememberTours()`. Promena i poništavanje filtera
uvek vraćaju listu na prvu stranu.

## Zašto traka radi i tokom učitavanja

Kada korisnik unese tekst u pretragu pa klikne na padajuću listu, polje prvo javi promenu i
učitavanje počne. Kada bi se traka tada onemogućila, klik bi propao. Zato joj stranica prosleđuje
`pending()`, a ne `busy()`.

Korisnik zato može da promeni filter i dok se lista učitava. `httpResource` tada otkazuje
prethodni zahtev, pa se uvek prikaže lista za poslednji izbor. `rememberTours()` mora da pamti
listu koja je na ekranu (`displayedTours()`), jer resurs usred učitavanja nema vrednost.
