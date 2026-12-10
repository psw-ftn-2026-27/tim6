# Zakazani poslovi iz funkcionalnog modula

Zakazani posao je poziv koda tvog modula u zadato vreme. Shared čuva posao u `shared` šemi,
budi ga kada dođe vreme, i to radi i posle restarta servera. Tvoj modul ne zna koja tehnika
posao izvršava: on samo zakazuje posao i piše handler.

Posao se identifikuje parom (naziv posla, ID entiteta). Naziv je string koji poseduje tvoj
modul, sa prefiksom modula, npr. `payment.discount-start`. Drži ga u konstanti, jer ga koriste
i komanda koja zakazuje i handler. Za jedan par postoji najviše jedan zakazan posao.

## Zakazivanje, pomeranje i otkazivanje

U aplikacionom sloju svog modula referenciraj `Shared.Contracts` i zatraži `IJobScheduler`
kroz konstruktor servisa. Vreme se uvek zadaje u UTC-u (`DateTimeKind.Utc`); drugačije vreme
se odbija.

- `ScheduleAsync(jobName, entityId, scheduledFor)` zakazuje posao. Ako par već ima zakazan
  posao, taj posao se pomera na novo vreme i ne nastaje drugi. Pomeranje je zato isto što i
  ponovno zakazivanje.
- `CancelAsync(jobName, entityId)` briše zakazan posao para. Ako ga nema, poziv prolazi bez
  greške.

Zakazivanje se čuva u `shared` šemi, odvojeno od transakcije tvog modula. Zato zakaži posao
tek pošto je tvoj entitet uspešno sačuvan.

```csharp
public sealed class DiscountManagementService
{
    private readonly IDiscountRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJobScheduler _jobs;

    public DiscountManagementService(IDiscountRepository repository, IUnitOfWork unitOfWork,
        IJobScheduler jobs)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _jobs = jobs;
    }

    public async Task CreateAsync(DiscountDto dto)
    {
        var discount = new Discount(dto.Percentage, dto.ValidFrom, dto.ValidTo);
        _repository.Add(discount);
        await _unitOfWork.SaveChangesAsync();

        await _jobs.ScheduleAsync(DiscountJobs.Start, discount.Id, discount.ValidFrom);
        await _jobs.ScheduleAsync(DiscountJobs.End, discount.Id, discount.ValidTo);
    }

    public async Task DeleteAsync(Guid discountId)
    {
        // ... učitaj, obriši i sačuvaj popust ...

        await _jobs.CancelAsync(DiscountJobs.Start, discountId);
        await _jobs.CancelAsync(DiscountJobs.End, discountId);
    }
}
```

Kada administrator promeni „važi od“ ili „važi do“, komanda sačuva izmenu i ponovo pozove
`ScheduleAsync` za iste parove, pa se poslovi pomeraju.

## Handler

Handler je klasa u aplikacionom sloju tvog modula koja implementira `IJobHandler`. `JobName`
kaže za koji naziv posla je zadužen, a `HandleAsync` dobija ID entiteta i vreme za koje je
posao bio zakazan. Kod jednokratnog posla ID entiteta uvek postoji.

```csharp
public static class DiscountJobs
{
    public const string Start = "payment.discount-start";
    public const string End = "payment.discount-end";
}

public sealed class DiscountStartHandler : IJobHandler
{
    private readonly IDiscountRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DiscountStartHandler(IDiscountRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public string JobName => DiscountJobs.Start;

    public async Task HandleAsync(Guid? entityId, DateTime scheduledFor)
    {
        var discount = await _repository.GetAsync(entityId!.Value);
        if (discount is null)
        {
            return;
        }

        discount.Start();
        await _unitOfWork.SaveChangesAsync();
    }
}
```

Handler radi kao komanda: učita agregat, pozove metodu na njemu i sačuva jednom, kroz unit of
work svog modula. Handler sme da proveri samo da li entitet još postoji. Provera stanja ide u
metodu agregata, ovde `Start`, koja ne radi ništa ako je popust već počeo, jer pravilo o stanju
ne pripada aplikacionom sloju. Posao se izvršava u sopstvenoj transakciji. Pravilo šta se dešava u zakazano
vreme pripada agregatu tvog modula, a Shared ne zna ništa o njemu.

Dva saveta za svaki handler:

- **Pre posledice proveri trenutno stanje.** Entitet je od zakazivanja mogao da se promeni ili
  nestane. Handler ne gleda na sat, nego u stanje entiteta.
- **Napiši ga tako da mu ponavljanje ne škodi.** Ako server padne posle izvršenog posla, a pre
  nego što zabeleži uspeh, posao može da se izvrši još jednom. Handler iz primera tada vidi da
  je popust već počeo, pa `Start` ne radi ništa.

Handler dobija vreme za koje je posao bio zakazan, a ne trenutno vreme. Ako server nije radio
u zakazano vreme, posao se izvrši čim server proradi, pa handler sam odlučuje da li je
zakasnio i šta tada radi. Handler koji odluči da ne uradi ništa je uspešan posao.

Ako handler baci izuzetak, greška se beleži uz pokušaj, a posao se ponavlja u sledećem krugu
mehanizma, sa istim zakazanim vremenom. Posao ima najviše četiri pokušaja (prvi i tri
ponavljanja); posle četvrtog neuspeha ostaje neuspešan. Ne hvataj izuzetak u handler-u samo
da bi ga sakrio, jer se tada greška nigde ne vidi. Uspešan posao se nikad ne izvršava ponovo.
Neuspešan jednokratni posao administrator može ručno da pokrene ponovo, osim ako je za isti
par u međuvremenu zakazan nov posao. To je jedan nov pokušaj, a ranije greške ostaju
zabeležene.

## Periodični handler

Periodični posao se izvršava jednom u svakom periodu i ne vezuje se za entitet. Definišeš ga
handler-om koji implementira `IPeriodicJobHandler` i nosi učestalost u `Interval`. Ne zakazuješ
ga sam: mehanizam pri pokretanju napravi prvi posao, koji se izvršava odmah, a kada se jedno
izvršavanje završi, pravi sledeće jedan period posle zakazanog vremena prethodnog. Ako server
nije radio nekoliko perioda, propušteni periodi se preskaču: sledeće izvršavanje je prvi period
posle trenutnog vremena. ID entiteta je tada `null`.

```csharp
public sealed class ExpiredDiscountsCleanupHandler : IPeriodicJobHandler
{
    public string JobName => "payment.expired-discounts-cleanup";

    public TimeSpan Interval => TimeSpan.FromDays(1);

    public async Task HandleAsync(Guid? entityId, DateTime scheduledFor)
    {
        // ... učitaj popuste kojima je istekao rok, primeni pravilo i sačuvaj ...
    }
}
```

## Registracija handler-a

Handler se registruje u `AddXxxModule` tvog modula, metodom `AddJobHandler<THandler>()` iz
`Shared.Infrastructure`. Ista metoda važi i za periodični handler.

```csharp
public static IServiceCollection AddPaymentModule(this IServiceCollection services,
    IConfiguration configuration)
{
    // ... postojeće registracije modula ...

    services.AddJobHandler<DiscountStartHandler>();
    services.AddJobHandler<DiscountEndHandler>();

    return services;
}
```

`Infrastructure` sloj modula ne sme da referencira `Shared.Contracts`, pa red koji pominje
`IJobHandler` ostaje u Shared-u, unutar `AddJobHandler`.

## Testovi

U testovima je izvršavanje u pozadini isključeno, a zakazivanje radi. Test kome treba
izvršen posao sam ga pokreće: iz DI opsega fabrike zatraži `JobRunningService` i pozove
`RunAsync` sa ID-jem posla.

Konkretne nazive poslova, učestalost periodičnih poslova i proveru stanja dogovara tim koji
poseduje modul.
