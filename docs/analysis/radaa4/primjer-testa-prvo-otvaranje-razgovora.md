# Primjer testa: prvo otvaranje direktnog razgovora

Ovo je samo primjer i nije dio `Social.Tests`. Ako se usvoji, mjesto mu je u klasi
`DirectConversationMessagingCommandTests`, koja već ima sve potrebne `using` direktive.

Test pokriva slučaj koji postojeći testovi ne pokrivaju: `OpenDirectAsync` pravi i čuva nov razgovor.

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

- `SecondDemoExplorer` postoji u Identity modulu, a sa `Explorer` nema razgovor u početnim podacima.
- Baza se čita kroz nov kontekst, pa test vidi samo ono što je zaista upisano.
- Provjeravaju se i učesnici, jer bi inače prošao i razgovor sačuvan sa pogrešnom osobom.

Rezultati ovog testa na ispravnom i pokvarenom kodu su u
[rezultatima kvarenja](rezultati-kvarenja.md#provjera-novog-testa).
