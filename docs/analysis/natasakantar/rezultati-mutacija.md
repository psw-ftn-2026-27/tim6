# Rezultati mutacija za `Trip`

Analiziran je commit `e3812573`. Mutacije su ciljane: birane su tamo gde se sumnjalo na rupu, pa broj
preživelih nije ocena celog skupa testova. Sve je rađeno u privremenoj kopiji; kod i testovi u projektu nisu menjani.

Polazno stanje: 157 od 157 testova za putovanja i aktivnosti prolazi.

| Oznaka | Ubačena greška | Postojeći testovi | Predloženi test |
|---|---|---|---|
| `INVITATIONS_OF_ALL` | lista primljenih pozivnica vraća sva putovanja | ne hvataju | `User_without_invitations_does_not_see_those_sent_to_others` |
| `ANY_INVITEE` | vraća svako putovanje koje ima bilo čiju pozivnicu | ne hvata (*) | isti |
| `MINE_ONLY_OWNED` | „moja putovanja“ bez onih kojima se korisnik pridružio | ne hvataju | `My_trip_list_contains_created_and_joined_trips_in_order_of_their_start` |
| `ALWAYS_CREATOR` | `IsCreator` je uvek tačno | ne hvataju | isti |
| `MINE_ORDER` | obrnut redosled liste | ne hvataju | isti |
| `INVITE_AS_OWNER` | servis poziva u ime kreatora, ma ko poslao zahtev | ne hvataju | `User_other_than_the_creator_cannot_invite_the_creators_friend` |
| `LONGITUDE_90` | geografska dužina ograničena na 90 | ne hvataju | `Destination_can_be_at_the_edge_of_the_coordinate_range` |
| `COORD_EDGE` | same granice (90, 180) nisu dozvoljene | ne hvataju | isti |
| `LEAVE_NONMEMBER` | `Leave` ne odbija korisnika koji nije član | ne hvataju | `User_who_is_not_a_member_cannot_leave_the_trip` |
| `MOVE_START_TODAY` | početak ne može da se pomeri na danas | ne hvataju | `Upcoming_trip_can_be_moved_to_start_today` |
| `END_TODAY` | kraj ne može da se pomeri na danas | ne hvataju | `Trip_in_progress_can_be_shortened_to_end_today` |
| `BLANK_NAME` | prazan naziv se ne pretvara u `null` | ne hvataju | `Trip_with_a_blank_name_has_no_name` |
| `CTRL_STARTED` | kontrola: početak putovanja u toku može da se menja | **hvataju** | nije potreban |

(*) Pokrenut je samo postojeći test za primljene pozivnice, jedini koji poziva taj upit. Mutacije upita i
`INVITE_AS_OWNER` puštene su na testovima grupa koje ih koriste, a domenske na svim testovima putovanja i
aktivnosti. Deo mutacija bio je uključen istovremeno.

## Greška u postojećem kodu

Naziv putovanja ili destinacije duži od 200 znakova vraća 500 umesto 400, jer dužinu ograničava samo baza.
Predlog ispravke je u `skripte/provera-duzine-naziva.js`, a testovi su `Trip_name_cannot_exceed_two_hundred_characters`
i `Destination_name_cannot_exceed_two_hundred_characters`.

## Kako ponoviti

Potrebni su Docker, Node i lokalni PostgreSQL. Iz korena repozitorijuma, u Git Bash-u:

```bash
# postojeći testovi, jedna mutacija
bash docs/analysis/natasakantar/skripte/pokreni-mutacije.sh INVITATIONS_OF_ALL

# sa predloženim testovima i proverom dužine naziva
SA_PREDLOZIMA=1 bash docs/analysis/natasakantar/skripte/pokreni-mutacije.sh NONE ANY_INVITEE
```

Više mutacija odjednom navodi se sa zarezom. Skripta koristi poseban Neo4j kontejner na portu 7688 i posebnu
bazu, pa ne dira razvojne podatke. Predloženi testovi u `predlozeni-testovi/` nisu deo projekta i ne izvršavaju se u CI-ju.
