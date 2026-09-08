# D — Product Owner · frontend features

**25 items · 18 are ⚑ · 95 lectures.** ⚑ = no lecture exists in 190 h of course material.

Numbers are each course's **global lecture number** — type it into the Udemy sidebar.

| Prefix | Course |
|---|---|
| **EC** | E-commerce with .NET and Angular — *the spine* |
| **BC** | ASP.NET Core — True Ultimate Guide |
| **NG** | Angular — The Complete Guide |
| **JS · TS · CSS · TW** | JavaScript · TypeScript · Advanced CSS · Tailwind |
| **b2 · b4** | *Real-World Web Development* · *Apps and Services* — beside this file |

⚠ **EC and NG section numbers collide.** EC S9 = shop UI, NG S9 = Services & DI. EC S11 = errors,
NG S11 = RxJS. EC S13 = cart, NG S13 = forms. EC S15 = Identity UI, NG S15 = code splitting.
EC S18 = webhooks, BC S18 = EF Core.
**Never read a bare number.**

---

## Two rules — week 1, not week 7

| Rule | Cost if followed | Cost if retrofitted |
|---|--:|--:|
| Every string through Transloco from your first component | 2 days | 1 week |
| Logical Tailwind only — `ps-` `pe-` `ms-` `me-` `text-start` | 2 days | 1 week |

## The spine — 95 lectures

| EC | Lec | Build |
|---|--:|---|
| S1 Introduction | 4 | Setup |
| S2 API Basics | 13 | Backend |
| S7 Angular Setup | 7 | `ng new`, HTTPS, Tailwind + Material |
| S8 Angular Basics | 11 | Components, HTTP, observables, zoneless |
| S9 Shop UI | 13 | Services, list page, dialogs |
| S10 Routing | 6 | Routes, params |
| S11 Errors & loading | 12 | Interceptors, toasts, error pages |
| **S15 Identity UI** | 18 | **Forms, validation, reusable inputs, guards** |
| **S20 Coupon challenge** | 1 | A brief, not a walkthrough |
| **S21** 232–241 | 10 | Directives, admin components, guards |

EC S15, S20 and S21 are yours alone — C does not watch them.

## Already in skinet — 7 of 25

| Item | File |
|---|---|
| Login / register forms + validation | `features/account/login`, `register` |
| Reusable form input | `shared/components/text-input` |
| Auth · role · empty-cart guards | `core/guards/` — all four |
| Admin orders table | `features/admin/` |
| Confirmation dialogs | `shared/components/confirmation-dialog` |
| Role-based display directive | `shared/directives/is-admin.ts` |
| Checkout stepper *(with B)* | `features/checkout/` — `@angular/cdk/stepper` |

Write it yourself, then diff against the file.

## ⚑ Your 18

| Item | Start from |
|---|---|
| Profile page · edit-profile form | NG S13 reactive forms |
| Avatar upload UI | E's endpoint · `FormData`, `reportProgress` |
| Friends list UI | B's endpoints |
| Chat UI — list, thread, send box | C's SignalR stream · **b4 ch12** for the client · `@angular/cdk/scrolling` |
| OAuth buttons + callback | **b2 p473–475** identity providers, configuring and registering · **b2 p230** Auth0 integration |
| Transloco setup, EN / FR / AR | Transloco docs — `translate` pipe, scopes, `setActiveLang` |
| **Cultures p269 · detecting and changing culture p270** | **b4 ch6** — your language switcher, server side |
| **Localizing a UI p278 · loading resources p278 · testing it p282** | **b4 ch6** — read before you write the AR files |
| **Localizing web UIs** | **b2 ch4** — server-side half of the same problem |
| Language switcher | Query param — NG S14 #286–289 |
| Admin users table | Copy `features/admin/` |
| Seller listing form | NG S13 #260–262 nested groups |
| Coupon entity, rules, ledger | See below |
| Coupon CRUD UI · apply / remove in cart | Same |
| Privacy Policy · Terms of Service | Static routes — do at EC S10 |

⚠ **Coupons.** `CourseAssets/challenges/` has a brief **and** a solution PDF. The solution is not the
module. Required: percentage/fixed, validity window, total + per-user caps, minimum order, scope,
**redemption ledger**, **server recomputes the total**, atomic redemption under a race,
re-validation at webhook. Demo it as an attack — DevTools, tamper the total, server rejects.

---

## Floor — before EC S2 · ~2 h 35

You watch 13 lectures of .NET in the common core. These make them readable.

| Watch | # | Time |
|---|---|--:|
| **BC S3** HTTP — **status codes, headers, request/response, Postman** | 16–27 | 1 h 59 |
| **BC S28** CORS — why your dev server call fails | **380–383** | 36 m |

BC S3 is what your error interceptor and toast messages are *about*. Every 400 and 401 you render
is defined here.

## Floor — before EC S7 · ~18 h 30

Start at JavaScript lecture 1.

| Watch | # | Time |
|---|---|--:|
| JS S1 Welcome | 1–4 | 20 m |
| JS S2 Fundamentals 1 | 5–31 | 4 h 33 |
| JS S3 Fundamentals 2 | 32–52 | 4 h 24 |
| JS S8 `this`, scope, arrow fns | 95, 96, 98, **100–102**, 104 | 1 h 55 |
| JS S9 destructuring, spread, `?.` | 108, 110–115, 117–120 | 2 h 35 |
| JS S10 closures, callbacks | 135–139, **144–145** | 1 h 15 |
| JS S11 `map` `filter` `reduce` | 149–151, 156, **157, 159, 160, 162**, 164, 167–170, 172, 175, 176 | 3 h |
| TS S1 · S2 · S3 · S5 · S6 · S7 · S8 | 1–9 · 13, 15–23, 25–39 · 40–49 · 58–66 · 69–87 · 89–93, 97, 99 · 100–109 | 4 h 15 |

Skip JS S6 `[OPTIONAL]` · TS S22–S25 `[LEGACY]`.

## EC S7 — Angular Setup

| Concept | Watch | # | Time |
|---|---|---|--:|
| Modules, npm, command line | JS S17 | 283–285, 288, 289 | 1 h 24 |
| Sass — variables, nesting, mixins | CSS S4 | 23–25 | 47 m |
| Tailwind utilities | TW S2 | 8–16 | 1 h 16 |
| Breakpoints, `rtl:` variants | TW S3 | 18 | 9 m |
| `@apply`, `@layer` | TW S4 | 27 | 10 m |

⚠ Course is Tailwind **v3**; project is **v4** — no `tailwind.config.js`, theme in `@theme {}` in
`src/tailwind.css`. **Skip TW S3 #24, TW S4 #26 #28.**

## EC S8 — Angular Basics

| Concept | Watch | # | Time |
|---|---|---|--:|
| Promises, `fetch`, errors | JS S16 | 258, 263–267, 269, 274–278 | 2 h 40 |
| **Components, bindings, signals, DI** | **NG S2** | 11–13, 15–37, 39–43, 45–64 | 3 h 30 |
| Observables, operators | NG S11 | 208–217 | 52 m |
| HTTP client, errors, services | NG S12 | 222, 224–232, 236 | 1 h |
| Zoneless | NG S10 | 195, 197–201, **206–207** | 45 m |

Watch NG S2 before EC S8.

## EC S9 — Shop UI

| Concept | Watch | # | Time |
|---|---|---|--:|
| Injectors, providers, DI tokens | NG S9 | 179–186, 188–190 | 1 h |
| **Content projection** *(your chat thread)* | **NG S6** | 98–100, 103, 107–112, 123–127, 129, 132–134, 138–139, 142–146 | 2 h 45 |
| Writing a pipe | NG S8 | 164–171, 173–174 | 40 m |

NG S6: skip 101, 102, 119, 128, 140, 141, 147 — titled *Repetition*.

## EC S10 — Routing

| Concept | Watch | # | Time |
|---|---|---|--:|
| Routes, params, nested | NG S14 | 267–284 | 1 h 15 |
| **Query params** *(language switcher)* | NG S14 | 286–289 | 15 m |
| **Guards** | NG S14 | **296, 298, 299** | 18 m |
| Route data, resolvers, titles | NG S14 | 290, 291, 293, 295 | 22 m |

Skip #292, #297 — *Optional: Class-based*. This project uses functional guards.
Ship Privacy Policy + ToS here.

## EC S11 — Errors & loading

| Concept | Watch | # | Time |
|---|---|---|--:|
| Interceptors | NG S12 | 238, 240 | 10 m |
| App-wide error management | NG S12 | 228, 236 | 18 m |

## EC S15 — Identity UI · your section

| Concept | Watch | # | Time |
|---|---|---|--:|
| Template-driven vs reactive | NG S13 | 242 | 3 m |
| Reactive setup, submission | NG S13 | 251–253 | 12 m |
| **Validators — custom, async** | NG S13 | **254, 255, 256** | 16 m |
| Form object, programmatic | NG S13 | 249, 250, 257 | 27 m |
| Validation feedback, styles | NG S13 | 246, 247, 248 | 19 m |
| **Nested groups · form arrays** | NG S13 | **260, 261, 262** | 19 m |
| Form-group validators | NG S13 | 264 | 8 m |
| Auth state, token, guard | NG S36 | 612, 624–628, 631 | 1 h |

Skip NG S13 #243–245 template-driven · #258, #259, #263 exercises.
**#260–262 carry your seller listing form and coupon rules form.**

⚠ NG S36 is the old Recipes project and stores tokens in `localStorage`. skinet uses **cookies,
`withCredentials: true`**. Take the concepts; confirm B's scheme.

## EC S21 — Directives, admin, guards

| Concept | Watch | # | Time |
|---|---|---|--:|
| Custom directives | NG S7 | 151, 153–158, 160–162 | 55 m |

Role-based display directive = #155–158.

## EC S20 — Coupon challenge

No new lectures. EC S15 forms + EC S21 guards, applied.

## Layout

| Concept | Watch | # | Time |
|---|---|---|--:|
| Cascade, specificity, box model | CSS S3 | 12–19 | 1 h 14 |
| Grid | CSS S8 | 90, 92–95, 98–104 | 1 h 45 |
| Flexbox, grid utilities | TW S3 | 20, 21 | 17 m |
| Interactivity, transitions, dark mode | TW S3 | 17, 22, 23, 25 | 38 m |

Skip CSS S5, S6, S7, S9 — hand-built Sass projects. Components are Angular Material.

---

## Coordination

| Who | What you need |
|---|---|
| **B** | Every endpoint — auth, profile, friends, roles, admin CRUD. Token scheme before EC S15 |
| **C** | SignalR stream for chat · owns RTL to your translations |
| **E** | Upload endpoint for avatar UI |
| **A + C** | Notifications. Your chat is a separate demo |

⚠ Chat (you), real-time (C), notifications (A+C) all run on SignalR — 5 pts on one stack.
Rehearse three separate demos.

## Done when

- [ ] Floor — BC S3, S28 · JS S1, S2, S3, S8–S11 + TS S1–S8
- [ ] Week-1 rules — Transloco wired, logical properties, PP + ToS live
- [ ] EC S7 · S8 · S9 · S10 · S11
- [ ] EC S15 — login, register, inputs, guards, written then diffed
- [ ] Profile · edit-profile · avatar · friends ⚑
- [ ] Chat UI on C's stream ⚑
- [ ] OAuth buttons + callback ⚑
- [ ] **b4 ch6 read** — then Transloco EN / FR / AR + switcher ⚑
- [ ] Admin users table · seller listing form ⚑
- [ ] EC S20 — rules, ledger, server recompute, race handled ⚑
- [ ] Coupon demo rehearsed as an attack
