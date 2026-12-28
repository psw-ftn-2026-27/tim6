# Lakoća održavanja klijentske aplikacije: razgovor sa agentom

- **Autor:** Radovan Vitomirov
- **Datum:** 28.12.2026.
- **Vrsta analize:** lakoća održavanja klijentske aplikacije (`frontend/`)
- **Analizirani kod:** grana `development`, commit `45a0e62`
- **Problem izabran za detaljnu razradu:** otpremanje slika, kopirano na 12 stranica
- **Propratni sadržaj:** [uporedi-dto-tipove.py](uporedi-dto-tipove.py), skripta koja poredi tipove klijenta sa DTO klasama servera

Poruke su prenete doslovno. Izostavljene su samo kratke poruke o napretku i pozivi alata tokom
analize, a putanje do datoteka su pretvorene u relativne veze. Zaključci su izvedeni čitanjem
koda, aplikacija nije pokretana.

---

## Radovan

> Ćao, imam jedan zadatak. Evo ga u nastavku:
>
> Cilj zadatka je da isprobaš rad sa agentskom tehnologijom van standardnog zahtevi/dizajn/implementacija ciklusa.
> Biraš jednu vrstu analize koju sprovodiš nad svojim repozitorijumom:
>
> * Upotrebljivost korisničkog interfejsa
> * Performanse serverske ili klijentske aplikacije
> * Lakoća održavanja serverske ili klijentske aplikacije
> * Efektivnost automatskih testova da pronađu regresije
> * Bezbednost kompletne aplikacije
>
> Za rešavanje zadatka je potrebno izdvojiti okvirno jedan fokusiran sat da se sprovede sledeći algoritam:
>
> 1. Kažeš agentu da želiš da sprovedeš određenu analizu i tražiš od njega da ti pomogne da preciziraš kakav oblik analize da sprovedeš. Za to te može služiti prompt poput:
>
> Želim da sprovedemo analizu kvaliteta automatskih testova u ovom rešenju, gde me zanima da li smo nabili code coverage ili stvarno imamo dobre testove koji štite od regresije.
>
> Pre analize mi treba tvoja pomoć da razumem šta se konkretno treba uzeti u obzir da se ova analiza dobro sprovede. Brine me da ako ostanemo na visokom nivou (npr. analiziraj kvalitet), tvoja pažnja će povući u pravcu koji nije najbolji.
> Objasni šta sve konkretno ima smisla analizirati da se ostvari viši cilj. Daj mi dovoljno informacije da razumem bez da me preopteretiš sa tekstom.
>
> 2. Po potrebi tražiš dodatna objašnjenja i primere (npr. kroz `/btw`) da razumeš sve što treba. Zatim tražiš da se analiza pokrene za date kriterijume, gde pored identifikovanih problema tražiš i predlog rešenja.
> 3. Kada dobiješ rezultate analize, uhvati se problema koji te najviše interesuje i traži da ti agent detaljnije objasni šta je problem i kako bi rešenje izgledalo. Ovo možeš realizovati kroz više razmena i slobodno usmeri konverzaciju sa svojim idejama vezanim za problem i moguće rešenje.
>
> Na odbrani ćeš asistentu u tri minuta objasniti:
>
> 1. Kakvu si analizu sproveo.
> 2. Šta je bio problem na koji si se fokusirao u koraku 3.
> 3. Šta je rešenje tog problema.
>
> Prvo treba da mi objasniš šta se od mene što se tiče zadatka očekuje, nisam baš razumeo.

## Agent

Zadatak ne traži da napraviš novu funkcionalnost, već da pomoću agenta **ispitaš kvalitet postojećeg koda**. Ocenjuje se da li razumeš šta si analizirao i šta si našao. Predviđeno je oko sat vremena.

**Šta radiš**

1. **Biraš jednu od pet analiza i preciziraš je sa mnom.** Dugački prompt o testovima je samo primer iz zadatka, za slučaj da izabereš testove. „Analiziraj kvalitet“ je preširoko, pa prvo tražiš da ti objasnim šta konkretno ima smisla proveriti. Rezultat je kratka lista kriterijuma koju razumeš.
2. **Pokrećeš analizu po tim kriterijumima.** Pre toga pitaš sve što ti nije jasno (`/btw` služi za usputna pitanja). Od mene dobijaš listu problema, svaki sa predlogom rešenja.
3. **Biraš jedan problem koji te najviše zanima i ulaziš u dubinu.** Pitaš zašto je to problem, kako bi rešenje izgledalo i ima li alternativa, i predlažeš svoje ideje. Ovo je najvažniji deo, jer o njemu pričaš na odbrani.

**Šta izlaziš da braniš (3 minuta)**

- Koju si analizu sproveo i po kojim kriterijumima.
- Koji si problem izabrao i zašto je važan.
- Kako se rešava.

U tekstu se ne traži da rešenje implementiraš, niti se pominje dokument ili PR. Dovoljno je da ga umeš objasniti, najbolje na konkretnom primeru iz koda.

**Moj predlog: efektivnost automatskih testova**

- Problem se lako pokazuje: „kad pokvarim ovu liniju koda, nijedan test ne padne“. To staje u tri minuta.
- Možemo se ograničiti na serverski kod, na primer na platformski deo koji tvoj tim poseduje, pa sat vremena ima smisla.

Druga dobra opcija je lakoća održavanja, jer si tu temu već radio kroz `psw-odrzavanje`, ali bi ti ovaj zadatak onda doneo manje novog.

Kad izabereš, krećemo od koraka 1: objasniću ti kriterijume, a analizu ne pokrećem dok ih ne potvrdiš.

Da li da uzmemo efektivnost automatskih testova?

---

## Radovan

> I ovo je drugi deo zadatka,
>
> Šta tražimo u tvom rešenju?
> A. Analiza sprovedena kroz bar tri poteza
>
> Na kraju razmene instruiraj agenta da sačuva rezultate analize koristeći sledeći prompt:
>
> Sačuvaj kao markdown dokument ovu konverzaciju u direktorijum `docs/analysis/MOJ-GITHUB-UNAME`. Ako je usput generisan interesantan propratni sadržaj (npr. prototipovi ili skripte za analizu), sačuvaj njih odvojeno.
>
> Na kraju formiraj commit na grani analysis/MOJ-GITHUB-UNAME i uradi push. Zatim ispiši ovde u konzolu punu adresu commita na centralnom repozitorijumu. Primer: https://github.com/Clean-CaDET/tutor/commit/9d3f671042e91bda63e20dfdbe9c31204f9d6b12
>
> U nastavku navedi link do commita na GitHubu koji uključuje naziv repozitorijuma i heš kod commita. Primer: https://github.com/Clean-CaDET/tutor/commit/9d3f671042e91bda63e20dfdbe9c31204f9d6b12.

## Agent

Ovaj deo menja ono što sam ti malopre rekao: **ipak se predaje nešto**, i to sačuvana konverzacija i link do commita. Implementacija rešenja se i dalje ne traži.

**„Bar tri poteza“** znači da analiza mora biti razgovor, a ne jedan prompt i jedan odgovor. Tri koraka iz prvog dela to prirodno pokrivaju:

1. Tražiš da ti objasnim kriterijume.
2. Tražiš da pokrenem analizu po njima.
3. Biraš jedan problem i ulaziš u dubinu. Ovde je dobro da imaš više poruka sa svojim pitanjima i idejama, jer se konverzacija čuva i vidi se koliko si učestvovao.

**Na kraju** mi pošalješ dati prompt, sa svojim GitHub korisničkim imenom umesto `MOJ-GITHUB-UNAME`. Tada:

- čuvam konverzaciju kao markdown u `docs/analysis/<tvoje-ime>/`, a eventualne skripte kao odvojene fajlove
- pravim commit na grani `analysis/<tvoje-ime>` i radim push
- ispisujem pun link do commita, koji ti predaješ kao rešenje

**Na šta da paziš**

- **Polazna grana:** sada si na `shared/maintainability-review`, gde je tvoj commit za `psw-odrzavanje`. Granu za analizu treba napraviti od `development`, da taj commit ne ode uz nju.
- **Vidljivost:** posle push-a konverzaciju mogu da vide svi koji imaju pristup repozitorijumu, pa ne piši ništa što ne želiš da podeliš.
- **Git:** do tog završnog prompta ne pokrećem nijednu git komandu.

Sledeći potez je tvoj, i to je ujedno korak 1. Ako ostaješ pri testovima, možeš poslati ovo:

> Želim da analiziramo efektivnost automatskih testova na serverskoj strani: da li stvarno štite od regresije ili samo podižu code coverage. Pre analize mi objasni koje konkretne kriterijume ima smisla proveriti, kratko i sa po jednim primerom.

Ako si se odlučio za drugu analizu, samo zameni temu u prvoj rečenici.

---

## Radovan

> Okej, pošto sam ti poslao ceo zadatak, samo u 2 minuta summary, da razumeš šta mi je zadatak.

## Agent

**Zadatak:** kroz razgovor sa agentom analiziraš jednu osobinu svog repozitorijuma, produbiš jedan nađeni problem i to odbraniš za tri minuta.

**Tok (oko sat vremena, bar tri poteza):**

1. **Preciziranje:** biraš jednu od pet analiza (upotrebljivost interfejsa, performanse, lakoća održavanja, efektivnost testova, bezbednost). Ja ti objašnjavam šta konkretno ima smisla proveriti.
2. **Analiza:** pokrećem je po kriterijumima koje si potvrdio i dobijaš listu problema sa predlozima rešenja.
3. **Produbljivanje:** biraš jedan problem i kroz više poruka razrađujemo zašto je problem i kako se rešava, uz tvoja pitanja i ideje.

**Predaja:** šalješ mi završni prompt, a ja čuvam konverzaciju u `docs/analysis/<tvoje-ime>/`, pravim commit na grani `analysis/<tvoje-ime>`, radim push i dajem ti link do commita. Taj link predaješ.

**Odbrana (3 minuta):**

- koju si analizu sproveo
- na koji si se problem fokusirao
- koje je rešenje tog problema

**Ne traži se** da rešenje implementiraš, samo da ga razumeš i umeš da objasniš.

Trenutno smo pre koraka 1: ostaje da izabereš analizu, a moj predlog je efektivnost automatskih testova.

---

## Radovan

> * Lakoća održavanja serverske ili klijentske aplikacije
>
> Ovo je moja vrsta analize koju želim da sprovedem nad repozitorijumom.

## Agent

Reč „održavanje“ je preširoka za analizu, pa predlažem da je svedemo na jedno pitanje:

> **Kad se zahtev promeni, na koliko mesta moram da menjam kod, koliko moram da pročitam pre toga i da li će me nešto upozoriti ako pogrešim?**

Van baze znanja: lekcije pokrivaju održavanje testova, ali ne i održavanje koda uopšte, pa su kriterijumi ispod moj predlog.

### Pet kriterijuma

Primeri su iz tvog koda. To još nisu nalazi, samo pokazuju šta bih tražio.

| Kriterijum | Pitanje | Primer |
|---|---|---|
| **1. Ponovljeno znanje** | Da li isto pravilo ili postupak živi na više mesta? | Svaka stranica sa slikama sama povezuje otpremanje, greške i brisanje nesačuvanih slika. |
| **2. Previše odgovornosti** | Koliko različitih razloga ima da se datoteka menja? | [location-challenge-list.ts](../../../frontend/src/app/modules/games/location-challenge-authoring/location-challenge-list/location-challenge-list.ts) (462 linije) drži listu, filter, sortiranje, formu, slike i mape. |
| **3. Teško praćenje stanja** | Koliko toga moram da držim u glavi da bih razumeo ponašanje? | Ista stranica ima odvojene signale `formOpen`, `editingChallengeId`, `confirmingAction`, `pending`... Koje kombinacije su dozvoljene? |
| **4. Nedoslednost** | Da li se isti problem rešava različito od modula do modula? | Potvrda brisanja ili prikaz greške, urađeni na više načina. |
| **5. Tihe greške** | Ako izmenim jedno mesto, a zaboravim drugo, ko će to primetiti? | Tipovi u `api/` se ručno prepisuju sa servera, pa kompajler ne vidi razliku. |

**Peti kriterijum određuje težinu ostalih.** Duplikat koji kompajler uhvati samo je dosadan, a onaj koji prođe neprimećeno je opasan.

### Šta ne bih računao

- dužinu datoteke samu po sebi
- sličnost modula koja potiče iz namerno iste strukture
- formatiranje i granice modula, jer njih već proveravaju linter i arhitektonski testovi

### Opseg: predlažem klijent

- Server već čuvaju kompajler i arhitektonski testovi, dok se klijent uglavnom oslanja na dogovor.
- Najveća serverska klasa ima 272 linije, a na klijentu je bar osam datoteka sa logikom veće od toga.
- Klijent ima oko 25.000 linija, pa bih prvo pretražio sve, a detaljno čitao samo sumnjiva mesta.

Za svaki nalaz dobio bi mesto u kodu, konkretnu buduću izmenu koju otežava, ozbiljnost i predlog rešenja. Najviše osam nalaza, od najvažnijeg.

Ako ti neki kriterijum nije jasan, pitaj pre pokretanja. Možeš i da izbaciš neki ili dodaš svoj, što je dobro i za odbranu.

Da li da pokrenem analizu klijenta po ovih pet kriterijuma?

---

## Radovan

> Razumeo sam kriterijume, onda ne gledamo da ti šaljem prompt po uzoru na tekst zadatka, već si to uračunao.

## Agent

Tako je, taj prompt ti ne treba. On je u zadatku samo primer kako da se dođe do konkretnih kriterijuma, a to smo već uradili: izabrao si lakoću održavanja, a ja sam predložio pet kriterijuma i opseg. **Korak 1 je time završen.**

Ni za korak 2 ne moraš da pišeš dugačak prompt. Zadatak tu traži dve stvari, i obe su već u dogovoru:

- analizu po datim kriterijumima
- predlog rešenja uz svaki problem

Dovoljno je da napišeš „pokreni“, uz eventualnu izmenu kriterijuma ili opsega. Bez izmena, analiziram klijent po svih pet i vraćam najviše osam nalaza, od najvažnijeg. Pri tome samo čitam kod, ništa ne menjam.

Tvoje poruke postaju važnije u **koraku 3**. Tu treba da svojim rečima kažeš koji te problem zanima i zašto, i da pitaš ili predložiš nešto svoje. To će se videti u sačuvanoj konverzaciji, a i lakše ćeš braniti ono o čemu si sam razmišljao.

---

## Radovan

> Okej šta smo do sada zaključili.

## Agent

**Zaključeno:**

- **Tema:** lakoća održavanja, to si ti izabrao.
- **Glavno pitanje:** kad se zahtev promeni, na koliko mesta menjam kod, koliko moram da pročitam pre toga i da li će me nešto upozoriti ako pogrešim?
- **Kriterijumi (moj predlog, rekao si da su ti jasni):**
  1. ponovljeno znanje
  2. previše odgovornosti
  3. teško praćenje stanja
  4. nedoslednost
  5. tihe greške, koje određuju i težinu ostalih nalaza
- **Ne računamo:** dužinu datoteke samu po sebi, namerno istu strukturu modula, ni ono što već proveravaju linter i arhitektonski testovi.

**Moj predlog, koji još nisi izričito potvrdio:** da gledamo samo klijent, jer se on više oslanja na dogovor nego na automatske provere, i da izdvojim najviše osam nalaza.

**Još nemamo nijedan nalaz.** Primeri uz kriterijume, kao `location-challenge-list.ts`, samo su ilustracija. Tek analiza treba da pokaže da li su to stvarni problemi.

**Gde smo u zadatku:**

| Korak | Stanje |
|---|---|
| 1. Preciziranje analize | završeno |
| 2. Pokretanje analize | sledeće, čeka tvoje „pokreni“ |
| 3. Produbljivanje jednog problema | posle rezultata |
| Čuvanje konverzacije, commit, push i link | na kraju, na tvoj prompt |
| Odbrana od tri minuta | posle predaje |

---

## Radovan

> Okej izlistaj mi tzih 5 kriterijuma i rečenicu za svaki da objasni suštinu.

## Agent

1. **Ponovljeno znanje:** isto pravilo ili postupak postoji na više mesta, pa svaku izmenu moraš da ponoviš svuda.
2. **Previše odgovornosti:** jedna datoteka radi više nepovezanih poslova, pa je menjaš iz mnogo razloga i lakše pokvariš nešto što nisi ni hteo da diraš.
3. **Teško praćenje stanja:** ponašanje zavisi od mnogo promenljivih odjednom, pa moraš sve da ih držiš u glavi da bi znao šta će se desiti.
4. **Nedoslednost:** isti problem je u različitim modulima rešen na različite načine, pa ono što naučiš u jednom ne važi u drugom.
5. **Tihe greške:** kad izmeniš jedno mesto, a zaboraviš drugo, ni kompajler, ni linter, ni test te ne upozore.

---

## Radovan

> Pokreni analizu klijenta po ovih pet kriterijuma, ako je ovo drugi korak onda kreni.

## Agent

Analiza je gotova: pretražio sam ceo klijent, detaljno pročitao sumnjiva mesta i ništa nisam menjao. **Našao sam sedam problema. Najvažniji je kopirano otpremanje slika, jer se u jednoj kopiji već krije greška.**

Zaključci su iz čitanja koda, aplikaciju nisam pokretao.

### Nalazi

#### 1. Otpremanje slika je kopirano na 12 stranica (visoka ozbiljnost)
**Kriterijumi:** ponovljeno znanje, tihe greške

- **Problem:** isti postupak postoji u 14 metoda, a kopije su se razišle. Ako korisnik zatvori formu dok se slika još šalje, neke kopije to proveravaju u kodu, neke zaključavaju dugmad, a jedna ne radi nijedno.
- **Greška:** u [my-spot-suggestions.ts:151](../../../frontend/src/app/modules/games/spot-suggesting/my-spot-suggestions/my-spot-suggestions.ts#L151) korisnik doda sliku predlogu A i odmah klikne „Edit“ na predlogu B. Kad se slanje završi, **slika predloga A upada u predlog B**.
- **Na svih 12 stranica:** ako odeš sa stranice usred slanja, slika ostaje na serveru i niko je ne briše.
- **Rešenje:** jedna klasa u `shared/image-uploading` koja vodi slike, greške i brisanje, i odbacuje slike koje stignu prekasno.

#### 2. Poslovna pravila su prepisana sa servera (srednja)
**Kriterijumi:** tihe greške, ponovljeno znanje

- **Problem:** preko 20 ograničenja postoji i na serveru i na klijentu. Danas se poklapaju, ali to ništa ne proverava.
- **Primer:** server računa da si stigao na tačku na 50 m, a klijent crta krug sa svojih 50 u [tour-execution.ts:18](../../../frontend/src/app/modules/exploration/tour-executing/tour-execution/tour-execution.ts#L18). Ako se server promeni, mapa prikazuje pogrešan krug.
- **Rešenje:** server šalje vrednost u odgovoru, kao što već radi sa `maxPending`.

#### 3. Datumi se prikazuju na desetak načina (srednja)
**Kriterijum:** nedoslednost

- **Problem:** novčanik prikazuje UTC vreme ([wallet.ts:91](../../../frontend/src/app/modules/payment/my-wallet/wallet/wallet.ts#L91)), a poklon-kartice u istom modulu lokalno. Zimi se zato razlikuju za sat.
- **Rešenje:** jedan zajednički način prikaza datuma u `shared/util`.

#### 4. Dve stranice za razgovor imaju istu logiku (srednja)
**Kriterijum:** ponovljeno znanje

- **Problem:** sedam metoda je isto ili skoro isto u [tour-conversation.ts](../../../frontend/src/app/modules/exploration/tour-conversation-messaging/tour-conversation/tour-conversation.ts) i [direct-conversation.ts](../../../frontend/src/app/modules/social/direct-conversation-messaging/direct-conversation/direct-conversation.ts). Ispravku spajanja poruka moraju da unesu dva tima.
- **Rešenje:** spajanje i redosled poruka izdvojiti u `shared`, a vezu sa serverom ostaviti stranici, kako pravila projekta traže.

#### 5. Otvoreni panel se prati kroz više promenljivih (srednja)
**Kriterijumi:** praćenje stanja, previše odgovornosti

- **Problem:** u [location-challenge-list.ts](../../../frontend/src/app/modules/games/location-challenge-authoring/location-challenge-list/location-challenge-list.ts) svaka metoda koja otvara jedan panel mora ručno da zatvori ostale. Ko doda novi panel, lako zaboravi neki.
- **Rešenje:** jedan signal koji kaže šta je otvoreno. Isti modul to već ima u [group-hunt-detail.ts:58](../../../frontend/src/app/modules/games/group-hunt-authoring/group-hunt-detail/group-hunt-detail.ts#L58).

#### 6. Forma za društveni izazov postoji dvaput (srednja)
**Kriterijumi:** ponovljeno znanje, nedoslednost

- **Problem:** kreiranje i izmena imaju ista pravila i skoro isti HTML, pa novo polje dodaješ na oba mesta.
- **Rešenje:** zajednička polja i pravila, kao u `group-hunt-details-fields`.

#### 7. Jezik interfejsa je mešovit (niska)
**Kriterijum:** nedoslednost

- **Problem:** u modulu Payment su „Moj novčanik“ i „Ponuda“ pored „Cart“ i „Gift cards“.
- **Rešenje:** izabrati jedan jezik i uskladiti tekstove.

### Šta se pokazalo dobro
Sumnjao sam na ručno prepisane tipove, pa sam skriptom uporedio **179 tipova** sa serverom, po imenima polja, `null` vrednostima i vrednostima enuma. **Nema nijedne razlike.** Skriptu sam proverio namerno ubačenim greškama i sačuvao van projekta, pa možemo da je priložimo uz analizu.

### Predlog za korak 3
Uzeo bih **nalaz 1**: greška se objašnjava u jednoj rečenici, jasno pokazuje zašto je kopiranje opasno, a rešenje pripada zajedničkom kodu koji tvoj tim poseduje. Trenutna pravila u `frontend/AGENTS.md` traže da svaka stranica to sama povezuje, pa bi se i ona menjala. To je dobra tema za diskusiju na odbrani.

Koji problem tebe najviše zanima za korak 3?

---

## Radovan

> Otpremanje slika

## Agent

Dobar izbor. Evo šta se tačno dešava, zašto, i kako bi rešenje izgledalo.

### Problem na primeru

Korisnik na stranici „Hidden spots“ ima dva predloga, A i B:

1. Klikne „Edit“ na A i izabere sliku. Slanje počinje i traje par sekundi.
2. Ne čeka, nego klikne „Edit“ na B. Forma se puni podacima predloga B.
3. Slanje se završi i kod dodaje sliku u **trenutno otvorenu formu**, a to je sada B.
4. Ako korisnik to ne primeti i klikne „Save“, B je sačuvan sa slikom predloga A.

```ts
const reference = await this.imageUploading.upload(file); // ovde se čeka
this.photos.update((list) => [...list, { reference, ... }]); // čija je ovo forma sada?
```

**Suština:** posle `await` niko ne proverava da li je i dalje otvorena ista forma.

### Zašto je to problem održavanja, a ne samo bag

U **istoj datoteci**, slike za tragove imaju tu proveru ([linija 215](../../../frontend/src/app/modules/games/spot-suggesting/my-spot-suggestions/my-spot-suggestions.ts#L215)), a glavne slike nemaju ([linija 151](../../../frontend/src/app/modules/games/spot-suggesting/my-spot-suggestions/my-spot-suggestions.ts#L151)). Neko je problem znao i rešio ga, ali rešenje nije stiglo do svih kopija. Na to ne upozorava ni kompajler, ni linter, a testova na klijentu nema.

### Rešenje

Jedna obična klasa u `shared/image-uploading`, a svaka forma pravi svoj primerak. Ključna ideja je **broj verzije**, koji se poveća kad god se forma otvori, zatvori ili napusti:

```ts
async upload(files: File[]): Promise<void> {
  const version = this.version;            // zapamti kojoj formi slika pripada
  for (const file of files) {
    const reference = await this.imageUploading.upload(file);
    if (version !== this.version) {        // forma se u međuvremenu promenila
      this.imageUploading.deleteAll([reference], false);
      return;
    }
    this.images.update((list) => [...list, { reference, fileKey: fileKey(file) }]);
  }
}
```

Ovo je skica, bez obrade grešaka. Rešava i mešanje slika i slike koje ostaju kad se stranica napusti. **Ne rešava** zatvaranje celog taba usred slanja, jer se tada kod više ne izvršava.

### Alternative

| Opcija | Prednost | Mana |
|---|---|---|
| Zaključati „Cancel“ i „Edit“ na toj stranici | dve male izmene | uzrok ostaje, sledeća kopija može opet da pogreši |
| **Zajednička klasa (moj predlog)** | ispravka na jednom mestu | menja se 12 stranica u tri modula i pravilo u `frontend/AGENTS.md` |
| Komponenta `app-image-upload` sama šalje slike | stranice skoro prazne | krši pravilo da prikazna komponenta ne poziva servise |

Zajednička klasa ne mora da se uvede odjednom. Osam stranica ima samo jednu grupu slika i lako prelazi na nju. Preostale četiri, sve u modulu Games, imaju slike i po tragovima ili tačkama, pa traže više posla.

### Tvoj red

Ovde je dobro da se u konverzaciji vidi tvoje razmišljanje: da li bi zajedničku klasu uveo odmah na svih 12 stranica, ili bi prvo zaključao dugmad na stranici sa greškom, pa prelazio postepeno, i zašto?

---

## Radovan

> Šta je stranica sa greškom?

## Agent

To je stranica **„Hidden spots“** u modulu Games, na adresi `/games/hidden-spots`. U kodu je to komponenta [my-spot-suggestions](../../../frontend/src/app/modules/games/spot-suggesting/my-spot-suggestions/my-spot-suggestions.ts).

**Čemu služi:** istraživač tu vidi svoje predloge skrivenih mesta (na primer mural ili vidikovac). Dok predlog čeka odluku administratora, može da ga izmeni ili povuče. Dugme „Edit“ otvara formu iznad liste, sa nazivom, opisom, slikama i tragovima.

**Zašto baš ona ima grešku:** dok se slika šalje, „Save“ je zaključan, ali „Cancel“ i „Edit“ na drugim predlozima nisu. Zato možeš da pređeš na drugi predlog pre nego što slika stigne. Na stranicama „My blogs“ i „My clubs“ ta dugmad su tada zaključana, pa se isto ne može desiti.

**Dopuna analize:** blaži oblik iste greške postoji i na stranici za ključne tačke ture ([tour-key-points](../../../frontend/src/app/modules/exploration/tour-authoring/tour-key-points/tour-key-points.html#L58)), što u nalazu nisam naveo. „Edit“ i „Cancel“ jesu zaključani, ali „Delete“ nije. Ako obrišeš tačku koju upravo menjaš dok se njena slika šalje, slika se pojavi u praznoj formi za novu tačku.

To ide u prilog zajedničkoj klasi: zaključavanje dugmadi zavisi od toga da se svaka stranica seti **svakog** dugmeta, a ovde su to propustile dve.

Kad sam pitao da li bi „prvo zaključao dugmad na stranici sa greškom“, mislio sam na ovo: brzo popraviti „Hidden spots“ (a sada i „Delete“ kod ključnih tačaka), pa zajedničku klasu uvoditi postepeno. Druga mogućnost je da se klasa odmah uvede svuda.

---

## Radovan

> Ne znam koliko je pametno da se klasa odmah uvede svuda, klasa zajednička nastaje kada više stvari zahtevaju isto ponašanje, a mi tu klasu ne znamo celu odmah da napišemo. Možda zaključati dugmad i refaktorisati to na zajedničku klasu i ići redom jedno po jedno.

## Agent

Slažem se, i tvoj redosled je bolji od uvođenja svuda odjednom. Uz jednu dopunu: ponašanje se već ponavlja na 12 stranica, pa razlog za zajedničku klasu **postoji**. Ono što još ne znamo je njen **tačan oblik**, i zato je dobro da raste iz stvarnih stranica.

### Tvoj plan, razrađen

**1. Zaključati dugmad.** Tri male izmene u HTML-u, dok slanje traje:
- „Cancel“ na stranici „Hidden spots“
- dugmad na karticama predloga („Edit“ i „Withdraw“) na istoj stranici
- „Delete“ na stranici za ključne tačke

Time se zaustavlja mešanje slika, ali slike i dalje ostaju na serveru kad se stranica napusti. To rešava tek klasa.

**2. Napraviti klasu na najlakšem primeru.** Prvo `create-blog`, koji ima samo nove slike. Zatim `my-blogs`, gde se pojavljuju i već sačuvane slike, koje se ne smeju obrisati sa servera. Posle te dve stranice imamo proveren osnovni oblik.

**3. Preći na ostalih šest jednostavnih stranica,** jednu po jednu. Pošto testova na klijentu nema, svaka se ručno proverava: uspori mrežu u pregledaču, pa probaj čuvanje, odustajanje i odlazak sa stranice usred slanja.

**4. Na kraju četiri stranice iz modula Games,** sa slikama po tragovima i tačkama. Tek tada odlučujemo da li ista klasa odgovara ili je treba prilagoditi.

### Na šta paziti

Glavni rizik postepenog prelaska je da se **stane na pola**. Tada postoje dva načina za isti posao, a to je naš četvrti kriterijum, nedoslednost. Zato:
- čim klasa prođe prve dve stranice, u `frontend/AGENTS.md` upisati da je nove stranice koriste
- voditi spisak stranica koje još nisu prešle

### Rečenica za odbranu

> „Grešku prvo zaustavljam malom izmenom, a uzrok uklanjam postepeno: zajednička klasa nastaje iz dve stvarne stranice, pa se širi jednu po jednu, jer njen konačan oblik ne znamo unapred.“

Ovim imaš sve što korak 3 traži: problem, rešenje i svoje obrazloženje.

Da li da ti sastavim tekst za odbranu od tri minuta?

---

## Radovan

> To ćemo kad završimo ceo zadatak.

## Agent

Važi, tekst za odbranu ostavljamo za kraj.

**Gde smo sada:**

| Korak | Stanje |
|---|---|
| 1. Preciziranje analize | završeno |
| 2. Analiza sa predlozima rešenja | završeno |
| 3. Produbljivanje jednog problema | završeno, osim ako želiš još nešto da pitaš |
| Čuvanje, commit, push i link | sledeće |
| Tekst za odbranu | posle toga |

**Sledeći korak je tvoj:** pošalji mi završni prompt iz zadatka, sa svojim GitHub korisničkim imenom umesto `MOJ-GITHUB-UNAME`. Njime mi odobravaš i git komande za čuvanje, commit i push.

**Šta ću tada uraditi:**

- U `docs/analysis/<tvoje-ime>/` sačuvati konverzaciju kao markdown, a skriptu za poređenje tipova kao poseban fajl.
- Granu `analysis/<tvoje-ime>` napraviti od `development`, da tvoj commit za `psw-odrzavanje` ne ode uz nju.
- Uraditi commit i push, pa ti ispisati pun link do commita, koji predaješ.

Ako imaš još pitanja o otpremanju slika, postavi ih pre tog prompta, da i ona uđu u sačuvanu konverzaciju.
