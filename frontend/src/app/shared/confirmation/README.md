# Potvrda na mestu dugmadi

`Confirmation` je prezentaciona komponenta koja pita korisnika pre radnje. Stoji na mestu
dugmadi elementa na koji se odnosi, nikada kao prozor preko stranice. Sama ništa ne šalje
serveru: komandu poziva stranica, tek kad stigne izlaz `confirmed`.

Potvrda je obavezna za radnju koja ne može da se poništi (brisanje). Za povratnu radnju je
dozvoljena, ali nije obavezna.

## Ulazi i izlazi

- `question`: pitanje koje imenuje element, npr. `Delete “Old Town walk”?`.
- `consequence`: šta će se desiti, npr. `The tour will be permanently deleted.`.
- `confirmLabel`: glagol radnje, npr. `Delete`. Nikada `Confirm` ili `Yes`.
- `pendingLabel`: tekst istog dugmeta dok zahtev traje, npr. `Deleting...`.
- `irreversible` (podrazumevano `true`): dugme za potvrdu je crveno. Za povratnu radnju
  prosledi `false`, pa je dugme obično primarno.
- `pending` (podrazumevano `false`): zahtev traje, oba dugmeta su onemogućena.
- `error` (`string | null`): poruka servera, prikazana unutar potvrde.
- Izlazi `cancelled` i `confirmed` nemaju vrednost.

## Obaveze stranice

Komponenta ne zna za ostatak stranice, pa ova pravila ispunjava stranica:

1. **Najviše jedna otvorena potvrda (P8).** Stranica pamti jedan ID, a ne po jedan za svaki
   element. Otvaranje druge potvrde zatvara prvu bez slanja.
2. **Dok zahtev traje, druga potvrda ne može da se otvori (P9).** Stranica prosleđuje
   `pending` potvrdi i istim signalom onemogućava ostalu dugmad u listi.
3. **Greška ostaje u potvrdi (P10).** Potvrda ostaje otvorena, pa korisnik može da pokuša
   ponovo ili da odustane. Izuzetak je odgovor 404: element više ne postoji, pa stranica
   zatvara potvrdu, ponovo učitava listu i poruku servera prikazuje iznad liste, do sledeće
   radnje korisnika.
4. **Odustajanje posle neuspeha ponovo učitava listu (P11).** Posle neuspeha stranica ne zna
   da li je lista na ekranu još tačna.

## Primer

```ts
import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { Confirmation } from '../../../../shared/confirmation/confirmation';
import { serverMessage } from '../../../../shared/util/server-message';

protected readonly tours = httpResource<TourDto[]>(() => '/api/exploration/tours/mine');

// Jedan signal za celu stranicu, pa je otvorena najviše jedna potvrda (P8).
protected readonly deletingId = signal<string | null>(null);
protected readonly pending = signal(false);
protected readonly confirmationError = signal<string | null>(null);
protected readonly error = signal<string | null>(null);
protected readonly busy = computed(() => this.pending() || this.tours.isLoading());

protected askToDelete(tour: TourDto): void {
  this.closeConfirmation();
  this.deletingId.set(tour.id);
}

protected cancelDelete(): void {
  this.closeConfirmation();
}

protected async delete(tour: TourDto): Promise<void> {
  this.pending.set(true);
  this.confirmationError.set(null);
  try {
    await this.tourAuthoring.delete(tour.id);
    this.deletingId.set(null);
    this.tours.reload();
  } catch (failure) {
    const message = serverMessage(failure, 'Could not delete the tour.');
    if (failure instanceof HttpErrorResponse && failure.status === 404) {
      // Ture više nema: potvrda se zatvara, a poruka ide iznad liste (P10).
      this.deletingId.set(null);
      this.error.set(message);
      this.tours.reload();
    } else {
      this.confirmationError.set(message);
    }
  } finally {
    this.pending.set(false);
  }
}

private closeConfirmation(): void {
  const failed = this.confirmationError() !== null;
  this.deletingId.set(null);
  this.confirmationError.set(null);
  this.error.set(null);
  if (failed) this.tours.reload(); // P11
}
```

```html
@if (error(); as error) {
  <p class="notice notice--danger" role="alert">{{ error }}</p>
}

<!-- u @for petlji, na mestu dugmadi jedne ture -->
@if (deletingId() === tour.id) {
  <app-confirmation
    [question]="'Delete “' + tour.name + '”?'"
    consequence="The tour will be permanently deleted."
    confirmLabel="Delete"
    pendingLabel="Deleting..."
    [pending]="pending()"
    [error]="confirmationError()"
    (cancelled)="cancelDelete()"
    (confirmed)="delete(tour)"
  />
} @else {
  <button class="button" type="button" [disabled]="busy()" (click)="askToDelete(tour)">
    Delete
  </button>
}
```

I ostale radnje na stranici (promena strane, filtera, druga komanda) treba da pozovu
`closeConfirmation()`. Ako lista ima strane, a obrisan je jedini element na strani većoj od
1, stranica prvo smanji `page`; vidi `shared/pagination/README.md`. Primer u stvarnom kodu je
`shared/notifications/notification-reading/notification-list/`.
