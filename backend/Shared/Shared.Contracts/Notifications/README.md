# Slanje notifikacija iz funkcionalnog modula

U aplikacionom sloju svog modula referenciraj `Shared.Contracts` i zatraži
`INotificationApi` kroz konstruktor servisa. Pozovi `SendAsync` kada događaj zaista
nastane. Poziv čuva notifikaciju u `shared` šemi i nije zavisan od toga da li je
primalac trenutno prijavljen.

`SendNotificationDto` prima `RecipientId` (`Guid` korisnika), `Type` (string koji
poseduje tvoj modul, npr. `payment.gift-card-received`), `Title`, `Text` i opcionu
`EntityId` (opcioni `Guid` povezanog sadržaja). Tip nije centralni enum.
Klijentski handler odgovarajućeg tipa od identifikatora sastavlja javnu rutu.
Identifikator ne daje pravo pristupa sadržaju; odredišna stranica i njen server
primenjuju svoja uobičajena pravila.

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
            recipientId,
            "payment.gift-card-received",
            "Primljen poklon",
            "Dobili ste poklon karticu.",
            giftCardId));
}
```

Konkretan događaj, tekst i rutiranje dogovaraju se sa timom koji poseduje modul.
Klijentski handler za taj tip živi u `modules/<name>/notifications/` i registruje se
preko javne funkcije u `notification-providers.ts`.
