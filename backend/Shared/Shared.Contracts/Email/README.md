# Mejl iz funkcionalnog modula

Tvoj modul šalje mejl jednim pozivom i ne zna ništa o mail serveru. Šablon i podatke daje
modul, a Shared pronalazi adresu primaoca, popunjava šablon i predaje mejl mail serveru u
pozadini. Za nov mejl ne menjaš kod u Shared-u.

## Šablon i polja

Šablon ima naslov (`Subject`) i telo (`Body`), oba obavezna. Polje je ime u dvostrukim
vitičastim zagradama, npr. `{{tourName}}`. Ime polja sadrži samo slova, cifre i donju crtu.
Vrednosti polja daješ u rečniku `Data` (ime polja → vrednost), bez zagrada.

Šablon drži u konstanti svog modula, pored koda koji šalje mejl. Piši ga na engleskom, kao i
ostale tekstove koje korisnik vidi. Telo je običan tekst, bez HTML-a.

```csharp
public static class TourEmails
{
    public static readonly EmailTemplateDto TourPublished = new(
        Subject: "Your tour {{tourName}} is published",
        Body: "Hello, your tour {{tourName}} is now visible to explorers: {{link}}");
}
```

**Obraćanje je uvek opšte.** Ime korisnika ne postoji u sistemu, pa šablon počinje opštim
pozdravom, npr. `Hello,`, a ne imenom primaoca.

**Polje koje nedostaje.** Ako šablon koristi polje za koje u `Data` nema vrednosti, mejl se ne
šalje. Grešku ne vidi tvoja komanda, jer je ona već odgovorila, nego posao slanja: zabeleži se
kao neuspešan, sa greškom koja imenuje polje, i vidi se na administratorskoj stranici
`/admin/jobs`.

## Rezervisano polje `link`

Polje `link` popunjava platforma. Ti zadaješ samo putanju stranice klijenta u `LinkPath`, npr.
`/tours/42`, a platforma joj dodaje adresu klijenta iz konfiguracije (`Email:ClientBaseUrl`),
pa primalac dobija pun link, npr. `http://localhost:4200/tours/42`.

- Ne stavljaj `link` u `Data`, jer se ta vrednost ne koristi.
- Šablon koji koristi `{{link}}`, a mejl nema `LinkPath`, pada kao polje koje nedostaje.
- Mejl bez linka ima `LinkPath: null` i šablon bez `{{link}}`.

## Slanje

Aplikacioni sloj tvog modula već referencira `Shared.Contracts`, pa samo zatraži `IEmailApi`
kroz konstruktor servisa. Pozovi `SendAsync` pošto je tvoj entitet uspešno sačuvan.

`SendEmailDto` prima `RecipientId` (`Guid` korisnika), `Template`, `Data` i opcioni
`LinkPath`. Primaoca navodiš samo po ID-ju; adresu pronalazi platforma. Jedan mejl ide jednom
primaocu. Koristi named argumente, da bi svaka vrednost bila jasno povezana sa svojim poljem.

```csharp
public sealed class TourPublishingService
{
    private readonly ITourRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailApi _emails;

    public TourPublishingService(ITourRepository repository, IUnitOfWork unitOfWork, IEmailApi emails)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _emails = emails;
    }

    public async Task PublishAsync(Guid authorId, Guid tourId)
    {
        var tour = await _repository.GetAsync(tourId)
            ?? throw new NotFoundException("Tour doesn't exist.");
        tour.Publish(authorId);
        await _unitOfWork.SaveChangesAsync();

        await _emails.SendAsync(new SendEmailDto(
            RecipientId: authorId,
            Template: TourEmails.TourPublished,
            Data: new Dictionary<string, string> { ["tourName"] = tour.Name },
            LinkPath: $"/tours/{tour.Id}"));
    }
}
```

`SendAsync` ne čeka mail server: sačuva mejl u `shared` šemi i zakaže posao `shared.send-email`
za sada, pa komanda odmah odgovara. Mejl se šalje u pozadini, kroz mehanizam zakazanih poslova
(`Shared.Contracts/Jobs/README.md`), pa važe njegova pravila. Ako mail server ne radi ili
primalac nema adresu, slanje se ponavlja, a posle četvrtog neuspeha posao je neuspešan i vidi
se na `/admin/jobs`. Ako server padne posle slanja, a pre nego što zabeleži uspeh, mejl
izuzetno može da stigne dva puta.

## Notifikacija i mejl

Mejl i notifikacija su dva odvojena kanala. Notifikacija ne ide automatski i mejlom, a mejl ne
pravi notifikaciju. **Modul koji želi oba kanala poziva oba:** `INotificationApi.SendAsync`
(`Shared.Contracts/Notifications/README.md`) i `IEmailApi.SendAsync`.

## Lokalno i u testovima

Lokalno mejl ide na testni mail server Mailpit, koji ne isporučuje mejl stvarnom primaocu.
Pokreni ga pre nego što pošalješ mejl; SMTP sluša na portu `1025`, a poslate mejlove vidiš u
pregledaču na `http://localhost:8025`. U CI-ju Mailpit radi kao servis, pored Postgres-a.

U testovima je izvršavanje poslova u pozadini isključeno. Test tvog modula koji pozove
`SendAsync` vidi zakazan posao, a mejl se ne šalje dok test sam ne pokrene posao.

Konkretan mejl, njegov tekst i putanju linka dogovara tim koji poseduje modul.
