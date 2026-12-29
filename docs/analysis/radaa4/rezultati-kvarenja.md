# Rezultati namjernog kvarenja

Polazni commit: `ccdff27`. Datum: 29. 12. 2026. Kvareno je u odvojenim worktree-ovima.

- **Bez izmjena:** `Shared.Conversations.Tests` 27/27, cijeli `Social.Tests` 512/512.
- **Za svaku izmjenu 1–9:** svih 27 zajedničkih testova i 23 Social testa za direktne poruke.
- **Padovi zbog brisanja baze:** nije ih bilo, svako pokretanje je dobilo novu bazu.

## Izmjene i ishodi

Očekivanja za 1–6 zapisana su prije pokretanja. Za 7–9 su izvedena iz čitanja testova i nisu
zapisana unaprijed.

| # | Šta je pokvareno | Mjesto | Očekivano | Stvarno | Koji test je pao i zašto |
|---|---|---|---|---|---|
| 1 | Obrisane poruke se broje kao nepročitane | `ConversationReadRepository.GetMineAsync` | pad | **pad** | `overview_counts_only_unread_messages_of_the_other_participant_that_are_not_deleted`: očekivano 1, dobijeno 2 |
| 2 | Autor može da označi svoju poruku kao pročitanu (samo domen) | `ChatMessage.MarkAsRead` | pad | **pad** | `author_does_not_mark_their_own_message_as_read`: `ReadAt` je dobio vrijednost |
| 3 | `IsRead` je uvijek `false` | `ConversationReadRepository.Map` | preživljava | **preživjelo** | nijedan |
| 4 | Nov razgovor se ne sačuva | `DirectConversationMessagingService.OpenDirectAsync` | preživljava | **preživjelo** | nijedan |
| 5 | Hub ne provjerava pristup | `DirectConversationHub.JoinConversation` | preživljava | **preživjelo** | nijedan |
| 6 | Upit učitava i već pročitane poruke | `ChatMessageRepository.GetUnreadFromOthersAsync` | preživljava | **preživjelo** | nijedan |
| 7 | Lista se sortira po datumu kreiranja razgovora | `ConversationReadRepository.GetMineAsync` | pad | **pad** | `overview_lists_only_conversations_with_messages_from_the_latest_message`: obrnut redoslijed |
| 8 | Novo čitanje mijenja vrijeme prvog (samo domen) | `ChatMessage.MarkAsRead` | pad | **pad** | `repeated_reading_keeps_the_time_of_the_first_reading`: 10:02 umjesto 10:01 |
| 9 | Isto kao 8, uz uklonjen filter iz upita | domen i `ChatMessageRepository` | pad | **pad** | isti test, isti razlog |

## Šta je preživjelo

| # | Da li bi korisnik primijetio? | Kako riješiti |
|---|---|---|
| 3 | Da. Pošiljalac nikad ne bi vidio da je poruka pročitana. | Test upita: `ThirdExplorersReadMessage` ima `IsRead` true, a `ThirdExplorersUnreadMessage` false. |
| 4 | Da, odmah. Dobio bi ID razgovora koji ne postoji. | [Primjer testa](primjer-testa-prvo-otvaranje-razgovora.md). |
| 5 | Vjerovatno ne. Autsajder koji zna ID razgovora saznao bi kad se poruke šalju i brišu, ali ne i sadržaj. | Testovi po uzoru na `TourConversationMessagingRealtimeTests`: učesnik se priključuje, autsajder ne. |
| 6 | Ne. Domen preskače već pročitane poruke. | Ništa, ovo nije rupa. |

## Provjera novog testa

| Kod | Novi test | Ostala 23 testa za poruke |
|---|---|---|
| Ispravan | prolazi | prolaze |
| Bez `SaveChangesAsync` u `OpenDirectAsync` | **pada**: `the collection is empty` | prolaze |
| Sačuvan pogrešan sagovornik | **pada**: pogrešan ID učesnika | prolaze |

## Istovremeno otvaranje razgovora

Dva korisnika su istovremeno otvarala razgovor jedno sa drugim. U 5 od 10 pokušaja nastala su dva
razgovora. Kad su zahtjevi išli jedan za drugim, oba puta je nastao jedan. Ovo je mjereno privremenim
testom koji nije sačuvan. Problem nije riješen.
