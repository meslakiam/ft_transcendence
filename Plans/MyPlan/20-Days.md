# 20 days — role C (frontend core)

Day 1 = Oct 15, Day 20 = Nov 3.

Two parts:
- **Part 1 (Days 1–13): what the course covers.** Your e-commerce lectures, built into the project.
- **Part 2 (Days 14–20): the missing parts ⚑.** No lecture covers them. You build them with what Part 1 taught you. This includes the frontend of E's three modules: file upload, 2FA, status page.

**Exception:** foundations that touch every component (Tailwind, theme, dark mode, mobile-first, RTL classes, translation keys) start on Day 1, even when the course or Part 2 covers them later. See [Do from Day 1 vs. can wait](#do-from-day-1-vs-can-wait).

Every day has a **must** part: e-commerce lectures + one project task.
When the day's **Done when** is true, the rest of the day goes to the [Extra queue](#extra-queue) at the bottom.

## Rules

1. **Must first, extras after.** If a day isn't done, the next day starts by finishing it. The extras wait, not the project.
2. **Morning, 10 minutes:** explain yesterday's code out loud, without looking. Re-watch only what you can't explain.
3. **Code along in a scratch folder, then build it in the project** with the marketplace names, without the video open.
4. **Stuck on a concept?** Look up the use level only (the "If stuck" link of the day, max 1 hour). Write deep questions in a "later" list.
5. **Commit and push every day** with a real message. The evaluation checks commits from every member.
6. **Foundations come from Day 1**, even when the course or Part 2 covers them later. See the next section.

## Do from Day 1 vs. can wait

The test: **does it touch every component?**
- **Yes →** start it on Day 1. Every page you build without it is a page you redo later.
- **No, it's added in one place** (a service, an interceptor, a route) **→** it can wait for its day.

**From Day 1, in every component you write:**

| What | How | If you wait |
|---|---|---|
| Tailwind styling | Utility classes in the template, no custom CSS unless Tailwind can't do it | Restyle every page |
| Theme colors | Only theme names (`bg-surface`, `text-primary`…) from Day 2, never `bg-white` / `#hex` | Hunt every color, and dark mode breaks |
| Dark mode | D's header already toggles `dark`. Theme colors handle it, or add `dark:` | Redo every page's colors |
| Mobile-first | Base classes for mobile, `md:` / `lg:` for bigger screens | Redo every layout |
| RTL | `ps-` `pe-` `ms-` `me-` `start-` `end-` `text-start` `text-end`. Never `pl-` `pr-` `ml-` `mr-` `left-` `right-` `text-left` `text-right` | About a week of fixes |
| Text | Transloco keys only, no text written in templates | About a week of fixes |
| State | Data the page shows lives in a `signal` (zoneless) | Bugs everywhere, then rewrite |
| Console | Fix every error/warning the same day | One huge pile on Day 19 |
| Shared components | Extract on the **second** use, not before and not at the end | Refactor every page |

**Every day's "Done when" also means:** the new page works at 375px width, in dark mode, and in Arabic (D's header switches `dir`), and the console is clean. That's a 2-minute check.

**Can wait for its day** (added in one place): interceptors, loading bar, lazy loading, SignalR, presence, live updates, notifications, Material `[dir]` + flipping icons, file upload, 2FA screens, status page.

## The project today

- D already built the Angular client on `role-d/frontend`: Angular 22 (zoneless), Material, Tailwind 3, Transloco (en/ar/fr), header, footer, login/register, a shop grid.
- **You don't create a new app. You build on D's client.**
- No product API yet → you start with mock data and switch when A's endpoint exists.
- Angular 22 is zoneless: **any data the page shows lives in a signal.**
- You also build the **frontend of E's three modules**: upload component, 2FA screens, status page. E builds the backend and keeps the modules.

## Who you wait on

| Day | From | What |
|---|---|---|
| 1 | D | Who owns the shop page; D opens a PR of the client into `main` |
| 1 | A + B | Product and `Pagination<T>` JSON shape (API contract) |
| 10 | A | `GET /api/products` with filter / sort / page / search |
| 11 | B | Hub URL + event names (presence, price/stock, notifications) |
| 11 | A | Notification event shape (from the EF interceptor) |
| 11 | E | Health JSON, upload endpoints (allowed types, max size), 2FA endpoints |
| 12 | B + D | Login endpoint + D's login form → the user store |

If something isn't ready: keep a fake that gives the same signals, and swap it later. Your stores don't care where the data comes from.

---

## Part 1 — what the course covers (Days 1–13)

### Day 1 — Oct 15 — Join D's client
- [x] Course: S1 (lectures 1–4) + S7 Angular Setup (56–62). D already did this setup: watch it to understand D's files, don't redo it.
- [x] Run `role-d/frontend` locally (`npm install`, `npm start`). Read every file D wrote.
- [x] Talk to D: you take `core/` (services, interceptors, stores) + `features/shop`. Ask D to PR the client into `main`, then branch from it.
- [ ] Ask A + B for the Product and Pagination JSON shape.
- **Done when:** the app runs on your machine, you can explain `app.config.ts` line by line, and you've written your ownership list in a GitHub issue.
- **If stuck:** https://angular.dev/tools/cli

### Day 2 — Oct 16 — Structure + one API URL
- [x] Course: S8 lectures 63–68.
- [x] Folders: `core/services`, `core/interceptors`, `core/stores`, `shared/components`, `shared/models`, `features/*`.
- [x] Replace the hardcoded `https://localhost:5001/api/` in `ShopService` with `/api/` from one place (environment file). nginx already proxies `/api/`.
- [ ] **Theme (foundation, can't wait):** palette + font in `tailwind.config.js`, colors as CSS variables with a light and a `.dark` value, so `bg-surface` works in both modes. Check D's `material-theme.scss` and dark toggle first, and agree with D: D's pages use the same names.
- **Done when:** changing the API URL means editing one line, and changing one theme variable changes every page in both modes.
- **If stuck:** https://angular.dev/tools/cli/environments · https://v3.tailwindcss.com/docs/customizing-colors#using-css-variables

### Day 3 — Oct 17 — Products from mock data, in signals
- [ ] Course: S8 lectures 69–73 (zoneless is here, see the 3 rules at the top).
- [ ] Copy the course's products seed JSON into `public/mock/`. `ShopService` returns `Pagination<Product>` from it.
- [ ] Shop page stores products in a `signal`. Never a plain property set inside `subscribe()`.
- **Done when:** the shop grid shows mock products, and you can say why a plain property wouldn't update the page.
- **If stuck:** https://angular.dev/guide/zoneless · https://angular.dev/guide/signals · https://angular.dev/guide/http/making-requests

### Day 4 — Oct 18 — Product card + shop params
- [ ] Course: S9 lectures 74–78.
- [ ] Product card component (`input.required<Product>()`), `ShopParams` class, `HttpParams` built from it.
- [ ] The mock applies the params (filter / sort / page) so the UI behaves like the real API.
- **Done when:** changing a value in `ShopParams` changes what the grid shows.
- **If stuck:** https://angular.dev/guide/components/inputs · https://angular.dev/guide/http/making-requests

### Day 5 — Oct 19 — Filters + sorting
- [ ] Course: S9 lectures 79–82.
- [ ] Filter dialog (`MatDialog` + selection list) for categories/brands, sort select.
- **Done when:** filter + sort work together, and closing the dialog without saving changes nothing.
- **If stuck:** https://material.angular.dev/components/dialog · https://material.angular.dev/components/list

### Day 6 — Oct 20 — Pagination + search → **Advanced search module**
- [ ] Course: S9 lectures 83–86.
- [ ] `MatPaginator`, search box (`[(ngModel)]` + `(ngSubmit)`).
- [ ] Search, filter, sort and page all combine; a new search goes back to page 1.
- **Done when:** you can demo the module: search "boot", filter one brand, sort by price, go to page 2.
- **If stuck:** https://angular.dev/guide/forms/template-driven-forms · https://material.angular.dev/components/paginator

### Day 7 — Oct 21 — Routing
- [ ] Course: S10 lectures 87–92.
- [ ] Routes: home, shop, `shop/:id`, not-found, `**` → not-found. Header links with `routerLinkActive`.
- [ ] Product detail page reads the id from the route.
- **Done when:** clicking a card opens its page, and a random URL shows your 404 page.
- **If stuck:** https://angular.dev/guide/routing

### Day 8 — Oct 22 — Error handling
- [ ] Course: S11 lectures 93–98.
- [ ] Error interceptor (`HttpInterceptorFn`): 400 → validation messages, 401 → toast, 404 → not-found, 500 → server-error page.
- [ ] Toast service (`MatSnackBar`). Toast text goes through Transloco.
- **Done when:** you can trigger each status (mock or test endpoint) and see the right result.
- **If stuck:** https://angular.dev/guide/http/interceptors · https://rxjs.dev/api/operators/catchError

### Day 9 — Oct 23 — Loading + auth interceptor
- [ ] Course: S11 lectures 99–104.
- [ ] Busy service + loading interceptor (`finalize`) + `MatProgressBar` under the header.
- [ ] Auth interceptor: `withCredentials: true` (ask B: cookie or token?).
- **Done when:** a slow request shows the bar, and two parallel requests don't hide it too early.
- **If stuck:** https://rxjs.dev/api/operators/finalize

### Day 10 — Oct 24 — Backend day + buffer
- [ ] Course: S2 API Basics (lectures 5–17) at 1.5x. You must explain the backend at the defense.
- [ ] If A's product endpoint exists: delete the mock, add a dev proxy for `ng serve` (`proxy.conf.json` → `https://localhost:8443`, `secure: false`), connect the real API, retest Day 6.
- [ ] Finish anything left from Days 1–9.
- **Done when:** Days 1–9 are all checked.

### Day 11 — Oct 25 — Signal stores + cart page
- [ ] Course: S13 lectures 113–121. Watch it for the state pattern, not for the cart.
- [ ] Message B (hub event names), A (notification shape) and E (health JSON, upload and 2FA endpoints). Send this today: they need time.
- [ ] Cart store in `core/stores`: `signal` for the cart, `computed` for count and total.
- [ ] Add / remove / change quantity, cart badge in the header, cart page.
- **Done when:** you can explain `signal` vs `computed` with your own store, and the badge updates instantly from any page.
- **If stuck:** https://angular.dev/guide/signals

### Day 12 — Oct 26 — Cart done + user store
- [ ] Course: S13 lectures 122–129.
- [ ] Cart survives a refresh (`localStorage` cart id). Order summary component.
- [ ] User store: current user `signal`, filled by D's login, cleared on logout.
- **Done when:** refresh keeps the cart; login/logout updates the header without a reload.
- **If stuck:** https://rxjs.dev/api/index/function/firstValueFrom

### Day 13 — Oct 27 — SignalR client + lazy loading
- [ ] Course: S18 lectures 207–208 (+ 206 to see B's side) + S22 lecture 247.
- [ ] `npm install @microsoft/signalr`. `SignalrService`: connect after login, `withAutomaticReconnect`, connection state as a `signal`, stop on logout.
- [ ] Feature routes with `loadComponent` / `loadChildren`.
- **Done when:** the console shows connected / reconnecting / reconnected when you restart the API container, and the network tab loads feature chunks only when you open them.
- **If stuck:** https://learn.microsoft.com/aspnet/core/signalr/javascript-client · https://angular.dev/guide/routing (lazy loading part)

**End of Part 1: every lecture you're assigned is done.**

---

## Part 2 — the missing parts ⚑ (Days 14–20)

No lecture covers these. You design them yourself, with the same tools: signals, stores, the SignalR service, interceptors, HttpClient.

### Day 14 — Oct 28 — Reconnection UI + online presence ⚑
- [ ] Banner "Reconnecting…" / "Connection lost" driven by the state signal.
- [ ] Presence store (set of online user ids) → green dot on seller / profile.
- **Done when:** two browsers: log one out and the dot disappears in the other; stop the API and the banner shows.

### Day 15 — Oct 29 — Live price and stock ⚑ + status page (E's module)
- [ ] Hub event → update the product `signal` on the detail page and in the grid.
- [ ] Status page: E's `/health` returns plain "Healthy" by default, so ask E for JSON (one entry per service: name, status, time).
- [ ] One row per service (API, SQL Server, Redis…), status as text **and** color, last-checked time, refresh every 30 s (`timer` + `switchMap`), "API unreachable" when the request itself fails. Last backup time if E exposes it.
- **Done when:** a seller changes a price in browser A and browser B sees it without a refresh; you stop the Redis container and the status page shows it down within 30 s, then healthy again when you restart it.
- **If stuck:** https://rxjs.dev/api/index/function/timer · https://rxjs.dev/api/operators/switchMap

### Day 16 — Oct 30 — Notifications ⚑
- [ ] Notification store, bell with unread count, notification centre (list, mark as read).
- [ ] Test that create, update **and** delete each fire one (the module requires all three).
- **Done when:** each of the 3 actions shows a notification in another browser.

### Day 17 — Oct 31 — File upload (E's module)
- [ ] Shared `FileUploadComponent`. Inputs `accept`, `maxSizeMb`, `multiple`, output `uploaded`, so D's avatar and listing forms can reuse it.
- [ ] Check type and size **before** sending, with the same limits as E's server (the module requires validation on both sides).
- [ ] Progress bar: `reportProgress: true` + `observe: 'events'`, read the upload-progress events.
- [ ] Preview: images with `URL.createObjectURL` (revoke it on destroy), file name + size for other types.
- [ ] List of uploaded files with delete (confirm first).
- **Done when:** a 5 MB image shows a moving bar, then a preview, and delete removes it from the server and the list; a wrong type or too-big file is refused in the browser, and also by the server when sent directly (Postman).
- **If stuck:** https://angular.dev/guide/http/making-requests (progress part) · https://developer.mozilla.org/docs/Web/API/URL/createObjectURL_static

### Day 18 — Nov 1 — 2FA screens (E's module)
- [ ] Ask E which endpoints the backend uses. If it's Identity's built-in `/manage/2fa`, it gives you the shared key and recovery codes, and login accepts a 2FA code.
- [ ] Setup screen: QR code (build the `otpauth://` link, render it with a library like `qrcode`), plus the key as text for manual entry.
- [ ] Code check: 6-digit input; 2FA is enabled only after a correct code.
- [ ] Recovery codes: shown once, copy/download buttons, a warning that they won't be shown again.
- [ ] Login step (with D, it's D's login form): after the password, ask for the code or a recovery code.
- [ ] Disable 2FA.
- **Done when:** you set it up with an authenticator app, log out, log in with a code, then log in with a recovery code, and that recovery code fails the second time.
- **If stuck:** https://learn.microsoft.com/aspnet/core/security/authentication/identity-api-authorization · https://www.npmjs.com/package/qrcode

### Day 19 — Nov 2 — RTL finish + final pass
You've used logical classes and checked mobile/console every day, so this is a final pass, not the first time.
- [ ] **RTL module ⚑:** D's switcher already sets `dir` on `<html>`. Add `lang`, and `[dir]` on the root wrapper so Material components (menus, dialogs, paginator) flip too. Flip arrows/chevrons with the `rtl:` variant.
- [ ] Search the code (yours and D's) for `pl-` `pr-` `ml-` `mr-` `left-` `right-` `text-left` `text-right`.
- [ ] Every page at 375px width (Chrome device toolbar): no horizontal scroll, menus usable.
- [ ] Chrome console: zero errors and zero warnings on every page, logged in and logged out.
- [ ] 3 browsers logged in at once: presence, live prices, notifications, cart, all correct.
- **Done when:** every page in Arabic mirrors English, and the checks above pass. Write down anything that fails.
- **If stuck:** https://material.angular.dev/cdk/bidi · https://v3.tailwindcss.com/docs/hover-focus-and-other-states#rtl-support

### Day 20 — Nov 3 — Defense + buffer
- [ ] Fix whatever Day 19 found.
- [ ] Your README part: features you built, your modules, the E frontends, challenges.
- [ ] Practise out loud: zoneless + signals, the interceptors chain, how search params reach the API, SignalR reconnection, your RTL approach, upload progress, how 2FA codes work.
- [ ] Explain one part you didn't write (D's i18n or B's hub).

## If you fall behind

Part 2 has no spare day, only Day 20. If you're more than a day late by Day 14, tell the team then, not on Day 19. The team's cut list in TRANSCENDENCE.md says what goes first: **notifications**, then coupons (D), then **2FA**, then **RTL**. Cutting is a team decision, and a cut module is removed from the README too.

---

## Extra queue

Only after the day's **Done when**. Take the next item, in this order: the Angular course is linear, so following its order means you always have the background for the next lecture.

1. [ ] S02 exercises 02.05 → 02.27, in order. Short on time? Do the ★ ones: ★02.09 ★02.11 ★02.12 ★02.14 ★02.15 ★02.21 ★02.22 ★02.25 ★02.26
2. [ ] Angular S05 — Debugging (helps the "clean console" item)
3. [ ] Angular S06 — Components & Templates deep dive
4. [ ] Angular S07 — Directives
5. [ ] Angular S08 — Pipes
6. [ ] Angular S09 — Services & DI
7. [ ] Angular S10 — Change detection (lecture 193, zoneless, now makes sense)
8. [ ] Angular S11 — RxJS
9. [ ] Angular S12 — HTTP
10. [ ] Angular S14 — Routing
11. [ ] Angular S15 — Lazy loading & deferrable views
12. [ ] Angular S13 — Forms (D's area, lowest priority)

Skip for now: Angular S03 (NgModules, your project is standalone), S04 (practice project). After the project: Tailwind S04+, the CSS course.

For each Angular section: ask for exercises in the same format as `Learn/angular/exercises`, done right after the section, not days later.
