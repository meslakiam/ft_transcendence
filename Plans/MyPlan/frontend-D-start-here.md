# D — Product Owner · frontend features

Rules, books, docs and the shared floor: **[before-the-course.md](before-the-course.md)** — read once, not repeated here.

**Modules — 5 pts:** User interaction — chat, profiles, friends (2) · OAuth 2.0 (1) · 3 languages EN/FR/AR (1) · Coupons (1)

**18 of your 25 items have no lecture.** Most of your time is building, not watching.

Tick a line when you have watched it **and** can explain it without notes.

---

## 1 · Floor — weeks 01–02 · 33 h · start at JavaScript lecture 1

- [ ] **JS S1** #1–4 · 20 m · **week 01**
- [ ] **JS S2** #5–31 · 4 h 33 · **week 01**
- [ ] **JS S3** #32–52 · 4 h 24 · **week 01**
- [ ] **JS S7** #75, 76, 77, 84, 85 · 59 m · **week 01** — DOM, events, Esc key
- [ ] **JS S8** #93–105 · 3 h · **week 02** — engine, scope, `this`, references, GC
- [ ] **JS S9** #108, 110–115, 117–120 · 2 h 35 · **week 02** — destructuring, spread, `?.`
- [ ] **JS S10** #135–139, 141, 144–145 · 1 h 37 · **week 02** — closures, `bind`
- [ ] **JS S11** #149–151, 156, 157, 159, 160, 162, 164, 167–170, 172, 175, 176 · 3 h · **week 02** — `map` `filter` `reduce`
- [ ] **JS S13** #197, 200, 201, 202, 207 · 1 h 07 · **week 02** — events, **smooth scrolling** (chat thread)
- [ ] **TS S1–S3, S5–S8** #1–9, 13, 15–23, 25–39, 40–49, 58–66, 69–87, 89–93, 97, 99, 100–109 · 4 h 15 · **week 02**
- [ ] **TS S11 + S12** #133–161 · 1 h 46 · **week 02** — **decorators: `@Component` is one**
- [ ] **TS S10** #118–132 · 1 h 18 · **week 02** — `keyof`, mapped types, `Partial<T>`
- [ ] **BC S3** #16–27 · 1 h 59 · **week 01** — HTTP status codes
- [ ] **BC S28** #375–389 · 2 h 34 · **week 02** — Angular and CORS

## 2 · Week 1 — set these before writing components · week 01 · no lectures, ~4 days of work

- [ ] Transloco wired; **every string** through the translate pipe from your first component · **week 01**
- [ ] Logical Tailwind only · **week 01** — `ps-` `pe-` `ms-` `me-` `text-start`. Never `pl-` `pr-` `text-left`
- [ ] Privacy Policy + Terms of Service pages shipped · **week 01**

Followed now: i18n and RTL cost ~2 days each. Retrofitted in week 7: ~1 week each.

## 3 · EC S7 — Angular Setup · week 02 · 3 h 46

**Week 02, the same week the floor finishes.** EC S7 is npm, Sass and Tailwind — it needs nothing from stage 1 that week 01 has not already given you. TypeScript lands the same week because **stage 4** needs it, and stage 4 is week 03.

- [ ] **JS S17** #283–285, 288, 289 · 1 h 24 · **week 02** — modules, npm
- [ ] **CSS S4** #23–25 · 47 m · **week 02** — Sass
- [ ] **TW S2** #8–16 · 1 h 16 · **week 02** — utilities
- [ ] **TW S3** #18 · 9 m · **week 02** — breakpoints, `rtl:` variants
- [ ] **TW S4** #27 · 10 m · **week 02** — `@apply`, `@layer`

⚠ Project is **Tailwind v4** — no `tailwind.config.js`. Skip TW S3 #24, TW S4 #26, #28.

## 4 · EC S8 — Angular Basics · week 03 · 8 h 47

- [ ] **NG S2** #11–13, 15–37, 39–43, 45–64 · 3 h 30 · **week 03** — **watch before EC S8**
- [ ] **JS S16** #258, 263–267, 269, 274–278 · 2 h 40 · **week 03** — promises, `fetch`, errors
- [ ] **NG S11** #208–217 · 52 m · **week 03** — Observables
- [ ] **NG S12** #222, 224–232, 236 · 1 h · **week 03** — HTTP client
- [ ] **NG S10** #195, 197–201, 206–207 · 45 m · **week 03** — change detection, zoneless

## 5 · EC S9 — Shop UI · week 04 · 4 h 40

- [ ] **NG S9** #179–186, 188–190 · 1 h · **week 04** — DI tokens
- [ ] **NG S6** #98–100, 103, 107–118, 123–127, 129, 132–134, 138–139, 142–146 · 3 h · **week 04** — **content projection = your chat thread**
- [ ] **NG S8** #164–171, 173–174 · 40 m · **week 04** — pipes

## 6 · EC S10 — Routing · week 04 · 2 h 10

- [ ] **NG S14** #267–284 · 1 h 15 · **week 04** — routes, params, nested
- [ ] **NG S14** #286–289 · 15 m · **week 04** — **query params = your language switcher**
- [ ] **NG S14** #296, 298, 299 · 18 m · **week 04** — guards
- [ ] **NG S14** #290, 291, 293, 295 · 22 m · **week 04** — route data, resolvers, titles

Skip #292, #297 — class-based. This project uses functional guards.

## 7 · EC S11 — Errors & loading · week 04 · 28 m

- [ ] **NG S12** #238, 240 · 10 m · **week 04** — interceptors
- [ ] **NG S12** #228, 236 · 18 m · **week 04** — app-wide errors

## 8 · EC S15 — Identity UI · your section · week 05 · 2 h 44

- [ ] **NG S13** #242 · 3 m · **week 05** — template-driven vs reactive
- [ ] **NG S13** #251–253 · 12 m · **week 05** — reactive setup, submission
- [ ] **NG S13** #254, 255, 256 · 16 m · **week 05** — **validators, custom, async**
- [ ] **NG S13** #249, 250, 257 · 27 m · **week 05** — the form object, programmatic
- [ ] **NG S13** #246, 247, 248 · 19 m · **week 05** — validation feedback and styles
- [ ] **NG S13** #260, 261, 262 · 19 m · **week 05** — **nested groups, form arrays**
- [ ] **NG S13** #264 · 8 m · **week 05** — form-group validators
- [ ] **NG S36** #612, 624–628, 631 · 1 h · **week 05** — auth state, token, guard

#260–262 carry your **seller listing form** and **coupon rules form**. Skip #243–245 template-driven, #258, #259, #263 exercises.

⚠ NG S36 is the old Recipes project and stores tokens in `localStorage`. skinet uses **cookies, `withCredentials: true`**. Take the concepts; confirm B's scheme.

## 9 · EC S21 — Directives, admin, guards · week 05 · 55 m

- [ ] **NG S7** #151, 153–158, 160–162 · 55 m · **week 05** — custom directives; #155–158 is your role-based display directive

## 10 · EC S20 — Coupon challenge · week 07 · no lectures

No new lectures. EC S15 forms + EC S21 guards, applied.

## 11 · Layout and i18n · week 05 · 8 h 44

- [ ] **CSS S3** #12–19 · 1 h 14 · **week 05** — cascade, specificity, box model
- [ ] **CSS S8** #90, 92–95, 98–104 · 1 h 45 · **week 05** — grid
- [ ] **TW S3** #17, 20–23, 25 · 55 m · **week 05** — flexbox, grid, transitions, dark mode
- [ ] **b4 ch6** p269–282 · 1 h 10 · **week 05** — cultures, changing culture, localizing a UI
- [ ] **b2 ch4** · 3 h 40 · **week 05** — localizing web UIs, server side

Skip CSS S5, S6, S7, S9 — hand-built Sass projects. Components are Angular Material.

---

## Build — your 18 ⚑

| ⚑ | Source |
|---|---|
| Profile page · edit-profile form | NG S13 reactive forms |
| Avatar upload UI | E's endpoint · `FormData`, `reportProgress` |
| Friends list UI | B's endpoints |
| **Chat UI** — list, thread, send box | C's SignalR stream · [cdk/scrolling](https://material.angular.dev/cdk/scrolling/overview) virtual scroll |
| **OAuth buttons + callback** | **b2 p473–475** identity providers · **b2 p230** Auth0 · [oauth.net/2](https://oauth.net/2/) |
| **Transloco EN / FR / AR** | [jsverse.github.io/transloco](https://jsverse.github.io/transloco/) |
| Language switcher | NG S14 #286–289 query params |
| Admin users table | Copy `features/admin/` |
| Seller listing form | NG S13 #260–262 nested groups |
| **Coupon rules, ledger, CRUD, cart apply** | **No doc anywhere.** Design on paper, put it in `docs/` |
| Notification-adjacent dialogs | [best-practices/a11y](https://angular.dev/best-practices/a11y) · [cdk/a11y](https://material.angular.dev/cdk/a11y/overview) |
| Privacy Policy · Terms of Service | Static routes — ship at stage 6 |

⚠ **Coupons.** `CourseAssets/challenges/` has a brief **and** a solution PDF. The solution is not the module. Required: percentage/fixed, validity window, total + per-user caps, minimum order, scope, **redemption ledger**, **server recomputes the total**, atomic redemption under a race, re-validation at webhook. Demo it as an attack — DevTools, tamper the total, server rejects.

## Already in skinet — write it yourself, then diff

`features/account/login`, `register` · `shared/components/text-input`, `confirmation-dialog` ·
`core/guards/` (all four) · `features/admin/` · `shared/directives/is-admin.ts` · `features/checkout/` (CDK stepper)

## Coordination

- **B** — every endpoint you call: auth, profile, friends, roles, admin CRUD. Token scheme before EC S15
- **C** — his SignalR stream feeds your chat; his RTL meets your Arabic. Settle folder layout at EC S7
- **E** — upload endpoint for your avatar UI
- Chat (you), real-time (C), notifications (A + C) all run on SignalR — rehearse three separate demos

---

## Time — 96 h 28

| | Video | Books · docs | Total |
|---|--:|--:|--:|
| Shared floor — backend only; stage 1 already covers the frontend floor | 22 h 36 | 10 h 10 | 32 h 46 |
| 1 · Floor | 33 h 27 | — | 33 h 27 |
| 2 · Week 1 rules | — | — | *no lectures · ~4 days of work* |
| 3 · EC S7 | 3 h 46 | — | 3 h 46 |
| 4 · EC S8 | 8 h 47 | — | 8 h 47 |
| 5 · EC S9 | 4 h 40 | — | 4 h 40 |
| 6 · EC S10 | 2 h 10 | — | 2 h 10 |
| 7 · EC S11 | 28 m | — | 28 m |
| 8 · EC S15 — Identity UI | 2 h 44 | — | 2 h 44 |
| 9 · EC S21 | 55 m | — | 55 m |
| 10 · EC S20 — coupons | — | — | *no lectures* |
| 11 · Layout and i18n | 3 h 54 | 4 h 50 | 8 h 44 |
| *BC S3 — counted in the shared floor and again in stage 1* | *− 1 h 59* | | *− 1 h 59* |
| **Total** | **81 h 28** | **15 h** | **96 h 28** |

**~4 ¾ weeks at 20 h a week · ~3 ¼ at 30.** Add **b1 ch1–ch5 · ~24 h** if C# is new.

**A third of that total is stage 1, and 18 of your 25 items have no lecture at all.** Coupons and the week-1 rules carry no hours here — that is the project, on top.

### By week — shared floor included

Your stage 1 replaces the shared frontend floor, so the shared **backend** rows trail behind it across weeks 01–06 instead of landing in weeks 01–02.

| Week | Study | The block |
|---|--:|---|
| **01** | 13 h 03 | Stage 1 from JS #1 · **stage 2 — the two rules, set them now** · BC S2, BC S3 |
| **02** | 24 h 58 | **The floor closes** — JS S8–S13, all of TypeScript, CORS · stage 3 EC S7 |
| **03** | 13 h 47 | Stage 4 EC S8 — on a finished floor · BC S6, BC S26 |
| **04** | 14 h 08 | Stages 5–7 — shop UI, routing, errors · BC S31, b3 ch10 |
| **05** | 18 h 46 | Stage 8 reactive forms · stage 9 directives · stage 11 i18n · BC S18 |
| **06** | 11 h 46 | BC S4, BC S5 · b3 ch3, b3 ch11 — the last of the shared floor |
| **07** | — | **Stage 10 coupons. No lectures — design it on paper** · Privacy Policy and ToS |
| **08** | — | Nothing. README and rehearsal |

**Week 02 is your peak at 25 h — that is the floor closing, and it is the price of starting at JS lecture 1.** Stage 1 alone is a third of your total. You start at JS lecture 1 while C starts at JS S3 — that gap is real, and it is why your two week-1 rules cannot slip: retrofitted in week 7 they cost a week each.
