---
description: Generera Claude Design-prompt baserat på SPEC.md, vänta på export till docs/design-reference/
---

Du ska generera en skarp prompt som Klas klistrar in på **claude.ai/design** för att bygga en interaktiv mockup, sedan vänta på att han exporterar tillbaka till `docs/design-reference/`.

## Steg 1 — Förkrav

Kontrollera att `SPEC.md` finns i repo root.

Om den saknas:
```
SPEC.md saknas. Kör /design först — vi behöver SPEC innan vi vet vad mockupen ska visa.
```

Om den finns: läs den i sin helhet. Läs också `IDEAS.md` för entryn som matchar SPEC.md:s projektnamn — där finns wow-moment och estetik-hintar för den valda idén.

## Steg 2 — Bestäm aesthetic direction

Välj **EN** av följande baserat på idéns story-ton:

| Aesthetic | Passar idéer som... |
|---|---|
| **editorial-magazine** | berättar en story (ResumeRadar, StudyBuddy) |
| **brutalist-raw** | tar plats, är politiskt eller direkt (LokalLänken, EkoSpegeln om miljö-vinkel) |
| **retro-futuristic** | har AI-feature centralt (PocketCommittee, CodeReviewBuddy) |
| **luxury-minimal** | är seriöst pålitligt (SafeWalk, ResumeRadar med corporate-vinkel) |
| **playful-maximalist** | är communityt-fokuserat (PulsBoard, LokalLänken) |
| **terminal-cyberpunk** | är dev-tool eller hacker-vinkel (CodeReviewBuddy) |
| **swiss-typographic** | är data-tungt med kalla siffror (EkoSpegeln) |
| **claymorphism** | är lekfullt eller barn/ung-fokuserat (StudyBuddy med skola-vinkel) |

Om Klas tidigare i sessionen har gett input om estetik (t.ex. "jag vill ha det dystopiskt", "ska vara eleganta") — använd hans riktning.

Om inget givits: föreslå EN baserat på idéns ton och säg "förslag — säg om du vill ha annan riktning".

## Steg 3 — Välj font-pairing

Föreslå ett konkret namngivet par som matchar aesthetic direction. Inte "en distinkt display + en raffinerad body" — namnge fonterna.

| Aesthetic | Förslag |
|---|---|
| editorial-magazine | Fraunces (display) + Söhne (body) |
| brutalist-raw | Space Mono (display) + IBM Plex Mono (body) |
| retro-futuristic | Major Mono Display (display) + JetBrains Mono (body) |
| luxury-minimal | Cormorant Garamond (display) + Söhne (body) |
| playful-maximalist | Recoleta (display) + Inter Tight (body) |
| terminal-cyberpunk | VT323 (display) + JetBrains Mono (body) |
| swiss-typographic | Neue Haas Grotesk Display (display) + Neue Haas Grotesk Text (body) |
| claymorphism | Quicksand (display) + Nunito (body) |

Förbjudna i prompten (skriv ut dem för att aktivt förhindra dem): Inter, Roboto, Arial, Space Grotesk.

## Steg 4 — Välj accent color

En enda bold accent. Resten monokromt. Föreslå en hex som matchar:
- editorial-magazine → `#E63946` (vivid red) eller `#FF5C28` (vivid orange)
- brutalist-raw → `#FFE600` (raw yellow) eller `#000000` (pure black, monokromt med ljus bg)
- retro-futuristic → `#00FFA3` (neon mint) eller `#FF00FF` (magenta)
- luxury-minimal → `#C9A96E` (champagne) eller `#9B7B3F` (brass)
- playful-maximalist → `#FF6B9D` (hot pink) + sekundär `#FFD60A`
- terminal-cyberpunk → `#00FF41` (matrix green)
- swiss-typographic → `#D62828` (poster red) eller pure black
- claymorphism → `#FFB4A2` (peach) eller `#A8DADC` (sage)

## Steg 5 — Generera prompten

Leverera prompten i ett markdown code block för Klas att klistra in. Exakt formatet (men anpassat till SPEC + valda värden):

````
```text
Build an interactive prototype of <APP NAME> — <ONE-LINE PITCH FROM SPEC>.

Aesthetic direction: <CHOSEN AESTHETIC>

Typography: <DISPLAY FONT> for display, <BODY FONT> for body. Avoid Inter, Roboto, Arial, Space Grotesk.

Color: dark mode default, single bold accent color <ACCENT HEX>, otherwise monochrome (near-black backgrounds, off-white text). No purple gradients. No lavender. No mauve.

Layout: asymmetric grid. Hero breaks the grid. Generous whitespace. Type-driven hierarchy — let typography do the work, not boxes and shadows.

Motion: one orchestrated page-load animation (staggered reveal, ~800ms). One scroll-triggered effect on the hero. Otherwise still — no decorative micro-animations on hover or idle.

Show these screens/components:
- <SCREEN 1 from SPEC, with sample data>
- <SCREEN 2 from SPEC, with sample data>
- <WOW MOMENT from IDEAS.md, fully designed>

Sample data: <3-5 realistic items so the prototype looks live, not empty. Use specific names, real-feeling numbers, plausible Swedish content where applicable>

Make it feel like the front cover of a design magazine, not an AI-generated dashboard.
```
````

(Notera de tre back-tickerna runt code-blocket så Klas kan kopiera ut hela texten utan att få med markdown-syntax.)

## Steg 6 — Instruktioner till Klas

Direkt efter prompten, skriv:

```
## Hur du gör nu

1. Öppna https://claude.ai/design i webbläsaren
2. Klicka "New Prototype"
3. Klistra in prompten ovan, kör
4. Iterera 2–3 gånger:
   - "Make the typography more <X>" om något ser tunt ut
   - "Stronger contrast on the wow-moment" om wow-momentet inte sticker ut
   - "Show me the <screen N> populated with edge cases"
5. När du är nöjd:
   - Klicka "Export" → välj "React (TSX)"
   - Spara filen/-erna i `docs/design-reference/`
   - Eller: ta skärmdumpar (en per skärm) och spara som `docs/design-reference/screen-<n>.png`
6. Säg "klart" till mig — jag läser in och bekräftar

Tidsbudget: 9 minuter (09:46–09:55 enligt playbook). Iterera inte längre än så — vi förlorar mer på över-finsippning än på en god-nog mockup.
```

## Steg 7 — Vänta på "klart"

När Klas svarar att han är klar:

1. `ls docs/design-reference/` — lista filer
2. För varje `.tsx`/`.html`-fil: läs hela innehållet
3. För varje `.png`/`.jpg`: notera filnamn (CC kan läsa bilder, läs en eller två som spot-check)
4. Sammanfatta för Klas:

```
## Design-reference inläst

**Filer:**
- <filename> (<antal rader / pixelstorlek>)
- ...

**Estetik extraherad:**
- Display font: <font>
- Body font: <font>
- Accent color: <hex>
- Background: <hex>
- Spacing rytm: <observation>
- Radius: <observation>
- Motion: <observation>

**Status:** klar att användas av /scaffold och /implement. claude-design-bridge-skillen tar över styrningen från och med nu.
```

## Begränsningar

- Generera bara EN prompt per `/mockup`-körning. Om Klas vill iterera om grunden — han kör om `/mockup` med ny input.
- Skriv inte kod. Bara prompt + instruktioner + inläsning.
- Om `docs/design-reference/` redan har filer när Klas kör `/mockup`: fråga om han vill ersätta dem, inte överskriv tyst.
- Om Klas avbryter mid-flow utan export: rapportera "ingen referens skapad — vi kör frontend-design-skill alone i /scaffold istället". Det är OK fallback.
