---
description: Review-grind + interaktiv git push / gh pr create
---

Du ska genomföra en säker push-cykel: review först, sen Klas-bekräftelse, sen push.

## Steg 1 — Kör /review

Aktivera `reviewer`-subagenten enligt `.claude/commands/review.md`-flödet (du kan inkludera den här direkt utan att kalla på /review-skillen — målet är att reviewer kör + skriver `last-review-pass.txt` om grön).

Om reviewer rapporterar Blockers: stoppa här. Visa rapporten. Säg till Klas att fixa Blockers och köra /push-it igen.

## Steg 2 — Sammanfatta ändringarna

När reviewer godkänt: ge Klas en sammanfattning på max 10 rader:

```
## Push-sammanfattning

**Branch:** <branch-namn>
**Commits sedan main:** <antal>
**Ändrade filer:** <antal>

**Vad ändrades:**
- <bullet 1>
- <bullet 2>
- <bullet 3>

**Test-resultat:** ✓ <N passed> / ✗ <N failed>
**Risker / observationer:** <max 1 rad>
```

## Steg 3 — Fråga och vänta

Fråga Klas:

```
Push och skapa PR? (ja / nej / bara push utan PR)
```

Vänta på svar. Tolka:
- "ja" → `git push -u origin HEAD` + `gh pr create --fill` (öppna PR med befintlig branch-info)
- "bara push" → `git push -u origin HEAD` utan PR
- "nej" eller annat → avbryt, säg "Avbruten."

## Steg 4 — Utför

Kör vald åtgärd. Push-gate-hooken släpper igenom eftersom `last-review-pass.txt` är färsk.

Vid PR-skapande: ge Klas PR-URLen.

Vid fel (push avvisad, etc): rapportera felmeddelandet direkt utan att försöka kringgå.

## Begränsningar

- Aldrig `git push --force` eller `git push -f` (deny-listad i settings.json)
- Aldrig `gh pr merge` automatiskt — Klas mergear själv när reviewer på GitHub-sidan godkänt
- Om branch är `main` (eller default-branch på remote): be Klas explicit bekräfta — direct-push till main är bara OK på hackathon-repo som ändå inte ska deployas
- Om vi befinner oss på en feature-branch som inte är pushad än: `git push -u origin <branch>` (sätter upstream)
