---
name: psw-bezbednosni-pregled
description: Pregleda bezbednost izmena na aktivnoj grani i beleži nalaz za trenutni commit. Pokreće se samo kada student pozove /psw-bezbednosni-pregled.
argument-hint: bez obaveznog unosa
disable-model-invocation: true
---

# Bezbednosni pregled

Input: $ARGUMENTS. Unos nije potreban; uvek pregledaj aktivnu granu. Ova veština ne
radi običan pregled kvaliteta koda.

## 1. Priprema

1. Pročitaj koreni `AGENTS.md`, zatim `backend/AGENTS.md` i/ili
   `frontend/AGENTS.md` ako izmena dira te delove. Pročitaj
   `.github/scripts/security-review/rules.md`; ista pravila koristi i GitHub provera.
2. Utvrdi aktivnu granu, puni SHA `HEAD` i SHA `origin/development`. Ako nema aktivne
   grane ili ciljne grane, reci šta nedostaje i stani. Nikada ne menjaj granu.
3. Zahtevaj čist radni direktorijum (`git status --porcelain`). Ako postoje
   necommitovane izmene, traži da ih student prvo commit-uje; nalaz za `HEAD` inače
   ne bi obuhvatio sav kod koji će poslati.
4. Pregledaj `git diff --no-ext-diff origin/development...HEAD` i po potrebi
   `git diff --name-status origin/development...HEAD` i postojeći kod. Ako nema izmena,
   to jasno reci i stani.

## 2. Pregled

Prati bezbednosno relevantne tokove kroz izmenjeni i postojeći kod. Za svaku
primedbu pokaži izmenjeni red i put do posledice. Proveri relevantna pravila iz
`.github/scripts/security-review/rules.md`, bez pretpostavke da svaki PR dotiče sve
oblasti. Ako nedostaje dokaz, navedi pitanje, bez blokirajuće ocene. Ne kopiraj tajne
u nalaz. Ne prijavljuj nalaze statičke analize prvog sprinta.

## 3. Nalaz

Odgovori studentu na srpskom (latinica, ekavica). Za svaku dokazanu primedbu napiši
ozbiljnost **kritično**, **visoko** ili **srednje**, putanju i red iz izmene, dokaz,
zašto je problem i kako se ispravlja. Zatim odvojeno navedi pitanja. Kada nema
primedbi, reci da u ovoj izmeni nisi dokazao bezbednosni propust.

Sačuvaj čitljiv UTF-8 Markdown izveštaj u
`.workspace/security-review/<pun-HEAD-SHA>.md`. Navedi granu, commit, bazni commit,
vreme pregleda i ishod. Pod `Nalazi` za svaku primedbu navedi ozbiljnost na srpskom,
putanju i red, dokaz, zašto je problem i kako se ispravlja. Pod `Pitanja` odvojeno
navedi ono za šta nema dovoljno dokaza. Ako nema nalaza ili pitanja, to izričito
napiši. U odgovoru studentu daj link do Markdown izveštaja.

Koristi ovaj raspored, bez praznih ili tehničkih JSON polja u tekstu za studenta:

```markdown
# Bezbednosni pregled

- Grana: ...
- Commit: ...
- Bazni commit: ...
- Vreme pregleda (UTC): ...
- Ishod: Kritični nalazi postoje / Nema kritičnih nalaza

## Nalazi

### 1. Kratak naziv — kritično / visoko / srednje
- Mesto: `putanja: red`
- Dokaz: ...
- Zašto je problem: ...
- Kako se ispravlja: ...

## Pitanja

- ...
```

Sačuvaj isti nalaz i kao UTF-8 JSON za proveru pre push-a u
`.workspace/security-review/<pun-HEAD-SHA>.json`:

```json
{
  "source": "local-skill",
  "commit": "<pun SHA HEAD>",
  "base": "<pun SHA origin/development>",
  "reviewedAt": "<ISO 8601 UTC>",
  "status": "completed",
  "findings": [
    {"severity": "critical", "file": "putanja", "line": 1,
     "side": "RIGHT", "evidence": "dokaz i put", "reason": "posledica", "fix": "ispravka"}
  ],
  "questions": ["putanja: pitanje"]
}
```

Napravi direktorijum ako nedostaje. Markdown i JSON moraju opisivati iste nalaze i
pitanja. Prvo završi Markdown, pa upiši JSON; ako Markdown ne možeš da sačuvaš, ne
upisuj `status: completed`. `findings` i `questions` mogu biti prazni.
`status` je `completed` samo kada si pregled završio; ako pregled nije moguć, ne
upisuj `completed` i jasno reci zašto. Pre upisa oba fajla proveri da `git rev-parse HEAD`
još uvek daje isti SHA; ako se promenio, ponovi pregled. Ne commituj izveštaje.
Kritičan nalaz znači da agent odbija naknadni zahtev za push tog commita dok se
propust ne ispravi i novi commit ne pregleda. Veština sama ne vrši push.
