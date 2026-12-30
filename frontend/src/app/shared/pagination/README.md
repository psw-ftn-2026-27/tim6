# Paginacija

`Pagination` je prezentaciona komponenta za listu koju server vraća kao `PageResult`.
Prikazuje dugmad `Previous` i `Next` i tekst „Page 1 of 4 · 73 jobs“. Na prvoj i na
poslednjoj strani odgovarajuće dugme je onemogućeno.

- `result`: `PageResult` koji je na ekranu; iz njega čita ukupan broj.
- `page`: trenutna strana, od 1.
- `pageSize`: isti broj koji stranica šalje serveru.
- `singular` i `plural`: imenica uz ukupan broj, npr. `job` i `jobs`.
- `disabled` (podrazumevano `false`): onemogućava oba dugmeta dok se lista učitava ili
  komanda traje.
- Izlaz `pageChanged` nosi broj nove strane.

## Primer

```ts
import { Pagination } from '../../../../shared/pagination/pagination';

protected readonly page = signal(1);
protected readonly pageSize = 20;

protected changePage(page: number): void {
  this.rememberTours(); // prethodna lista ostaje na ekranu, vidi shared/list-state/README.md
  this.page.set(page);
}
```

```html
@if (result.items.length === 0) {
  <p>Nothing on this page.</p>
} @else {
  <!-- lista -->
}
<app-pagination
  [result]="result"
  [page]="page()"
  [pageSize]="pageSize"
  singular="tour"
  plural="tours"
  [disabled]="busy()"
  (pageChanged)="changePage($event)"
/>
```

## Obaveze stranice

- Promena filtera vraća `page` na 1.
- Kada komanda ukloni jedini element sa strane veće od 1, stranica smanji `page` pre ponovnog
  učitavanja, inače korisnik ostaje na strani koje više nema.
- Strana može da se isprazni i mimo ove stranice, npr. iz drugog taba. Tada piše „Nothing on
  this page.“, a paginacija ostaje vidljiva: `Previous` vodi na poslednju postojeću stranu.
- Kada je `totalCount` nula ili učitavanje ne uspe, paginacija se ne prikazuje.
