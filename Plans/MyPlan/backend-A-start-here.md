# A — Tech Lead · backend core · database

Rules, books, docs and the shared floor: **[before-the-course.md](before-the-course.md)** — read once, not repeated here.

**Modules — 5 pts:** Public API — API key, rate limiting, Swagger (2) · ORM EF Core (1) · Notifications (1, shared with C) · Data export/import (1)

Tick a line when you have watched it **and** can explain it without notes.

---

## 1 · Before anyone starts · week 01 · 1 h 30

- [ ] **EC S23 + S24** · 6 lec · 1 h 30 · **week 01** — pin the package versions for the whole team
- [ ] API contract document, with **B** · **week 01** — before he starts EC S14

## 2 · Floor — after the shared floor · week 03 · 19 h 07

- [ ] **BC S12** #128–142 · 3 h 35 · **week 03** — DI, lifetimes, why a class asks
- [ ] **BC S7** #63–83 · 4 h · **week 03** — model binding and validation
- [ ] **BC S23** #315–324 · 1 h 54 · **week 03** — SOLID
- [ ] **BC S24** #325–331 · 1 h 18 · **week 03** — clean architecture
- [ ] **b3 ch17 · ch18** · 5 h 50 · **week 03** — design patterns, solution architecture
- [ ] **b3 ch9** p343–372 · 2 h 30 · **week 03** — `async`/`await`; **p363 shared-state races**

You decide the solution layout for four other people. Do BC S23 + S24 before EC S23/S24.

## 3 · EC S3 · S4 · S5 — architecture, specification, pagination · weeks 04–05 · 26 h 26

- [ ] **BC S18** #218–243 · 6 h 23 · **week 02** — EF Core: tracking, relationships, migrations, loading
- [ ] **b1 ch10** p513–564 · 4 h 20 · **b1 ch11** p567–607 · 3 h 25 · **week 04** — models, querying, **LINQ with EF Core p586**
- [ ] **b4 ch7 · ch8** · 6 h 30 · **week 05** — SQL directly, entity models in depth
- [ ] **BC S19** #244–265 · 5 h 48 · **week 04** — repository pattern and test doubles

## 4 · EC S6 — error handling · week 04 · 2 h 57

- [ ] **BC S22** #310–314 · 59 m · **week 04** — exception middleware, problem details
- [ ] **BC S28** #375–389 · 1 h · **week 04** — CORS
- [ ] **BC S13** #143–149 · 58 m · **week 04** — environments; why a secret is not in the file

## 5 · EC S12 · S22 — Redis and caching · week 06 · 4 h 20

- [ ] **b2 ch6** · 3 h · **week 06** — caching, and what may safely be cached
- [ ] **b4 ch11** p497–512 · 1 h 20 · **week 06** — in-memory, distributed, hybrid, HTTP caching

## 6 · Filters — every request runs through them · week 05 · 8 h 54

- [ ] **BC S21** #283–309 · 8 h 09 · **week 05** — all five filter types
- [ ] **b2 p222–230** · 45 m · **week 05** — the five interfaces in depth

Your response-caching attribute **is** an action filter. *"What runs between routing and your action?"* is a normal defense question.

## 7 · ⚑ Public API — Major, 2 pts · weeks 06–07 · 17 h 43

- [ ] **BC S27** #367–374 · 1 h 15 · **week 06** — Swagger / OpenAPI
- [ ] **b3 ch6** · 3 h 40 · **week 07** — documenting code, APIs and services
- [ ] **BC S25** #332–354 · 5 h 03 · **week 06** — auth handlers, for the API key
- [ ] **b4 ch10** p463–474 · 1 h · **week 06** — Minimal API, **rate limiting**
- [ ] [performance/rate-limit](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit) · 45 m · **week 06** — `UseRateLimiter` **after** `UseRouting`; `AddRateLimiter` required
- [ ] **b3 ch13** · 3 h 10 · **week 07** — benchmarking, load and stress testing; proves the limiter works
- [ ] **BC S14** #150–163 · 2 h 50 · **week 06** — configuration, options pattern

## 8 · Also worth it · week 07 · 10 h 43

- [ ] **BC S15** #164–194 · 6 h · **week 07** — xUnit. You review every PR
- [ ] **BC S20** #266–282 · 2 h 33 · **week 07** — logging and Serilog
- [ ] **b3 ch12** · 2 h 10 · **week 07** — integration and **security** testing (graded, mandatory)

---

## Build — your ⚑

| ⚑ | Source |
|---|---|
| Notification system — EF `SaveChanges` interceptor | [EF Core interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors) + b4 ch8. **Agree the event shape with C first** |
| Data export / import — JSON, XML | **b1 ch9 p494–510** serializing object graphs |
| ↳ CSV | [CsvHelper](https://joshclose.github.io/CsvHelper/) — not in any book |
| PostgreSQL — Npgsql, regenerated migrations | [npgsql.org/efcore](https://www.npgsql.org/efcore/). Course uses SQL Server — **skip EC S2 lectures 10–11** |
| Concurrency tokens — the race item | [EF Core concurrency](https://learn.microsoft.com/en-us/ef/core/saving/concurrency) · **b3 ch9 p363** |
| Seller ownership on products | Your schema decision |
| Database schema diagram | For the README |

## Coordination

- **B** — API contract before he starts EC S14. You stop at the controller on EC S17
- **C** — agree the notification event shape before either of you builds it
- **Everyone** — you review every PR. Untested code is your call to reject

---

## Time — 134 h 55

| | Video | Books · docs | Total |
|---|--:|--:|--:|
| Shared floor — [before-the-course.md](before-the-course.md) | 39 h 28 | 10 h 10 | 49 h 38 |
| 1 · Before anyone starts | 1 h 30 | — | 1 h 30 |
| 2 · Floor | 10 h 47 | 8 h 20 | 19 h 07 |
| 3 · EC S3 · S4 · S5 | 12 h 11 | 14 h 15 | 26 h 26 |
| 4 · EC S6 | 2 h 57 | — | 2 h 57 |
| 5 · EC S12 · S22 | — | 4 h 20 | 4 h 20 |
| 6 · Filters | 8 h 09 | 45 m | 8 h 54 |
| 7 · ⚑ Public API | 9 h 08 | 8 h 35 | 17 h 43 |
| 8 · Also worth it | 8 h 33 | 2 h 10 | 10 h 43 |
| *BC S18 — counted in the shared floor and again in stage 3* | *− 6 h 23* | | *− 6 h 23* |
| **Total** | **86 h 20** | **48 h 35** | **134 h 55** |

**~6 ¾ weeks at 20 h a week · ~4 ½ at 30.** Add **b1 ch1–ch5 · ~24 h** if C# is new.

The heaviest of the five files. The ⚑ table above carries no hours — that is the project, on top.

### By week — shared floor included

| Week | Study | The block |
|---|--:|---|
| **01** | 23 h 53 | Shared floor · pin the versions · API contract with B |
| **02** | 23 h 15 | Shared floor — EF Core, the JS/TS floor |
| **03** | 23 h 07 | Stage 2 — DI, model binding, SOLID, clean architecture, async · b3 ch11 |
| **04** | 16 h 30 | Stage 3 EF Core in depth, repository · stage 4 error handling |
| **05** | 15 h 24 | b4 ch7 · ch8 · stage 6 filters |
| **06** | 15 h 13 | Stage 5 caching · stage 7 Swagger, auth handler, rate limiting, config |
| **07** | 17 h 33 | b3 ch6 · b3 ch13 · stage 8 xUnit, Serilog, security testing |
| **08** | — | Nothing. README and rehearsal |

**Weeks 01–03 are 23 h each and you are also pinning versions, writing the API contract and reviewing PRs.** Yours is the heaviest file of the five. If a week slips, drop **stage 5 caching** — COURSE.md already says it earns no points.
