# Razgovor: kvalitet testova za tri funkcionalnosti modula Payment

Razgovor studenta i agenta Claude Code. Poruke su prenete doslovno, osim što su naslovi spušteni za jedan nivo. Izostavljene su kratke poruke o toku rada, pozivi alata i njihov ispis.

- Analizirano stanje koda: commit `276218d1`, grana `payment/kupovina-stepenasti-popust`.
- Specifikacije na koje se razgovor poziva nalaze se u lokalnom folderu `.workspace/specs`, koji nije deo repozitorijuma.
- Prateći sadržaj: [rezultati mutacija](rezultati-mutacija.md), [skripte](skripte/) i [predloženi testovi](predlozeni-testovi/).

## Student

Želim da sprovedemo analizu kvaliteta automatskih testova u ovom rešenju, gde me zanima da li smo nabili code coverage ili stvarno imamo dobre testove koji štite od regresije.

Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.

## Claude

Ključno pitanje za svaki deo koda je: **ako neko sutra pokvari ovo ponašanje, hoće li neki test pasti?** Coverage na to ne odgovara, jer beleži da je red izvršen, a ne da je ishod proveren.

Zasad sam pregledao samo strukturu i nekoliko testova, pa ovo još nije ocena:
- Četiri feature modula imaju oko 1.860 test metoda.
- PR provera traži **najmanje 70% pokrivenosti novih linija**, pa podsticaj za nabijanje coverage-a postoji.
- Frontend nema nijedan `.spec.ts`, pa se analiza odnosi samo na backend.

### Šta analizirati, po važnosti

**1. Jačina provera.** Da li test proverava posledicu ili samo da je kod prošao?
- Uspešna komanda proverava samo status 204, a ne i upisani red u bazi.
- Odbijena komanda ne proverava da je stanje ostalo isto.
- Upit proverava da lista nije prazna, a ne i ko jeste, a ko nije u njoj.
- Očekivana vrednost je izračunata istom formulom kao u kodu, pa test ponavlja i njenu grešku.

**2. Nepokrivena pravila.** Ovde se polazi od koda, a ne od testova. Za svaki agregat i domenski servis popišemo pravila, pa tražimo test za svako:
- obe strane grananja i granične vrednosti (tačno 100, a ne samo 50 i 200)
- nedozvoljene prelaze stanja
- kombinacije pravila, npr. kupon + poklon kartica + popust

Čitanjem samih testova ne vidi se šta nedostaje.

**3. Raspored prema riziku.** Greška u naplati košta više nego greška u opisu ture. Gledamo da li su najjači testovi na novcu, pravima pristupa, prelazima stanja i saradnji modula, ili tamo gde ih je bilo najlakše napisati.

**4. Testovi bez vrednosti.** Provere dodele u konstruktoru, DTO-a i mapiranja, kao i isto pravilo testirano na više nivoa. Oni su najjasniji trag nabijanja coverage-a.

**5. Lažni pozitivi i nestabilnost.** Provere teksta poruke, fiksni brojevi redova, zavisnost od trenutnog vremena. Oni ne propuštaju greške, ali uče tim da ignoriše crvene testove.

Prve tri tačke govore da li ste zaštićeni, a poslednje dve koliko vas testovi nepotrebno koštaju.

### Kako doći do dokaza

Van baze znanja: **Mutaciono testiranje** direktno odgovara na ključno pitanje. Namerno pokvarimo kod (`>` u `>=`, obrišemo proveru, izostavimo čuvanje) i pokrenemo testove. Ako svi prođu, našli smo rupu. To možemo uraditi ručno na 10 do 15 odabranih mesta, bez novog alata. Alat Stryker.NET to automatizuje, ali bi ga morao odobriti platformski tim.

### Kako usmeriti moju pažnju

- **Uzak opseg:** jedan modul po prolazu, jer bih na svih 1.860 testova čitao površno.
- **Dokaz uz svaki nalaz:** konkretna izmena koda koju testovi ne bi uhvatili. Bez toga nalaz je samo utisak.
- **Bez zbirne ocene:** „testovi su 7/10“ ne pomaže. Korisnija je lista nezaštićenih ponašanja, poređana po šteti.
- **Merilo su vaša pravila:** odeljak Testing u `backend/AGENTS.md`, a ne opšte „dobre prakse“. Na primer, to što repozitorijum nema svoj test ovde nije propust.

### Predlog

Počeo bih od modula **Payment**, tačnije od kupovine i popusta: rizik je najveći, a pravila se najviše kombinuju. Popisao bih pravila, upario ih sa testovima i sumnjiva mesta potvrdio ručnim mutacijama, koje odmah vraćam. Ako se postupak pokaže korisnim, ponovimo ga na ostalim modulima.

Da li da krenem sa modulom Payment, uz privremene izmene koda radi mutacija, ili ti je neki drugi modul važniji?

## Student

Treba da radimo analizu konkretong resenja, saljem ti listu specifikacija cije testove treba da pregledamo: payment-pregled-potrosnje, payment-stepenasti-popust, payment-kupovina-stepenasti-popust, sve specifikacije se nalaze u .workspace/specs. Nemoj da bude trajnih izmena u kodu posto radimo analizu kvaliteta

## Claude

Testovi za ove tri specifikacije su **uglavnom stvarni, a ne nabijanje coverage-a**. Ipak, imaju rupe, a najozbiljnije su tamo gde se mešaju novac i više proizvoda ili popusta.

U kopiju koda sam ubacio 30 namernih kvarova i za svaki pustio testove modula Payment, koji bez kvarova svi prolaze (322):
- **15 kontrolnih kvarova** glavnih pravila: testovi su otkrili svih 15.
- **15 kvarova na mestima koja su mi pri čitanju delovala nezaštićeno**: testovi nisu otkrili nijedan.

Ovo nije ocena od 50%, jer sam drugu grupu ciljano birao.

### Ocena po specifikaciji

| Specifikacija | Šta je dobro zaštićeno | Rupe |
|---|---|---|
| Pregled potrošnje | potrošnja, ušteda, besplatne ture, tuđi podaci | jedna, manja |
| Stepenasti popust | redosled i broj stepenica, preklapanje, zabrana izmene posle početka | vlasništvo nad proizvodom, prikaz stepenica |
| Kupovina po stepenastom popustu | izbor stepenice, zauzimanje mesta, odbijanje više cene | kombinacije proizvoda, popusta i kupona |

### Nezaštićena ponašanja, po šteti

**Visoka šteta**
1. **Popust na tuđ proizvod.** Provera vlasništva i ponude može da se obriše i iz pravljenja i iz izmene stepenastog popusta (P6). Testirana je samo za popust sa jednim procentom, a ovo su zasebne metode (`DiscountAuthoringService.cs`).
2. **Popust se prelije na druge ture u korpi.** Ako se u `CalculateCurrentPrices` izgubi provera kom proizvodu popust pripada, i ostale ture pojeftine.
3. **Kupon sakrije poskupljenje.** Ako se viđena cena poredi sa cenom posle kupona, kupac plaća višu cenu bez potvrde (P5, P6). Test koristi kupon od 10%, premali da to otkrije.
4. **Stavka čiju cenu kupac nije video.** Kupovina može da prođe i kada klijent ne pošalje cenu neke stavke.

**Srednja šteta**

5. **Kupovina pre početka popusta zauzima mesto**, iako P1 to izričito zabranjuje.
6. **Istekao stepenasti popust uz nov popust sa jednim procentom:** kupac može da dobije redovnu cenu umesto snižene.
7. **Cena za druge module:** `GetCurrentPricesAsync` može da ignoriše stepenice, pa bi Exploration prikazao pogrešnu cenu.
8. **Zamenjeni broj kupaca i procenat u spisku i izveštaju.** Oba testa očekivanu vrednost računaju preko `DiscountTiersDto.From`, istog koda koji proveravaju, pa greše zajedno s njim.

**Niska šteta**

9. Napomena o starim kupovinama može da se prikaže svakom kupcu koji je nešto kupio (P5).
10. Granice od 1% i 100% za stepenicu nisu testirane kao dozvoljene.
11. Tura van popusta može da dobije oznaku stepenice i zauzme mesto.
12. Zakazivanje poslova za stepenasti popust može da se obriše. Šteta je mala jer se njegova cena računa uživo.

### Još dva zapažanja
- **Popust sa jednim procentom** je van ovih specifikacija, ali se oslanja na cenu sačuvanu u korpi, koju menjaju zakazani poslovi. U testovima modula Payment nema nijedne provere tih poslova. To nisam proverio kvarom, ali je rizik veći nego u tački 12.
- **Istovremena kupovina istog mesta** nema test, što je u specifikaciji svesno prihvaćeno.

### Zaključak
Planirani testovi postoje i proveravaju posledice, a trivijalne nisam našao. Slabost je u planu: pravila su uglavnom testirana jedno po jedno, sa jednim popustom i jednim proizvodom, a greške ostaju na njihovim kombinacijama.

Tvoj kod nije menjan. Privremeni kontejner i kopiju sam obrisao, a ostala je samo preuzeta Docker slika `postgres:17-alpine`, koju koristi i vaš `docker-compose.yml`.

Predlažem da prvo dodate testove za tačke 1–4, a zatim ispravite očekivane vrednosti u tački 8. Hoćeš li da ti pripremim predlog tih testova, bez upisivanja u projekat?

## Student

Pripremi predlog tih testova, bez upisivanja u projekat uz detaljnije objasnjenje kako bi izgledalo resavanje glavnih problema

## Claude

Pripremio sam pet novih testova i ispravku dva postojeća. U privremenoj kopiji svih 327 testova prolazi na sadašnjem kodu, a **svaki kvar koji ovi testovi treba da otkriju sada obara baš njih**. U projekat ništa nije upisano.

Sadašnji kod radi ispravno u svim ovim slučajevima. Zato se ne menja produkcioni kod, već se dodaje zaštita od budućih izmena.

### Problem 1: popust na tuđ proizvod

**Zašto je promaklo:** pravilo je u `DiscountConflictChecker`, ali ga svaka od četiri metode servisa poziva zasebno. Testirani su samo pozivi za popust sa jednim procentom.

**Rešenje:** po jedan integracioni test za pravljenje i izmenu. Period je za 20 do 22 dana, da zahtev ne bi bio odbijen zbog preklapanja, pa bi test prolazio iz pogrešnog razloga.

U `DiscountAuthoringCommandTests.cs`:

```cs
[Fact]
public async Task New_tiered_discount_with_another_owners_product_is_rejected_and_nothing_is_stored()
{
    var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
    using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
    var discountCountBefore = arrangeContext.Discounts.Count();
    var dto = new SaveTieredDiscountDto(
        [ProductSeed.SecondExplorersTourInOffer.Id], new DiscountTiersDto([new(3, 30)], 5), Today.AddDays(20), Today.AddDays(22));

    var response = await client.PostAsJsonAsync("/api/payment/discounts/tiered", dto);

    response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    using var assertContext = Factory.CreateContext<PaymentDbContext>();
    assertContext.Discounts.Should().HaveCount(discountCountBefore);
}

[Fact]
public async Task Changed_tiered_discount_with_another_owners_product_is_rejected_and_stays_as_it_was()
{
    var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
    var seeded = DiscountSeed.ExplorersScheduledTieredDiscount;
    var dto = new SaveTieredDiscountDto(
        [ProductSeed.SecondExplorersTourInOffer.Id], new DiscountTiersDto([new(4, 60)], 15), Today.AddDays(20), Today.AddDays(22));

    var response = await client.PutAsJsonAsync($"/api/payment/discounts/{seeded.Id}/tiered", dto);

    response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    using var assertContext = Factory.CreateContext<PaymentDbContext>();
    var stored = assertContext.Discounts.Single(discount => discount.Id == seeded.Id);
    stored.ProductIds.Should().BeEquivalentTo(seeded.ProductIds);
    stored.Tiers!.Items.Should().Equal(seeded.Tiers!.Items);
    stored.Tiers.RemainingPercentage.Should().Be(seeded.Tiers.RemainingPercentage);
    stored.Period.Should().Be(seeded.Period);
}
```

### Problem 2: popust se prelije na drugu turu

**Zašto je promaklo:** nijedan test ne proverava cenu ture van popusta kada je u korpi zajedno sa turom na stepenastom popustu.

**Rešenje:** korpa sa obe ture, uz proveru **one druge**. Isti test pokriva i tačku 11, jer proverava da ta tura nema oznaku stepenice.

U `CartCheckoutTests.cs`, kao i naredna dva testa:

```cs
[Fact]
public void Tiered_discount_does_not_change_the_price_of_a_product_that_is_not_on_it()
{
    var tieredProduct = CreateGroupProduct();
    var otherProduct = new Product(Guid.NewGuid(), "Bački salaši", tieredProduct.OwnerId, 100, OfferedOn);
    var cart = CreateCartWith(tieredProduct, otherProduct);

    var cartPrice = _cartCheckout.CalculatePrice(
        cart, [tieredProduct, otherProduct], [CreateTieredDiscount(tieredProduct)], null, null, PurchasedAt);

    var otherItem = cartPrice.Items.Single(item => item.EntityId == otherProduct.EntityId);
    otherItem.OriginalPrice.Should().Be(100);
    otherItem.TierPercentage.Should().BeNull();
    otherItem.RemainingSeats.Should().BeNull();
}
```

### Problem 3: kupon sakrije poskupljenje

**Zašto je promaklo:** cena raste sa 210 na 240 EC, a kupon u postojećem testu je 10%.

| Kupon | Cena posle kupona | Pogrešno poređenje sa viđenih 210 |
|---|---|---|
| 10% | 216 | i dalje odbija, pa se greška ne vidi |
| 20% | 192 | propušta kupovinu, pa test pada |

**Rešenje:** poseban test sa kuponom od 20%. Mogao bi se samo promeniti broj u postojećem testu, ali se tada ne bi videlo zašto je baš 20.

```cs
[Fact]
public void Purchase_at_a_higher_price_than_seen_is_rejected_even_if_the_coupon_lowers_it_below_the_seen_price()
{
    var product = CreateGroupProduct();
    var cart = CreateCartWith(product);
    var tieredDiscount = CreateTieredDiscount(product);
    tieredDiscount.TakeSeat(product.Id);
    var buyersWallet = CreateBuyersWalletWith(1000);
    var coupon = new Coupon(product.OwnerId, product.Id, 20, PurchasedAt.AddDays(1), PurchasedAt.AddDays(-1));

    var purchase = () => _cartCheckout.Purchase(
        cart,
        buyersWallet,
        [new Wallet(product.OwnerId)],
        [product],
        [tieredDiscount],
        new Dictionary<Guid, int> { [product.EntityId] = 210 },
        coupon,
        null,
        PurchasedAt);

    purchase.Should().Throw<DomainException>();
    buyersWallet.Payments.Should().BeEmpty();
}
```

### Problem 4: cena koju kupac nije video

**Zašto je promaklo:** pravilo postoji samo kao komentar u kodu, a nema ga ni u specifikaciji. Do ovoga realno dolazi kada kupac doda turu u drugom tabu, pa klikne „Buy“ na staroj stranici.

**Rešenje:** test, a preporučujem i da pravilo dopišete u specifikaciju.

```cs
[Fact]
public void Purchase_with_an_item_whose_price_the_buyer_has_not_seen_is_rejected()
{
    var seenProduct = CreateGroupProduct();
    var unseenProduct = new Product(Guid.NewGuid(), "Bački salaši", seenProduct.OwnerId, 100, OfferedOn);
    var cart = CreateCartWith(seenProduct, unseenProduct);
    var buyersWallet = CreateBuyersWalletWith(1000);

    var purchase = () => _cartCheckout.Purchase(
        cart,
        buyersWallet,
        [new Wallet(seenProduct.OwnerId)],
        [seenProduct, unseenProduct],
        [],
        new Dictionary<Guid, int> { [seenProduct.EntityId] = 300 },
        null,
        null,
        PurchasedAt);

    purchase.Should().Throw<DomainException>();
    buyersWallet.Payments.Should().BeEmpty();
}
```

### Problem 8: test greši zajedno sa kodom

**Zašto je promaklo:** očekivana vrednost se računa preko `DiscountTiersDto.From`, istog koda koji pravi odgovor. Ako `From` zameni broj kupaca i procenat, obe strane su jednako pogrešne.

**Rešenje:** u `DiscountAuthoringQueryTests.cs` upisati konkretne vrednosti iz seed-a:

```cs
// Discount_list_shows_the_tiers_in_order...
listed.Tiers.Should().BeEquivalentTo(
    new DiscountTiersDto([new(3, 30), new(10, 20), new(5, 10)], 5), options => options.WithStrictOrdering());

// Report_of_an_ended_tiered_discount...
report.Tiers.Should().BeEquivalentTo(
    new DiscountTiersDto([new(5, 50), new(10, 25)], 0), options => options.WithStrictOrdering());
```

Ako neko promeni te stepenice u seed-u, mora da promeni i test. To je prihvatljiva cena, jer inače test ne štiti prikaz.

### Kako sprečiti iste rupe ubuduće

Pri pisanju odeljka „Testovi“ u specifikaciji postavite četiri pitanja:
1. **Šta ne sme da se promeni?** Pored ture na popustu, proverite i onu koja nije na njemu.
2. **Da li test pada iz pravog razloga?** Proverite da zahtev ne odbija neko drugo pravilo.
3. **Da li brojevi razlikuju ispravan kod od pogrešnog?** Kupon od 10% nije, a kupon od 20% jeste.
4. **Odakle dolazi očekivana vrednost?** Ne sme da je računa kod koji se testira.

Ostaju tačke 5, 6 i 7: kupovina pre početka popusta, nov popust posle isteklog i cena za druge module. Njih bih uradio sledeće.

Želiš li da ovih pet testova i dve ispravke upišem u projekat na trenutnoj grani, bez commit-a?

## Student

Nemoj menjati kod u projektu, Sačuvaj kao markdown dokument ovu konverzaciju u direktorijum `docs/analysis/ZoranSarenac`. Ako je usput generisan interesantan propratni sadržaj (npr. prototipovi ili skripte za analizu), sačuvaj njih odvojeno.

Na kraju formiraj commit na grani analysis/ZoranSarenac i uradi push. Zatim ispiši ovde u konzolu punu adresu commita na centralnom repozitorijumu. Primer: https://github.com/Clean-CaDET/tutor/commit/9d3f671042e91bda63e20dfdbe9c31204f9d6b12
