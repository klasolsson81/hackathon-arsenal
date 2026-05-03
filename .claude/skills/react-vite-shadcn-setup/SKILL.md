---
name: react-vite-shadcn-setup
description: >
  Hackathon frontend scaffold and conventions: Vite + React + TypeScript +
  Tailwind + shadcn/ui + TanStack Query. Use when scaffolding the web/
  folder, adding a shadcn component, wiring TanStack Query, or building a
  page that talks to the .NET API. Covers the npm-based init sequence,
  fetch-wrapper, and the proxy config so the React app can hit the .NET
  Api on its own port without CORS surprises.
---

# Frontend stack — Vite + React + TS + Tailwind + shadcn + TanStack Query

## Design reference handling (kör FÖRST)

Innan du sätter upp Tailwind-config eller skriver `globals.css` / `index.css`, kontrollera `docs/design-reference/`:

```bash
ls docs/design-reference/
```

**Om mappen har innehåll** (mockup från Claude Design eller annan referens):

1. Läs alla `.tsx`/`.html`-filer i sin helhet. Öppna `.png`/`.jpg`-skärmdumpar (CC kan tolka bilder).
2. Extrahera enligt `claude-design-bridge`-skillen — display font, body font, accent color, bg, spacing, radius, motion.
3. **Inför referensens värden som CSS variables i `:root`**, inte som default shadcn-färger:

   ```css
   /* src/index.css */
   @import url('https://fonts.googleapis.com/css2?family=<DISPLAY>:wght@400;700&family=<BODY>:wght@400;500;700&display=swap');
   @import "tailwindcss";

   :root {
     --bg: <hex from reference>;
     --fg: <hex from reference>;
     --accent: <hex from reference>;
     --radius: <px from reference>;
     /* shadcn-vars overridda till matchande värden */
     --background: var(--bg);
     --foreground: var(--fg);
     --primary: var(--accent);
     --primary-foreground: var(--bg);
     --border: <muted hex from reference>;
     /* osv för card, popover, muted, accent — alla mappade till referensens palett */
   }
   ```

4. **Uppdatera `tailwind.config.js`** med referensens fonts:
   ```js
   theme: {
     extend: {
       fontFamily: {
         display: ['<DISPLAY>', 'serif'],
         body: ['<BODY>', 'sans-serif'],
       },
       colors: {
         bg: 'var(--bg)',
         fg: 'var(--fg)',
         accent: 'var(--accent)',
       },
       borderRadius: {
         DEFAULT: 'var(--radius)',
       },
     },
   }
   ```

5. **Default-shadcn-färgerna ska INTE användas** om en referens finns. Klas har medvetet valt en estetik — håll dig till den. Om en shadcn-komponent inte ser rätt ut med override:n, modifiera komponentens varianter under `src/components/ui/` istället för att falla tillbaka till defaults.

**Om mappen är tom**: använd `frontend-design`-skillen som primär guide. Pick ONE bold aesthetic direction (editorial-magazine / brutalist-raw / luxury-minimal / etc.) och håll fast vid den genom hela bygget. Avoid generic shadcn-defaults.

## Init sequence (run from repo root, after .NET scaffold)

```bash
# 1. Vite + React + TS
npm create vite@latest web/<project>-web -- --template react-ts
cd web/<project>-web
npm install

# 2. Tailwind v4 (current as of 2026 — uses Vite plugin, no postcss config needed)
npm install -D tailwindcss @tailwindcss/vite
# In vite.config.ts add: import tailwindcss from '@tailwindcss/vite'
#                       plugins: [react(), tailwindcss()]
# In src/index.css replace contents with: @import "tailwindcss";

# 3. shadcn/ui
npx shadcn@latest init
# Pick: TypeScript, Default style, Slate base color, src/index.css path
# This creates components.json, tailwind.config.js, src/lib/utils.ts

# 4. shadcn components (add as needed)
npx shadcn@latest add button card input label dialog table sonner

# 5. TanStack Query
npm install @tanstack/react-query
npm install -D @tanstack/react-query-devtools

# 6. (optional) react-router for multi-page demos
npm install react-router-dom
```

> **If Tailwind v4 init feels off:** fall back to Tailwind v3 (`npm install -D tailwindcss@3 postcss autoprefixer && npx tailwindcss init -p`). Both work; v4 is faster but v3 has more shadcn examples.

## Vite config — proxy to .NET API

`vite.config.ts`:
```ts
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5050',  // adjust to whatever Api launchSettings says
        changeOrigin: true,
      },
    },
  },
})
```

With proxy, fetch('/api/jobads') from React goes to .NET. No CORS issues during dev.

## Folder layout

```
web/<project>-web/
├── src/
│   ├── components/
│   │   ├── ui/                  # shadcn-generated (don't edit content, only compose)
│   │   └── <Feature>/           # app-specific components
│   ├── pages/
│   │   ├── HomePage.tsx
│   │   └── <Resource>/
│   │       ├── <Resource>ListPage.tsx
│   │       └── <Resource>DetailPage.tsx
│   ├── hooks/
│   │   └── use<Resource>.ts     # TanStack Query hooks per resource
│   ├── lib/
│   │   ├── api.ts               # fetch wrapper
│   │   └── utils.ts             # shadcn-generated cn() helper
│   ├── types/
│   │   └── api.ts               # mirrors C# DTOs (see api-contract-typescript-types skill)
│   ├── App.tsx                  # router + QueryClientProvider
│   ├── main.tsx
│   └── index.css                # @import "tailwindcss";
├── components.json              # shadcn config
├── tailwind.config.js
├── tsconfig.json
├── vite.config.ts
└── package.json
```

## App root with QueryClient + Router

`src/App.tsx`:
```tsx
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { BrowserRouter, Routes, Route } from 'react-router-dom'
import HomePage from './pages/HomePage'
import { Toaster } from '@/components/ui/sonner'

const queryClient = new QueryClient({
  defaultOptions: {
    queries: { staleTime: 30_000, retry: 1 },
  },
})

export default function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <Routes>
          <Route path="/" element={<HomePage />} />
        </Routes>
      </BrowserRouter>
      <Toaster />
    </QueryClientProvider>
  )
}
```

## Fetch wrapper

`src/lib/api.ts`:
```ts
const BASE = '/api'

class ApiError extends Error {
  constructor(public status: number, public code: string, message: string) {
    super(message)
  }
}

export async function api<T>(path: string, init?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE}${path}`, {
    ...init,
    headers: {
      'Content-Type': 'application/json',
      ...init?.headers,
    },
  })

  if (!res.ok) {
    let body: any = {}
    try { body = await res.json() } catch {}
    throw new ApiError(res.status, body.code ?? 'UNKNOWN', body.message ?? res.statusText)
  }

  if (res.status === 204) return undefined as T
  return res.json() as Promise<T>
}
```

## TanStack Query hook (per resource)

`src/hooks/useJobAds.ts`:
```ts
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { api } from '@/lib/api'
import type { JobAd, CreateJobAdInput } from '@/types/api'

const KEY = 'jobads'

export function useJobAds() {
  return useQuery({
    queryKey: [KEY],
    queryFn: () => api<JobAd[]>('/jobads'),
  })
}

export function useJobAd(id: string) {
  return useQuery({
    queryKey: [KEY, id],
    queryFn: () => api<JobAd>(`/jobads/${id}`),
    enabled: !!id,
  })
}

export function useCreateJobAd() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (input: CreateJobAdInput) =>
      api<{ id: string }>('/jobads', { method: 'POST', body: JSON.stringify(input) }),
    onSuccess: () => qc.invalidateQueries({ queryKey: [KEY] }),
  })
}
```

## Component pattern (shadcn-friendly)

```tsx
// src/pages/JobAds/JobAdListPage.tsx
import { useJobAds } from '@/hooks/useJobAds'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'

export default function JobAdListPage() {
  const { data, isLoading, error } = useJobAds()

  if (isLoading) return <div className="p-8 text-muted-foreground">Laddar...</div>
  if (error) return <div className="p-8 text-destructive">Kunde inte ladda annonser</div>
  if (!data?.length) return <div className="p-8 text-muted-foreground">Inga annonser ännu</div>

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 p-8">
      {data.map(j => (
        <Card key={j.id}>
          <CardHeader><CardTitle>{j.title}</CardTitle></CardHeader>
          <CardContent>
            <p className="text-sm text-muted-foreground">{j.company}</p>
            <p className="mt-2 font-medium">{j.salary} kr</p>
          </CardContent>
        </Card>
      ))}
    </div>
  )
}
```

## Conventions

- **Function components only**, no class components
- **No `any`** — use `unknown` and narrow with type guards
- **No `useEffect` for data fetching** — TanStack Query
- **Server-state vs client-state:** server state via TanStack Query, local UI state via `useState`. No global store unless demo demands it.
- **Component names:** PascalCase, one export per file
- **Hook names:** `use*`, one export per file
- **Routes:** Swedish slugs in UI (`/annonser`), English code identifiers (`JobAdListPage`)
- **shadcn ui/ components:** add via `npx shadcn add` — never copy-paste the source

## Anti-patterns

- ❌ `any` type
- ❌ `useEffect(() => fetch(...), [])` — use TanStack Query
- ❌ Hardcoded `http://localhost:5050` in components — use the proxy + `/api`
- ❌ Inline styles when Tailwind works
- ❌ `console.log` in committed code
- ❌ Mutating state directly (`array.push`, `obj.foo = bar`) — React expects immutable updates
- ❌ Drop shadows / glow / glassmorphism — civic-utility aesthetic per CLAUDE.md
- ❌ Emojis or exclamation marks in user-facing copy
