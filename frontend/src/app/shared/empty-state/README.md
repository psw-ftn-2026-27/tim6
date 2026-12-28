# Prazno stanje

`EmptyState` je prezentaciona komponenta koja stoji na mestu liste kada nema nijednog
elementa. Prikazuje ikonicu, jednu rečenicu i, po potrebi, vezu ka stranici koja pomaže.

- `icon`: ime simbola iz fonta `material-symbols`, npr. `notifications_off`.
- `message`: rečenica na engleskom. Kada je lista prazna zbog filtera, poruka to kaže
  (`No failed jobs.`), umesto da tvrdi da podataka nema.
- `action` (podrazumevano `null`): `{ label, link }`, tekst veze i putanja u aplikaciji.

Izlaza nema.

## Primer

```ts
import { EmptyState } from '../../../../shared/empty-state/empty-state';
```

```html
@if (result.totalCount === 0) {
  <app-empty-state
    icon="map"
    message="You have no tours."
    [action]="{ label: 'Create a tour', link: '/exploration/create' }"
  />
}
```

Lista sa stranama prikazuje prazno stanje samo kada je `totalCount` nula. Ako je prazna samo
trenutna strana, piše „Nothing on this page.“, a paginacija ostaje; vidi
`shared/pagination/README.md`. Prazno stanje se ne prikazuje dok se lista učitava ni kada
učitavanje ne uspe; vidi `shared/list-state/README.md`.
