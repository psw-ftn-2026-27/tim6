# Razgovor: kvalitet testova za direktne poruke i pročitanost

Razgovor sa agentom Claude Code, 29. 12. 2026, grana `analysis/radaa4`, polazni commit `ccdff27`.
Poruke su prenijete doslovno iz zapisa sesije. Izostavljeni su pozivi alata i njihovi ispisi, kao i
završni zahtjev da se ovaj dokument napravi. Lična putanja do privremenog foldera zamijenjena je
oznakom `<privremeni-folder>`; taj folder više ne postoji.

Povezani dokumenti:
- [Rezultati namjernog kvarenja](rezultati-kvarenja.md)
- [Primjer testa za prvo otvaranje razgovora](primjer-testa-prvo-otvaranje-razgovora.md)

---

# Korisnik

Želim da sprovedemo analizu kvaliteta automatskih testova u modulu Social. Zanima me da li stvarno štite od regresije ili smo samo nabili code coverage. Najviše me zanimaju testovi za direktne poruke i pročitanost, jer sam to radila.
Prije analize mi pomozi da razumijem šta konkretno treba gledati da se ovo dobro uradi. Brine me da će analiza, ako ostanemo na visokom nivou, otići u pogrešnom pravcu. Predloži mi 4 do 5 konkretnih kriterijuma, za svaki kratko objasni zašto je bitan i daj po jedan primjer iz našeg koda. Reci i da li bi imalo smisla da namjerno pokvarimo neko pravilo i vidimo da li će test pasti. Još ništa ne pokreći i ne mijenjaj kod.

---

# Agent

Prvo ću pročitati testove i kod za poruke, da primjeri budu iz stvarnog koda. Samo čitam, ništa ne pokrećem.

Da, ima smisla namjerno pokvariti pravila, i to bih uzela kao glavni dokaz u analizi. Da ne odemo u širinu, **krenimo od pravila, a ne od testova**: popišemo šta poruke moraju da garantuju, pa za svako pravilo tražimo test koji bi pao kad se ono prekrši.

Sve ispod je zaključeno čitanjem koda, ništa nije pokrenuto.

## Kriterijumi

**1. Ima li svako pravilo test?**
- **Zašto:** rupe se ne vide dok gledaš samo postojeće testove.
- **Primjer:** `OpenDirectAsync` testiramo za postojeći razgovor, razgovor sa sobom i nepostojećeg korisnika. Nijedan test ne otvara **nov** razgovor (`DirectConversationMessagingService.cs:47-49`).
- **Još jedna rupa:** nijedan test u Social ne provjerava da autsajder ne može da se priključi hubu (`DirectConversationHub.cs:18`). Exploration ima takav test.

**2. Da li test provjerava rezultat ili samo izvrši kod?**
- **Zašto:** ovo je razlika između pokrivenosti i zaštite.
- **Primjer:** `participant_reads_the_conversation_and_its_messages` izvrši mapiranje `IsRead` (`ConversationReadRepository.cs:111`), ali ga nijedan test ne provjerava. Da uvijek vraća `false`, testovi bi vjerovatno prošli, a oznaka pročitanosti na frontendu ne bi radila.

**3. Razlikuju li početni podaci ispravno ponašanje od pogrešnog?**
- **Zašto:** i dobra provjera je slijepa ako oba ponašanja daju isti rezultat.
- **Dobar primjer:** `overview_counts_only_unread_messages...`. Seed ima pročitanu, sopstvenu, nepročitanu i obrisanu poruku, pa bi uklanjanje bilo kog uslova brojanja promijenilo očekivani broj 1.

**4. Da li odbijanje dokazuje pravi razlog i da ništa nije upisano?**
- **Zašto:** 400 može stići i iz drugog razloga, a `AGENTS.md` traži provjeru da upisa nema.
- **Primjer:** `outsider_cannot_send_to_a_direct_conversation` provjerava samo status. `empty_message_is_rejected_without_being_stored` provjerava i bazu.

**5. Pada li test samo kad je ponašanje pokvareno?**
- **Zašto:** zbog lažnih uzbuna tim prestaje da vjeruje testovima.
- **Primjer:** `overview_lists_only_conversations_with_messages...` traži tačnu listu od dva razgovora. Novi razgovor s porukama za istog korisnika u seedu oborio bi ga iako kod radi. Provjera redoslijeda jeste korisna, ali očekivanje treba izvesti iz seeda.

## Namjerno kvarenje

Van baze znanja: ovo se zove mutaciono testiranje. Napraviš jednu malu, realnu grešku, pokreneš testove i vratiš kod. Ako nijedan ne padne, greška je „preživjela“. Ne treba nam nova biblioteka, dovoljno je nekoliko ručnih izmjena:

| Izmjena | Moje predviđanje |
|---|---|
| Ukloniti `DeletedAt == null` iz brojanja nepročitanih | test pada |
| Ukloniti provjeru autora iz `ChatMessage.MarkAsRead` | pada jedinični test u `Shared.Conversations.Tests` |
| `IsRead` uvijek `false` | **preživljava** |
| Ukloniti `SaveChangesAsync` iz `OpenDirectAsync` | **preživljava** |
| Ukloniti provjeru pristupa u hubu | **preživljava** |
| Ukloniti `ReadAt == null` iz `GetUnreadFromOthersAsync` | preživljava, ali **nije rupa** |

Zadnji red je zamka: domen svakako ignoriše već pročitane poruke, pa se ponašanje ne mijenja. Zato za svaku preživjelu grešku prvo pitamo da li bi je korisnik primijetio.

Na šta treba paziti:
- **Oba projekta:** pokrećemo `Social.Tests` i `Shared.Conversations.Tests`, jer dio pravila živi u zajedničkom domenu.
- **Razlog pada:** seed koristi iste domenske metode, pa kvarenje domena može oboriti test iz pogrešnog razloga.
- **Lokalni podaci:** testovi Social modula prazne lokalni Neo4j graf, pa bi izgubila razvojne podatke o praćenjima.
- **Izolacija:** kvarimo u odvojenom git worktree-u, da ništa ne završi u tvojoj grani.

Predlažem da prvo uradimo samo poruke i pročitanost: tabela „pravilo → test → šta bi ga oborilo“, pa ovih šest izmjena. Tek onda isti postupak širimo na ostatak modula.

Koja još pravila o porukama i pročitanosti moraju da važe, a ne vidiš ih ovdje? Ti si to pisala, pa ćeš lakše primijetiti šta fali.

Da li da napravim tabelu pravila, pa u odvojenom worktree-u isprobam ovih šest izmjena, uz to da pokretanje testova isprazni tvoj lokalni Neo4j graf?

---

# Korisnik

moze, napravi tabelu i isprobaj te izmjene u odvojenom worktree-u, neo4j graf slobodno isprazni; dodaj jos dvije stvari koje su mi bitne: da se lista konverzacija sortira po zadnjoj poruci a ne po datumu kad je konverzacija napravljena, i da se vrijeme prvog citanja ne mijenja kad korisnik opet otvori chat. pokvari i to dvoje pa da vidimo hoce li neki test pasti; kad smo testove za social pokretali dva puta zaredom padali su jer se stara baza ne stigne obrisati za 30 sekundi. to nemoj racunati kao da je test uhvatio gresku. za svaki pad provjeri da li je pao bas onaj test koji treba i zbog cega. napravi pauzu izmedju pokretanja ili pokreni samo testove koji ti trebaju. i prvo ih pokreni bez izmjena da znamo da je sve zeleno; na kraju mi napravi tabelu sta si pokvario, sta si ocekivao, sta se stvarno desilo i koji test je pao. za ono sto je prezivjelo napisi da li bi korisnik to primijetio i kako bi to rijesio. na mojoj grani nista ne mijenjaj

---

# Agent

Krećem: prvo gledam kako testovi prave i brišu bazu, da razdvojim pad zbog okruženja od pravog pada, pa pravim worktree izvan tvog foldera.

Slobodno je samo 3,4 GB memorije, pa idem na dva toka umjesto tri. Jedan koristi postojeći Neo4j, a drugi privremeni sa ograničenom memorijom.

Do sada je pet izmjena gotovo, a sve se poklapa s predviđanjima. Preostale se završavaju same, pa čekam.

Vremena kreiranja se razlikuju 4,6 ms i idu suprotnim redom od zadnjih poruka, pa je pad stvaran. Čistim samo ono što sam ja napravila: baze `explorer-mut*`, privremeni kontejner i dva worktree-a.

Testovi za poruke i pročitanost većinom stvarno štite od regresije: uhvatili su i oba pravila koja su ti bitna. Našli smo ipak **tri prave rupe**: `IsRead`, otvaranje novog razgovora i pristup hubu.

Bez izmjena je sve bilo zeleno: `Shared.Conversations.Tests` 27/27 i cijeli `Social.Tests` 512/512. Za svaku izmjenu sam pokrenula svih 27 zajedničkih i 23 Social testa za poruke. U svakom pokretanju pao je najviše jedan test, i to na provjeri baš tog pravila. Pada zbog brisanja baze nije bilo, jer je svako pokretanje dobilo novu bazu.

## Šta sam pokvarila

Za 1–6 očekivanje je iz prethodne poruke. Za 7–9 je iz čitanja testova, nisam ga zapisala unaprijed.

| # | Šta je pokvareno | Očekivano | Stvarno | Koji test je pao i zašto |
|---|---|---|---|---|
| 1 | Obrisane poruke se broje kao nepročitane | pad | **pad** | `overview_counts_only_unread_messages_of_the_other_participant_that_are_not_deleted`: očekivano 1, dobijeno 2 |
| 2 | Autor može da označi svoju poruku kao pročitanu (samo domen) | pad | **pad** | `author_does_not_mark_their_own_message_as_read`: `ReadAt` je dobio vrijednost |
| 3 | `IsRead` je uvijek `false` | preživljava | **preživjelo** | nijedan |
| 4 | Nov razgovor se ne sačuva | preživljava | **preživjelo** | nijedan |
| 5 | Hub ne provjerava pristup | preživljava | **preživjelo** | nijedan |
| 6 | Upit učitava i već pročitane poruke | preživljava | **preživjelo** | nijedan |
| 7 | Lista se sortira po datumu kreiranja razgovora | pad | **pad** | `overview_lists_only_conversations_with_messages_from_the_latest_message`: obrnut redoslijed |
| 8 | Novo čitanje mijenja vrijeme prvog (samo domen) | pad | **pad** | `repeated_reading_keeps_the_time_of_the_first_reading`: 10:02 umjesto 10:01 |
| 9 | Isto kao 8, uz uklonjen filter iz upita | pad | **pad** | isti test, isti razlog |

Izmjenu 9 sam dodala jer vrijeme prvog čitanja čuvaju i domen i upit. Tek kad se uklone oba, vrijeme se stvarno mijenja pri ponovnom otvaranju chata.

## Šta je preživjelo

| # | Da li bi korisnik primijetio? | Kako riješiti |
|---|---|---|
| 3 | **Da.** Pošiljalac nikad ne bi vidio da je poruka pročitana. | Test upita: `ThirdExplorersReadMessage` ima `IsRead` true, a `ThirdExplorersUnreadMessage` false. Seed već postoji. |
| 4 | **Da, odmah.** Dobio bi ID razgovora koji ne postoji, pa ne bi mogao da piše nekome prvi put. | Test: `Explorer` otvara razgovor sa `SecondDemoExplorer`, pa provjera da je u bazi sa oba učesnika. |
| 5 | **Vjerovatno ne, i zato je opasno.** Autsajder koji zna ID razgovora saznao bi kad se poruke šalju i brišu, ali ne i sadržaj. | Prenijeti dva testa iz `TourConversationMessagingRealtimeTests`: učesnik se priključuje, autsajder ne. |
| 6 | **Ne.** Domen preskače već pročitane poruke; samo bi se učitavalo više redova. | Ništa, ovo nije rupa. |

## Pravila i testovi

| Pravilo | Zaštita |
|---|---|
| Broje se samo tuđe, nepročitane i neobrisane poruke | dokazano za obrisane (1), ostalo pročitano iz koda |
| Autor ne čita svoju poruku | dokazano (2) |
| Lista ide po zadnjoj poruci | dokazano (7) |
| Vrijeme prvog čitanja se ne mijenja | dokazano, samo jediničnim testom (8, 9) |
| Autsajder ne može da označi poruke kao pročitane | test postoji, nije kvareno |
| Autsajder ne može da šalje | test postoji, ali ne provjerava da poruka nije upisana |
| Pošiljalac vidi da je poruka pročitana | **nema testa** (3) |
| Nov razgovor se sačuva | **nema testa** (4) |
| Samo učesnik prima događaje razgovora | **nema testa** (5) |

O tvoja dva pravila:
- **Sortiranje:** test radi, ali zavisi od toga što je `Direct` u seedu napravljen prije drugog razgovora (razlika 4,6 ms). Ako neko obrne redoslijed, test više ne bi razlikovao ova dva sortiranja. Vrijedi to napisati u komentaru u seedu.
- **Prvo čitanje:** vrijeme se sada nigdje ne prikazuje, frontend dobija samo `isRead`. Greška bi zato bila vidljiva samo u bazi.

Tvoja grana je nepromijenjena, a privremene baze, kontejner i worktree-ove sam obrisala. Lokalni Neo4j više nema tvoja razvojna praćenja.

Prvo bih riješila 4, pa 5, pa 3.

Da li da na novoj grani napišem testove za te tri rupe i ponovim iste tri izmjene, da potvrdimo da sada padaju?

---

# Korisnik

hajde da se fokusiramo na 4, otvaranje novog razgovora; objasni mi detaljno al jednostavno: sta se desi u kodu od klika na Message do upisa u bazu, sta je tacno pokvareno kad se izbaci SaveChangesAsync i zasto onda korisnik dobije id razgovora koji ne postoji. i zasto postojeci testovi za OpenDirectAsync to ne vide, sta oni ustvari provjeravaju; onda mi pokazi kako bi izgledao test koji bi to uhvatio. zanima me i da li je dovoljno provjeriti samo da je razgovor u bazi ili treba provjeriti i ucesnike, i sta bi se desilo ako dvoje ljudi u isto vrijeme otvore razgovor jedno sa drugim; test napisi u odvojenom worktree-u, pokazi mi da prolazi na ispravnom kodu a pada kad se izbaci cuvanje. na mojoj grani nista ne mijenjaj

---

# Agent

Pratim put od klika do baze kroz stvarni kod, uključujući ograničenja u bazi koja odlučuju šta se dešava kad dvoje otvore razgovor istovremeno.

Test radi ono što treba, a trka se potvrdila. Sklanjam sondu, pokvarene kopije i privremene resurse. Ostavljam samo worktree sa čistim testom.

Baze imaju nastavak `-social`, pa ih ovo brisanje nije našlo. Popravljam to:

Novi test prolazi na ispravnom kodu, a pada kad se izbaci čuvanje. Učesnike **treba** provjeriti. Kad dvoje otvore razgovor istovremeno, mogu nastati **dva razgovora**, i to sam uspjela da izazovem.

## Od klika do baze

1. **Klik na Message** poziva `open(user.userId)` (`conversation-list.ts:58`).
2. **Frontend šalje** `POST /api/social/conversations/direct/{otherUserId}` i čeka ID razgovora.
3. **Kontroler** uzima tvoj ID iz tokena i poziva `OpenDirectAsync`.
4. **Servis** (`DirectConversationMessagingService.cs:33-50`) redom:
   - `CreateDirect` pravi razgovor sa dva učesnika **u memoriji**. Tu dobija i ID, a razgovor sa samim sobom se odbija.
   - `GetDirectAsync` traži postojeći razgovor. Ako ga nađe, vraća njegov ID i tu je kraj.
   - Provjerava da drugi korisnik postoji. Ako ne postoji, vraća 404.
   - `Add(candidate)` samo kaže EF-u: „ovo treba upisati“.
   - `SaveChangesAsync()` **tek sada** upisuje razgovor i oba učesnika.
   - Vraća `candidate.Id`.
5. **Frontend** otvara `/social/messages/{id}`.

## Šta je pokvareno bez `SaveChangesAsync`

ID ne pravi baza, nego naš kod (`Guid.NewGuid()`), prije upisa. Zato `return candidate.Id` radi i kad ništa nije sačuvano. Kad se zahtjev završi, EF kontekst nestaje, a s njim i razgovor.

Kao da dobiješ broj narudžbe, a narudžbu niko nije zapisao. Server vraća 200, a greška izbija tek na sljedećoj stranici: učitavanje razgovora i slanje poruke vraćaju 404.

## Zašto postojeći testovi to ne vide

Nijedan ne stigne do čuvanja:

| Test | Gdje se završi | Šta provjerava |
|---|---|---|
| Isti razgovor ponovo | `return existing.Id` | vraća se stari ID i nema novog razgovora |
| Razgovor sa sobom | izuzetak u `CreateDirect` | 400 |
| Nepostojeći korisnik | izuzetak prije `Add` | 404 |

To su dobri testovi, ali za druga pravila. Glavni slučaj, prvo otvaranje, nema test.

## Test

```csharp
[Fact]
public async Task first_opening_of_a_direct_conversation_stores_it_with_both_participants()
{
    var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
    Guid[] participants = [WellKnownUsers.Explorer, FollowSeed.SecondDemoExplorer];

    var response = await client.PostAsync(
        $"/api/social/conversations/direct/{FollowSeed.SecondDemoExplorer}", null);

    response.StatusCode.Should().Be(HttpStatusCode.OK);
    var id = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
    using var context = Factory.CreateContext<SocialDbContext>();
    context.Conversations.Where(conversation => conversation.Id == id).ToList()
        .Should().ContainSingle()
        .Which.Participants.Select(participant => participant.UserId)
        .Should().BeEquivalentTo(participants);
}
```

`SecondDemoExplorer` je izabran jer stvarno postoji u Identity modulu, a sa `Explorer` nema razgovor u seedu. Baza se čita kroz nov kontekst, pa test vidi samo ono što je zaista upisano.

| Kod | Novi test | Ostala 23 testa za poruke |
|---|---|---|
| Ispravan | prolazi | prolaze |
| Bez `SaveChangesAsync` | **pada**: `the collection is empty` | prolaze |
| Sačuvan pogrešan sagovornik | **pada**: pogrešan ID učesnika | prolaze |

## Da li je dovoljno provjeriti da razgovor postoji?

Nije. Treći red to pokazuje: razgovor postoji, ali sa pogrešnom osobom. Provjera postojanja bi prošla, a pravi sagovornik ne bi mogao da ga otvori. Uloge i datum ne bih provjeravala, jer bi test postao krhkiji bez veće koristi.

## Kad dvoje otvore razgovor istovremeno

Van baze znanja: ovo je *race condition* (trka). Oba zahtjeva provjere bazu prije nego što je ijedan upisao, oba zaključe „nema razgovora“ i oba ga naprave.

U privremenom testu desilo se u **5 od 10** istovremenih pokušaja. Kad su zahtjevi išli jedan za drugim, oba puta je nastao samo jedan razgovor.

- **Baza to ne sprečava:** jedinstveni indeks je na (razgovor, učesnik), pa brani istu osobu dvaput u jednom razgovoru, ali ne i dva razgovora istog para.
- **Šta korisnici vide:** svako može pisati u svoj razgovor, pa se u listi ista osoba pojavi dvaput. Sljedeći klik na Message otvara jedan od ta dva, bez garancije koji.
- **Rješenje:** jedinstveno pravilo u bazi za par korisnika. Zahtjev koji zakasni tada vraća već napravljeni razgovor. Dodatna provjera u servisu ne bi pomogla, jer bi trka ostala.

To traži migraciju i vjerovatno izmjenu zajedničkog `Conversation`, pa bih prvo pitala platformski tim. Trku ne bih dodavala u redovne testove, jer bi nekad prošla, a nekad pala.

Tvoja grana je nepromijenjena. Test je nekomitovan u worktree-u `<privremeni-folder>/open-ok`. To je privremeni folder, pa ga ne ostavljaj dugo tamo.

Da li da ovaj test prebacim na novu granu iz `development` i komitujem ga tamo, bez pusha?
