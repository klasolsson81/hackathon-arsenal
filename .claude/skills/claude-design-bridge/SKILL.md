---
name: claude-design-bridge
description: Use when integrating mockups from Claude Design (claude.ai/design) into the codebase. Activates when user mentions "mockup", "design reference", "claude design", or when files appear in docs/design-reference/.
---

# Claude Design bridge

Klas använder **Claude Design** (claude.ai/design) som ett externt verktyg för att bygga interaktiva mockups. Output landar i `docs/design-reference/` som `.tsx`, `.html`, eller skärmdumpar (`.png`, `.jpg`).

Den här skillen styr hur Claude Code (CC) tar in den output:en när vi sedan kodar de riktiga React-komponenterna mot vårt .NET-API.

## Grundprincipen — vem äger vad

| Domän | Ägare | Konkret |
|---|---|---|
| **Estetik** | design-reference | Font-pairings, accent color, spacing scale, radius, shadow-style, layout-rytm, animation feel |
| **Struktur** | CC | State management, data flow, error handling, loading states, accessibility, type safety, test-baseable component split |

Tänk: design-reference är *facit för hur det ska se ut*. CC är *facit för hur det ska fungera*. Konflikter löses enligt regelverket nedan.

## Workflow när mockup finns

När CC ska bygga en React-komponent och `docs/design-reference/` har innehåll:

1. **Läs design-reference FÖRST** innan du skriver en rad ny kod. Lista filerna med `ls docs/design-reference/`. Läs alla `.tsx`/`.html`-filer i sin helhet. Öppna `.png`/`.jpg`-skärmdumpar (CC kan läsa bilder).
2. **Extrahera estetiken** — gör en intern sammanfattning av:
   - Font-familj/-er (display + body)
   - Primär accent color (hex)
   - Bakgrunds-baseline (mörk/ljus, neutralton)
   - Spacing scale (är det 4/8/16-rytm? eller något annat?)
   - Radius-konvention (skarp / 4px / 12px / pill)
   - Shadow-konvention (none / subtle / dramatic)
   - Animation feel (still / staggered reveal / scroll-triggered)
3. **Implementera kompromisslöst på estetiken**:
   - Sätt fonts via `@font-face` eller Google Fonts-import — använd EXAKT de fonts referensen valt
   - Skriv accent color som CSS variable i `:root`
   - Default shadcn-färgerna ersätts av referens-paletten
   - Tailwind config-extensions matchar referensen
4. **Byt UT mock-data mot riktiga API-anrop** via TanStack Query enligt `react-vite-shadcn-setup`-skillen. Mockens fake-data raderas, riktiga DTO-typer från `src/types/api.ts` används.
5. **Tillför struktur som referensen saknar**:
   - Loading state, error state, empty state
   - Form-validering (Zod-schemas)
   - ARIA-attribut, focus-rings, semantic HTML
   - Component splits för testbarhet (container vs presentational)

## Konflikt-resolution

**Scenario A: Design-reference bryter mot `frontend-design`-skillens regler**
Exempel: referensen använder `Inter` som body-font, vilket `frontend-design`-skillen banlyser.

→ **Behåll referensens val.** Klas har medvetet valt det i Claude Design-iterationen. Skriv en kort kommentar i CSS:n: `/* Inter används medvetet — designval gjort i Claude Design-iteration */`. Hoppa inte över detta steg — kommentaren skyddar dig från att en framtida `/review` flaggar det som regel-brott.

**Scenario B: Design-reference ser ut som AI-slop**
Tecken: purple gradient, generisk shadcn-default i alla färger, "modern dashboard"-känsla utan röd tråd, lavendel-mauve-aubergine, glassmorphism utan koppling till estetiken.

→ **Stoppa och fråga Klas.** En rad: "Designreferensen ser ut som AI-default — har du iterat den eller är detta första utkastet? Kör vi vidare på den eller iterar vi med tydligare aesthetic direction?". Vänta på svar. Kör inte vidare på en svag referens; det smittar produkten.

**Scenario C: Design-reference saknar en skärm vi behöver**
Exempel: referensen visar landing + listsida, men vi behöver också en detail-sida.

→ **Extrapolera estetiken.** Bygg detail-sidan i samma visuella språk: samma fonter, samma accent, samma spacing, samma motion. Säg åt Klas i rapporten: "Detail-sidan extrapolerad från referens-estetiken — verifiera att den matchar din vision".

**Scenario D: Klas vill gå utanför referensen mid-build**
Exempel: "kan vi byta accent till orange istället?".

→ **Gör det — referensen är inte heligare än Klas.** Men flagga implikationen: "byter på alla 6 platser där accent används, inkl primary buttons, focus rings, link colors, success indicators".

## Vad du INTE gör

- ❌ Kopiera referensens `.tsx` rakt in i `web/<project>-web/src/` — den är mock-data + mock-fetches; estetiken kopieras, inte koden
- ❌ Bygga en till variant av samma sida för att "testa en alternativ design" — referensen är beslutet
- ❌ Sänka kvalitetståget för att referensen var en quick mock — alla anti-patterns från `react-vite-shadcn-setup` (any, useEffect-fetching, drop shadows etc.) gäller fortfarande
- ❌ Argumentera mot Klas's estetiska val — du tolkar referensen, du ändrar den inte

## När referens saknas

Om `docs/design-reference/` är tom: använd `frontend-design`-skillen som primär guide istället. Pick ONE aesthetic direction tidigt och håll fast vid den genom hela bygget. Hellre konsekvent än varied.

## Exempel: extraktion från en .tsx-mockup

Mockupens `LandingPage.tsx` innehåller:
```tsx
<div className="bg-[#0A0A0A] text-[#F5F5F5] font-['Fraunces']">
  <h1 className="text-7xl tracking-tight">...</h1>
  <button className="bg-[#FF5C28] text-black rounded-none px-8 py-4">
```

Du extraherar och dokumenterar för dig själv:
- Background: `#0A0A0A` (near-black, not pure)
- Foreground: `#F5F5F5` (off-white)
- Display font: `Fraunces`
- Accent: `#FF5C28` (vivid orange)
- Buttons: rectangular (`rounded-none`), thick padding
- Display sizing: 7xl (large)

Sätt detta i `web/<project>-web/src/index.css`:
```css
@import url('https://fonts.googleapis.com/css2?family=Fraunces:wght@400;700&display=swap');

:root {
  --bg: #0A0A0A;
  --fg: #F5F5F5;
  --accent: #FF5C28;
  --radius: 0;
}

body {
  background: var(--bg);
  color: var(--fg);
  font-family: 'Fraunces', serif;
}
```

Och uppdatera `tailwind.config.js`:
```js
theme: {
  extend: {
    colors: {
      bg: '#0A0A0A',
      fg: '#F5F5F5',
      accent: '#FF5C28',
    },
    borderRadius: { DEFAULT: '0' },
    fontFamily: {
      display: ['Fraunces', 'serif'],
    },
  },
},
```

Sen bygger du komponenterna i samma språk, men med riktiga TanStack Query-hooks och proper state-handling.
