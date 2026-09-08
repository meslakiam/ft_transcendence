# C — frontend core · understanding what you type

The E-commerce course shows you **how to build the app**. It does not show you **why any of it
works**. You follow along, the app runs, and you cannot explain a line of it.

This file closes that gap. For every section of the E-commerce course you watch, it names the
concepts you will type and where to learn them first.

> **You will write the complete code again** in `ft_transcendence`. Pasted code you cannot explain
> fails the 42 defense — and the evaluator asks *you* to explain the frontend.

**⚑ = no course covers it. Not the E-commerce course, not the other five.**

## ⚠ Two courses, colliding section numbers

**`E-commerce with .NET and Angular`** is the spine. **`Angular — The Complete Guide`** is a
different course. Their section numbers overlap and mean completely different things:

| Bare "S" | **EC** — the E-commerce course | **NG** — the Angular course |
|:--:|---|---|
| S7 | Angular Setup | Directives Deep Dive |
| S8 | Angular Basics | Pipes Deep Dive |
| S9 | Building the shop UI | Services & DI Deep Dive |
| S10 | Angular Routing | Change Detection Deep Dive |
| S11 | Errors & loading | RxJS / Observables |
| S13 | Cart & Signals | Forms |
| S15 | Identity UI | Code Splitting |

**Every reference below is prefixed. Never read a bare number.**

| Prefix | Course |
|---|---|
| **EC** | E-commerce with .NET and Angular — *the project you build* |
| **NG** | Angular — The Complete Guide |
| **JS** | The Complete JavaScript Course 2025 |
| **TS** | Understanding TypeScript |
| **CSS** | Advanced CSS and Sass |
| **TW** | Tailwind CSS From Scratch |

Only EC has no saved curriculum page here — its lecture numbers come from
[COURSE.md](../teamPlan/COURSE.md).

**All lecture numbers below are the course's own global numbering** — the number Udemy shows in the
sidebar, counting from lecture 1 of the whole course, not from the start of the section. `JS S8 #95`
is *Execution Contexts and The Call Stack*, the 95th lecture in the JavaScript course. Type the
number straight into the sidebar. Quizzes and coding exercises carry no number and are not cited.

---

## The spine — your 86 lectures

From [COURSE.md](../teamPlan/COURSE.md). **69 of them are Angular.**

| E-comm section | Lec | What you build |
|---|--:|---|
| **EC S1** Introduction | 4 | Setup, per-section source code |
| **EC S2** API Basics | 13 | Backend — *you are here* |
| **EC S7** Angular Setup | 7 | `ng new`, HTTPS in dev, Tailwind + Material |
| **EC S8** Angular Basics | 11 | Components, HTTP, observables, TypeScript, zoneless |
| **EC S9** Building the shop UI | 13 | Services, list page, filter dialog, sort, pagination, search |
| **EC S10** Angular Routing | 6 | Routes, route params |
| **EC S11** Errors & loading | 12 | Interceptors, toasts, loading bar, 404 and error pages |
| **EC S13** Cart & Signals | 17 | Signals and client-side state |
| **EC S18** 207–208 | 2 | SignalR on the client |
| **EC S22** 247 | 1 | Lazy loading |

That is your whole front end in **45 lectures** past the common core. It is not enough to
understand any of it. That is what the rest of this file is for.

## The five lookup courses

| | Course | Total | You take |
|---|---|--:|--:|
| **JS** | The Complete JavaScript Course 2025 | 71 h | ~16 h 30 |
| **TS** | Understanding TypeScript | 22 h 30 | ~4 h 15 |
| **NG** | Angular — The Complete Guide | 56 h | ~16 h |
| **CSS** | Advanced CSS and Sass | 28 h | ~4 h 50 |
| **TW** | Tailwind CSS From Scratch | 12 h 30 | ~2 h 30 |

**~44 h of 190, and only ~9 h of it before you touch Angular.** The rest is looked up section by section,
while you build.

## Where you are

| | |
|---|---|
| **JS** | JS S1 ✔ · JS S2 ✔ · **JS S3 — 17 of 26, with lectures 16–18 skipped** |
| **CSS** | CSS S1 ✔ · **CSS S2 — 3 of 7** |
| **NG** | **NG S1 — 5 of 9** |
| **TS · TW** | not started |
| **EC** | EC S2, backend. `MySkinet` has no client yet. |

**Start today: JS S3 lecture 16, *Object Methods* — the one you jumped over.**

---

## The floor — before EC S7

~9 h, not 21. With the full lecture list visible, most of these sections are half project work
you do not need — the Bankist app rebuilds by hand what Angular does for you.

**Take the lectures named. Skip the rest of the section.**

### JS S3 — finish it · 1 h 30 · ⚠ you have a hole, not a tail

You did up to #44, then **jumped to #47**. Nine left, and the first three are the ones that matter:

| # | Lecture | |
|--:|---|--:|
| **45** | **Object Methods** | **23 m** |
| 46 | CHALLENGE #3: Video Solution | 10 m |
| 49 | Looping Backwards and Loops in Loops | 12 m |
| 50 | The while Loop | 12 m |
| 51 | CHALLENGE #4: Video Solution | 11 m |
| 52 | Section Summary PDF | 1 m |

**Lecture 45 is the one you skipped and the one you need most.** *Object Methods* is where `this`
inside a method is taught. Every Angular service method you write is `this.http.get(...)`. Go back
for it before anything else.

### JS S8 — the `this` and scope block · 1 h 55

I cut this section before. That was wrong — the lecture titles show why.

| # | Lecture | |
|--:|---|--:|
| 95 | Execution Contexts and The Call Stack | 18 m |
| 96 | Scope and The Scope Chain | 26 m |
| 98 | Variable Environment: Hoisting and The TDZ | 11 m |
| **100–101** | **The `this` Keyword** + in Practice | **20 m** |
| **102** | **Regular Functions vs. Arrow Functions** | **18 m** |
| 104 | Object References: Shallow vs. Deep Copies | 21 m |

Lectures 100–102 are the ones that break people in Angular. Skip 93, 94, 97, 99, 103, 105.

### JS S9 — modern syntax · 2 h 35

You cannot read Angular code without these.

| # | Lecture | |
|--:|---|--:|
| 108 · 110 | Destructuring Arrays · Objects | 40 m |
| 111 · 112 | Spread · Rest | 40 m |
| 113 · 114 · 115 | Short Circuiting · `??` · Logical Assignment | 32 m |
| 117 · 118 | for-of · Enhanced Object Literals | 14 m |
| **119** | **Optional Chaining (`?.`)** | **16 m** |
| 120 | Looping Objects: keys, values, entries | 10 m |

**Skip 122–126 (Sets and Maps, 56 m)** and **128–132 (Strings, 1 h 33)** for now. Come back if a
lecture needs them.

### JS S10 — functions · 1 h 15

| # | Lecture | |
|--:|---|--:|
| 135 · 136 | Default Parameters · Value vs. Reference | 23 m |
| 137 · 138 · 139 | First-Class and HOF · Callbacks · Returning Functions | 27 m |
| **144–145** | **Closures** + More Closure Examples | **38 m** |

**Skip 140, 141, 143 — `call`, `apply`, `bind`, IIFE (47 m).** Arrow functions made them rare in Angular.

### JS S11 — arrays · 3 h

The section is 7 h. **Half of it is the Bankist DOM app** — login screens and transfer forms built
by hand. Angular replaces every line of that.

| # | Lecture | |
|--:|---|--:|
| 149 · 150 · 151 | Simple Array Methods · `at` · `forEach` | 37 m |
| 156 | Data Transformations: map, filter, reduce | 5 m |
| **157 · 159 · 160** | **map · filter · reduce** | **43 m** |
| **162** | **The Magic of Chaining Methods** | **20 m** |
| 164 · 167 · 168 | find · findIndex · findLast | 28 m |
| 169 · 170 | some and every · flat and flatMap | 25 m |
| 172 · 175 | Sorting Arrays · Non-Destructive Alternatives | 28 m |
| 176 | Summary: Which Array Method to Use? | 11 m |

**Skip 152, 153, 158, 165, 166 — the Bankist build (1 h 26).** Skip the challenges on the first pass.

### TS — types · 4 h 15

| Section | Lectures | | |
|---|---|---|--:|
| **TS S1** | 1–9 | Getting started | 24 m |
| **TS S2** | 13, 15–23, 25–39 | Types, unions, literals, **35 optional chaining**, **39 nullish coalescing** | 1 h 30 |
| **TS S3** | 40–49 | `tsconfig`, strict mode | 28 m |
| **TS S5** | 58–66 | Arrow functions, spread, destructuring, modules | 34 m |
| **TS S6** | 69–87 | **Classes and interfaces — every Angular service is a class** | 55 m |
| **TS S7** | 89–93, 97, 99 | Type guards, discriminated unions, `as const`, `satisfies` | 30 m |
| **TS S8** | 100–109 | **Generics — `Pagination<T>` is this** | 28 m |

**TS S2: skip 11, 12, 14, 24** (Node setup and asides). **TS S7: skip 94–96, 98, and lecture 101** — a
28-minute *Advanced Types* recap you do not need yet.

Skip **TS S22–S25**, labelled `[LEGACY]`.

**Skip JS S6** — the course itself labels it `[OPTIONAL] HTML & CSS Crash Course`.

---

## Section by section

Every row names **exact lecture numbers**. The sections are padded with project work and lectures
labelled *Repetition*; you are not watching those.

### EC S7 — Angular Setup · 7 lectures

You type `ng new`, `angular.json`, HTTPS certs, Tailwind and Material installs, `styles.scss`.

| Concept | Watch | Lectures | Time |
|---|---|---|--:|
| ES modules, npm, the command line | **JS S17** | 283–285, 288, 289 | 1 h 24 |
| Sass — variables, nesting, mixins | **CSS S4** | **23–25 only** | 47 m |
| Tailwind utilities | **TW S2** | 8–16 | 1 h 16 |
| `@apply`, `@layer` — used in `tailwind.css` | **TW S4** | **27 only** | 10 m |
| The CLI, what boots the app | **NG S1** | 6–9 | 15 m |

**CSS S4: skip 26–29** (command line, NPM install, build scripts, live reload — 44 m). The Angular
CLI does all of it.

⚠ **The Tailwind course is v3; this project is v4.** No `tailwind.config.js` exists — `src/tailwind.css`
is `@import "tailwindcss"` and `.postcssrc.json` loads `@tailwindcss/postcss`. Theming is
`@theme { --color-…: }` in CSS. **Skip TW S3 lecture 24 (*Config & Customization*)** and **TW S4
lectures 26 and 28** — all three teach the v3 config file. Lecture 27 survives because `@apply` and
`@layer` are unchanged and skinet uses both.

### EC S8 — Angular Basics · 11 lectures

You type `@Component`, standalone `imports:`, `inject(HttpClient)`, interfaces, `.subscribe()`, **zoneless**.

| Concept | Watch | Lectures | Time |
|---|---|---|--:|
| Promises, `fetch`, error handling | **JS S16** | 258, 263–267, 269, 274–278 | 2 h 40 |
| Components, bindings, signals, inputs, DI | **NG S2** | 11–13, 15–37, 39–43, 45–64 | 3 h 30 |
| Observables, operators, **Signals vs Observables** | **NG S11** | **208–217** | 52 m |
| HTTP client, errors, services | **NG S12** | 222, 224–232, 236 | 1 h |
| **Zoneless** | **NG S10** | **195, 197–201, 205–207** | 45 m |

**NG S2 is the most valuable block in this document.** EC S8 shows the syntax; NG S2 says what
it means. Watch it *first*. Skip only lecture 14 (JS refresher), 38 and 62 (exercises), 44 (legacy
`ngFor`/`ngIf` — this project uses `@for` / `@if`).

**NG S11 is 52 minutes total. Watch all of it.** Lecture 213, *Signals vs Observables*, answers the
question your whole state layer rests on.

**NG S10 lectures 206–207 are literally called *Zoneless & Angular 21+* and *Going Zoneless!*** —
14 minutes that cover exactly what EC S8 name-drops and never explains.

**JS S16: skip 260 (XMLHttpRequest — obsolete), 262 (callback hell), 271–272, and the challenges.**

### EC S9 — Building the shop UI · 13 lectures

You type services, `Pagination<T>`, `HttpParams` chaining, filter dialogs, sort, search, paging.

| Concept | Watch | Lectures | Time |
|---|---|---|--:|
| Generics — `Pagination<T>` | **TS S8** ✔ *floor* | — | — |
| `map` · `filter` · `reduce` | **JS S11** ✔ *floor* | — | — |
| Injectors, providers, **custom DI tokens** | **NG S9** | 179–186, **188–190** | 1 h |
| Content projection, lifecycle, `viewChild` | **NG S6** | 98–100, 103, 107–112, 123–127, 129, 132–134, 138–139, 142–146 | 2 h 45 |
| Writing a directive | **NG S7** | 151, 153–158, 160–162 | 55 m |
| Writing a pipe | **NG S8** | 164–171, 173–174 | 40 m |

**NG S6 is 54 lectures but seven of them are titled *Repetition*** — 101, 102, 119, 128, 140, 141, 147.
Skip those and the host-element block (113–118) unless you write a custom directive. Saves ~1 h 15.

**NG S9 lectures 188–190 are the ones people miss** — custom DI tokens and injecting non-class values.
That is how config reaches a service.

### EC S10 — Angular Routing · 6 lectures

| Concept | Watch | Time |
|---|---|--:|
| Routes, params, guards | **NG S14** *(35 lec)* | 2 h |

### EC S11 — Errors & loading · 12 lectures

You type functional interceptors, `catchError`, `tap`, `finalize`, snackbars, error pages.

| Concept | Watch | Lectures | Time |
|---|---|---|--:|
| **Interceptors** | **NG S12** | **238, 240** | 10 m |
| App-wide error management | **NG S12** | 228, 236 | 18 m |
| Operators, `pipe()` | **NG S11** ✔ *(S8 above)* | — | — |
| Closures — an interceptor **is** one | **JS S10** ✔ *floor* | — | — |

Ten new minutes. The floor is paying for itself.

### EC S13 — Cart & Signals · 17 lectures

Nominally a shopping cart. **What you take is the state pattern.**

| Concept | Watch | Lectures | Time |
|---|---|---|--:|
| `signal`, `computed`, `effect` | **NG S40** | **674–683** | 28 m |
| Signal effects and cleanup | **NG S6** | 138, 139 | 6 m |
| OnPush, signals across components | **NG S10** ✔ *(S8 above)* | — | — |
| `reduce` — the cart total | **JS S11** ✔ *floor* | — | — |

NG S40 lecture 679 still teaches `mutate()`, which Angular removed. Use `update()`.

### EC S18 · 207–208 — SignalR client · 2 lectures

**Two lectures for a Major, 2-point module.** The largest gap in this plan.

| Concept | Watch | |
|---|---|---|
| Streams and subscriptions | **NG S11** ✔ | — |
| Connection lifecycle, reconnect, presence | ⚑ **Nothing. See below.** | — |

### EC S22 · 247 — Lazy loading · 1 lecture

| Concept | Watch | Lectures | Time |
|---|---|---|--:|
| Route-based lazy loading, deferrable views | **NG S15** | 302–307, 309, 311 | 27 m |

### Layout, whenever you hit it

| Concept | Watch | Lectures | Time |
|---|---|---|--:|
| Cascade, specificity, inheritance, box model, px→rem | **CSS S3** | 12–19 | 1 h 14 |
| Grid | **CSS S8** | 90, 92–95, 98–104 | 1 h 45 |
| **Breakpoints the way you will actually write them** | **TW S3** | **18** | 9 m |
| Flexbox and grid utilities | **TW S3** | 20, 21 | 17 m |
| Interactivity, transitions, dark mode | **TW S3** | 17, 22, 23, 25 | 38 m |
| Mobile-first thinking, responsive images | **CSS S6** | **55, 60–63 only** | 1 h 05 |

⚠ **CSS S6 is mostly a trap.** Lectures 56–59 are *"Let's Use Sass Mixins to Write Media Queries"* and
three lectures of writing them into the Natours sections — **1 h 28 of a project you never built**.
Take lecture 55 for mobile-first thinking and 60–63 for responsive images. Skip the rest.

**CSS S3: skip 20–21 (BEM).** BEM is a naming convention for hand-written CSS. You use Tailwind
utilities and Material.

**Skip CSS S5, S7, S9 entirely** — Natours, Trillo and Nexter are hand-built projects. Your
components are Angular Material restyled through `mat.*-overrides()`.

**Skip TW S5–S11** — six static websites.

---

## ⚑ The four things nothing teaches

I searched all five course pages. Every hit for *accessibility*, *aria*, *rtl* and *i18n* was
Udemy's own page chrome — the site's navigation, not a lecture. **Zero lectures in 190 hours.**

| ⚑ Your item | What to read | Already installed |
|---|---|---|
| Reconnection and disconnect handling | `@microsoft/signalr` — `HubConnectionState`, `onreconnecting`, `onreconnected`, retry policy | `@microsoft/signalr` 8.0.7 |
| Online presence indicator | B's hub. `NotificationHub.cs` already tracks `UserConnections` by email | — |
| Notification bell and centre | `LiveAnnouncer`, `FocusTrap`, `FocusMonitor` | `@angular/cdk/a11y` |
| RTL mirroring and direction switching | `dir="rtl"`, logical properties, Tailwind `rtl:` | `@angular/cdk/bidi` |

Every one has a tool already in the project. None has a lecture. **RTL is a full module point and
the CDK ships the primitive** — that is the whole hint.

**Write logical properties from your first stylesheet.** `margin-inline-start`, never
`margin-left`. Retrofitting RTL in month three is the expensive way.

---

## How to use skinet

`../../../skinet` is the **finished** course app. `MySkinet` is your follow-along.
`ft_transcendence` is the real project, where the complete code gets written again.

**Do not read skinet before you write.** Use it as the answer key:

1. Watch the E-comm lecture.
2. Fill the concept gap from the table above.
3. Write it yourself in `ft_transcendence`.
4. *Then* open the skinet file and diff your thinking against it.

The files worth diffing against: `core/interceptors/` (all three), `core/services/shop.service.ts`,
`cart.service.ts`, `signalr.service.ts` *(34 lines — read how little it does)*, `core/guards/`,
`features/shop/`, `shared/components/`.

**Flag for the team:** *Advanced search (Minor 1)* is already fully implemented in skinet's
`shop.service.ts` — brands, types, sort, search, pageSize, pageIndex. Ask whether rewriting course
code earns the point before you plan around 4 points.

---

## Coordination

- **Notifications** shared with **A**, counted once. Agree the event shape first.
- **B owns `NotificationHub.cs`** and it sends exactly one event today. You need his contract.
- **B owns presence** on the server — the dictionary already exists. You render it.
- **D** builds forms, guards and Transloco on your structure. Settle folder layout at **EC S7**.
- **D owns the 3-language module.** His Arabic meets your RTL. Talk early.

## Done when

- [ ] Floor — JS S3, S9, S10, S11 + TS S1–S8
- [ ] **EC S7** — Angular project running, Tailwind v4 `@theme` written
- [ ] **EC S8** — you can explain `inject()`, an Observable, and why zoneless matters
- [ ] **EC S9** — shop UI written by you, then diffed against skinet
- [ ] **EC S10** — routes and guards
- [ ] **EC S11** — you can explain all three interceptors line by line
- [ ] **EC S13** — signals state, and you can say why it is not an Observable
- [ ] **EC S18** — SignalR client, plus reconnect, presence, live stock ⚑
- [ ] **EC S22** — lazy routes
- [ ] RTL switching, Intl formatting ⚑
- [ ] Console clean — no errors, no warnings
