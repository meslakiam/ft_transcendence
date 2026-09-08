# C# Learning Map

Two books and one video course, ordered into a single path: from the first line of C# to a web API
you can put on a server.

## The material

| Material | What it is | Size |
|---|---|--:|
| **book1** | *C# 14 and .NET 10*, Mark J. Price — 16 chapters | the language and the platform |
| **book2** | *Real-World Web Development with .NET 10*, Mark J. Price — 15 chapters | the web side, in depth |
| **book3** | *Tools and Skills for .NET 10*, 2nd ed, Mark J. Price — 20 chapters | the craft around the code |
| **book4** | *Apps and Services with .NET 10*, 3rd ed, Mark J. Price — 14 chapters | the services beyond a CRUD API |
| **course** | *ASP.NET Core 10 — True Ultimate Guide*, Udemy — 34 sections | 104 h of video |

All four books are .NET 10 editions. book1 and book2 carry the path below. book3 and book4 are
reference — they close most of *What this material does not cover*, and you own them.

## Where you are today

- **book1** — not started.
- **book2** — not started.
- **book3**, **book4** — reference, not a track. Read the chapter you need, when you need it.
- **course** — Section 1, 3 lectures of 10.

## How the two sources split

The books carry the spine. They cover the language completely and reading is faster than video.

The course carries the topics that land better watched than read — the request pipeline, routing,
model binding, dependency injection, testing, identity — where two hours of someone building it in
front of you is worth more than a paragraph.

## How to read the list

Go down from the top. One line at a time.

- **CORE** — a C# developer is expected to know this.
- **DEPTH** — take it once the CORE lines around it are done. It is the difference between code
  that runs and code that holds up.
- **LATER** — take it the day a job asks for it.

The **◆ CHECKPOINT** rows are the real work. Stop there and build something of your own before
moving on; a chapter you have not used is a chapter you have not learned.

## The hours

Counting only the **CORE** lines:

| At this checkpoint | Study behind you |
|---|--:|
| A tested class library | **~14 h** |
| Ordinary C#, read and written fluently | **~30 h** |
| A small HTTP API with tests | **~54 h** |
| The same API configured, error-handled and callable from a browser | **~61 h** |
| Backed by a database | **~71 h** |
| With registration, login and tokens | **~80 h** |
| Logged, containerised, ready to deploy | **~86 h** |

The **DEPTH** lines add about 34 more hours.

---

## The list

| # | Material · Part | Time | Need | Why here |
|---|---|--:|:--:|---|
| 1 | **b1 ch1** — Hello, C#! Welcome, .NET! | 2 h | CORE | The SDK, `dotnet` on the command line, projects and solutions |
| 2 | **b1 ch2** — Speaking C# | 3 h | CORE | Variables, types, `var`, the value-versus-reference split. Every line you write rests on this |
| 3 | **b1 ch3** — Controlling Flow, Converting Types, Handling Exceptions | 3 h | CORE | `switch`, loops, arrays, casting, exceptions |
| 4 | **b1 ch4** — Writing, Debugging, and Testing Functions | 3 h | CORE | Functions, the debugger, and the first unit test |
| 5 | **b1 ch5** — Building Your Own Types with OOP | 3 h | CORE | Class libraries, fields, properties, records |
| ◆ | **CHECKPOINT — a tested library** · *~14 h* | | | Write a class library with no dependencies and a test project beside it. A unit converter, a string toolkit, a small matrix type — anything you can prove with tests |
| 6 | **b1 ch6** — Implementing Interfaces and Inheriting Classes | 4 h | CORE | Interfaces, generics, inheritance. The joints every codebase is assembled from |
| 7 | **b1 ch8** — Working with Common .NET Types | 3 h | CORE | Numbers, text, dates, and collections — `List<T>`, `Dictionary<TKey,TValue>` |
| 8 | **b1 ch9** — Working with Files, Streams, and Serialization | 3 h | CORE | Files, streams, and JSON in both directions |
| 9 | **b1 ch11** — Querying and Manipulating Data Using LINQ | 3 h | CORE | `Where`, `Select`, `OrderBy`, grouping, joins. You will use it daily |
| 10 | **course 31** — Extra: C# Essentials | 4 h 31 | LATER | Lines 2 to 9 again, on video. Take it only if one of them stayed unclear |
| 11 | **b1 ch7** — Packaging and Distributing .NET Types | 2 h | DEPTH | NuGet, versioning, publishing a library others consume |
| 12 | **course 23** — SOLID Principles | 1 h 54 | CORE | Five rules that decide whether a codebase is still workable in a year |
| 13 | **course 24** — Clean Architecture | 1 h 18 | CORE | Layers, and which way a reference is allowed to point |
| ◆ | **CHECKPOINT — you can read and write ordinary C#** · *~30 h* | | | Take the library from the last checkpoint and rebuild it behind interfaces, with LINQ over its data and JSON on its edges |
| 14 | **b1 ch12** — Introducing Modern Web Development Using .NET | 2 h | CORE | What ASP.NET Core is and how a web solution is laid out |
| 15 | **course 2, 3** — Getting Started · HTTP | 2 h 45 | CORE | Methods, status codes, headers, the request-and-response pair. Everything below assumes you know it cold |
| 16 | **course 4** — Middleware | 1 h 29 | CORE | The request pipeline. `Program.cs` is a pipeline and nothing about it makes sense until you have seen one built |
| 17 | **course 5** — Routing | 2 h 24 | CORE | How a URL reaches a method |
| 18 | **course 6** — Controllers & IActionResult | 2 h 32 | CORE | Returning data, and the status code that belongs with it |
| 19 | **course 7** — Model Binding and Validations | 3 h 59 | CORE | How a JSON body becomes a C# object, and how a bad one is rejected |
| 20 | **course 12** — Dependency Injection | 2 h 37 | CORE | Services, lifetimes, and why a class asks for what it needs instead of building it |
| 21 | **b1 ch15** — Building and Consuming Web Services | 2 h | DEPTH | The book's shorter pass over lines 17 to 19. Read it as consolidation |
| 22 | **course 15** — xUnit | 6 h | CORE | The largest CORE line here and worth every hour. Line 4 showed you what a test is; this shows you how to write a suite |
| ◆ | **CHECKPOINT — a small API** · *~54 h* | | | A few endpoints over in-memory data, with a test project that covers them. No database yet |
| 23 | **course 22** — Error Handling | 59 min | CORE | Exception middleware, problem details, and errors that cross the wire as data |
| 24 | **course 13** — Environments | 59 min | CORE | Development, staging, production — and why a secret never sits in the file |
| 25 | **course 14** — Configuration & HttpClient | 2 h 49 | CORE | `appsettings.json`, the options pattern, settings supplied at start-up, and calling another service |
| 26 | **course 28** — Angular and CORS | 2 h 36 | CORE | Watch the CORS half. A browser app on one origin calling an API on another is the normal layout |
| 27 | **course 27** — Swagger / OpenAPI | 1 h 15 | DEPTH | An API that describes itself and can be browsed |
| 28 | **course 26** — ASP.NET Core Web API | 2 h 27 | LATER | Lines 17 to 19 built again as one continuous piece. Revision |
| ◆ | **CHECKPOINT — configured and reachable** · *~61 h* | | | The same API, environment-aware, failing cleanly, and called from a page in a browser |
| 29 | **b1 ch10** — Working with Data Using Entity Framework Core | 4 h | CORE | Tables, keys, relationships, migrations — the database thinking under any data layer |
| 30 | **course 18** — EntityFrameworkCore | 6 h 22 | CORE | The ORM in depth: change tracking, relationships, migrations, loading strategies |
| 31 | **b2 ch3** — Model Binding, Validation, and Data Using EF Core | 3 h | DEPTH | Validation in depth, and a second pass over EF Core from a different angle |
| 32 | **course 19** — Advanced Unit Testing: Moq & Repository Pattern | 5 h 48 | DEPTH | Test doubles — proving a service works without a real database behind it |
| ◆ | **CHECKPOINT — backed by a database** · *~71 h* | | | Real tables, migrations you wrote, and the API reading and writing through them |
| 33 | **course 25** — Identity, Authorization, Security | 5 h 03 | CORE | Registration, login, roles, and how a password is actually stored |
| 34 | **course 29** — JWT & Web API Authentication | 4 h 10 | CORE | Tokens, refresh, and an API that checks one on every request |
| 35 | **b2 ch5** — Authentication and Authorization | 2 h | DEPTH | Claims and policies — how a permission rule gets written once and enforced everywhere |
| ◆ | **CHECKPOINT — users** · *~80 h* | | | Register, log in, hold a token, and refuse the request that does not carry one |
| 36 | **course 20** — Logging and Serilog | 2 h 34 | CORE | Structured logging. You will want it the first hour something fails on a server you cannot see |
| 37 | **b2 ch8** — Configuring and Containerizing ASP.NET Core Projects | 3 h | CORE | Docker images for .NET, and the dependency injection chapter done properly |
| 38 | **course 21** — Filters | 7 h 11 | DEPTH | The first two hours carry it: code that runs around an action, so a check is written once |
| 39 | **b2 ch6** — Performance and Scalability Using Caching | 3 h | DEPTH | In-memory and distributed caching, and what may safely be cached |
| 40 | **b2 ch11** — Testing and Debugging Web Services | 3 h | DEPTH | Integration testing — starting the whole API inside a test and calling it |
| 41 | **b2 ch10** — Building Clients for Web Services | 3 h | DEPTH | Typed `HttpClient`s, retries, timeouts, resilience |
| 42 | **course 30** — Minimal API | 1 h 46 | DEPTH | The other way to declare an endpoint. Common in new services and in every modern sample |
| ◆ | **CHECKPOINT — deployable** · *~86 h core* | | | Logged, containerised, integration-tested, and running somewhere that is not your laptop |

---

## Server-rendered UI — a second track

C# draws HTML as well. None of it is needed for an API, and all of it turns up in .NET jobs.
Take the block whole, after the checkpoints above, or when a role asks for it.

| Material | Time | What it gives you |
|---|--:|---|
| **b2 ch1, 2** — intro · MVC | 6 h | The MVC pattern: controllers, views, view models |
| **b2 ch4** — Razor Pages and Bootstrap | 3 h | Page-per-route sites, and styling one |
| **course 8, 9, 10, 11** — Razor Views · Layout · Partial · View Components | 7 h 27 | Writing HTML from C#, and cutting it into reusable pieces |
| **course 17** — Tag Helpers | 2 h 27 | Server-side components inside markup |
| **course 16** — CRUD Operations [MVC] | 2 h 56 | The four operations end to end with views |
| **b1 ch13** — Building Websites Using ASP.NET Core | 3 h | Blazor static server-side rendering |
| **b1 ch14** — Building Interactive Web Components Using Blazor | 3 h | Razor components, `EditForm`, interactivity |
| **b2 ch7** — Web UI Testing Using Playwright | 3 h | Driving a real browser from a test |

## Optional

| Material | Time | What it is |
|---|--:|---|
| **b2 ch12** — OData | 3 h | A query protocol over HTTP. Take it when a system you join speaks it |
| **b2 ch13** — FastEndpoints | 3 h | A third endpoint style, faster to write than controllers |
| **b2 ch9** — Building Web Services Using ASP.NET Core Web API | 3 h | The same ground as lines 17 to 19 |
| **b2 ch14, 15** — Umbraco CMS | 6 h | A .NET content management system |
| **b1 ch16 · Epilogue** | 30 min | Closing pages of book1 |
| **course 32, 33, 34** — Practical Test · Outro · Bonus | 3 min | Closing sections of the course |

## What this material does not cover

book1, book2 and the course leave these out. **book3 and book4 close most of them** — you own both,
so these are no longer gaps, just reading you have not scheduled.

| Gap | Where it actually is |
|---|---|
| **Concurrency** — `async`/`await`, `Task`, thread safety | **b3 ch9** — Multitasking and Concurrency |
| **SQL itself** — joins, indexes, query plans | **b4 ch7** — Managing Relational Data Using SQL |
| **Background work** — hosted services, queues, retries | **b4 ch11** — Caching, Queuing, and Resilient Background Services |
| **Real-time** — SignalR, gRPC | **b4 ch12** (SignalR) · **b4 ch14** (gRPC) |
| **Observability past logging** — tracing, metrics | **b3 ch5** — Logging, Tracing, and Metrics for Observability |
| **Performance work** — profiling, BenchmarkDotNet | **b3 ch13** — Benchmarking Performance, Load, and Stress Testing |
| **Design** — patterns, domain modelling, architecture | **b3 ch17** (patterns) · **b3 ch18** (solution architecture) |
| **Delivery** — git in earnest | **b3 ch3** — Source Code Management Using Git |
| **Security past login** — cryptography, security testing | **b3 ch8** (cryptography) · **b3 ch12** (integration and security testing) |

Also in book3, and better than the course lines they duplicate:

| Map line | Book chapter |
|:--:|---|
| 20 — course 12, Dependency Injection | **b3 ch10** — DI, Containers, and Service Lifetime |
| 12 — course 23, SOLID | **b3 ch17** — Design Patterns and Principles |
| 13 — course 24, Clean Architecture | **b3 ch18** — Software and Solution Architecture Foundations |
| 22 — course 15, xUnit | **b3 ch11** (unit testing and mocking) · **b3 ch12** (integration) |
| 32 — course 19, Moq | **b3 ch11** — Unit Testing and Mocking |
| 37 — b2 ch8, containerizing | **b3 ch15** — Containerization Using Docker |

Still not covered anywhere you own: **Dapper and micro-ORMs**, and **messaging brokers** —
RabbitMQ and Azure Service Bus — beyond the queuing section in b4 ch11.

## How to know a line landed

Close the book and answer these out loud, without looking anything up. A line you cannot answer
is the line to go back to — not the next four.

- **The language:** What is the difference between a `class` and a `record`? When does `struct`
  earn its place? What does `async` change about the method that returns?
- **Design:** Why may a lower layer not reference an upper one? What breaks the first time it does?
- **The pipeline:** Name the middleware between a request arriving and your action method running.
  Which order matters, and why?
- **Dependency injection:** Singleton, scoped, transient — what goes wrong when a singleton holds
  a scoped service?
- **Data:** What does a migration do to a database that already has rows in it?
- **Auth:** What is inside a JWT, who can read it, and what stops someone editing it?
- **Tests:** Given a service that calls a database, how do you test it without one?
