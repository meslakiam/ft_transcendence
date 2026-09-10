# C — frontend core

Rules, books, docs and the shared floor: **[before-the-course.md](before-the-course.md)** — read once, not repeated here.

**Modules — 4 pts:** SignalR real-time (2) · Advanced search (1) · Notifications (1) · RTL (1)

Tick a line when you have watched it **and** can explain it without notes.

---

## 1 · Floor — weeks 01–02 · Sep 06–19 · 25 h

- [x] **JS S3** #32–52 · 4 h 24 · **week 01**
- [x] **JS S7** #75, 76, 77, 84, 85 · 59 m · **week 01** — DOM, events, `classList`, Esc key
- [ ] **JS S8** #93–105 · 3 h · **week 01** — engine, scope, `this`, **references (`OnPush`)**, GC
- [ ] **JS S9** #108, 110–115, 117–120 · 2 h 35 · **week 01** — destructuring, spread, `?.`
- [ ] **JS S10** #135–139, 141, 144–145 · 1 h 37 · **week 02** — closures, callbacks, `bind`
- [ ] **JS S11** #149–151, 156, 157, 159, 160, 162, 164, 167–170, 172, 175, 176 · 3 h · **week 02** — `map` `filter` `reduce`
- [ ] **JS S13** #197, 199, 201, 202, 204, 207, 209, 212 · 2 h 10 · **week 02** — delegation, **IntersectionObserver**
- [ ] **TS S1–S3, S5–S8** #1–9, 13, 15–23, 25–39, 40–49, 58–66, 69–87, 89–93, 97, 99, 100–109 · 4 h 15 · **week 02**
- [ ] **TS S11 + S12** #133–161 · 1 h 46 · **week 02** — **decorators: `@Component` is one**
- [ ] **TS S10** #118–132 · 1 h 18 · **week 02** — `keyof`, mapped types, `Partial<T>`
- [ ] **BC S3** #16–27 · 1 h 59 · **week 03** — HTTP status codes your interceptor renders
- [ ] **BC S28** #375–389 · 2 h 34 · **week 02** — Angular and CORS

## 2 · EC S7 — Angular Setup · week 02 · Sep 13–19 · 3 h 46

**Week 02, the same week the floor finishes.** EC S7 is npm, Sass and Tailwind — it needs nothing from stage 1 that week 01 has not already given you. Decorators and CORS land the same week because **stage 3** needs them, and stage 3 is week 03.

- [ ] **JS S17** #283–285, 288, 289 · 1 h 24 · **week 02** — modules, npm
- [ ] **CSS S4** #23–25 · 47 m · **week 02** — Sass; `styles.scss` uses `@use '@angular/material'`
- [ ] **TW S2** #8–16 · 1 h 16 · **week 02** — utilities
- [ ] **TW S3** #18 · 9 m · **week 02** — breakpoints, `rtl:` variants
- [ ] **TW S4** #27 · 10 m · **week 02** — `@apply`, `@layer`

⚠ Project is **Tailwind v4** — no `tailwind.config.js`, theme in `@theme {}`. Skip TW S3 #24, TW S4 #26, #28.

## 3 · EC S8 — Angular Basics · week 03 · Sep 20–26 · 8 h 47

- [ ] **NG S2** #11–13, 15–37, 39–43, 45–64 · 3 h 30 · **week 03** — **watch before EC S8**
- [ ] **JS S16** #258, 263–267, 269, 274–278 · 2 h 40 · **week 03** — promises, `fetch`, errors
- [ ] **NG S11** #208–217 · 52 m · **week 03** — Observables; **#213 Signals vs Observables**
- [ ] **NG S12** #222, 224–232, 236 · 1 h · **week 03** — HTTP client
- [ ] **NG S10** #195, 197–201, 206–207 · 45 m · **week 03** — change detection, zoneless

⚠ skinet runs `provideZoneChangeDetection({ eventCoalescing: true })` — **not zoneless**. Angular 21+ defaults to zoneless. Know both.

## 4 · EC S9 — Shop UI · week 04 · Sep 27–Oct 03 · 5 h 35

- [ ] **NG S9** #179–186, 188–190 · 1 h · **week 04** — injectors, providers, DI tokens
- [ ] **NG S6** #98–100, 103, 107–118, 123–127, 129, 132–134, 138–139, 142–146 · 3 h · **week 04** — projection, lifecycle, `viewChild`, **host elements**
- [ ] **NG S7** #151, 153–158, 160–162 · 55 m · **week 04** — directives
- [ ] **NG S8** #164–171, 173–174 · 40 m · **week 04** — pipes

## 5 · EC S10 — Routing · week 04 · Sep 27–Oct 03 · 1 h 33

- [ ] **NG S14** #267–284, 296, 298, 299 · 1 h 33 · **week 04**

## 6 · EC S11 — Errors & loading · week 04 · Sep 27–Oct 03 · 28 m

- [ ] **NG S12** #238, 240 · 10 m · **week 04** — interceptors
- [ ] **NG S12** #228, 236 · 18 m · **week 04** — app-wide errors

## 7 · EC S13 — Cart & Signals · week 04 · Sep 27–Oct 03 · 34 m

- [ ] **NG S40** #674–683 · 28 m · **week 04** — `signal`, `computed`, `effect`
- [ ] **NG S6** #138, 139 · 6 m · **week 04** — signal effects and cleanup

## 8 · EC S18 207–208 — SignalR · week 06 · Oct 11–17 · 3 h 15

Two lectures for a 2-point module.

- [ ] **b4 ch12** p561–590 · 2 h 30 · **week 06** — hub p565, **JS client p570–578**, streaming p582
- [ ] [SignalR JavaScript client](https://learn.microsoft.com/en-us/aspnet/core/signalr/javascript-client) · 45 m · **week 06** — `withAutomaticReconnect`, `onreconnecting`, `onreconnected`

Read b4 ch12 with **B** — he takes the hub half. You need his contract first.

## 9 · EC S22 247 — Lazy loading · week 06 · Oct 11–17 · 27 m

- [ ] **NG S15** #302–307, 309, 311 · 27 m · **week 06**

## 10 · Layout and locale · week 05 · Oct 04–10 · 7 h 14

- [ ] **CSS S3** #12–19 · 1 h 14 · **week 05** — cascade, specificity, box model
- [ ] **CSS S8** #90, 92–95, 98–104 · 1 h 45 · **week 05** — grid
- [ ] **TW S3** #17, 20–23, 25 · 55 m · **week 05** — flexbox, grid, transitions, dark mode
- [ ] **CSS S6** #55, 60–63 · 1 h 05 · **week 05** — mobile-first, responsive images
- [ ] **JS S12** #186, 189–191 · 1 h 05 · **week 05** — `Intl`
- [ ] **b4 ch6** p269–282 · 1 h 10 · **week 05** — cultures, localizing a UI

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

---

## Time — 92 h 03

| | Video | Books · docs | Total |
|---|--:|--:|--:|
| Shared floor — backend only; stage 1 already covers the frontend floor | 22 h 36 | 10 h 10 | 32 h 46 |
| 1 · Floor | 29 h 37 | — | 29 h 37 |
| 2 · EC S7 | 3 h 46 | — | 3 h 46 |
| 3 · EC S8 | 8 h 47 | — | 8 h 47 |
| 4 · EC S9 | 5 h 35 | — | 5 h 35 |
| 5 · EC S10 | 1 h 33 | — | 1 h 33 |
| 6 · EC S11 | 28 m | — | 28 m |
| 7 · EC S13 | 34 m | — | 34 m |
| 8 · EC S18 — SignalR | — | 3 h 15 | 3 h 15 |
| 9 · EC S22 | 27 m | — | 27 m |
| 10 · Layout and locale | 6 h 04 | 1 h 10 | 7 h 14 |
| *BC S3 — counted in the shared floor and again in stage 1* | *− 1 h 59* | | *− 1 h 59* |
| **Total** | **77 h 28** | **14 h 35** | **92 h 03** |

**86 h 40 left** — 5 h 23 of stage 1 is already ticked. Add **b1 ch1–ch5 · ~24 h** if C# is new.

The lightest of the five files — a 2-point module rests on two lectures. The ⚑ table carries no hours; your ten flags are the project, on top.

### Right now — Thursday Sep 10, week 01

**Week 01 ends Saturday Sep 12. Two days, two lines — 5 h 35, so under 3 h a day:**

- [ ] **JS S8** #93–105 · 3 h — engine, scope, `this`, references, GC
- [ ] **JS S9** #108, 110–115, 117–120 · 2 h 35 — destructuring, spread, `?.`

Both are load-bearing: **all of TypeScript lands in week 02 and stands on them.** Finish these two and the floor stays on schedule.

BC S2 and BC S3 moved out — **BC S3 to week 03**, in front of the interceptor work in stage 6; **BC S2 to week 06**, next to EF Core where it belongs. Neither was needed this week.

### By week — your file and the shared floor together

Your stage 1 replaces the shared **frontend** floor, so the shared **backend** rows trail behind it across weeks 01–06 instead of landing in weeks 01–02. **The week labels inside [before-the-course.md](before-the-course.md) are written for A, B and E — follow this table instead.**

| Week | Dates | Left | Your file | Shared floor |
|---|---|--:|---|---|
| **01** | Sep 06–12 | **5 h 35 · 2 days** | JS S8 · JS S9 | — |
| **02** | Sep 13–19 | 20 h 26 | **The floor closes** — JS S10, S11, S13 · all of TypeScript · BC S28 CORS · **stage 2 EC S7** | — |
| **03** | Sep 20–26 | 14 h 36 | **stage 3 EC S8** — on a finished floor · **BC S3** HTTP status codes | **b3 ch3 Git** |
| **04** | Sep 27–Oct 03 | 15 h 30 | **stages 4–7** — shop UI, routing, errors, signals | BC S6 · BC S26 · b3 ch10 |
| **05** | Oct 04–10 | 15 h 44 | **stage 10** — layout, RTL, `Intl`. Phase 2 puts i18n and RTL here, not later | BC S31 · b3 ch11 |
| **06** | Oct 11–17 | 14 h 49 | **stage 8 SignalR** · stage 9 lazy loading | BC S18 EF Core · BC S2 · BC S4 · BC S5 |
| **07** | Oct 18–24 | — | Hardening — console clean, mobile, three browsers at once | |
| **08** | Oct 25–31 | — | Nothing. README and rehearsal | |

**Week 02 is your peak at 20 h 26 — but that is 2 h 55 a day across a full seven days.** Every other week sits between 14 h 30 and 15 h 45, which is close to 2 h a day. Nothing after week 02 is a crunch.

**The floor closes Sep 19.** Stage 3 is the first Angular section that stands on it, so decorators, typed services and CORS all land before it, not beside it. If the floor slips past Sep 19, EC S8 slips with it — that is the one date on this table worth defending.

**Weeks 07 and 08 have no learning in them.** Anything unwatched by Oct 17 is a line you drop, not a line you postpone.

**The lightest file of the five — and you still have ten ⚑ to build.** That is the trade: two lectures buy the 2-point SignalR module, and everything after them is yours to design.
