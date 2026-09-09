# A — Tech Lead · backend core · database

Rules, books, docs and the shared floor: **[before-the-course.md](before-the-course.md)** — read once, not repeated here.

**Modules — 5 pts:** Public API — API key, rate limiting, Swagger (2) · ORM EF Core (1) · Notifications (1, shared with C) · Data export/import (1)

Tick a line when you have watched it **and** can explain it without notes.

---

## 1 · Before anyone starts

- [ ] **EC S23 + S24** · 6 lec — pin the package versions for the whole team
- [ ] API contract document, with **B** — before he starts EC S14

## 2 · Floor — after the shared floor

- [ ] **BC S12** #128–142 · 3 h 35 — DI, lifetimes, why a class asks
- [ ] **BC S7** #63–83 · 4 h — model binding and validation
- [ ] **BC S23** #315–324 · 1 h 54 — SOLID
- [ ] **BC S24** #325–331 · 1 h 18 — clean architecture
- [ ] **b3 ch17 · ch18** — design patterns, solution architecture
- [ ] **b3 ch9** p343–372 — `async`/`await`; **p363 shared-state races**

You decide the solution layout for four other people. Do BC S23 + S24 before EC S23/S24.

## 3 · EC S3 · S4 · S5 — architecture, specification, pagination

- [ ] **BC S18** #218–243 · 6 h 23 — EF Core: tracking, relationships, migrations, loading
- [ ] **b1 ch10** p513–564 · **b1 ch11** p567–607 — models, querying, **LINQ with EF Core p586**
- [ ] **b4 ch7 · ch8** — SQL directly, entity models in depth
- [ ] **BC S19** #244–265 · 5 h 48 — repository pattern and test doubles

## 4 · EC S6 — error handling

- [ ] **BC S22** #310–314 · 59 m — exception middleware, problem details
- [ ] **BC S28** #375–389 · 1 h — CORS
- [ ] **BC S13** #143–149 · 58 m — environments; why a secret is not in the file

## 5 · EC S12 · S22 — Redis and caching

- [ ] **b2 ch6** · 3 h — caching, and what may safely be cached
- [ ] **b4 ch11** p497–512 — in-memory, distributed, hybrid, HTTP caching

## 6 · Filters — every request runs through them

- [ ] **BC S21** #283–309 · 8 h 09 — all five filter types
- [ ] **b2 p222–230** — the five interfaces in depth

Your response-caching attribute **is** an action filter. *"What runs between routing and your action?"* is a normal defense question.

## 7 · ⚑ Public API — Major, 2 pts

- [ ] **BC S27** #367–374 · 1 h 15 — Swagger / OpenAPI
- [ ] **b3 ch6** — documenting code, APIs and services
- [ ] **BC S25** #332–354 · 5 h 03 — auth handlers, for the API key
- [ ] **b4 ch10** p463–474 — Minimal API, **rate limiting**
- [ ] [performance/rate-limit](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit) — `UseRateLimiter` **after** `UseRouting`; `AddRateLimiter` required
- [ ] **b3 ch13** — benchmarking, load and stress testing; proves the limiter works
- [ ] **BC S14** #150–163 · 2 h 50 — configuration, options pattern

## 8 · Also worth it

- [ ] **BC S15** #164–194 · 6 h — xUnit. You review every PR
- [ ] **BC S20** #266–282 · 2 h 33 — logging and Serilog
- [ ] **b3 ch12** — integration and **security** testing (graded, mandatory)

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
