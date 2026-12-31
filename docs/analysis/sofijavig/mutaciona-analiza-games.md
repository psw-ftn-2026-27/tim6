# Mutaciona analiza testova modula Games

Razgovor sa agentom (Claude Code) o tome da li testovi u modulu Games (GroupHuntRuns,
HuntWaitingRooms, TeamOffers, TeamInvitations) stvarno štite od regresije ili samo podižu
pokrivenost koda. Mutanti su pokretani nad `origin/development` na `20bb2db9`.

Prateći fajlovi u ovom direktorijumu:

- `mutate.py`: skripta koja primenjuje mutante jedan po jedan, pušta sve testove modula Games i
  vraća izmenu.
- `results.json`: sirovi rezultati skripte.
- `novi-test-ponovni-dolazak.md`: test koji ubija mutanta 1, sa oba rezultata.

---

## 1. Šta uopšte gledati

**Sofija:**

> Želim da sprovedemo analizu automatskih testova u modulu Games (GroupHuntRuns, HuntWaitingRooms,
> TeamOffers, TeamInvitations). Zanima me da li smo samo nabili code coverage ili nas testovi stvarno
> štite od regresije.
>
> Pre analize mi pomozi da razumem šta konkretno treba gledati, da ne ostanemo na "analiziraj
> kvalitet". Razmišljala sam da namerno pokvarimo po jedno pravilo i vidimo da li neki test padne.
> Objasni mi jednostavno, sa primerom iz našeg koda, da li je to dobar način i šta još ima smisla
> gledati. Još ništa ne pokreći i ne menjaj.

**Claude:**

Da, kvarenje po jednog pravila je dobar način, i to je baš ono što pokrivenost ne može da ti kaže.

**Zašto pokrivenost nije dovoljna.** Lekcija `testovi/2-aspekti-kvaliteta-testa.md` kaže:
pokrivenost beleži da je red **izvršen**, a ne da je **proveren**. Test bez ijedne provere daje istu
pokrivenost kao dobar test.

Van baze znanja: ovo što predlažeš ima ime, **mutaciono testiranje** (engl. *mutation testing*).
Namerno uneseš malu grešku u kod (to se zove *mutant*) i pokreneš testove. Ako neki test padne,
mutant je „ubijen” i test štiti to pravilo. Ako svi testovi prođu, mutant je „preživeo”. To znači da
neko može da pokvari to pravilo, a da niko ne primeti.

**Primer 1, mutant koji bi verovatno bio ubijen.** `TeamOffer.IsOpenAt` je `now <= ClosesAt`. Ako
`<=` postane `<`, trebalo bi da padne
`Member_accepting_exactly_ten_minutes_after_the_last_station_is_recorded`, a njegov par
(10 min + 1 s) pokriva drugu stranu granice.

**Primer 2, mutant koji bi mogao da preživi.** Konstruktor `TeamOffer` odbija neuspešan prolaz
(P1), ali jedinični testovi ponudu prave samo od uspešnog prolaza. Hipoteza: brisanje tog `if`-a
niko ne bi primetio.

**Kako da eksperiment bude koristan:**

1. Spisak pravila praviti iz specifikacije i komentara P1, P2…, ne iz testova.
2. Jedna realna izmena po pokušaju: granica (`<=` u `<`), obrnut ili obrisan uslov, preskočena
   dodela, pogrešan `return`.
3. Za svaki pokušaj zapisati pravilo, izmenu i koji test je pao.
4. Zanimljivi su samo preživeli: fali li test, ili je pravilo zaštićeno negde drugde?

**Šta još gledati, prema lekciji.** Mutacije mere samo zaštitu od regresije. Za ostale ocene:
otpornost na refaktorisanje (na primer, ne proveravati tekst poruke izuzetka), trivijalni testovi,
da li integracioni test proverava i status i bazu, da li svaka komanda ima test uspeha i svakog
odbijanja, i da li se iz imena testa razume pravilo.

---

## 2. Pokretanje mutanata

**Sofija:**

> Nemoj samo TeamOffer, hoću po malo iz sva četiri dela, a tvoj primer sa konstruktorom ulazi u
> spisak. Ne moraš da mi šalješ spisak na odobrenje, pokreni odmah.
>
> Napravi poseban worktree od svežeg origin/development, moj radni folder ne diraj. Baza za testove
> je na portu 5432. Za svaki mutant pokvari samo tu jednu stvar, pusti sve testove modula Games (i
> jedinične i integracione) i vrati izmenu pre sledećeg. Pre prvog mutanta pusti testove bez
> izmena, da znamo da sve prolazi.
>
> Ove kandidate sam dobila čitanjem koda sa drugim AI alatom, plus tvoj pod 7. Proveri ih
> pokretanjem, nemoj da im veruješ na reč:
> 1. GroupHuntRun.CheckIn: obriši _arrivals.RemoveAll
> 2. TeamInviter.Invite: obriši proveru da je pozivalac član
> 3. TeamInviter.Invite: obriši EnsureFree
> 4. TeamInviter.CheckDeparture: neka busy uvek bude prazna lista
> 5. TeamInviter.Invite: obriši hunt.EnsureAcceptsPlayers
> 6. TeamInvitation.Withdraw: obriši Version++
> 7. TeamOffer konstruktor: obriši if za neuspešan prolaz
>
> Za poređenje, ovi bi trebalo da budu ubijeni:
> 8. TeamOffer.IsOpenAt: <= u <
> 9. Arrival: pomeri granicu od 5 minuta
> 10. TeamInvitation: pomeri granicu od 15 minuta
> 11. TeamFormer: pokvari proveru za najviše 5 ekipa
>
> Dodaj još jedan iz HuntWaitingRoom koji sam izabereš.
>
> Daj mi tabelu: pravilo, šta si pokvario, ubijen ili preživeo, koji test je pao. Za svaki
> preživeli napiši šta bi igrač osetio, da li je pravilo zaštićeno negde drugde i kakav test fali.
> Na kraju proveri da nijedna izmena nije ostala u kodu.

**Claude:**

Pustila sam 12 mutanata plus dve varijante za tvoj 7. **Svih šest kandidata od drugog alata (1–6)
je preživelo**, a preživele su i obe varijante tvog 7. Svih pet „kontrolnih” (8–12) je ubijeno. Na
kraju sam proverila da u kodu nije ostala nijedna izmena.

**Kako je rađeno:** worktree je napravljen od svežeg `origin/development` (`20bb2db9`). Pre prvog
mutanta: **956/956 prolazi**. Za svaki mutant jedna izmena, pa svih 956 testova modula Games
(jedinični i integracioni, PostgreSQL na 5432), pa `git checkout` pre sledećeg.

### Tabela

| # | Pravilo | Šta je pokvareno | Ishod | Test koji je pao |
|---|---|---|---|---|
| 1 | P5 Run: novi dolazak istog člana zamenjuje stari | `GroupHuntRun.CheckIn`: obrisan `_arrivals.RemoveAll(...)` | **preživeo** | – |
| 2 | P1 Poziv: poziva samo član ekipe | `TeamInviter.Invite`: obrisan `if (!team.IsMember(...))` | **preživeo** | – |
| 3 | P5/P6 Poziv: pozivalac mora biti slobodan | `TeamInviter.Invite`: obrisan `EnsureFree(...)` | **preživeo** | – |
| 4 | P8 Polazak: ko je u međuvremenu zauzet ne kreće | `TeamInviter.CheckDeparture`: `busy = new List<Guid>()` | **preživeo** | – |
| 5 | P1 Poziv: potraga mora primati igrače | `TeamInviter.Invite`: obrisan `hunt.EnsureAcceptsPlayers()` | **preživeo** | – |
| 6 | Konkurentnost: izlazak iz ekipe | `TeamInvitation.Withdraw`: obrisan `Version++` | **preživeo** | – |
| 7 | P1 Ponuda: samo posle uspešnog prolaza | `TeamOffer` konstruktor: obrisan ceo `if` | **ne prevodi se** | CS8629 na `run.CompletedAt.Value` |
| 7b | isto | obrisan `if`, a `.Value` → `!.Value` | **preživeo** | – |
| 7c | isto | uslov sveden na `run.CompletedAt is null` | **preživeo** (ekvivalentan) | – |
| 8 | P1 Ponuda: 10 min, uključivo | `IsOpenAt`: `<=` → `<` | ubijen | `TeamOfferTests.Member_accepting_exactly_ten_minutes_after_the_last_station_is_recorded` |
| 9 | P4 Run: dolasci ≤ 5 min | `Arrival.IsValidAt`: `<=` → `<` | ubijen | `ArrivalTests.Arrival_is_valid_for_five_minutes(secondsLater: 300, isValid: True)` |
| 10 | P1 Poziv: 15 min | odgovor: `now >= ExpiresAt` → `>` | ubijen | `TeamInvitationTests.Answer_when_the_fifteen_minutes_run_out_is_rejected` |
| 11 | P4 Ponuda: najviše 5 ekipa | `TeamFormer`: `>= MaxTeamsPerTourist` → `>` | ubijen | `TeamFormerTests.Explorer_who_has_five_teams_cannot_accept` |
| 12 | P6 Čekaonica: rok se otkazuje kad padne ispod minimuma (izbor agenta) | `CheckFormation`: obrisana grana `DeadlineCancelled` | ubijen | 2 jedinična u `HuntWaitingRoomTests` + integracioni `Leaving_below_the_smallest_group_cancels_the_deadline_and_its_job` |

Za 9 i 10 „pomeranje granice” je urađeno kao zamena `<=`/`>=` na samoj granici. To je najstroža
verzija: test mora da proveri tačno 5. odnosno 15. minut. Konstante (na primer 5 → 6) nisu menjane.

### Preživeli, jedan po jedan

**1. `RemoveAll` u `CheckIn`.** Pronalaženje stanice i dalje radi, jer uslov preskače sopstvene
dolaske. Ali `GroupHuntPlayingQueries` radi
`waiting.SingleOrDefault(arrival => arrival.TouristId == memberId)`.
- *Igrač:* ako dvaput pritisne „Stigao sam” pre nego što stigne drugi član, `SingleOrDefault` baca
  izuzetak. Stranica prolaza vraća 500 celoj ekipi dok stariji dolazak ne istekne (do 5 min).
- *Zaštićeno drugde:* ne.
- *Fali:* test koji proverava da posle drugog dolaska istog člana čeka samo noviji (vidi poglavlje 3).

**2. Provera člana u `Invite`.** Kontroler proverava samo ulogu explorer. Servis ne proverava
članstvo, a konstruktor `TeamInvitation` pozivaoca samo izbaci iz liste pozvanih.
- *Igrač:* bilo koji istraživač koji zna ID tuđe ekipe može da je pozove na potragu. Pri tome je on
  sam automatski upisan kao „Idem”, a članovi dobijaju obaveštenje. Ekipa može da krene u prolaz sa
  strancem.
- *Zaštićeno drugde:* ne. Ovo je najozbiljniji nalaz, praktično rupa u autorizaciji.
- *Fali:* `TeamInviterTests.Explorer_who_is_not_a_member_cannot_invite_the_team` i integracioni test
  da nečlan dobija odbijanje i da se ništa ne čuva.

**3. `EnsureFree` za pozivaoca.** Postoje dobri testovi za samo `ReasonNotFree`, ali nijedan ne
proverava da ga `Invite` zaista poziva.
- *Igrač:* ko je usred prolaza ili u čekaonici može da pošalje poziv. Ekipa troši vreme, a pri
  polasku ga P8 izbacuje. Ko je **već rešio** potragu prolazi i pri polasku, jer `CheckDeparture`
  prosleđuje `progress: null`, pa pravilo „rešio si” niko više ne proverava. Takav igrač ponovo igra
  rešenu potragu.
- *Zaštićeno drugde:* delimično (P8 pri polasku, osim za „rešio”).
- *Fali:* `Invite` od zauzetog pozivaoca se odbija. Bar za „igra prolaz” i „rešio potragu”.

**4. `busy` prazna lista u `CheckDeparture`.** `GroupHuntJoiner` ne proverava prihvaćene pozive, pa
se onaj ko je rekao „Idem” može ubaciti u čekaonicu i dobiti prolaz odatle.
- *Igrač:* kad poziv krene, isti igrač završi u **dva prolaza istovremeno**.
- *Zaštićeno drugde:* ne.
- *Fali:* `CheckDeparture` sa prihvaćenim članom koji je u međuvremenu u čekaonici ili prolazu, pa
  on nije u `outcome.Members`. Isti obrazac kao kod 3: pravilo je testirano, poziv pravila nije.

**5. `EnsureAcceptsPlayers` u `Invite`.**
- *Igrač:* stiže poziv za potragu koja ne prima igrače. Članovi odgovaraju, a na kraju poziv
  završi bez polaska, posle odgovora svih ili posle isteka 15 min.
- *Zaštićeno drugde:* delimično. `CheckDeparture` dobija `huntAcceptsPlayers`, pa prolaz nikad ne
  nastaje. Šteta je izgubljeno vreme i lažna obaveštenja.
- *Fali:* `Invite` za potragu koja ne prima igrače se odbija (jedinični u `TeamInviterTests`).

**6. `Version++` u `Withdraw`.** Odgovori se čuvaju kao JSON u istom redu, a `Version` je token
konkurentnosti. Ako izlazak iz ekipe (A) i „Idem” drugog člana (B) učitaju isti poziv, pa
**A sačuva prvi** bez promene `Version`, onda B-ov `UPDATE ... WHERE Version = staro` i dalje
pogađa red. B time pregazi ceo JSON odgovora.
- *Igrač:* povlačenje onoga ko je izašao iz ekipe se izgubi. On može da krene u prolaz sa ekipom
  koju je napustio. Retko je, ali je tiho.
- *Zaštićeno drugde:* ne. `ConcurrentTeamOfferAcceptanceTests` pokriva ponude, ne povlačenje.
- *Fali:* integracioni test po uzoru na postojeći: dva konteksta učitaju poziv, u jednom `Withdraw`
  i čuvanje, u drugom `Accept`, pa drugo čuvanje mora da padne.

**7 / 7b / 7c. Konstruktor `TeamOffer`.**
- Originalni mutant se ne prevodi. Bez `if`, nullable analiza ne dozvoljava `run.CompletedAt.Value`,
  a upozorenja su greške. To je mala zaštita, ali je čovek zaobilazi jednim `!`.
- **7b** (bez `if`, sa `!`): za prolaz u toku `.Value` baca `InvalidOperationException`. *Igrač*
  dobija 500 umesto jasnog odbijanja. Ponuda se ipak ne čuva, pa podaci ostaju ispravni.
  *Zaštićeno drugde:* upit `MakeUnsavedOfferAsync` proverava `Succeeded` i vraća 404, ali komanda
  `TeamFormingService.MakeOfferAsync` ne proverava. *Fali:* jedinični test da se ponuda za prolaz u
  toku odbija sa `DomainException`, ili integracioni test da „Ostanimo ekipa” za prolaz u toku vraća
  odbijanje, a ne 500.
- **7c:**
  Van baze znanja: ovo je **ekvivalentan mutant**, izmena koja ne menja ponašanje. Zato ga nijedan
  test ne može ubiti.
  `GroupHuntRunStatus` ima samo `InProgress` i `Succeeded`, a `CompletedAt` se postavlja samo uz
  `Succeeded`. Zato je „nije uspešan” isto što i „`CompletedAt` je null”. Test bi počeo da vredi tek
  kad se doda status poput „neuspešan” koji ima vreme završetka.

### Šta iz ovoga čitam

- Granice i agregati su dobro pokriveni: svih pet kontrolnih je ubijeno, a 12 je palo na tri testa,
  i jediničnim i integracionim.
- Slaba tačka je **domenski servis `TeamInviter`**. Njegova pravila su testirana kao izolovane
  funkcije (`ReasonNotFree`), ali nijedan test ne proverava da ih `Invite` i `CheckDeparture` zaista
  pozivaju. Četiri od šest preživelih su tu. To je tačno ona situacija gde pokrivenost izgleda
  visoko, jer se redovi izvršavaju, a pravilo nije zaštićeno.
- Integracioni testovi za poziv proveravaju uspeh, zauzetog člana pri „Idem” i uloge, ali ne i
  nečlana kao pozivaoca, zauzetog pozivaoca ni potragu koja ne prima igrače.
- Po ozbiljnosti: prvo 2 (nečlan poziva tuđu ekipu), pa 4 i 3.

**Provera čistoće:** posle svakog od 14 pokretanja worktree je bio bez izmena, a HEAD je ostao
`20bb2db9`. Radni folder nije diran.

---

## 3. Zašto je mutant 1 preživeo iako test postoji

**Sofija:**

> Jasno mi je da je broj 2 najozbiljniji, ali mene najviše zanima broj 1, jer test
> "Newer_arrival_of_a_member_replaces_the_earlier_one..." postoji, a mutant je ipak preživeo.
>
> Objasni mi jednostavno, korak po korak sa minutima iz tog testa, zašto prolazi i kad je RemoveAll
> obrisan. Moja ideja je da test posle drugog klika proveri i da postoji tačno jedan dolazak tog
> člana, i to noviji. Da li je to dovoljno, i da li da to dodamo u postojeći test ili da napravimo
> nov?
>
> Onda u onom worktree-u napiši taj test i dokaži da radi: sa ispravnim kodom prolazi, a sa
> obrisanim RemoveAll pada. Pokaži mi kod i oba rezultata, pa vrati sve kako je bilo.

**Claude:**

Postojeći test proverava samo da li se stanica pronađe. Pronalaženje radi isto i sa duplim
dolaskom, pa test prolazi i kad je `RemoveAll` obrisan.

Test ima ove korake: **minut 10** First stiže, **minut 14** First stiže ponovo, **minut 17** stiže
Second, a test proverava samo da je rezultat `StationFound`. Kad Second stigne, kod pita jedno: „da
li postoji važeći dolazak **nekog drugog** člana, ne starijeg od 5 minuta?”

| Minut | Ispravan kod (`RemoveAll` postoji) | Mutant (`RemoveAll` obrisan) |
|---|---|---|
| 10 | dolasci: First@10 | dolasci: First@10 |
| 14 | First@10 obrisan, dodat First@14 → **First@14** | First@14 samo dodat → **First@10, First@14** |
| 17, Second | First@14 je star 3 min, važi → `StationFound` | First@10 je star 7 min, ne važi; First@14 je star 3 min, važi → `StationFound` |

U oba slučaja odgovor je „da”, jer **noviji** dolazak važi. Test zato dokazuje da se drugi klik
**računa** (da je zadržan samo stari, u 17. minutu bi bio istekao). Ne dokazuje da drugi klik
**zamenjuje** prvi, iako to piše u imenu.

**Da li je ideja dovoljna.** Jeste, uz dve dopune:

1. Proveriti kroz `WaitingArrivals(now)`, a ne kroz sirovu listu `Arrivals`. `WaitingArrivals` je
   ono što stranica prikazuje, i tu dupli dolazak pravi štetu. Test je tako vezan za posledicu, a
   ne za unutrašnju listu (otpornost na refaktorisanje).
2. Minuti moraju biti unutar 5 minuta. U 16. minutu bi First@10 već istekao i `WaitingArrivals` bi
   ga sakrio, pa bi test prošao i kod mutanta.

„Tačno jedan, i to noviji” hvata i obrnutu grešku: kad se stari obriše, a novi ne doda.

**Nov test ili dopuna postojećeg.** Nov test. U postojećem je radnja dolazak člana Second u 17.
minutu, a tada se stanica pronađe i `_arrivals.Clear()` isprazni listu. Provera bi morala da stoji
između dva koraka pripreme, pa bi test imao dve radnje i dve provere, što krši tri dela testa iz
lekcije `1-anatomija-jedinicnog-testa.md`. Postojećem testu ime obećava više nego što proverava;
mogao bi se preimenovati u nešto poput
`Newer_arrival_of_a_member_still_finds_the_station_after_the_earlier_one_expired`.

Kod testa i oba rezultata su u `novi-test-ponovni-dolazak.md`. Ukratko: sa ispravnim kodom klasa
`GroupHuntRunTests` prolazi 17/17. Sa obrisanim `RemoveAll` pada samo novi test (16/17), a stari i
dalje prolazi. Izmena i test su posle vraćeni sa `git checkout`.

---

## 4. Da li stranica treba da pukne

**Sofija:**

> Zanima me ako se nekad ipak desi da je isti igrač upisan dvaput, da li je bolje da stranica pukne
> ili da samo uzme noviji dolazak? Meni deluje da je gore da pukne celoj grupi, ali onda možda niko
> ne bi primetio grešku. Šta ti misliš i šta bi bilo dobro kod nas? Objasni kratko i jednostavno,
> ništa ne menjaj.

**Claude:**

Mislim da ni jedno ni drugo nije pravo mesto da se ova greška primeti. Treba da je uhvati test pre
nego što kod stigne do igrača.

Van baze znanja: postoje dva pristupa. Jedan je da sistem odmah pukne kad naiđe na nemoguće stanje
(engl. *fail fast*). Drugi je da ga tiho zaobiđe. Obe strane imaju pravo:

- **Da stranica pukne:** greška se odmah vidi. Ali vidi je cela grupa usred igre, a poruka 500 ne
  kaže koje pravilo je prekršeno. Igrači plaćaju da bismo mi saznali za grešku.
- **Da se uzme noviji dolazak:** igra radi dalje, ali greška ostaje skrivena. Pravilo P5 bi tada
  postojalo na dva mesta, u agregatu i u upitu. Komentar u `Arrival.cs` kaže da pravilo treba da
  živi na jednom mestu, da se dva mesta ne bi razišla.

**Šta bi bilo dobro kod nas:**

1. Pravilo „jedan dolazak po članu” čuva agregat (`RemoveAll` u `CheckIn`), a test iz poglavlja 3
   proverava da ga niko ne obriše. To je pravo mesto da se greška primeti: na računaru studenta ili
   u CI-ju, a ne kod igrača.
2. Upit ne treba da dobije odbrambeni kod tipa „ako ih ima dva, uzmi noviji”. Taj kod bi sakrio
   grešku i dupliro pravilo.
3. Ako tim ipak hoće da stranica nikad ne pukne, ispravka ide u agregat, a ne u upit.
   `WaitingArrivals` bi vraćao najviše jedan dolazak po članu, pa pravilo i dalje živi na jednom
   mestu.

---

## Zaključak

- Mutaciono testiranje je pokazalo ono što pokrivenost ne može: od 12 mutanata koji se prevode i
  menjaju ponašanje, 7 je preživelo (1–6 i 7b). Mutant 7c je ekvivalentan i nijedan test ga ne može
  ubiti, a originalni 7 se ne prevodi.
- Agregati i granice (vremenski rokovi, najviše 5 ekipa, otkazivanje roka u čekaonici) su dobro
  zaštićeni.
- Slaba tačka je domenski servis `TeamInviter`: pravila su testirana sama za sebe, ali ne i to da ih
  `Invite` i `CheckDeparture` pozivaju. Najozbiljniji nalaz je mutant 2, jer bez provere člana bilo
  ko može da pozove tuđu ekipu.
- Test čije ime tvrdi pravilo ne mora to pravilo i da proverava (mutant 1). Test za ponovni dolazak
  napisan u ovoj analizi to ispravlja i dokazano ubija mutanta.
- Nemoguće stanje treba da uhvati test, a ne stranica koja puca ili upit koji ga tiho zaobilazi.
- Testovi koji fale (2, 4, 3, 5, 6, 7b) još nisu napisani.
