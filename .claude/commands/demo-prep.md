---
description: Demo-polish — README, screenshots, 3-min pitch, smoke test, backup
---

Du ska köra `demo-polish`-skillen för att förbereda demonstrationen.

## Steg 1 — Läs in skillen

Läs `.claude/skills/demo-polish/SKILL.md` och följ den 6-stegssekvensen i ordning:

1. **Demo data sanity check** (~5 min) — verifiera att appen ser fylld och fungerande ut
2. **README.md** (~10 min) — använd mallen i skillen, fyll i från SPEC.md
3. **Screenshots** (~10 min) — 3–5 bilder under `docs/`
4. **PITCH.md** (~10 min) — 3-minuters pitch-script
5. **Final smoke run** (~5 min) — kör hela demo-flödet en gång
6. **Backup** (~5 min) — `pre-demo-rollback`-branch + skärm-capture-video av wow-momentet

## Steg 2 — Aktivera implementer för README + Screenshots

Delegera till `implementer`-subagenten med uppgift att:
- Skriva `README.md` enligt mallen
- Skapa `docs/`-mappen
- (Om Playwright är installerat) skriva ett script i `web/<project>-web/scripts/screenshot.mjs`
- Annars: bara säga "ta screenshots manuellt med Win+Shift+S, spara som docs/screenshot-hero.png osv."

## Steg 3 — Aktivera planner (eller skriv direkt) för PITCH.md

Delegera till `planner`-subagenten (han har story-tänket) med uppgift att skriva `PITCH.md` enligt mallen. Klas läser igenom och justerar.

## Steg 4 — Final checks

- [ ] `README.md` finns och har screenshots länkade
- [ ] `docs/screenshot-*.png` är tagna
- [ ] `PITCH.md` finns och är under 3 minuter att läsa högt
- [ ] `git status` är clean (allt commitat)
- [ ] Backup-branch `pre-demo-rollback` skapad och pushad
- [ ] Skärm-capture-video av wow-moment sparad lokalt

Rapportera till Klas vad som är klart och vad han manuellt behöver göra (screenshots, övning av pitch).

## Begränsningar

- Lägg INTE till nya features. Det är för sent.
- Refaktorera INTE. Det är för sent.
- Fixa bara buggar som syns i demo-flödet. Allt annat: dokumentera som "future work" i README.
- Tidsbudget för hela /demo-prep: 45 minuter. Stanna när tiden är slut, även om något är ofullständigt — bättre att hinna öva pitchen än att fila på en screenshot.
