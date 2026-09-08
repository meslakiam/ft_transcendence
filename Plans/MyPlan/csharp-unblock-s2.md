# What to learn before video 12

Common core lectures 12, 13 and 14 are the first real C# in the course. Everything before them was
command lines and file layout.

You are **C — frontend core**. Budget: **~38 h, then stop.** Your ceiling on
[csharp-learning-map.md](csharp-learning-map.md) is its *ordinary C#* checkpoint, plus four lines
pulled forward.

**⚑ = nothing you own covers it.**

| | Book |
|---|---|
| **b1** | *C# 14 and .NET 10* |
| **b2** | *Real-World Web Development Using .NET* |
| **b3** | *Tools and Skills for .NET 10*, 2nd ed |
| **b4** | *Apps and Services with .NET 10*, 3rd ed |

---

## Where you stalled

`API/Controllers/ProductsController.cs` — signature written, body empty.

```csharp
public async Task<ActionResult<IEnumerable<Product>>> GetProducts([FromServices] StoreContext context)
```

Nine unfamiliar ideas in one line. Not a comprehension failure — a missing 20 hours.

| In your code | Map line |
|---|:--:|
| `required string Name { get; set; }`, `decimal` vs `string` | **2** |
| `StoreContext(DbContextOptions options) : DbContext(options)` | 5 |
| `Product : BaseEntity`, `override`/`base OnModelCreating` | 5, 6 |
| `IEnumerable<Product>`, `<T>`, `IEntityTypeConfiguration<Product>` | **6** |
| `opt => opt.UseSqlServer(...)`, `p => p.Price` | 4, 9 |
| `async`, `await`, `Task<T>` | b3 ch9 |
| `[FromServices]`, `builder.Services.AddDbContext<StoreContext>(...)` | **20** |
| `StoreContext`, `DbSet<Product>`, migrations | 29 |
| the body of `GetProducts` — `ToListAsync()` | 9, 29 |
| `ActionResult<T>`, `[HttpGet]`, `[ApiController]` | 17, 18 |
| `Program.cs`, top to bottom | 16 |
| `Core` cannot reference `Infrastructure` | 13 |

Three carry most of it: **2**, **6**, **20**.

---

## The 38 hours

### The language — 18 h

| Map line | Chapter | Time |
|:--:|---|--:|
| 1 | b1 ch1 — Hello, C#! | 2 h |
| 2 | b1 ch2 — Speaking C# | 3 h |
| 3 | b1 ch3 — Flow, Types, Exceptions | 3 h |
| 4 | b1 ch4 — Functions | 3 h |
| 5 | b1 ch5 — OOP | 3 h |
| 6 | b1 ch6 — Interfaces & Inheritance | 4 h |

In order. Line 6 does not land without 5, and 5 does not land without 2. Take the map's ◆ checkpoint
after line 5.

### Async — 4 h

b1 p5 says *multitasking and concurrency* lives in a companion book. That book is **b3**, on your disk.

- **b3 ch9 — Multitasking and Concurrency**, p343–382
  - processes, threads, tasks — 343 · running tasks asynchronously — 347
  - synchronizing shared resources — 363 · **understanding async and await — 372**
- **b2 ch3, p162** — *Making controller action methods asynchronous*. 20 min, and it is exactly your
  case: why `GetProducts` is `async`

Straight after line 6. The map calls for "a dedicated week from the .NET docs" — it turns out to be
forty pages you already have.

### Enough to write the controller — 13 h

| Map line | Chapter | Time |
|:--:|---|--:|
| 7 | b1 ch8 — Common .NET Types | 3 h |
| 9 | b1 ch11 — LINQ | 3 h |
| 20 | course 12 — Dependency Injection | 2 h 37 |
| 29 | b1 ch10 — EF Core | 4 h |

**Lines 20 and 29 are pulled forward.** In map order you reach them in November; S2 needs them now.

For line 20, **b3 ch10** goes deeper — see *Special cases of DI with ASP.NET Core*, p406.
For line 29, `Learn/EF_CORE_MIGRATIONS_GUIDE.md` covers the migration half — reread it after ch10.

### For the defense — 3 h

| Map line | Course | Book instead |
|:--:|---|---|
| 12 | course 23 — SOLID, 1 h 54 | b3 ch17 — Design Patterns and Principles |
| 13 | course 24 — Clean Architecture, 1 h 18 | b3 ch18 — Solution Architecture Foundations |

Skippable for code, not for the evaluation. The evaluator asks every member to explain the backend
and the database. Line 13 answers *why three projects, and why can't `Core` see `Infrastructure`?*

---

## What you do not take

| Map line | Whose |
|---|---|
| 22 — xUnit, 6 h | A, B |
| 30 — course 18, EF Core, 6 h 22 | A |
| 32 — Moq & Repository, 5 h 48 | A |
| 33, 34 — Identity, JWT, 9 h | B |
| 36–42 — logging, Docker, filters, caching | A, B, E |
| Server-rendered UI — MVC, Razor, Blazor | nobody |

---

## Later, not now

Your **Real-time features (SignalR) — Major, 2 pts** has a chapter after all:

- **b4 ch12 — Broadcasting Real-Time Communication Using SignalR**, p561–588. Hub design, method
  signatures, streaming. The client is JavaScript, not Angular, but the server half and the ideas
  behind your ⚑ *reconnection and disconnect handling* are here.

Read it before S18 lectures 207–208 — not before S7.

⚑ **RTL — Minor, 1 pt** stays yours alone. b4 ch6 is .NET cultures and localization, which serves
D's *3 languages* module, not your CSS direction mirroring. Nothing you own covers RTL layout.

---

## Then leave

[frontend-learning-map.md](frontend-learning-map.md) — JS section 3 lecture 38, TypeScript not
started, Angular 2 of 9. Roughly 3 h into an 83 h track.

[Modules.md](../ft_transcendence/Plans/Modules.md) — 26 items and 4 module points on you, 10 of them
⚑ with no lecture behind them: SignalR reconnection, presence, notification centre, RTL mirroring,
responsive layouts, custom Tailwind theme.

Run the C# beside the front-end map, never instead of it. When the 38 h are done, C# drops to zero
until A or B needs a reviewer.

Rewatch 12, 13, 14 — not 15. Then finish S2 and go to **S7 — Angular Setup**.
