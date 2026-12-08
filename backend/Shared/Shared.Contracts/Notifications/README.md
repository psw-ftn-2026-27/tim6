# Notifikacije iz funkcionalnog modula

Svaki tip pripada modulu koji proizvodi događaj. Modul registruje tip i traži
slanje; `Shared` proverava katalog i primaočeva podešavanja. Funkcionalni modul
ne čita podešavanja.

## Ime tipa i tekstovi

- `Type` je stabilan identifikator oblika `<module>.<event-name>`, malim slovima,
  sa crticama između reči događaja: `payment.gift-card-received`. Isti string stoji
  u registraciji, `SendNotificationDto` i klijentskom handleru. Ne menjaj ga za
  već poslate notifikacije, jer je sačuvan uz njih.
- `Name` je kratak engleski naziv tipa za podešavanja, npr. `Gift card received`.
  Piši ga kao oznaku, bez tačke na kraju.
- `Description` je obavezna neprazna engleska rečenica koja kaže kada korisnik
  dobija taj tip, npr. `Get notified when you receive a gift card.` U opisu nema
  podataka pojedinačnog događaja, jer se isti tekst prikazuje svim korisnicima.
- `Title` u `SendNotificationDto` je kratak engleski naslov konkretne notifikacije,
  npr. `Gift received`. `Text` je engleska rečenica sa pojedinostima tog događaja,
  npr. `You received a new gift card worth 50 EC.`

Katalog odbija prazan `Type`, `Name` ili `Description`, kao i dupliran `Type`.
Slanje neregistrovanog tipa se odbija. Novi tip je podrazumevano uključen.

## Ugovor za slanje

U aplikacionom sloju svog modula referenciraj `Shared.Contracts` i zatraži
`INotificationApi` kroz konstruktor servisa. Pozovi `SendAsync` kada događaj zaista
nastane. Poziv čuva notifikaciju u `shared` šemi i nije zavisan od toga da li je
primalac trenutno prijavljen.

`SendNotificationDto` prima `RecipientId` (`Guid` korisnika), `Type` (string koji
poseduje tvoj modul, npr. `payment.gift-card-received`), `Title`, `Text` i opcionu
`EntityId` (opcioni `Guid` povezanog sadržaja). Tip nije centralni enum.
Prilikom pravljenja DTO-a za slanje koristi named argumente, da bi svaka vrednost
bila jasno povezana sa svojim poljem.
Klijentski handler odgovarajućeg tipa od identifikatora sastavlja javnu rutu.
Identifikator ne daje pravo pristupa sadržaju; odredišna stranica i njen server
primenjuju svoja uobičajena pravila.

## Registracija tipa

Modul okuplja opise svojih tipova u internoj extension metodi, koju poziva iz
postojećeg `Add<Name>Module` metoda:

```csharp
internal static IServiceCollection AddPaymentNotificationTypes(this IServiceCollection services)
{
    services.AddNotificationType("payment.gift-card-received", "Gift card received",
        "Get notified when you receive a gift card.");
    return services;
}

// U AddPaymentModule:
services.AddPaymentNotificationTypes();
```

Registracija koristi `Shared.Infrastructure`; samo aplikacioni sloj funkcionalnog
modula koristi `Shared.Contracts`. Njegov infrastrukturni sloj ne referencira
`Shared.Contracts` direktno.

## Primer slanja

```csharp
public sealed class GiftCardSendingService
{
    private readonly INotificationApi _notifications;

    public GiftCardSendingService(INotificationApi notifications)
    {
        _notifications = notifications;
    }

    // U stvarnoj komandi pozovi ovo pošto je poklon uspešno sačuvan.
    public Task NotifyRecipientAsync(Guid recipientId, Guid giftCardId) =>
        _notifications.SendAsync(new SendNotificationDto(
            RecipientId: recipientId,
            Type: "payment.gift-card-received",
            Title: "Gift received",
            Text: "You received a new gift card.",
            EntityId: giftCardId));
}
```

Pozovi `SendAsync` pošto je događaj uspešno sačuvan. `RecipientId` je `Guid`
primaoca, a `EntityId` je opcioni `Guid` povezanog sadržaja. Poziv nije zavisan od
toga da li je primalac trenutno prijavljen. Za isključen tip uspešno se završava
bez čuvanja i isporuke; ranije notifikacije ostaju. Konkretan događaj, tekst i
rutiranje dogovaraju se sa timom koji poseduje modul.

Klijentski handler je opisan u `frontend/src/app/shared/notifications/README.md`.
