# The course — who watches what

Find your letter in [TEAM_PLAN.md](TEAM_PLAN.md), then read your block below. The day each block is watched is in [Modules.md](Modules.md), under "Order of work".

254 lectures exist. You watch between 57 and 94 of them.

## How to watch

**Use the per-section source code.** The course ships a starting snapshot for every section (S1, lecture 4). Download the snapshot for *your* section instead of building from lecture 1. That is how D starts S15 without having built S9–S14.

**Code along in a scratch repo. Then write it again in the team repo, yourself.** Pasted code you cannot explain fails the defense.

**The finished course project is the reference.** Open it when a lecture is unclear, and run it locally to build against its API.

**Log deviations** in `docs/course-deltas.md` — Postgres instead of SQL Server, Docker instead of Azure, `ILike` instead of `Contains`, listings with an owner.

## Nobody watches

| Section | Lectures | Why |
|---|---|---|
| S12 — API Shopping Cart | 8 | Redis cart. We build no cart. |
| S16 — Checkout & Stripe | 24 | No checkout. |
| S17 — Orders | 14 | No orders. |
| S18 — all but 206–208 | 11 | Orders UI and Stripe webhooks. 206–208 are SignalR — B and C watch them. |
| S19 — all but 213, 214, 220, 223 | 9 | Azure portal clicking. We deploy with Docker. E watches the other 4. |
| S20 — Coupon Challenge | 1 | No coupons. |
| S22 — all but 247 | 6 | Redis response cache. 247 is lazy loading — C watches it. |

## Everyone watches these 41

| Section | Lectures | |
|---|---|---|
| S1 — Introduction | 4 | Setup, and where to get the per-section source code |
| S2 — API Basics | 13 | .NET layout, entity, EF, first controller |
| S7 — Angular Setup | 7 | Angular project, HTTPS in dev, Tailwind + Material |
| S8 — Angular Basics | 11 | Components, HTTP, observables, TypeScript, zoneless |
| S10 — Angular Routing | 6 | Routes, route params |

S2 lectures 10–11 install SQL Server. Skip those two steps and use A's Postgres setup instead.

**Why everyone:** the evaluator asks *each* member to explain the frontend, the backend and the database, and asks two different members to explain the whole project. A DevOps person who cannot explain a component costs the team points.

---

## A — 85 lectures

| Section | Lectures | |
|---|---|---|
| S23 + S24 | 6 | **Watch first.** Pin the versions before anyone starts. |
| Common core | 41 | |
| S3 — API Architecture | 10 | Repository pattern, seeding, filtering, sorting |
| S6 — Error handling | 6 | Exception middleware, validation responses, CORS |
| S4 — Specification pattern | 14 | |
| S5 — Pagination & search | 8 | Use `ILike` where lecture 48 uses `Contains` |

**Backend first.** Watch S2, S3, S6, S4 and S5 before the Angular part of the common core (S7, S8, S10). Those can wait until days 13–20.

**The Public API module has no lectures.** Read the ASP.NET Core docs on rate limiting middleware, custom authentication handlers and OpenAPI.

---

## B — 76 lectures

| Section | Lectures | |
|---|---|---|
| Common core | 41 | |
| S3 — API Architecture | 10 | |
| S6 — Error handling | 6 | |
| S14 — Identity | 12 | Auth, register, user endpoints |
| S21 — lectures 226–231 | 6 | Roles, admin controller. Skip the refund code — there are no orders. |
| S18 — lecture 206 | 1 | SignalR on the API |

**No lectures for:** following, avatar, public profile, admin user CRUD, moderator endpoints, online events, live listing events. That work is invented from scratch.

---

## C — 86 lectures

| Section | Lectures | |
|---|---|---|
| Common core | 41 | |
| S9 — Building the shop UI | 13 | Services, list page, filter dialog, sorting, pagination, search |
| S11 — Errors & loading | 12 | Interceptors, toasts, loading bar, 404 and error pages |
| S13 — Cart & Angular Signals | 17 | Watch for `signal()`, `computed()` and client state. The cart itself is not built. |
| S18 — lectures 207–208 | 2 | SignalR on the client |
| S22 — lecture 247 | 1 | Lazy loading |

---

## D — 94 lectures

| Section | Lectures | |
|---|---|---|
| Common core | 41 | |
| S15 — Identity UI | 18 | Forms, validation, reusable inputs, guards |
| S9 — Building the shop UI | 13 | |
| S11 — Errors & loading | 12 | |
| S21 — lectures 232–241 | 10 | Role directive, admin components, admin guard. The course builds an orders table; D builds a users table the same way. |

**S15 comes before S9 and S11.** D starts with the login and register forms. By the time D watches S9 and S11, C has built that part in the team repo — watch them to understand it, not to build it again.

**OAuth has no lectures.**

---

## E — 57 lectures, plus the work no lecture covers

| Section | Lectures | |
|---|---|---|
| Common core | 41 | |
| S14 — Identity | 12 | 2FA and file access control both sit on Identity |
| S19 — lecture 213 | 1 | Production Angular build |
| S19 — lecture 214 | 1 | Serving the .NET app, prod config |
| S19 — lecture 220 | 1 | Continuous integration |
| S19 — lecture 223 | 1 | Building both parts in a pipeline |

You build these without the course:

- `Dockerfile` for the API; `Dockerfile` for the Angular build + nginx
- `docker-compose.yml` — api, client, postgres, backup — running with **one command**
- **HTTPS** — nginx reverse proxy, self-signed cert, serving the Angular build and proxying `/api`
- `.env` in `.gitignore`, `.env.example` committed
- GitHub Actions building both projects on every push
- File upload, health checks, backups and restore, 2FA

**Practice on the finished course project first.** Write the Dockerfiles and the nginx config for it during days 4–12, then move the same files to the team repo.

Fewest lectures, most unassisted work.

---

## Load

| Person | Lectures | Share of the course |
|---|---|---|
| A | 85 | 33% |
| B | 76 | 30% |
| C | 86 | 34% |
| D | 94 | 37% |
| E | 57 + Docker | 22% |
