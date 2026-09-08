# Before the E-commerce course — all roles

What to take **first**, so you understand the code instead of typing it.

| Prefix | Course | Size |
|---|---|--:|
| **EC** | E-commerce with .NET and Angular — *the project* | 254 lec |
| **BC** | ASP.NET Core — True Ultimate Guide | 486 lec · 104 h |
| **NG** | Angular — The Complete Guide | 770 lec · 56 h |
| **JS** | The Complete JavaScript Course | 345 lec · 71 h |
| **TS** | Understanding TypeScript | 347 lec · 22 h |
| **CSS · TW** | Advanced CSS and Sass · Tailwind | 123 · 77 lec |
| **b1** | [*C# 14 and .NET 10*](C%23_14_and_.NET_10.pdf) — the language | 16 ch |
| **b2** | [*Real-World Web Development Using .NET*](Real-World%20Web%20Development%20Using%20.NET.pdf) — the web side | 15 ch |
| **b3** | [*Tools and Skills for .NET 10*, 2nd ed](Tools_and_Skills_for_.NET10_SecondEdition.pdf) — the craft | 20 ch |
| **b4** | [*Apps and Services with .NET 10*, 3rd ed](Apps_and_Services_with_.NET_10_Third_Edition.pdf) — beyond CRUD | 14 ch |

All four PDFs sit in this folder. **b3 and b4 are not a track — they are the answer key for the ⚑
items.** Between them they cover SignalR, Docker, i18n, cryptography, caching, background services,
observability and API documentation, none of which any video course here teaches.

Numbers are each course's **global lecture number** — type it into the sidebar.

⚠ **EC and every other course collide on section numbers.** EC S9 = shop UI, NG S9 = Services & DI.
EC S11 = errors, NG S11 = RxJS. EC S18 = webhooks, BC S18 = EF Core. **Never read a bare number.**

---

## Everyone watches the same 41 lectures

| EC | Lec | |
|---|--:|---|
| S1 Introduction | 4 | Setup, per-section source code |
| S2 API Basics | 13 | .NET layout, entity, EF, first controller |
| S7 Angular Setup | 7 | Angular project, HTTPS, Tailwind + Material |
| S8 Angular Basics | 11 | Components, HTTP, observables, zoneless |
| S10 Angular Routing | 6 | Routes, params |

**Backend people watch Angular. Frontend people watch .NET.** The evaluator asks each member to
explain the frontend, the backend and the database, and asks two members to explain the whole project.

## The shared floor — before EC S2

Everyone. ~14 h.

| Watch | # | Time |
|---|---|--:|
| **BC S31** C# Essentials — *if C# is new* | 413–430 | 4 h 30 |
| **BC S2** Getting Started | 10–15 | 48 m |
| **BC S3** HTTP — methods, status codes, headers | 16–27 | 1 h 59 |
| **BC S4** Middleware — `Program.cs` is a pipeline | 28–37 | 1 h 30 |
| **BC S5** Routing | 38–50 | 2 h 26 |
| **BC S6** Controllers & IActionResult | 51–62 | 2 h 32 |

Or read **b1 ch1–ch5** instead of BC S31 — faster, same ground.

## The shared floor — before EC S7

Everyone. ~9 h. The frontend language floor.

| Watch | # | Time |
|---|---|--:|
| **JS S8** `this`, scope, arrow functions | 95, 96, 98, **100–102**, 104 | 1 h 55 |
| **JS S9** destructuring, spread, `?.` | 108, 110–115, 117–120 | 2 h 35 |
| **JS S11** `map` `filter` `reduce` | 149–151, 156, **157, 159, 160, 162**, 164, 167–170, 172, 175, 176 | 3 h |
| **TS** S1 · S2 · S3 · S5 · S6 · S7 · S8 | 1–9 · 13, 15–23, 25–39 · 40–49 · 58–66 · 69–87 · 89–93, 97, 99 · 100–109 | 4 h 15 |

If JavaScript is new, start at **JS #1** and add S1–S3 (~9 h) in front.

## The shared floor — before EC S8

Everyone. ~5 h.

| Watch | # | Time |
|---|---|--:|
| **NG S2** Components, bindings, signals, DI | 11–13, 15–37, 39–43, 45–64 | 3 h 30 |
| **NG S11** Observables, operators | 208–217 | 52 m |
| **NG S10** Zoneless | 195, 197–201, **206–207** | 45 m |

**Watch NG S2 before EC S8.** EC S8 shows the syntax; NG S2 says what it means.

---

## Then split by role

| | Role | EC lectures | Own map |
|---|---|--:|---|
| **A** | Tech Lead · backend core · database | 99 | [backend-A-start-here.md](backend-A-start-here.md) |
| **B** | backend features | 109 | [backend-B-start-here.md](backend-B-start-here.md) |
| **C** | frontend core | 86 | [frontend-C-start-here.md](frontend-C-start-here.md) |
| **D** | Product Owner · frontend features | 95 | [frontend-D-start-here.md](frontend-D-start-here.md) |
| **E** | Project Manager · DevOps | 45 + Docker | [devops-E-start-here.md](devops-E-start-here.md) |

## The books close the ⚑ gaps

Read the chapter when you reach the item, not before.

| ⚑ Item | Book | Whose |
|---|---|---|
| **SignalR — hub p565, JS client p570, streaming p582** | **b4 ch12** *(p561–590)* | **B + C** |
| **Docker concepts p561 · managing containers p570 · Testcontainers p588** | **b3 ch15** | **E** |
| **Cultures p269, changing culture p270, localizing UI p278** | **b4 ch6** | **C + D** |
| Localizing web UIs | **b2 ch4** | **D** |
| Hashing p321 · signing p326 · **secure random p329** *(2FA)* | **b3 ch8** | **E** |
| Caching p497 · **retry / circuit breaker p516** · background services p539 · **scheduled jobs p546** | **b4 ch11** | **A + B + E** |
| Documenting APIs and services *(Swagger)* | **b3 ch6** | **A** |
| Logging p206 · metrics p216 · **OpenTelemetry p224** | **b3 ch5** | **E** |
| **Health checks and monitoring p267** | **b2 ch5** | **E** |
| **OAuth — identity providers p473–475 · Auth0 p230** | **b2** | **D** |
| Serializing object graphs — JSON, XML | **b1 ch9** p494–510 | **A** |
| Integration and **security testing** | **b3 ch12** | **A + E** |
| Unit testing and mocking | **b3 ch11** | everyone |
| Dependency injection, containers, service lifetime | **b3 ch10** | everyone |
| Design patterns · solution architecture | **b3 ch17, ch18** | **A** |
| Source code management using Git | **b3 ch3** | everyone — commits are graded |
| Debugging and memory troubleshooting | **b3 ch4** | everyone |
| SQL · entity models with EF Core | **b4 ch7, ch8** | **A** |
| Building and securing **Minimal API** services | **b4 ch10** | **A** |
| **Rate limiting — DoS p463 · package p464 · middleware p474** | **b4 ch10** | **A** |
| Benchmarking, load and stress testing | **b3 ch13** | **A** |
| End-to-end testing with Playwright | **b3 ch14** · **b2 ch7** | **E** |

## Still ⚑ after searching all four books

Searched 168,000 lines of text. These have **no chapter and no lecture** anywhere:

| ⚑ | Whose | Closest thing found |
|---|---|---|
| nginx config, reverse proxy, SPA fallback | E | b2 links to MS docs. Nothing more |
| GitHub Actions pipeline | E | b3 mentions it twice in passing |
| 2FA — TOTP, QR, recovery codes | E | b3 ch8 gives crypto primitives only |
| CSV export | A | b1 ch9 covers JSON and XML, not CSV |
| RTL mirroring · accessibility | C | b2 p277 is a one-line compliance mention |
| Payment idempotency keys | B | b2 p388 is the REST principle, not the pattern |
| Chat UI · friends · presence | B, C, D | b4 ch12 gives the transport, not the feature |
| Coupon rules and ledger | D | Nothing |

## Skip in every role

| | Why |
|---|---|
| **BC S8, S9, S10, S11, S16, S17** | Razor Views, Layout, Partial, View Components, MVC CRUD, Tag Helpers — **MVC only.** This project is Web API + Angular |
| **NG S18–S35, S37, S38** | `[Angular < 16]` — the course again in NgModule style, ~19 h |
| **TS S22–S25** · **JS S21** | `[LEGACY]` |
| **JS S6** | The course itself labels it `[OPTIONAL] HTML & CSS Crash Course` |
| **EC S19** | Azure portal clicking. E takes 4 lectures; everyone else skips |

## Two rules to set in week 1

| Rule | Owner | If followed | If retrofitted |
|---|---|--:|--:|
| Every string through Transloco from the first component | D | 2 days | 1 week |
| Logical Tailwind only — `ps-` `pe-` `ms-` `me-` `text-start` | C | 2 days | 1 week |

## Watch first, before anyone starts

**EC S23 + S24** (6 lectures, A) — pin the package versions for the whole team.
