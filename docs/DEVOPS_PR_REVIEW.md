# DevOps PR review — what it needs before merge

Branch `DevOps` → `main` · 8 commits · 59 files.

Checked against four things:

- the subject: `ft_transcendence` v21.2 (mandatory part + modules)
- the course: E-commerce .NET + Angular ("skinet"), as mapped in `Plans/MyPlan/E-commerce-Section-Prerequisites.md`
- the team plan: [TEAM_PLAN.md](TEAM_PLAN.md), [TRANSCENDENCE.md](TRANSCENDENCE.md), [COURSE.md](COURSE.md), [Modules.md](Modules.md)
- the `FrontendCoreLearn` branch, folder `src/` (course Section 2 code)

Every "verified" item below was run against the stack started with this branch (`make`, ports `8081`/`8443` from `.env.example`).

## Contents

1. [Summary](#1-summary)
2. [Must fix before merge](#2-must-fix-before-merge)
3. [Should fix in this PR](#3-should-fix-in-this-pr)
4. [Can wait — open issues for these](#4-can-wait--open-issues-for-these)
5. [Compared with the course](#5-compared-with-the-course)
6. [Compared with FrontendCoreLearn `src/`](#6-compared-with-frontendcorelearn-src)
7. [Compared with the subject](#7-compared-with-the-subject)
8. [Is this a microservice backend?](#8-is-this-a-microservice-backend)
9. [How a microservice backend would look](#9-how-a-microservice-backend-would-look)
10. [Test checklist for the reviewer](#10-test-checklist-for-the-reviewer)
11. [Merge plan](#11-merge-plan)

---

## 1. Summary

The infrastructure is good work. Once running, these work (verified):

| Check | Result |
|---|---|
| `mssql`, `redis`, `api`, `nginx` | all `healthy` |
| `ef-update`, `client` | `Exited (0)` |
| `https://localhost:8443/health` | `Healthy` (checks SQL Server + Redis) |
| `http://localhost:8081/` | `301` → `https://localhost:8443/` |
| API on plain HTTP from the host | not reachable — correct, the subject wants HTTPS only |
| Git history | no `.env` or secret file ever committed |

Four things block the merge:

1. `make` fails on a fresh clone: no `.env`.
2. `make` fails on school machines: `mkcert -install` needs `sudo`.
3. The docs and the code disagree on the database: PostgreSQL vs SQL Server.
4. The docs give commands that fail and describe a game the project does not have.

There is no API to test yet ([2.3](#23-there-is-no-api-to-test)). That does not block this PR: `BackendFeutures` has it and merges right after. Order: [section 11](#11-merge-plan).

---

## 2. Must fix before merge

### 2.1 `make` fails on a fresh clone — `.env` is never created

The `Makefile` does not copy `.env.example` to `.env`. `docker-compose.yml` needs `.env` (`env_file: .env` and `${API_ENVIRONMENT}` …).

Verified, compose without `.env`:

```text
env file .../.env not found: stat .../.env: no such file or directory
exit=14
```

The subject asks for "run with a single command". The team plan says a manual step loses all bonus points.

Fix — make `.env` a file target, so it is created only when missing and never overwrites local edits:

```make
up: .env secrets
	docker compose up -d --build

.env:
	cp .env.example .env
```

`BackendFeutures` already has a correct version of this (`env:` with `if [ ! -f .env ]`). Take either one.

> `FrontendCoreLearn/src/Makefile` has `env: cp .env.example .env`. Do not copy that one: it overwrites `.env` every time.

### 2.2 `make` fails on school machines — `mkcert -install` needs `sudo`

`gen-secrets.sh` runs `mkcert -install`. On Linux that writes to the system trust store with `sudo`. No `sudo` → the command fails → `set -e` stops the script → `make` stops.

Trusting the CA is optional. Without it, HTTPS still works; the browser shows a warning once.

Fix — try the user-level store only, and never fail:

```sh
install_mkcert

# Trust the local CA only in the browser store (no sudo).
# If that fails, HTTPS still works; the browser warns once.
TRUST_STORES=nss mkcert -install \
    || echo "warning: local CA not trusted, accept the browser warning once" >&2
```

Also pin the download URL. `releases/latest/download/mkcert-v1.4.4-…` breaks on the day mkcert publishes a new release:

```sh
"https://github.com/FiloSottile/mkcert/releases/download/v1.4.4/mkcert-v1.4.4-$platform-$architecture"
```

Update the README and `docs/` lines that say the script "installs its local trust root".

### 2.3 There is no API to test

`backend/API` has no controller. `Core` and `Infrastructure` hold only `Class1` placeholders. The migration creates no table.

Verified:

```text
GET https://localhost:8443/api/products        → 404
GET https://localhost:8443/api/openapi/v1.json → 404
```

Nobody can check that the full path browser → nginx → API → SQL Server works with real data. That is the "walking skeleton" from [TRANSCENDENCE.md](TRANSCENDENCE.md#team-rules).

Fix — not in this PR. B's branch `BackendFeutures` already has course Section 2 in `backend/`, the same layout as this PR:

| In `BackendFeutures` | Replaces in this PR |
|---|---|
| `Core/Entities/BaseEntity.cs`, `Core/Entities/Product.cs` | `Core/Class1.cs` |
| `Infrastructure/Config/ProductConfiguration.cs` | — |
| `Infrastructure/Data/StoreContext.cs` | `AppDbContext` in `Infrastructure/Class1.cs` |
| `API/Controllers/ProductsController.cs` + `API.http` with product requests | — |
| `Migrations/20260924101131_InitialCreate*` with the `Products` table | the empty `20260922115341_InitialCreate*` |

Merge it right after this PR ([section 11](#11-merge-plan)).

- Keep one `InitialCreate`: B's. The team rule is "migrations only from A", so A reviews it.
- Everyone runs `make fclean` once after that merge, because the old empty migration is in their database volume.

`FrontendCoreLearn/src` has the same Section 2 code, but it is a learning branch; do not merge it.

To see the API docs through nginx, map OpenAPI under `/api/`. nginx only forwards `/api/` and `/health`:

```csharp
app.MapOpenApi("/api/openapi/{documentName}.json");
```

`API_ENVIRONMENT=Production` hides it today (`MapOpenApi` only runs in Development). A owns the public API module, which needs documentation anyway.

### 2.4 Database: the docs say PostgreSQL, the code says SQL Server

| File | Says |
|---|---|
| [TEAM_PLAN.md](TEAM_PLAN.md) | "**Decided:** … PostgreSQL" |
| [TRANSCENDENCE.md](TRANSCENDENCE.md) | Postgres setup steps, `postgres:17-alpine`, `ILike`, `DateTime.UtcNow` |
| [COURSE.md](COURSE.md) | "Skip [S2 lectures 10–11] and use A's Postgres setup" |
| [Modules.md](Modules.md) | "PostgreSQL setup — Npgsql provider" |
| `STACK_VERSIONS.md`, `README.md`, all code | SQL Server 2025 |

The team must pick one and fix the other side in this PR.

| | SQL Server | PostgreSQL |
|---|---|---|
| Course match | same as the videos, no surprises | `Contains` → `ILike`, `DateTime.Now` throws, sort order differs |
| Already working | yes, this PR | no |
| Image size | ~1.7 GB, needs 2 GB RAM | ~0.3 GB |
| Apple Silicon | x86_64 only (emulated) | native |

Recommendation: keep SQL Server, since it works now and matches the course 1:1, and update the four docs. If any team member uses an Apple Silicon Mac, check that first.

### 2.5 The docs do not match the project

| Where | Says | Reality (verified) |
|---|---|---|
| `README.md:285`, `DEVOPS_MICROSERVICES_BACKEND_REPORT.md:597` | `curl http://localhost:8080/health` | `Connection refused`: compose uses `expose`, not `ports` |
| `README.md:288`, `services/API_SERVICE.md:43`, report `:206` | "The API is published to the host on port 8080" | only nginx is published |
| `README.md:31-32`, `:126`, `:131` | `Modules.md`, `project_folder_structure.md` at the root | both are in `docs/`; this PR deletes the root `Modules.md` |
| report `:561` | "not implemented: API gateway or nginx routing" | nginx routing is implemented |
Use `curl -k https://localhost:8443/health` (port from `.env`). Keep the API unpublished: the subject wants every browser-to-backend connection on HTTPS.

The docs also describe a **game**. The project is a marketplace on the course's e-commerce domain ([TRANSCENDENCE.md](TRANSCENDENCE.md#what-we-build)), and nothing in [Modules.md](Modules.md) is a game. All five lines come from this PR; `main` has none:

| Where | Says | Replace with (from [Modules.md](Modules.md)) |
|---|---|---|
| `README.md:247` | "entity sets such as users, games, or other…" | users, products, orders, chat messages, coupons |
| `README.md:343` | "authentication, file management, and game or user-related services" | remove; see [section 8](#8-is-this-a-microservice-backend) |
| `README.md:357` | `├── Game service` (in "Planned Microservice Evolution") | remove the diagram, or use the one in [9.1](#91-the-services) |
| `DEVOPS_MICROSERVICES_BACKEND_REPORT.md:564` | "Independent Auth, Game, File, or other domain services" | remove; microservices are not in the plan ([section 8](#8-is-this-a-microservice-backend)) |
| `services/MSSQL_SERVICE.md:15` | "such as users, games, profiles, orders…" | users, profiles, products, orders |

---

## 3. Should fix in this PR

### 3.1 SignalR has no route through nginx

The course maps the hub at `/hub/notifications` (S18). nginx forwards only `/api/` and `/health`. Everything else goes to the Angular `index.html`.

Verified:

```text
GET https://localhost:8443/hub/notifications → <!doctype html> … (Angular page)
```

The real-time module (C), chat (D) and notifications (A + C) all depend on it. Fix:

```nginx
http {
    map $http_upgrade $connection_upgrade {
        default upgrade;
        ''      close;
    }

    # inside the 443 server
    location /hub/ {
        proxy_pass http://api_backend;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto https;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection $connection_upgrade;
        proxy_read_timeout 1h;
    }
}
```

In `location /api/`, also replace `Connection "upgrade"` with `Connection $connection_upgrade`. A fixed `"upgrade"` is sent on every normal request.

### 3.2 The API does not know it is behind HTTPS

nginx sends `X-Forwarded-Proto https`, but the API never reads it. The API sees `http://`. That breaks things later:

- OAuth (D): the callback URL is built from the request scheme → `http://…` → the provider rejects it.
- Identity cookies (B, S14) and redirects use the wrong scheme.

Fix — one line in `docker-compose.yml`, service `api`:

```yaml
ASPNETCORE_FORWARDEDHEADERS_ENABLED: "true"
```

### 3.3 A password is written in the code

`backend/Infrastructure/AppDbContextFactory.cs:13`:

```text
...User Id=sa;Password=LocalDevelopmentOnly!123;...
```

It is only a dev fallback, but an evaluator searching for `Password=` finds it. The team plan says "a credential found anywhere in git history is immediate failure".

Fix — make the factory build the connection the same way as `Program.cs` (read `DB_SA_PASSWORD_FILE` and `DB_*`), with no password literal. `dotnet ef migrations add` does not connect to the database, so it does not need a real password. If `ef-update` stays ([3.6](#36-ef-update-is-not-needed--migrate-from-the-api-as-the-course-does)), it can then run without `--connection "...Password=$(cat ...)"` on the command line.

### 3.4 There is no development loop

Everything runs only inside Docker. SQL Server and Redis are not reachable from the host. The course loop is `dotnet watch` for the API and `ng serve` for Angular. Here, every code change means `docker compose up --build` (SDK image, `npm ci`).

Fix — a dev-only override that publishes the database ports on `127.0.0.1` only. The main compose file stays HTTPS-only.

`docker-compose.dev.yml`:

```yaml
services:
  mssql:
    ports: ["127.0.0.1:1433:1433"]
  redis:
    ports: ["127.0.0.1:6379:6379"]
```

`Makefile` (same idea as `up-sql` / `watch` / `ef_*` in `FrontendCoreLearn/src/Makefile`):

```make
dev-db: .env secrets
	docker compose -f docker-compose.yml -f docker-compose.dev.yml up -d --wait mssql redis

watch:
	dotnet watch --project backend/API/API.csproj
```

`backend/API/Properties/launchSettings.json` then needs `DB_SERVER=localhost,1433`, `REDIS_CONNECTION=localhost:6379` and `DB_SA_PASSWORD_FILE` pointing at `secrets/db_sa_password`.

For Angular, a `client/proxy.conf.json` lets `ng serve` call the API through nginx with no CORS:

```json
{
  "/api": { "target": "https://localhost:8443", "secure": false },
  "/hub": { "target": "https://localhost:8443", "secure": false, "ws": true }
}
```

with `"proxyConfig": "proxy.conf.json"` under `serve.options` in `angular.json`.

### 3.5 Small cleanups

| File | Problem | Fix |
|---|---|---|
| `.env.example` | `CONNECTION_STRING_FILE` is used by nothing | remove |
| `.env.example` + compose | `ACCEPT_EULA`, `MSSQL_PID`, `DB_SA_PASSWORD_FILE` set in both | keep one place |
| `docker-compose.yml:16-17` | `DB_SA_PASSWORD_FILE` (read by `init.sh`) and `MSSQL_SA_PASSWORD_FILE` (read by `sqlservr`) do the same job | keep one: either `init.sh` or the official variable |
| `Infrastructure/Class1.cs` | holds `AppDbContext` plus an empty `Class1` | one file per class; delete both `Class1` |
| `API/API.http` | calls `localhost:5215/weatherforecast` | `https://localhost:8443/health`, `/api/products` |
| `API/Dockerfile` | `COPY . .` before `restore` → every code change downloads packages again | copy the `.csproj` files first, then restore, then the code (as in `FrontendCoreLearn/src/Dockerfile`) |
| `client/certs/.gitkeep` | nothing uses it | remove, or use it for `ng serve` certs |

### 3.6 `ef-update` is not needed — migrate from the API, as the course does

Migrations have two steps:

| Step | When | Who |
|---|---|---|
| Create a migration (`dotnet ef migrations add`) | during development, before deployment | A, on a dev machine; the files are committed |
| Apply migrations (`database update`) | when the stack starts | must run on every machine |

Applying cannot happen before deployment. Every machine (each teammate's, and the evaluator's) starts from an empty `mssql-data` volume. The database exists only after `make` starts it. So something must apply the migrations at startup; the only question is what.

What `ef-update` costs (verified):

| | `ef-update` | `api` |
|---|---|---|
| Image size | **1.51 GB** (full .NET SDK + `dotnet-ef`) | 321 MB |
| Build | the whole backend a second time on every `make` | — |
| Extra parts | 1 Dockerfile, 1 compose service, 1 doc, password on the command line | — |

The reasons in [services/EF_UPDATE_SERVICE.md](services/EF_UPDATE_SERVICE.md), checked:

| Reason given | Check |
|---|---|
| "Multiple API replicas do not all try to migrate at once" | there is one API. Also, EF Core 9+ takes an exclusive lock; the `ef-update` log shows `Acquiring an exclusive lock for migration application` |
| "Database changes remain visible in source-controlled migration files" | true whoever applies them |
| "Migration failures are separate from API failures" / "logs clearly show…" | the API log shows a failed migration too; with `throw;` the API stops and is marked unhealthy |

Fix — do what course S3 does. In `Program.cs`, after `var app = builder.Build();`:

```csharp
try
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<StoreContext>();
    await context.Database.MigrateAsync();
    await StoreContextSeed.SeedAsync(context);   // arrives with S3
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "Database migration or seeding failed");
    throw;
}
```

Then delete `backend/ef-update/`, the `ef-update` service, `api.depends_on.ef-update`, and `docs/services/EF_UPDATE_SERVICE.md`, and update the README and the report.

> Microsoft's docs advise against applying migrations at app startup for *production* databases: several instances, DDL rights, no review of the SQL. Here there is one instance, a fresh database on every machine, and the app already connects as `sa`.
>
> If the team still wants a separate step, use an EF *migrations bundle* (`dotnet ef migrations bundle`). Build it in the API Dockerfile's build stage and run it from the small runtime image. You keep the separation without the 1.5 GB SDK image.

---

## 4. Can wait — open issues for these

These are not this PR's job, but nothing tracks them yet.

| Item | Owner | Why it matters |
|---|---|---|
| GitHub Actions workflow that builds backend + client on every push | E | in [Modules.md](Modules.md); only the Discord notifier exists |
| Discord workflow builds JSON by string; a `"` in a PR title breaks it | E | notifications silently fail |
| `README.md` in the subject's format: italic first line, Description, Instructions, Resources + AI use, Team, Project Management, Stack, DB schema, Features, Modules, Contributions | E + everyone | the current README is an infrastructure guide; move it to `docs/` |
| Status page, backups, restore / disaster-recovery procedure | E | the health-check module (1 pt) needs all three; only `/health` exists |
| Tailwind + Angular Material | C (S7) | the subject requires a CSS framework |
| Angular 22.2 + TypeScript 6.0 vs the course's Angular 21 | A pins | Material and Tailwind versions follow this choice |
| `docs/course-deltas.md` | A | this PR adds many deltas ([section 5](#5-compared-with-the-course)) |
| `client` copies into the `angular-assets` volume and never deletes old files | E | old hashed bundles pile up; clear the folder before `cp` |
| The app logs in as `sa` | A + E | use a database user with only the rights the app needs |

---

## 5. Compared with the course

| Section | The course does | This PR does | Action |
|---|---|---|---|
| S2 API basics | `StoreContext`, `Product`, `ProductsController`; connection string in `appsettings`; SQL Server in compose; API on the host with `dotnet watch` (`https://localhost:5001`) | `AppDbContext` in `Class1.cs`; no entity, no controller; connection built from env + secret file; API only in Docker | name it `StoreContext` so the videos match; add the S2 code ([2.3](#23-there-is-no-api-to-test)); dev loop ([3.4](#34-there-is-no-development-loop)) |
| S3 architecture | `context.Database.MigrateAsync()` + `StoreContextSeed` at API startup | a separate `ef-update` container runs migrations | remove `ef-update`; migrate + seed in the API, as in the course ([3.6](#36-ef-update-is-not-needed--migrate-from-the-api-as-the-course-does)) |
| S6 errors + CORS | CORS `AllowCredentials` for `https://localhost:4200` | nginx serves client and API from one origin → no CORS needed | CORS only for `ng serve`, or use the proxy file |
| S7 Angular setup | Material + Tailwind 4; mkcert certs in `angular.json` for `ng serve` | default Angular page; no Material, no Tailwind | C does S7 on this client |
| S8 basics | `environment.ts`: dev `https://localhost:5001/api/`, prod `api/` | nginx forwards `/api/` | prod `api/` works as-is; dev via proxy |
| S12 Redis | `ConnectionStrings:Redis`, singleton `IConnectionMultiplexer` | `REDIS_CONNECTION`, singleton + health check | ✅ only the name differs; log it |
| S14 Identity | cookie auth, `MapIdentityApi` under `/api` | — | needs forwarded headers ([3.2](#32-the-api-does-not-know-it-is-behind-https)) |
| S16 Stripe | keys in user-secrets | Docker secret files exist | add Stripe keys as Docker secrets (B + E) |
| S18 SignalR | `MapHub<NotificationHub>("/hub/notifications")` | no `/hub/` route in nginx | [3.1](#31-signalr-has-no-route-through-nginx) |
| S19 publishing | Angular built into `API/wwwroot` + `FallbackController`; GitHub Actions build | nginx serves Angular from a volume; Actions only notify Discord | nginx is the better design for Docker; log the delta; add the build workflow |
| S22 caching | Redis database 1 | Redis present | ✅ |
| S23–S24 versions | .NET 10, Angular 21, Tailwind 4, zoneless | .NET 10, Angular 22.2, TypeScript 6.0, zoneless by default | A decides 21 or 22 |

---

## 6. Compared with FrontendCoreLearn `src/`

| | DevOps PR (`backend/`) | FrontendCoreLearn (`src/`) |
|---|---|---|
| Solution | `Ecommerce.slnx` | `MySkinet.slnx` |
| DbContext | `AppDbContext`, empty | `StoreContext` with `Products` |
| Entities | none | `BaseEntity`, `Product`, `ProductConfiguration` (`decimal(18,2)`) |
| Endpoints | `/health` | `ProductsController`: list, get, create, update, delete (+ template `WeatherForecast`) |
| Migration | empty `InitialCreate` (2026-09-22) | `InitialCreate` with `Products` (2026-09-08) |
| Connection string | built in `Program.cs` from `DB_*` + password file | whole string in a secret file made by the script |
| Migrations run by | `ef-update` service, own Dockerfile | `db-update` target in the same Dockerfile |
| Restore cache | none (`COPY . .` first) | `.csproj` files copied first |
| Host ports | nginx only | `mssql` 1433, `api` 5000 (plain HTTP) |
| Makefile | `up` `down` `clean` `fclean` `re` `secrets` | `up` `up-sql` `watch` `run` `ef_migration` `ef_update` `ef_install` `env` |
| Redis | ✅ + health check | — |
| nginx, HTTPS, client | ✅ | — |

Take from `FrontendCoreLearn`: the `.csproj`-first Dockerfile, the dev Makefile targets. The S2 code comes from `BackendFeutures` instead ([2.3](#23-there-is-no-api-to-test)).

Keep from `DevOps`: nginx + HTTPS, Redis, health checks, no host ports in the main compose file.

Neither branch needs a migration container: the course migrates from the API ([3.6](#36-ef-update-is-not-needed--migrate-from-the-api-as-the-course-does)).

Do not take: `api` on `5000:8080` in the main compose file (plain HTTP), the overwriting `env` target, `WeatherForecast`.

---

## 7. Compared with the subject

Mandatory part — state after this PR:

| Requirement | State | Owner |
|---|---|---|
| Frontend + backend + database | ⚠️ skeleton only: placeholder page, `/health`, no tables | all |
| Docker, one command | ❌ [2.1](#21-make-fails-on-a-fresh-clone--env-is-never-created), [2.2](#22-make-fails-on-school-machines--mkcert--install-needs-sudo) | E |
| HTTPS for every browser → backend connection | ✅ nginx TLS + `301`; API not published | E |
| `.env` ignored, `.env.example` committed | ✅ | E |
| No credentials in git | ⚠️ history clean; one literal password ([3.3](#33-a-password-is-written-in-the-code)) | A + E |
| CSS framework | ❌ not installed | C |
| Database with clear schema and relations | ❌ no tables | A |
| Sign up / log in, hashed + salted passwords | ❌ | B |
| Validation in frontend and backend | ❌ | B + D |
| Privacy Policy + Terms of Service pages | ❌ | D |
| Chrome, no console errors, multi-user | — not testable yet | C |
| README format | ❌ ([section 4](#4-can-wait--open-issues-for-these)) | E + all |

Modules this PR touches ([TRANSCENDENCE.md](TRANSCENDENCE.md#modules--25-points-claimed)):

| Module | State |
|---|---|
| Frameworks, Angular + ASP.NET Core (major, 2) | skeleton in place |
| ORM, EF Core (minor, 1) | wired, no entities |
| Health checks + status page + backups + DR (minor, 1) | only `/health` |

---

## 8. Is this a microservice backend?

**No.** It is one ASP.NET Core API split into layers (`API` → `Infrastructure` → `Core`): a *layered monolith*. That is what the course teaches, and it is a good starting point.

More containers does not mean microservices:

| Container | What it is |
|---|---|
| `api` | the only service with business code, and it has no endpoints yet |
| `mssql`, `redis` | infrastructure (data stores) |
| `nginx` | infrastructure (gateway) |
| `ef-update`, `client` | one-shot jobs (migrations, asset copy) |

The subject's module "Backend as microservices" (DevOps, major, 2 pts) asks for:

- loosely-coupled services with clear interfaces
- REST APIs or message queues between them
- one responsibility per service

None of that exists yet. The report says so itself ("does not claim the entire microservices module is complete"), but its title and the README's "Planned Microservice Evolution" suggest otherwise. Both also plan a game service, and the project has no game ([2.5](#25-the-docs-do-not-match-the-project)).

**The 25 claimed points in [TRANSCENDENCE.md](TRANSCENDENCE.md) do not include this module.** Nothing in the plan needs it.

Fix for this PR: rename the report (for example "DevOps backend infrastructure report"), and remove the five game lines listed in [2.5](#25-the-docs-do-not-match-the-project). Link to the design below if the team wants to keep the idea.

---

## 9. How a microservice backend would look

Built from the owners and features in [Modules.md](Modules.md).

### 9.1 The services

```text
                           Browser (Angular)
                                  │ HTTPS
                                  ▼
        ┌──────────────────── nginx gateway ────────────────────┐
        │  TLS · serves Angular · routes by URL path            │
        └──┬─────────┬──────────┬───────────┬─────────┬─────────┘
           ▼         ▼          ▼           ▼         ▼
       identity   catalog   ordering     social     files      status
           │         │          │           │         │      (polls every
           ▼         ▼          ▼           ▼         ▼       /health)
      IdentityDb CatalogDb  OrderingDb  SocialDb   FilesDb
                  + Redis    + Redis     + Redis   + file volume
                  (cache)    (cart)      (presence)
           │         │          │           │         │
           └─────────┴──── message broker ──┴─────────┘
                    (RabbitMQ, or Redis Streams)
```

| Service | Owner | One responsibility | Data |
|---|---|---|---|
| **gateway** (nginx) | E | TLS, Angular files, routing by path | — |
| **identity** | B, + D (OAuth), + E (2FA) | register, login, logout, OAuth, 2FA, roles, admin user CRUD, profile | `IdentityDb` |
| **catalog** | A | products and listings, seller ownership, search / filter / sort / pagination, cache, public API (API key, rate limit, docs), export / import | `CatalogDb` + Redis cache |
| **ordering** | B, + D (coupons) | cart, checkout, orders, Stripe PaymentIntent + webhook + reconciliation + refunds, coupons + redemption ledger | `OrderingDb` + Redis cart |
| **social** | B, + C (client), + D (UI) | SignalR hub, chat + history, friends, online presence, delivering notifications | `SocialDb` + Redis |
| **files** | E | upload, type / size checks, storage, access control, preview, delete (avatars, product photos) | `FilesDb` + volume |
| **status** | E | status page from every service's `/health`, backup job | — |

nginx routes:

| Path | Service |
|---|---|
| `/api/account/*`, `/api/users/*`, `/api/admin/users/*` | identity |
| `/api/products/*`, `/api/public/*` | catalog |
| `/api/cart/*`, `/api/orders/*`, `/api/payments/*`, `/api/coupons/*`, `/api/webhooks/stripe` | ordering |
| `/api/friends/*`, `/api/chat/*`, `/hub/*` | social |
| `/api/files/*` | files |
| `/status` | status |

### 9.2 The rules that make it microservices

Without these, it is a *distributed monolith*: all the cost, none of the gain.

1. **One database per service.** One SQL Server container is fine, but each service has its own database and its own login. No service reads another service's tables.
2. **No foreign keys across services.** Store the other service's id (`SellerId`, `BuyerId` as strings) and copy what you need. The course's `ProductItemOrdered` (S17) already does this: the order keeps a *snapshot* of name, picture and price.
3. **Each service is a full project:** its own `API/Core/Infrastructure`, Dockerfile, migrations, `/health`, and tests.
4. **Two ways to talk:**
   - **REST** when you need an answer now. Example: ordering asks catalog "what is the price of product 12?" at checkout.
   - **Events** through the broker when something happened. Example: `OrderPaid` → catalog lowers the stock, social sends "item sold".
5. **One login for all services.** The course (S14) uses Identity cookies. A cookie is encrypted with ASP.NET *Data Protection* keys, so every service must share the same key ring: `PersistKeysToStackExchangeRedis` + the same `SetApplicationName`. The other way: identity issues a JWT and the other services check it.
6. **Shared code is only contracts.** A small `Contracts` project holds the event records (`OrderPaid`, `PriceChanged`, …). Never shared entities or a shared DbContext.

### 9.3 Example: a buyer pays

```text
1. Browser ──POST /api/payments──▶ ordering
                                   ordering ──GET /api/products/12──▶ catalog   (REST: price snapshot)
                                   ordering ──create PaymentIntent──▶ Stripe
2. Stripe  ──webhook─────────────▶ ordering   order = Paid
                                   ordering ──OrderPaid──▶ broker
3. broker  ──OrderPaid──▶ catalog  stock - 1  ──StockChanged──▶ broker
4. broker  ──OrderPaid, StockChanged──▶ social ──SignalR──▶ buyer + seller
                                                          ("item sold", live stock)
```

The notification module (A + C) changes too. In the monolith, the EF `SaveChanges` interceptor calls the hub directly. Here, each service's interceptor publishes an event, and only `social` pushes to the browser.

### 9.4 Folder layout

```text
backend/
├── Contracts/                 # event records only
├── Services/
│   ├── Identity/   API/ Core/ Infrastructure/ Dockerfile
│   ├── Catalog/    API/ Core/ Infrastructure/ Dockerfile
│   ├── Ordering/   API/ Core/ Infrastructure/ Dockerfile
│   ├── Social/     API/ Core/ Infrastructure/ Dockerfile
│   └── Files/      API/ Core/ Infrastructure/ Dockerfile
├── Status/
└── Transcendence.slnx
```

### 9.5 What it costs

The course is one API with one `StoreContext`. After the split, these sections no longer match the videos:

| Section | In the course | With microservices |
|---|---|---|
| S14, S21 | users, roles and orders in one database | admin pages call two services |
| S16–S17 | checkout reads cart, products and delivery methods in one transaction | REST calls + snapshots, no shared transaction |
| S18 | webhook updates the order and calls the hub in the same process | webhook → event → social service |
| S22 | one cache | one cache per service |

So A and B rewrite course code in every section after S12. All of that buys 2 points that are not in the plan, inside an 8-week timeline.

### 9.6 Recommendation

- **Do not claim it now.** Keep one API, as the course teaches and as the 25-point plan assumes. It is honest, and evaluators accept a layered monolith.
- **Rename the report** and remove the microservice wording from the README.
- **If the team wants it later,** decide in week 1 and plan the full split. Two small services next to one big API (for example `files` + `status`, which no lecture covers) is a weak claim for "*backend* as microservices".

---

## 10. Test checklist for the reviewer

From an empty folder, on a school machine, without `sudo`:

```sh
git clone <repo> t && cd t && git checkout DevOps
make                                  # must work with no other step

docker compose ps -a                  # api, nginx, mssql, redis: healthy
                                      # client: Exited (0)  (ef-update too, if kept)

curl -k https://localhost:8443/health                     # Healthy
curl -k https://localhost:8443/api/products               # 200 + JSON (after 2.3)
curl -s -o /dev/null -w '%{http_code}\n' http://localhost:8081/   # 301
curl -k https://localhost:8443/hub/notifications          # not the Angular page (after 3.1)

git grep -n "Password=" -- ':!*.md'   # no literal password (after 3.3)
make fclean && make                   # works a second time
```

---

## 11. Merge plan

Three branches rebuilt the same starting files from `main`:

| Branch | Owner | Touches |
|---|---|---|
| `DevOps` (this PR) | E | compose, nginx, Makefile, secrets, `backend/` skeleton, `client/` placeholder + Dockerfile |
| `BackendFeutures` | B | `backend/` (course S2), compose, Makefile, `gen-secrets.sh`, `.env.example` |
| `role-d/frontend` | D | `client/` (Angular 22, Material, Tailwind 3.4, Transloco, header, footer, login, register) |

Merge them one at a time, each rebased on the new `main`, so every conflict is solved once.

| Step | Branch | Before merging |
|---|---|---|
| 1 | `DevOps` | Makefile `.env` ([2.1](#21-make-fails-on-a-fresh-clone--env-is-never-created)), `mkcert -install` ([2.2](#22-make-fails-on-school-machines--mkcert--install-needs-sudo)), password literal ([3.3](#33-a-password-is-written-in-the-code)). The team says SQL Server or PostgreSQL ([2.4](#24-database-the-docs-say-postgresql-the-code-says-sql-server)). In the README, fix only the lines these changes touch: start with `make`, the mkcert trust root, `curl -k https://localhost:8443/health` |
| 2 | `BackendFeutures` | Keep B's `StoreContext`, `Product`, `ProductsController` and migration; delete `AppDbContext` and the empty migration. `Program.cs` = B's controllers + this PR's health checks and Redis. Pick one connection-string method: B's `connection_string` secret, or this PR's `DB_*` + password file. Move `1433:1433` to the dev override on `127.0.0.1` ([3.4](#34-there-is-no-development-loop)). Do not publish the API port. |
| 3 | `role-d/frontend` | Take D's `client/` source; keep this PR's `client/Dockerfile`, `asset-entrypoint.sh`, `.dockerignore`. **Fix the build path:** D's Angular project is named `client`, so the build writes `dist/client/browser`, but `client/Dockerfile` copies `dist/transcendence-client/browser` → the image build fails. Decide Tailwind 3.4 (D) or 4 (course S7, S23). |
| 4 | small follow-up PRs | nginx `/hub/` ([3.1](#31-signalr-has-no-route-through-nginx)), forwarded headers ([3.2](#32-the-api-does-not-know-it-is-behind-https)), dev loop ([3.4](#34-there-is-no-development-loop)), `ef-update` ([3.6](#36-ef-update-is-not-needed--migrate-from-the-api-as-the-course-does)) — before SignalR, Identity and OAuth work starts |
| later | README in the subject's format | the full rewrite, the game lines ([2.5](#25-the-docs-do-not-match-the-project)), the report name ([section 8](#8-is-this-a-microservice-backend)) — E + everyone ([section 4](#4-can-wait--open-issues-for-these)) |

After step 3, everyone runs `make fclean && make` once and starts new work from `main`.

`FrontendCoreLearn` is a learning branch (`Learn/`, `Plans/`, a copy of course code in `src/`). It is not merged.
