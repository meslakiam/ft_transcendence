# C — frontend core

Rules, books, docs and the shared floor: **[before-the-course.md](before-the-course.md)** — read once, not repeated here.

**Modules — 4 pts:** SignalR real-time (2) · Advanced search (1) · Notifications (1) · RTL (1)

Tick a line when you have watched it **and** can explain it without notes.

---

## 1 · Floor — 25 h

- [x] **JS S3** #32–52 · 4 h 24
- [ ] **JS S7** #75, 76, 77, 84, 85 · 59 m — DOM, events, `classList`, Esc key
- [ ] **JS S8** #93–105 · 3 h — engine, scope, `this`, **references (`OnPush`)**, GC
- [ ] **JS S9** #108, 110–115, 117–120 · 2 h 35 — destructuring, spread, `?.`
- [ ] **JS S10** #135–139, 141, 144–145 · 1 h 37 — closures, callbacks, `bind`
- [ ] **JS S11** #149–151, 156, 157, 159, 160, 162, 164, 167–170, 172, 175, 176 · 3 h — `map` `filter` `reduce`
- [ ] **JS S13** #197, 199, 201, 202, 204, 207, 209, 212 · 2 h 10 — delegation, **IntersectionObserver**
- [ ] **TS S1–S3, S5–S8** #1–9, 13, 15–23, 25–39, 40–49, 58–66, 69–87, 89–93, 97, 99, 100–109 · 4 h 15
- [ ] **TS S11 + S12** #133–161 · 1 h 46 — **decorators: `@Component` is one**
- [ ] **TS S10** #118–132 · 1 h 18 — `keyof`, mapped types, `Partial<T>`
- [ ] **BC S3** #16–27 · 1 h 59 — HTTP status codes your interceptor renders
- [ ] **BC S28** #375–389 · 2 h 34 — Angular and CORS

## 2 · EC S7 — Angular Setup

- [ ] **JS S17** #283–285, 288, 289 · 1 h 24 — modules, npm
- [ ] **CSS S4** #23–25 · 47 m — Sass; `styles.scss` uses `@use '@angular/material'`
- [ ] **TW S2** #8–16 · 1 h 16 — utilities
- [ ] **TW S3** #18 · 9 m — breakpoints, `rtl:` variants
- [ ] **TW S4** #27 · 10 m — `@apply`, `@layer`

⚠ Project is **Tailwind v4** — no `tailwind.config.js`, theme in `@theme {}`. Skip TW S3 #24, TW S4 #26, #28.

## 3 · EC S8 — Angular Basics

- [ ] **NG S2** #11–13, 15–37, 39–43, 45–64 · 3 h 30 — **watch before EC S8**
- [ ] **JS S16** #258, 263–267, 269, 274–278 · 2 h 40 — promises, `fetch`, errors
- [ ] **NG S11** #208–217 · 52 m — Observables; **#213 Signals vs Observables**
- [ ] **NG S12** #222, 224–232, 236 · 1 h — HTTP client
- [ ] **NG S10** #195, 197–201, 206–207 · 45 m — change detection, zoneless

⚠ skinet runs `provideZoneChangeDetection({ eventCoalescing: true })` — **not zoneless**. Angular 21+ defaults to zoneless. Know both.

## 4 · EC S9 — Shop UI

- [ ] **NG S9** #179–186, 188–190 · 1 h — injectors, providers, DI tokens
- [ ] **NG S6** #98–100, 103, 107–118, 123–127, 129, 132–134, 138–139, 142–146 · 3 h — projection, lifecycle, `viewChild`, **host elements**
- [ ] **NG S7** #151, 153–158, 160–162 · 55 m — directives
- [ ] **NG S8** #164–171, 173–174 · 40 m — pipes

## 5 · EC S10 — Routing

- [ ] **NG S14** #267–284, 296, 298, 299 · 1 h 33

## 6 · EC S11 — Errors & loading

- [ ] **NG S12** #238, 240 · 10 m — interceptors
- [ ] **NG S12** #228, 236 · 18 m — app-wide errors

## 7 · EC S13 — Cart & Signals

- [ ] **NG S40** #674–683 · 28 m — `signal`, `computed`, `effect`
- [ ] **NG S6** #138, 139 · 6 m — signal effects and cleanup

## 8 · EC S18 207–208 — SignalR

Two lectures for a 2-point module.

- [ ] **b4 ch12** p561–590 — hub p565, **JS client p570–578**, streaming p582
- [ ] [SignalR JavaScript client](https://learn.microsoft.com/en-us/aspnet/core/signalr/javascript-client) — `withAutomaticReconnect`, `onreconnecting`, `onreconnected`

Read b4 ch12 with **B** — he takes the hub half. You need his contract first.

## 9 · EC S22 247 — Lazy loading

- [ ] **NG S15** #302–307, 309, 311 · 27 m

## 10 · Layout and locale

- [ ] **CSS S3** #12–19 · 1 h 14 — cascade, specificity, box model
- [ ] **CSS S8** #90, 92–95, 98–104 · 1 h 45 — grid
- [ ] **TW S3** #17, 20–23, 25 · 55 m — flexbox, grid, transitions, dark mode
- [ ] **CSS S6** #55, 60–63 · 1 h 05 — mobile-first, responsive images
- [ ] **JS S12** #186, 189–191 · 1 h 05 — `Intl`
- [ ] **b4 ch6** p269–282 — cultures, localizing a UI

⚠ CSS S6 #56–59 is 1 h 28 of Sass media queries in a Natours project you never built. Skip CSS S5, S7, S9.

---

## Build — your 10 ⚑

| ⚑ | Source |
|---|---|
| Reconnection, disconnect handling | [SignalR JS client](https://learn.microsoft.com/en-us/aspnet/core/signalr/javascript-client) |
| Online presence indicator | B's hub. `OnConnectedAsync` / `OnDisconnectedAsync` |
| Live stock and price updates | Hub sends one event today — you add the rest |
| Notification bell and centre | [best-practices/a11y](https://angular.dev/best-practices/a11y) · [cdk/a11y](https://material.angular.dev/cdk/a11y/overview) `LiveAnnouncer`, `cdkTrapFocus` |
| RTL mirroring, direction switching | [cdk/bidi](https://material.angular.dev/cdk/bidi/overview) · [CSS logical properties](https://developer.mozilla.org/en-US/docs/Web/CSS/CSS_logical_properties_and_values) · [dir](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Global_attributes/dir) |
| Responsive layouts, breakpoints | [cdk/layout](https://material.angular.dev/cdk/layout/overview) `BreakpointObserver` |
| Custom Tailwind theme | [tailwindcss.com/docs/theme](https://tailwindcss.com/docs/theme) — v4 `@theme` |
| Console error and warning cleanup | [tools/devtools](https://angular.dev/tools/devtools) |

## Already in skinet — write it yourself, then diff

`core/interceptors/` (all three) · `core/guards/` (all four) · `core/services/` shop, cart, snackbar, signalr ·
`features/shop/` + `filters-dialog` · `shared/components/` text-input, empty-state, not-found, server-error ·
`shared/directives/is-admin.ts`

⚠ **Advanced search (1 pt) already exists** in `shop.service.ts` — brands, types, sort, search, paging. Ask the team whether rewriting it earns the point.

## Coordination

- **B** — hub contract before stage 8; token scheme (cookies, `withCredentials`) for the auth interceptor
- **A** — agree the notification event shape before either of you builds it
- **D** — settle folder layout and shared components at EC S7; his Arabic meets your RTL
- Chat (D), real-time (you), notifications (A + you) all run on SignalR — rehearse three separate demos
