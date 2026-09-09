# D — Product Owner · frontend features

Rules, books, docs and the shared floor: **[before-the-course.md](before-the-course.md)** — read once, not repeated here.

**Modules — 5 pts:** User interaction — chat, profiles, friends (2) · OAuth 2.0 (1) · 3 languages EN/FR/AR (1) · Coupons (1)

**18 of your 25 items have no lecture.** Most of your time is building, not watching.

Tick a line when you have watched it **and** can explain it without notes.

---

## 1 · Floor — 33 h · start at JavaScript lecture 1

- [ ] **JS S1** #1–4 · 20 m
- [ ] **JS S2** #5–31 · 4 h 33
- [ ] **JS S3** #32–52 · 4 h 24
- [ ] **JS S7** #75, 76, 77, 84, 85 · 59 m — DOM, events, Esc key
- [ ] **JS S8** #93–105 · 3 h — engine, scope, `this`, references, GC
- [ ] **JS S9** #108, 110–115, 117–120 · 2 h 35 — destructuring, spread, `?.`
- [ ] **JS S10** #135–139, 141, 144–145 · 1 h 37 — closures, `bind`
- [ ] **JS S11** #149–151, 156, 157, 159, 160, 162, 164, 167–170, 172, 175, 176 · 3 h — `map` `filter` `reduce`
- [ ] **JS S13** #197, 200, 201, 202, 207 · 1 h 07 — events, **smooth scrolling** (chat thread)
- [ ] **TS S1–S3, S5–S8** #1–9, 13, 15–23, 25–39, 40–49, 58–66, 69–87, 89–93, 97, 99, 100–109 · 4 h 15
- [ ] **TS S11 + S12** #133–161 · 1 h 46 — **decorators: `@Component` is one**
- [ ] **TS S10** #118–132 · 1 h 18 — `keyof`, mapped types, `Partial<T>`
- [ ] **BC S3** #16–27 · 1 h 59 — HTTP status codes
- [ ] **BC S28** #375–389 · 2 h 34 — Angular and CORS

## 2 · Week 1 — set these before writing components

- [ ] Transloco wired; **every string** through the translate pipe from your first component
- [ ] Logical Tailwind only — `ps-` `pe-` `ms-` `me-` `text-start`. Never `pl-` `pr-` `text-left`
- [ ] Privacy Policy + Terms of Service pages shipped

Followed now: i18n and RTL cost ~2 days each. Retrofitted in week 7: ~1 week each.

## 3 · EC S7 — Angular Setup

- [ ] **JS S17** #283–285, 288, 289 · 1 h 24 — modules, npm
- [ ] **CSS S4** #23–25 · 47 m — Sass
- [ ] **TW S2** #8–16 · 1 h 16 — utilities
- [ ] **TW S3** #18 · 9 m — breakpoints, `rtl:` variants
- [ ] **TW S4** #27 · 10 m — `@apply`, `@layer`

⚠ Project is **Tailwind v4** — no `tailwind.config.js`. Skip TW S3 #24, TW S4 #26, #28.

## 4 · EC S8 — Angular Basics

- [ ] **NG S2** #11–13, 15–37, 39–43, 45–64 · 3 h 30 — **watch before EC S8**
- [ ] **JS S16** #258, 263–267, 269, 274–278 · 2 h 40 — promises, `fetch`, errors
- [ ] **NG S11** #208–217 · 52 m — Observables
- [ ] **NG S12** #222, 224–232, 236 · 1 h — HTTP client
- [ ] **NG S10** #195, 197–201, 206–207 · 45 m — change detection, zoneless

## 5 · EC S9 — Shop UI

- [ ] **NG S9** #179–186, 188–190 · 1 h — DI tokens
- [ ] **NG S6** #98–100, 103, 107–118, 123–127, 129, 132–134, 138–139, 142–146 · 3 h — **content projection = your chat thread**
- [ ] **NG S8** #164–171, 173–174 · 40 m — pipes

## 6 · EC S10 — Routing

- [ ] **NG S14** #267–284 · 1 h 15 — routes, params, nested
- [ ] **NG S14** #286–289 · 15 m — **query params = your language switcher**
- [ ] **NG S14** #296, 298, 299 · 18 m — guards
- [ ] **NG S14** #290, 291, 293, 295 · 22 m — route data, resolvers, titles

Skip #292, #297 — class-based. This project uses functional guards.

## 7 · EC S11 — Errors & loading

- [ ] **NG S12** #238, 240 · 10 m — interceptors
- [ ] **NG S12** #228, 236 · 18 m — app-wide errors

## 8 · EC S15 — Identity UI · your section

- [ ] **NG S13** #242 · 3 m — template-driven vs reactive
- [ ] **NG S13** #251–253 · 12 m — reactive setup, submission
- [ ] **NG S13** #254, 255, 256 · 16 m — **validators, custom, async**
- [ ] **NG S13** #249, 250, 257 · 27 m — the form object, programmatic
- [ ] **NG S13** #246, 247, 248 · 19 m — validation feedback and styles
- [ ] **NG S13** #260, 261, 262 · 19 m — **nested groups, form arrays**
- [ ] **NG S13** #264 · 8 m — form-group validators
- [ ] **NG S36** #612, 624–628, 631 · 1 h — auth state, token, guard

#260–262 carry your **seller listing form** and **coupon rules form**. Skip #243–245 template-driven, #258, #259, #263 exercises.

⚠ NG S36 is the old Recipes project and stores tokens in `localStorage`. skinet uses **cookies, `withCredentials: true`**. Take the concepts; confirm B's scheme.

## 9 · EC S21 — Directives, admin, guards

- [ ] **NG S7** #151, 153–158, 160–162 · 55 m — custom directives; #155–158 is your role-based display directive

## 10 · EC S20 — Coupon challenge

No new lectures. EC S15 forms + EC S21 guards, applied.

## 11 · Layout and i18n

- [ ] **CSS S3** #12–19 · 1 h 14 — cascade, specificity, box model
- [ ] **CSS S8** #90, 92–95, 98–104 · 1 h 45 — grid
- [ ] **TW S3** #17, 20–23, 25 · 55 m — flexbox, grid, transitions, dark mode
- [ ] **b4 ch6** p269–282 — cultures, changing culture, localizing a UI
- [ ] **b2 ch4** — localizing web UIs, server side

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
