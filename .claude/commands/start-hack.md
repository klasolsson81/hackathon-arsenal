---
description: Starta hackathon — tema → 3 idéer → val → SPEC.md
argument-hint: <tema>
---

Hackathon-tema: **$ARGUMENTS**

Du ska nu starta dagens hackaton.

## Steg 1 — Aktivera planner

Delegera till `planner`-subagenten. Skicka temat ovan + instruktion att läsa `IDEAS.md` och `CLAUDE.md` och leverera:

1. Tema-analys (under 80 ord)
2. 3 ranked idéer med scoring-tabell (theme fit / demo wow / feasibility / story / sponsor) — markera topp-1 som **★ Recommended**
3. Vänta på Klas's "kör på #N" innan SPEC.md skrivs

## Steg 2 — Skriv SPEC.md (efter Klas's val)

När Klas valt idé (svarar t.ex. "kör på #2" eller "vi tar den första"):

Be planner skriva `SPEC.md` till repo root enligt mallen i `agents/planner.md`. Mallen har sektioner: Theme, Pitch, Demo flow, MVP scope, Stretch, Out of scope, Data model, Key user flows, Risk register, Time budget.

## Steg 3 — Bekräfta nästa steg

När SPEC.md är skriven, säg till Klas:

```
SPEC.md klar. Nästa steg: kör /design för att låta architect skapa ARCHITECTURE.md.
```

## Begränsningar

- Tema är obligatoriskt. Om `$ARGUMENTS` är tomt: fråga Klas vad temat är, gå inte vidare.
- Skriv inte kod här. Bara SPEC.md.
- Hela /start-hack-flödet ska ta max 15 minuter realtid (planner-analys + Klas-val + SPEC-skrivning).
