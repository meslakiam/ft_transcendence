# Before the course — shared by A, B, C, D, E

Everything common lives here and is **not repeated** in the role files. Read this once.

## Courses and books

| | | Size |
|---|---|--:|
| **EC** | E-commerce with .NET and Angular — *the project you build* | 254 lec |
| **BC** | ASP.NET Core — True Ultimate Guide | 486 lec · 104 h |
| **NG** | Angular — The Complete Guide | 770 lec · 56 h |
| **JS** | The Complete JavaScript Course 2025 | 345 lec · 71 h |
| **TS** | Understanding TypeScript | 347 lec · 22 h |
| **CSS** | Advanced CSS and Sass | 123 lec · 28 h |
| **TW** | Tailwind CSS From Scratch | 77 lec · 12 h |
| **b1** | *C# 14 and .NET 10* | 16 ch |
| **b2** | *Real-World Web Development Using .NET* | 15 ch |
| **b3** | *Tools and Skills for .NET 10*, 2nd ed | 20 ch |
| **b4** | *Apps and Services with .NET 10*, 3rd ed | 14 ch |

Lecture numbers are each course's **global number** — type it into the sidebar. Quizzes have no number and are never cited.

⚠ **Section numbers collide between courses.** EC S9 = shop UI, NG S9 = Services & DI. EC S11 = errors, NG S11 = RxJS. EC S13 = cart, NG S13 = forms. EC S15 = Identity UI, NG S15 = code splitting. EC S18 = webhooks, BC S18 = EF Core. **Never read a bare number — always the prefix.**

## The cutting rule

**If the framework uses it, learn it in depth.** Not *"will I type this?"* but *"does Angular or ASP.NET Core stand on it?"* At the defense an evaluator may ask about anything under your code, and *"the framework does that for me"* is a failing answer.

Only three things are cut:

| Cut | Why it is safe |
|---|---|
| **Project builds** — Guess My Number, Pig Game, Bankist, Natours, Trillo, Nexter, the six Tailwind sites | Reps, not concepts. You build the real thing instead |
| **Redundant** — **JS S6** `[OPTIONAL] HTML & CSS Crash Course` | You own a 28 h CSS course |
| **Legacy style** — **NG S18–S35, S37, S38** `[Angular < 16]` · **TS S22–S25** `[LEGACY]` · **JS S21** · **BC S8–S11, S16, S17** Razor and MVC views · class-based guards and interceptors | Server-rendered MVC and the old way of writing the same idea. This project is Web API + Angular |
| **Wrong version** — Tailwind v3 config lectures, EC S19 Azure | Actively misleading. Project is Tailwind v4 and deploys with Docker |

## Two rules to set in week 1

| Rule | Now | Retrofitted |
|---|--:|--:|
| Every user-facing string through Transloco from the first component | 2 days | 1 week |
| Logical Tailwind only — `ps-` `pe-` `ms-` `me-` `text-start` | 2 days | 1 week |

## The shared floor — everyone

### Backend · ~22 h

- [ ] **b1 ch1–ch5** *if C# is new*
- [ ] **BC S2** #10–15 · 48 m — getting started
- [ ] **BC S31** #413–430 · 4 h 30 — C# Essentials

- [ ] **BC S3** #16–27 · 1 h 59 — HTTP methods, status codes, headers
- [ ] **BC S4** #28–37 · 1 h 30 — middleware; `Program.cs` is a pipeline
- [ ] **BC S5** #38–50 · 2 h 26 — routing
- [ ] **BC S6** #51–62 · 2 h 32 — controllers, `IActionResult`
- [ ] **BC S26** #355–366 · 2 h 28 — **ASP.NET Core Web API — what you are all building**

- [ ] **BC S18** #218–243 · 6 h 23 — EF Core
- [ ] **b3 ch3** — Git. Commits under your own name are graded

- [ ] **b3 ch11** — unit testing and mocking
- [ ] **b3 ch10** — DI, containers, service lifetime

### Frontend — before EC S7 · ~9 h

**Everyone**, not just C and D. The common core includes EC S7, S8 and S10 — you write Angular.

- [ ] **JS S8** #95, 96, 98, 100–102, 104 · 1 h 55 — `this`, scope, arrow functions, references
- [ ] **JS S9** #108, 110–115, 117–120 · 2 h 35 — destructuring, spread, `?.`
- [ ] **JS S11** #149–151, 156, 157, 159, 160, 162, 164, 167–170, 172, 175, 176 · 3 h — `map` `filter` `reduce`
- [ ] **TS S1–S3, S5–S8** #1–9, 13, 15–23, 25–39, 40–49, 58–66, 69–87, 89–93, 97, 99, 100–109 · 4 h 15

If JavaScript is new, start at **JS #1** and add S1–S3 (~9 h) in front.

### Frontend — before EC S8 · ~5 h

- [ ] **NG S2** #11–13, 15–37, 39–43, 45–64 · 3 h 30 — components, bindings, signals, DI
- [ ] **NG S11** #208–217 · 52 m — Observables, operators
- [ ] **NG S10** #195, 197–201, 206–207 · 45 m — change detection, zoneless

**Watch NG S2 before EC S8.** EC S8 shows the syntax; NG S2 says what it means.

C and D go deeper — see their files. A, B and E stop here.

## The books are the depth layer

Videos show the mechanism; books explain it.

| The framework uses it | Video | Book |
|---|---|---|
| **Filters — all five types** | BC S21 | **b2 p222–230** — `IAuthorizationFilter` p227 · `IResourceFilter` p228 · `IActionFilter` p228 · `IExceptionFilter` p229 · `IResultFilter` p229 |
| Middleware pipeline | BC S4 | b2 p321–332 — scoped services in middleware p321 |
| Model binding and validation | BC S7 | b2 p130 · `ValidationProblem` p144 |
| **`async` / `await`, `Task`** | — | **b3 ch9** p343–372 |
| **Races and shared state** | — | **b3 ch9 p363** — the mandatory "no race conditions" item |
| LINQ | BC S18 | b1 ch11 — **LINQ with EF Core p586** |
| EF Core models, querying | BC S18 | b1 ch10 · b4 ch8 |
| Memory and garbage collection | — | b3 ch4 |
| Attributes and reflection | — | b1 ch7 |
| **SignalR** | EC S18 · 2 lec | **b4 ch12** — hub p565, JS client p570, streaming p582 |
| **Docker** | — | **b3 ch15** — concepts p561, containers p570, Testcontainers p588 |
| Caching · retry · background jobs | EC S12 | b4 ch11 — caching p497, **retry p516**, background p539, **scheduled p546** |
| Cryptography — hashing, signing, random | — | b3 ch8 p309–339 |
| Internationalization | — | b4 ch6 p243–282 |
| Observability, metrics | BC S20 | b3 ch5 — metrics p216, OpenTelemetry p224 |
| Rate limiting | — | b4 ch10 p463–474 · **b3 ch13** load and stress testing |
| Health checks | — | b2 p267 |
| OAuth identity providers | — | b2 p473–475 · Auth0 p230 |
| **Authentication and authorization, claims, policies** | BC S25 | **b2 ch5** |
| Localizing web UIs, server side | — | b2 ch4 |
| Third-party libraries | — | b4 ch5 |
| Integration and security testing | — | b3 ch12 |

⚠ The four books are **.NET only**. C and D get b4 ch12 and b4 ch6 and nothing else — for them the Angular course and the docs below *are* the depth layer.

## Docs — the primary source for every ⚑

### Backend — [Microsoft Learn · ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/)

| ⚑ | Page | Whose |
|---|---|---|
| Rate limiting — `UseRateLimiter` **after** `UseRouting`; `AddRateLimiter` required | [performance/rate-limit](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit) | A |
| API key auth handler | [security/authentication/policyschemes](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/policyschemes) | A |
| EF `SaveChanges` interceptor | [EF Core interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors) | A |
| PostgreSQL provider | [npgsql.org/efcore](https://www.npgsql.org/efcore/) | A |
| Concurrency tokens — the race item | [EF Core concurrency](https://learn.microsoft.com/en-us/ef/core/saving/concurrency) | A · B |
| CSV export | [CsvHelper](https://joshclose.github.io/CsvHelper/) | A |
| Health checks | [host-and-deploy/health-checks](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks) | E |
| File uploads — `IFormFile`, size and type limits | [mvc/models/file-uploads](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads) | E |
| 2FA TOTP + QR — **Identity ships no QR generator** | [identity-enable-qrcodes](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-enable-qrcodes) | E |
| nginx reverse proxy | [host-and-deploy/linux-nginx](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/linux-nginx) | E |
| GitHub Actions | [docs.github.com/actions](https://docs.github.com/en/actions) | E |
| Docker multi-stage, compose | [multi-stage](https://docs.docker.com/build/building/multi-stage/) · [compose](https://docs.docker.com/compose/) | E |
| **SignalR JS client, reconnect** | [signalr/javascript-client](https://learn.microsoft.com/en-us/aspnet/core/signalr/javascript-client) | C |
| SignalR hubs, groups | [signalr/hubs](https://learn.microsoft.com/en-us/aspnet/core/signalr/hubs) | B |

### Stripe — [docs.stripe.com](https://docs.stripe.com) · B

| ⚑ | Page |
|---|---|
| **Idempotency keys** — UUID or `customerId+orderId`, every POST | [api/idempotent_requests](https://docs.stripe.com/api/idempotent_requests) |
| **Webhook signatures** — needs the **raw body** | [webhooks/signature](https://docs.stripe.com/webhooks/signature) |
| Webhooks, retries, ordering | [webhooks](https://docs.stripe.com/webhooks) |

### Frontend — C · D

| ⚑ | Page |
|---|---|
| Accessibility | [best-practices/a11y](https://angular.dev/best-practices/a11y) · [cdk/a11y](https://material.angular.dev/cdk/a11y/overview) |
| **Security — XSS, sanitization** *(graded)* | [best-practices/security](https://angular.dev/best-practices/security) |
| RTL | [cdk/bidi](https://material.angular.dev/cdk/bidi/overview) · [CSS logical properties](https://developer.mozilla.org/en-US/docs/Web/CSS/CSS_logical_properties_and_values) · [dir](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Global_attributes/dir) |
| Signals · zoneless · zone pollution | [essentials/signals](https://angular.dev/essentials/signals) · [guide/zoneless](https://angular.dev/guide/zoneless) · [zone-pollution](https://angular.dev/best-practices/zone-pollution) |
| Breakpoints · virtual scroll | [cdk/layout](https://material.angular.dev/cdk/layout/overview) · [cdk/scrolling](https://material.angular.dev/cdk/scrolling/overview) |
| Tailwind **v4** theme | [tailwindcss.com/docs/theme](https://tailwindcss.com/docs/theme) |
| Transloco | [jsverse.github.io/transloco](https://jsverse.github.io/transloco/) |
| DevTools — profiler, change detection | [tools/devtools](https://angular.dev/tools/devtools) |
| Event loop · events · IntersectionObserver · `Intl` | [MDN](https://developer.mozilla.org/en-US/docs/Web/API/Intersection_Observer_API) |

### No doc exists — design it, put it in `docs/`

Coupon rules and ledger (D) · chat, friends, profiles as features (B, C, D) · per-seller order split and order state machine (B) · status page, DR procedure, README (E).

These are what an evaluator presses hardest on, because there is no tutorial answer to recite.

## Watch first, before anyone starts

**EC S23 + S24** — 6 lectures, A watches them and pins the package versions for the whole team.
