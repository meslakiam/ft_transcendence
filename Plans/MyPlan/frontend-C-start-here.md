# C — frontend core

**26 items · 10 are ⚑ · 86 lectures · 4 module pts.** ⚑ = no lecture exists in 190 h.

Shared prerequisites: [before-the-course.md](before-the-course.md). This file is what C adds.

Numbers are each course's **global lecture number** — type it into the Udemy sidebar.

| Prefix | Course |
|---|---|
| **EC** | E-commerce with .NET and Angular — *the spine* |
| **BC** | ASP.NET Core — True Ultimate Guide |
| **NG** | Angular — The Complete Guide |
| **JS · TS · CSS · TW** | JavaScript · TypeScript · Advanced CSS · Tailwind |
| **b4** | *Apps and Services with .NET 10* — beside this file |

⚠ **EC and NG section numbers collide.** EC S9 = shop UI, NG S9 = Services & DI. EC S11 = errors,
NG S11 = RxJS. EC S13 = cart, NG S13 = forms. EC S18 = webhooks, BC S18 = EF Core.
**Never read a bare number.**

---

## Modules — 4 pts

| Module | Pts |
|---|--:|
| Real-time features (SignalR) | Major 2 |
| Advanced search — filters, sorting, pagination | Minor 1 |
| ⚑ Notification system *(shared with A)* | Minor 1 |
| ⚑ RTL support | Minor 1 |

⚠ **Advanced search is already fully implemented** in skinet's `shop.service.ts` — brands, types,
sort, search, pageSize, pageIndex. Ask the team whether rewriting course code earns the point.

## The spine — 86 lectures

| EC | Lec | |
|---|--:|---|
| Common core | 41 | |
| S9 Shop UI | 13 | Services, list page, filter dialog, sort, pagination, search |
| S11 Errors & loading | 12 | Interceptors, toasts, loading bar, 404 and error pages |
| **S13 Cart & Signals** | 17 | **Watch it for the state pattern, not the cart** |
| **S18** 207–208 | 2 | **SignalR client — 2 lectures for a Major module** |
| S22 247 | 1 | Lazy loading |

## Already in skinet — 11 of your 16 "also builds"

| Item | File |
|---|---|
| App structure, folder layout | `client/src/app/` — `core / features / layout / shared` |
| Routing, lazy-loaded | `app.routes.ts` |
| Auth · error · loading interceptors | `core/interceptors/` — all three |
| Toast / snackbar service | `core/services/snackbar.service.ts` |
| 404 and server error pages | `shared/components/not-found`, `server-error` |
| API base service | `core/services/shop.service.ts` |
| Signals state stores | `cart.service.ts`, `account.service.ts` |
| Product list · detail · filter dialog | `features/shop/` |
| SignalR client service | `core/services/signalr.service.ts` — **34 lines** |
| Shared components | `shared/components/` |

Write it yourself, then diff against the file.

## ⚑ Your 10

| Item | Start from |
|---|---|
| Reconnection and disconnect handling | `signalr.service.ts` has `.withAutomaticReconnect()` and a bare `.catch(console.log)`. No state signal, no UI |
| Online presence indicator | B's `NotificationHub.cs` already tracks `UserConnections` by email |
| Live stock and price updates | The hub sends **one** event today: `OrderCompleteNotification` |
| Notification bell and centre | `@angular/cdk/a11y` — `LiveAnnouncer`, `FocusTrap`. Installed |
| RTL mirroring and direction switching | `@angular/cdk/bidi` — `Directionality`, `Dir`. Installed, unused |
| Responsive layouts and breakpoints | `@angular/cdk/layout` — `BreakpointObserver` |
| Custom Tailwind theme | `src/tailwind.css` is 15 lines. **v4 — `@theme {}`, no config file** |
| Console error and warning cleanup | Ongoing |

⚠ **Write logical properties from your first stylesheet** — `ps-` `pe-` `ms-` `me-` `text-start`.
Never `pl-` `pr-` `ml-` `mr-`. Followed from the start RTL costs 2 days; retrofitted, a week.

---

## Floor — before EC S2 · ~2 h 35

You watch 13 lectures of .NET in the common core. These make them readable.

| Watch | # | Time |
|---|---|--:|
| **BC S3** HTTP — **status codes, headers, request/response, Postman** | 16–27 | 1 h 59 |
| **BC S28** CORS — why your dev server call fails | **380–383** | 36 m |

BC S3 is what your error interceptor is *about*. Every 400 and 401 you render is defined here.

## Floor — before EC S7 · ~9 h

| Watch | # | Time |
|---|---|--:|
| **JS S3** finish it | 45, 46, 49–52 | 1 h 30 |
| **JS S8** `this`, scope, arrow functions | 95, 96, 98, **100–102**, 104 | 1 h 55 |
| **JS S9** destructuring, spread, `?.` | 108, 110–115, 117–120 | 2 h 35 |
| **JS S10** closures, callbacks | 135–139, **144–145** | 1 h 15 |
| **JS S11** `map` `filter` `reduce` | 149–151, 156, **157, 159, 160, 162**, 164, 167–170, 172, 175, 176 | 3 h |
| **TS** S1 · S2 · S3 · S5 · S6 · S7 · S8 | 1–9 · 13, 15–23, 25–39 · 40–49 · 58–66 · 69–87 · 89–93, 97, 99 · 100–109 | 4 h 15 |

⚠ **You skipped JS #45 *Object Methods*** — you went #44 → #47. That is where `this` inside a method
is taught, and every service you write is `this.http.get(...)`. Go back for it first.

Skip JS S6 `[OPTIONAL]` · TS S22–S25 `[LEGACY]`.

## EC S7 — Angular Setup

| Concept | Watch | # | Time |
|---|---|---|--:|
| Modules, npm, command line | JS S17 | 283–285, 288, 289 | 1 h 24 |
| Sass — `styles.scss` uses `@use '@angular/material'` | CSS S4 | 23–25 | 47 m |
| Tailwind utilities | TW S2 | 8–16 | 1 h 16 |
| **Breakpoints, `rtl:` variants** | TW S3 | **18** | 9 m |
| `@apply`, `@layer` | TW S4 | 27 | 10 m |

⚠ Course is Tailwind **v3**; project is **v4** — no `tailwind.config.js`, theme in `@theme {}` in
`src/tailwind.css`. **Skip TW S3 #24, TW S4 #26 #28.** CSS S4: skip #26–29.

## EC S8 — Angular Basics

| Concept | Watch | # | Time |
|---|---|---|--:|
| Promises, `fetch`, errors | JS S16 | 258, 263–267, 269, 274–278 | 2 h 40 |
| **Components, bindings, signals, DI** | **NG S2** | 11–13, 15–37, 39–43, 45–64 | 3 h 30 |
| **Observables · Signals vs Observables (#213)** | **NG S11** | 208–217 | 52 m |
| HTTP client, errors, services | NG S12 | 222, 224–232, 236 | 1 h |
| **Zoneless** | NG S10 | 195, 197–201, **206–207** | 45 m |

Watch NG S2 before EC S8. NG S11 is 52 min total — watch all of it.
NG S2: skip #14, #38, #62, #44. JS S16: skip #260, #262, #271–272.

## EC S9 — Shop UI

| Concept | Watch | # | Time |
|---|---|---|--:|
| Injectors, providers, **DI tokens** | NG S9 | 179–186, **188–190** | 1 h |
| Content projection, lifecycle, `viewChild` | NG S6 | 98–100, 103, 107–112, 123–127, 129, 132–134, 138–139, 142–146 | 2 h 45 |
| Writing a directive | NG S7 | 151, 153–158, 160–162 | 55 m |
| Writing a pipe | NG S8 | 164–171, 173–174 | 40 m |

NG S6: skip 101, 102, 119, 128, 140, 141, 147 — titled *Repetition*. Skip 113–118 host elements.

## EC S10 — Routing

| Concept | Watch | # | Time |
|---|---|---|--:|
| Routes, params, guards | NG S14 | 267–284, 296, 298, 299 | 1 h 33 |

## EC S11 — Errors & loading

| Concept | Watch | # | Time |
|---|---|---|--:|
| **Interceptors** | NG S12 | **238, 240** | 10 m |
| App-wide error management | NG S12 | 228, 236 | 18 m |

Ten new minutes. The floor is paying for itself.

## EC S13 — Cart & Signals

| Concept | Watch | # | Time |
|---|---|---|--:|
| `signal`, `computed`, `effect` | NG S40 | 674–683 | 28 m |
| Signal effects and cleanup | NG S6 | 138, 139 | 6 m |

NG S40 #679 still teaches `mutate()`, which Angular removed. Use `update()`.

## EC S18 207–208 — SignalR client

**Two lectures for a Major, 2-point module.** The video courses give you nothing more — but a book does.

| Need | Source |
|---|---|
| **SignalR end to end — hub, JS client, streaming** | **b4 ch12**, p561–590 |
| **The JavaScript SignalR client — your half** | **b4 ch12**, **p570–578** |
| Connection lifecycle, reconnect | `@microsoft/signalr` docs — `HubConnectionState`, `onreconnecting`, `onreconnected` |

**b4 ch12 is the only real teaching of SignalR you have.** Read it with B — he builds the hub from
the same chapter. You need his contract before you start; it sends one event today.

## EC S22 247 — Lazy loading

| Concept | Watch | # | Time |
|---|---|---|--:|
| Route lazy loading, deferrable views | NG S15 | 302–307, 309, 311 | 27 m |

## Layout

| Concept | Watch | # | Time |
|---|---|---|--:|
| Cascade, specificity, box model | CSS S3 | 12–19 | 1 h 14 |
| Grid | CSS S8 | 90, 92–95, 98–104 | 1 h 45 |
| Flexbox, grid utilities | TW S3 | 20, 21 | 17 m |
| Interactivity, transitions, dark mode | TW S3 | 17, 22, 23, 25 | 38 m |
| Mobile-first, responsive images | CSS S6 | **55, 60–63 only** | 1 h 05 |
| Intl — dates and numbers per locale | JS S12 | 186, 189–191 | 1 h 05 |
| **Cultures p269 · changing culture p270 · localizing UI p278** | **b4 ch6** | — | — |

⚠ **CSS S6 #56–59 is 1 h 28 of writing Sass media queries into a Natours project you never built.**
Take #55 and #60–63. Skip CSS S5, S7, S9 — components are Angular Material.
CSS S3: skip #20–21 (BEM).

---

## Coordination

| Who | What you need |
|---|---|
| **B** | Hub contract before EC S18. Token scheme before your auth interceptor |
| **A** | Notification event shape — one module, two owners |
| **D** | Folder layout and shared components at EC S7. His Arabic meets your RTL |

⚠ Real-time (you), chat (D), notifications (A + you) all run on SignalR — 5 pts on one stack.
Rehearse three separate demos.

## Done when

- [ ] Floor — BC S3, S28 · JS #45 first, then S8–S11 + TS S1–S8
- [ ] EC S7 — project running, `@theme` written, logical properties from line one
- [ ] EC S8 — you can explain `inject()`, an Observable, and why zoneless matters
- [ ] EC S9 — shop UI written by you, then diffed
- [ ] EC S10 · S11 — routes, guards, three interceptors explained line by line
- [ ] EC S13 — signals state, and why it is not an Observable
- [ ] **b4 ch12 read** — then EC S18: SignalR client, reconnect, presence, live stock ⚑
- [ ] EC S22 — lazy routes
- [ ] Notification bell + centre ⚑
- [ ] RTL switching, Intl formatting ⚑
- [ ] Console clean — no errors, no warnings
