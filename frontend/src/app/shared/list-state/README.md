# Učitavanje i greška liste

`ListState` je prezentaciona komponenta koja stoji na mestu liste dok nema šta da se prikaže.
Bez greške piše „Loading...“, a sa greškom prikazuje poruku i dugme `Try again`.

- `error` (`string | null`): poruka servera, ili `null` dok se lista učitava.
- Izlaz `tryAgain` nema vrednost; stranica na njega ponovo učita resurs.

## Primer

Stranica ima jedan izračunat signal, `displayedTours`: listu koja je na ekranu, ili `null`.
Zato se `<app-list-state>` i lista nikada ne vide istovremeno.

```ts
import { ListState } from '../../../../shared/list-state/list-state';
import { serverMessage } from '../../../../shared/util/server-message';

protected readonly tours = httpResource<PageResult<TourDto>>(
  () => `/api/exploration/tours?page=${this.page()}&pageSize=${this.pageSize}`,
);

private readonly previousTours = signal<PageResult<TourDto> | null>(null);
protected readonly displayedTours = computed(() => {
  if (this.tours.hasValue()) return this.tours.value();
  return this.tours.isLoading() ? this.previousTours() : null;
});
protected readonly loadError = computed(() =>
  this.tours.error() && !this.tours.isLoading()
    ? serverMessage(this.tours.error(), 'Could not load tours.')
    : null,
);

protected tryAgain(): void {
  this.previousTours.set(null);
  this.tours.reload();
}

private rememberTours(): void {
  const tours = this.displayedTours();
  this.previousTours.set(tours !== null && tours.items.length > 0 ? tours : null);
}
```

```html
@if (displayedTours(); as result) {
  <div class="list-refresh" [class.list-refresh--loading]="tours.isLoading()">
    <div class="list-refresh__status" role="status">
      @if (tours.isLoading()) {
        <span class="list-refresh__label">Loading...</span>
      }
    </div>
    <div class="list-refresh__content stack">
      <!-- prazno stanje, ili lista i paginacija -->
    </div>
  </div>
} @else {
  <app-list-state [error]="loadError()" (tryAgain)="tryAgain()" />
}
```

## Zašto stranica pamti prethodnu listu

`httpResource` zadržava vrednost posle `reload()`, ali je briše čim se promeni adresa zahteva,
npr. strana ili filter. Da lista ne bi nestala dok nova ne stigne, stranica je zapamti
**pre** nego što promeni adresu: prvo `rememberTours()`, pa `page.set(...)`. Dok se lista
učitava, paginacija i dugmad u listi su onemogućeni, a filter traka radi (vidi
`shared/filter-bar/README.md`).

Filter i broj strane se promene odmah, a lista na ekranu je još stara. Da korisnik ne bi
pogrešno protumačio podatke, okvir `list-refresh` izbledi staru listu i iznad nje ispiše
„Loading...“. Natpis ne pomera listu i ostaje vidljiv i kada je korisnik pri dnu stranice.

Ako se adresa menja i mimo korisnika (na stranici notifikacija kada stigne nova), uz listu se
pamti i adresa za koju važi, da se ne bi pojavila neka starija lista. Primer je
`shared/notifications/notification-reading/notification-list/`.
