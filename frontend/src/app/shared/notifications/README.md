# Handleri notifikacija u funkcionalnom modulu

Backend registruje tip, naziv i opis, a ekran podešavanja ih čita sa servera.
Frontend ne održava drugi katalog tipova. Handler služi samo da korisnika koji
otvori notifikaciju odvede na javnu rutu njenog modula. Jedan handler može da
podržava više tipova, ali svaki tip sme da ima samo jedan handler.

## Handler

U `modules/<name>/notifications/` napravi klasu koja implementira
`NotificationHandler` iz `shared/notifications/notification-dispatcher.ts`.
`supportedTypes` navodi iste stabilne identifikatore koje modul registruje na
backendu, npr. `payment.gift-card-received`. `handle(notification)` koristi
`inject(Router)` i vodi na javnu rutu svog modula. Ako mu treba konkretan sadržaj,
može da upotrebi `notification.entityId` (`string | null`); proveri `null` pre
sastavljanja adrese. Handler ne poziva endpoint drugog modula i ne odlučuje o
pravu pristupa sadržaju: odredišna stranica i server to proveravaju.

Postojeći primer je
`modules/payment/notifications/gift-card-received-handler.ts`:

```ts
@Injectable()
export class GiftCardReceivedHandler implements NotificationHandler {
  private readonly router = inject(Router);
  readonly supportedTypes = ['payment.gift-card-received'];

  handle(): void {
    void this.router.navigate(['/payment/gift-cards']);
  }
}
```

Ako tip nema handler, dispatcher ga ne otvara. Ranije sačuvana notifikacija ostaje
u spisku. Dispatcher odbija dva handlera za isti tip.

## Registracija

U istom `notifications/` direktorijumu izloži usku funkciju
`provide<Name>NotificationHandlers()` iz `notification-providers.ts`. Svaki
handler prijavi na `NOTIFICATION_HANDLERS` sa `multi: true`:

```ts
export function providePaymentNotificationHandlers(): Provider[] {
  return [{ provide: NOTIFICATION_HANDLERS, useClass: GiftCardReceivedHandler, multi: true }];
}
```

Platformski `app.config.ts` poziva tu funkciju pri pokretanju aplikacije.
Dodavanje funkcije novog modula u `app.config.ts` dogovori sa platformskim timom;
funkcionalni modul ne uvozi tuđi handler ili tip. Rute stranica ostaju u tabeli
ruta modula i učitavaju se po potrebi, dok ulazna tačka za handlere ostaje mala.

## Tekst

Naziv tipa i njegov opis stižu iz backend kataloga i prikazuju se na ekranu
podešavanja. Naslov i tekst pojedinačne notifikacije stižu iz `SendAsync` poziva.
Sva četiri teksta koja korisnik vidi pišu se na engleskom. Pravila za identifikator,
naziv, opis i naslov su u `backend/Shared/Shared.Contracts/Notifications/README.md`.
