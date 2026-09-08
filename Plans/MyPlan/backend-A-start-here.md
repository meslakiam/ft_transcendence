# A — Tech Lead · backend core · database

**28 items · 13 are ⚑ · 99 lectures · 5 module pts.** ⚑ = no lecture exists.

Shared prerequisites: [before-the-course.md](before-the-course.md). This file is what A adds.

Numbers are each course's **global lecture number**.
⚠ **EC S18 = webhooks. BC S18 = EF Core.** Never read a bare number.

---

## Modules — 5 pts

| Module | Pts |
|---|--:|
| ⚑ Public API — API key, rate limiting, Swagger, 5+ endpoints | Major 2 |
| ORM (EF Core) | Minor 1 |
| ⚑ Notification system — create / update / delete *(shared with C)* | Minor 1 |
| ⚑ Data export / import — JSON, CSV, XML | Minor 1 |

## The spine — 99 lectures

| EC | Lec | |
|---|--:|---|
| Common core | 41 | |
| **S23 + S24** | 6 | **Watch first — pin versions for the team** |
| S3 API Architecture | 10 | Repository pattern, seeding, filtering, sorting |
| S4 Specification pattern | 14 | |
| S5 Pagination & search | 8 | |
| S6 Error handling | 6 | Exception middleware, validation responses, CORS |
| S12 Redis | 8 | |
| S17 184–190 | 7 | Order aggregate, entity config, Unit of Work |
| S22 243–246 | 5 | Caching — drop this first if behind |

**S17 is yours at the schema and the transaction boundary.** Hand off to B at the controller.
Order items store a **snapshot** — name, picture, price at purchase — not a FK to the live product.

---

## Floor — after the shared floor

| Watch | # | Time |
|---|---|--:|
| **BC S12** Dependency Injection — lifetimes, why a class asks | 128–142 | 3 h 35 |
| **BC S7** Model Binding and Validation | 63–83 | 4 h |
| **BC S23** SOLID | 315–324 | 1 h 54 |
| **BC S24** Clean Architecture — which way a reference points | 325–331 | 1 h 18 |
| **b3 ch17 · ch18** Design patterns · solution architecture | — | — |
| **b3 ch10** DI, containers, service lifetime | — | — |

BC S23 + S24 before EC S23/S24. You are deciding the solution layout for four other people.

## EC S3 · S4 · S5 — Architecture, Specification, Pagination

| Concept | Watch | # | Time |
|---|---|---|--:|
| **EF Core in depth** — tracking, relationships, migrations, loading | **BC S18** | 218–243 | 6 h 23 |
| Repository pattern + test doubles | **BC S19** | 244–265 | 5 h 48 |
| LINQ — `Where` `Select` `OrderBy`, grouping, joins | **b1 ch11** | — | 3 h |
| Tables, keys, relationships, migrations | **b1 ch10** | — | 4 h |
| **SQL directly** · **entity models in depth** | **b4 ch7** · **b4 ch8** | — | — |

**BC S19 is where the repository pattern is actually taught.** EC S3 shows you one; BC S19 explains it.

## EC S6 — Error handling

| Concept | Watch | # | Time |
|---|---|---|--:|
| Exception middleware, problem details | **BC S22** | 310–314 | 59 m |
| CORS | **BC S28** | 375–389 *(CORS half)* | 1 h |
| Environments — why a secret is not in the file | **BC S13** | 143–149 | 58 m |

## EC S12 · S22 — Redis and caching

| Concept | Watch | # | Time |
|---|---|---|--:|
| Caching, and what may safely be cached | **b2 ch6** | — | 3 h |
| **In-memory p503 · distributed p506 · hybrid p510 · HTTP caching p512** | **b4 ch11** | — | — |
| **Filters** — code that runs around an action | **BC S21** | 283–309 *(first 2 h carry it)* | 2 h |

Your response-caching attribute is a filter. BC S21 is 8 h; the first two hours are the section.

## ⚑ Public API — Major, 2 pts

| Need | Source | # | Time |
|---|---|---|--:|
| Swagger / OpenAPI | **BC S27** | 367–374 | 1 h 15 |
| **Documenting your code, APIs and services** | **b3 ch6** | — | — |
| API key auth handler | **BC S25** | 332–354 | 5 h 03 |
| **Building and securing Minimal API services** | **b4 ch10** | — | — |
| **Rate limiting — DoS p463, package p464, client p468, middleware p474** | **b4 ch10** | — | — |
| Configuration, options pattern | **BC S14** | 150–163 | 2 h 50 |

## ⚑ The rest — no lecture anywhere

| ⚑ Item | Start from |
|---|---|
| Notification system — EF `SaveChanges` interceptor | EF Core interceptors docs + **b4 ch8**. Agree the event shape with **C** first |
| Data export / import — JSON and XML | **b1 ch9 "Serializing object graphs" p494–510.** CSV is still yours — `CsvHelper` |
| PostgreSQL — Npgsql, regenerated migrations | Course uses SQL Server. **Skip EC S2 lectures 10–11**, use Postgres |
| Seller ownership on products | Your schema decision |
| Database schema diagram | For the README |
| `docs/course-deltas.md` | Postgres not SQL Server, Docker not Azure, `ILike` not `Contains` |
| API contract document *(with B)* | Before B starts EC S14 |

## Also worth it

| Watch | # | Time | Why |
|---|---|--:|---|
| **BC S15** xUnit | 164–194 | 6 h | You review every PR. Untested code is your call to reject |
| **BC S20** Logging & Serilog | 266–282 | 2 h 33 | First hour something fails on a server you cannot see |
| **b3 ch11** Unit testing and mocking | — | — | You reject untested PRs |
| **b3 ch12** Integration and **security** testing | — | — | Security is graded and mandatory |
| **b3 ch3** Git | — | — | Commits under your own name are graded |

---

## Coordination

| Who | What |
|---|---|
| **B** | API contract before he starts EC S14. You stop at the controller on EC S17 |
| **C** | Notification event shape — one module, two owners |
| **E** | Your Postgres setup goes in his compose file |
| **Everyone** | EC S23 + S24 first. You pin the versions |

## Done when

- [ ] Shared floor + BC S12, S7, S23, S24
- [ ] EC S23 + S24 — versions pinned, team unblocked
- [ ] BC S18 EF Core — then EC S3, S4, S5
- [ ] Postgres, migrations, seed data
- [ ] EC S6 — exception middleware, CORS
- [ ] EC S17 — order aggregate, Unit of Work, price snapshot
- [ ] Public API — key, rate limit, Swagger, 5+ endpoints ⚑
- [ ] Notification interceptor ⚑
- [ ] Export / import with validation ⚑
- [ ] Schema diagram + `docs/course-deltas.md` ⚑
