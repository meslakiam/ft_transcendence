# ft_transcendence — marketplace

A marketplace built with Angular and one ASP.NET Core backend, using Entity
Framework Core, SQL Server, Redis, Docker Compose, and nginx.

The backend is a single layered application, not a microservices architecture.
API, Core, and Infrastructure are projects within the same application. SQL
Server, Redis, nginx, the frontend asset builder, and the migration job run in
separate containers to support that application.

The repository currently provides the deployment foundation, an Angular shell,
a product catalog API backed by EF Core and SQL Server, Redis connectivity and
health checks, and an initial migration containing the `Products` table.
Authentication, the Redis-backed cart, orders/payments, and the remaining
business screens are still planned.

## Start on a school machine

Requirements: Docker with Compose access, Make, and OpenSSL. Startup requires no
sudo, mkcert installation, system trust-store changes, or host Node installation.
The optional API test harness does require host Node.js and Postman CLI; see
[API tests](#api-tests).

From the repository root:

```sh
make up
docker compose ps -a
curl --fail --cacert secrets/certs/dev.crt https://localhost:8443/health
```

`make up` copies `.env.example` to `.env` if `.env` is missing, generates missing
secrets/certificates, and starts the stack. Use `make up-build` after changing
code or Dockerfiles so the images are rebuilt. Existing `.env` values and
secrets are preserved. Template defaults are HTTP `8081` and HTTPS `8443`; use
your configured ports if you changed `.env`.

Open `https://localhost:8443` for the Angular shell. OpenSSL generates a
self-signed development certificate for `localhost` and `127.0.0.1`.
Accept the local certificate in the browser when prompted. The curl example
explicitly trusts the generated certificate without modifying system trust.
Existing certificates are reused; replace them explicitly with:

```sh
./gen-secrets.sh --regenerate-certs
```

The API listens inside Compose on port `8080`; it is reached from the host
through nginx. SQL Server and Redis also remain internal. The `client` asset
builder and `ef-update` migration job should finish with `Exited (0)`.

## Make commands

| Command | Purpose |
| --- | --- |
| `make` / `make up` | Create missing `.env` and secrets, then start the stack. |
| `make up-build` | Rebuild images, then start the stack. |
| `make env` | Copy `.env.example` to `.env` only when missing. |
| `make secrets` | Prepare `.env`, then generate missing secrets/certificates and repair their permissions. |
| `make test` | Start the stack, run every active Postman section, and open the HTML report. |
| `make test section=1` | Run one section by its id, slug, or short name. |
| `make test-only` | Run the tests against an already-running stack (no `up`/health wait). |
| `make test-sections` | List active and future sections with their request counts. |
| `make test-report` | Open the latest generated HTML report. |
| `make test-clean` | Remove generated reports and temporary test files. |
| `make down` / `make clean` | Stop and remove containers; preserve data volumes and secrets. |
| `make fclean` | Remove containers, data volumes, local images, and generated secrets. |
| `make re` | Fully reset local data/secrets and start again. |

`make fclean` and `make re` delete local database and Redis data. Set
`OPEN=0` to stop `make test` from opening the report automatically.

## API tests

The API checks are Postman v3 collections under
[`postman/collections/Marketplace/`](postman/collections/Marketplace). Each
section is a folder whose `.resources/definition.yaml` keeps the
human-readable display name; the folder itself is a short slug such as
`section-02-api-basics`.

```sh
make test-sections          # list section ids, state, and request counts
make test section=1         # health plus products/brands/types smoke checks
make test section 1         # same, with space-separated Make goals
make test section=3         # Section 3 - Architecture
make test                   # every active section, then open the report
make test-only section=6    # run against the stack already running
make test section=14        # force a future section to run
```

Section numbers follow the course sections (`S2`–`S22`). `Section 1 - Smoke
Tests` is an additional fast check for health, products, brands, and types.
Sections 1–6 and 12 are active; sections 14, 16, 17, 20, 21, and 22 are marked
`enabled: false` because their features are not implemented yet. They are
skipped by default and run with a warning when selected explicitly. A section
can also be selected by slug or short name:

```sh
make test section=section-14-identity
make test section=api-basics
```

The runner writes a standalone visual report to
[`postman/reports/latest.html`](postman/reports/latest.html) and the same data
as JSON to `postman/reports/latest.json`. The report has pass/fail badges,
response
codes, timings, request/response bodies, assertion results, and filters for
failures, slow requests, and expected errors. It opens automatically when a
graphical session is available.

Expected error responses belong in
[`postman/tools/expectations.json`](postman/tools/expectations.json); any request not
listed there must return `2xx` or `3xx`. This keeps intentional error tests
(for example `GET /api/products/999999` returning `404`) separate from real
regressions. Active sections also inherit a folder-level success/time
assertion; catalog sections additionally assert that the response is JSON.

Tests need two host tools that the stack itself does not use:

- **Node.js 18+** to run `postman/tools/run-api-tests.mjs`.
- **Postman CLI** (`postman`, v1.75+): install it from
  <https://www.postman.com/downloads/postman-cli/> or set
  `POSTMAN_CLI=/path/to/postman`.

Sections are self-cleaning where they mutate data. Section 2 creates a
temporary product, captures its id, reads and updates it, then deletes it.
Section 12 uses the isolated `qa-cart` key rather than a developer's real cart.
For diagnosis, run one section at a time with `make test section=<id>`.

## Repository layout

```text
ft_transcendence/
├── backend/
│   ├── API/                 # HTTP application and shared multi-stage Dockerfile
│   │   └── Controllers/     # ProductsController catalog CRUD endpoints
│   ├── Core/                # Product entity, specifications, repository contracts
│   ├── Infrastructure/      # EF context, connection configuration, and migrations
│   ├── Ecommerce.slnx
│   └── .dockerignore
├── client/                  # Angular shell and production asset builder
├── nginx/                   # HTTPS gateway and static frontend serving
├── sqlServer/               # SQL Server image and secret-reading entrypoint
├── docs/                    # Modules, course, workflows, and service documentation
├── postman/                 # Postman section tests, runner, and generated reports
├── test/                    # Separate weather-forecast sample, outside backend solution
├── .github/workflows/       # Build validation and Discord PR notifications
├── docker-compose.yml
├── Makefile
├── gen-secrets.sh
└── .env.example
```

## Application architecture

```text
Browser / API client
        │ HTTPS
        ▼
      nginx ── serves Angular assets
        │ /api/* and /health
        ▼
   ASP.NET Core API
        ├── Core: domain code and interfaces
        └── Infrastructure: EF Core and external integrations
                ├── SQL Server
                └── Redis
```

The project dependency direction is `API → Infrastructure → Core`, with API
also referencing Core. Core remains independent of application projects.
Marketplace features will live inside this backend: products/listings, users,
orders, payments, files, and notifications.

## Backend projects

### API

`backend/API/Program.cs` registers controllers, SQL Server, Redis, health checks,
and OpenAPI. `ProductsController` exposes paginated catalog reads plus product
create/update/delete actions. Those write actions are currently anonymous; add
authentication and authorization before exposing the API outside local
development.

`RedisHealthCheck.cs` verifies Redis connectivity; Redis is not yet used for the
cart. `GET /health/live` checks only the process, `GET /health/ready` and
`GET /health` check SQL Server and Redis, and `/openapi/v1.json` is mapped
inside the API when it runs in Development. nginx proxies `/api/` and `/health`,
but not the OpenAPI or separate live/ready paths. The template environment is
Production.

`backend/API/API.http` contains health and product requests. It targets the
nginx HTTPS port and relies on the generated development certificate.

### Core

`backend/Core/` contains the `Product` and `BaseEntity` models, the generic
repository contract, and the specification classes used by catalog queries.
Authentication, cart, and order domain models do not exist yet.

### Infrastructure

- `StoreContext.cs`: EF Core context and `Products` DbSet.
- `ProductConfiguration.cs`: product entity mapping.
- `StoreContextSeed.cs` / `SeedData/products.json`: demo catalog seed.
- `DatabaseConnection.cs`: shared secret-file connection construction.
- `StoreContextFactory.cs`: design-time context creation for EF tooling.
- `Migrations/`: versioned EF changes; `InitialCreate` creates `Products`.

## Current API and limitations

The catalog API is implemented:

- `GET /api/products` — paginated, with search/brand/type filters and price/name sorting.
- `GET /api/products/{id}`.
- `GET /api/products/brands`.
- `GET /api/products/types`.
- `POST`, `PUT`, `DELETE /api/products` — currently unauthenticated.

Authentication, authorization, the Redis-backed cart, checkout, orders, and
payments are not implemented. Treat the write endpoints as development-only
until authentication, authorization, and seller ownership checks are added.

The catalog is seeded on startup from
`backend/Infrastructure/Data/SeedData/products.json` when the `Products` table
is empty. See [COURSE.md](docs/COURSE.md) for the course sequence.

## Docker build targets and migration workflow

Both backend images use `backend/API/Dockerfile` with `./backend` as context:

| Target | Purpose | Compose service |
| --- | --- | --- |
| `build` | Restore and build the API and referenced projects in Release. | Shared intermediate stage |
| `efupdate` | Reuse the build, install pinned `dotnet-ef`, and retain SDK/source. | `ef-update` |
| `publish` | Publish the built application. | Intermediate stage |
| `runtime` | Run published API files with the ASP.NET runtime and curl. | `api` |

There is no separate `backend/ef-update/` directory. Compose selects
`target: efupdate` for the migration job and `target: runtime` for the API.
The job runs EF using Infrastructure as the migration project and API as the
startup project. It reads the password from its mounted secret rather than
passing the password as a command-line argument.

```text
SQL Server healthy ──> ef-update completes ──┐
SQL Server healthy ─────────────────────────┼──> API starts ──> nginx starts
Redis healthy ──────────────────────────────┘                   ▲
Angular asset build completes ──────────────────────────────────┘
```

To create a migration from the repository root with an installed matching EF CLI:

```sh
make secrets
DB_USER=sa DB_SA_PASSWORD_FILE="$PWD/secrets/db_sa_password" \
  dotnet ef migrations add <MigrationName> \
  --project backend/Infrastructure/Infrastructure.csproj \
  --startup-project backend/API/API.csproj \
  --output-dir Migrations
```

Migration creation needs the configured context, not a host-exposed SQL Server.
Database updates run inside Compose, where `mssql` resolves to SQL Server:

```sh
docker compose up -d --wait mssql
docker compose run --rm ef-update
```

Rebuild the migration image after adding migrations, or use `make up-build` to
rebuild and apply them through the startup sequence. Inspect failures with:

```sh
docker compose logs -f ef-update
docker compose logs -f api
```

## Configuration and secrets

`.env.example` documents non-secret configuration; Make creates the ignored
`.env` copy before Compose starts. `.env` provides database settings, the API
environment/internal port, and the public HTTP/HTTPS ports.

The generated database password is stored in `secrets/db_sa_password`. Compose
mounts it at `/run/secrets/db_sa_password` only into SQL Server, the migration
job, and API. TLS files are mounted read-only into nginx.

`gen-secrets.sh` creates the secret directories with mode `700`, the password
and TLS private key with mode `640`, and the certificate with mode `644`. The
files are group-owned by the invoking user's primary group (or `SECRETS_GID`).
The SQL Server and API containers receive that group as a supplementary group
via Compose `group_add`, so they can read the files without making them
world-readable. On a host where that group is shared with untrusted users, use
a dedicated group or a secret manager instead.

The runtime accepts `ConnectionStrings__Default`, or constructs the connection
from `DB_SERVER`, `DB_NAME`, `DB_USER`, and `DB_SA_PASSWORD_FILE`. EF tooling
accepts `DESIGN_TIME_CONNECTION`, then `ConnectionStrings__Default`, then the
same secret-file settings. Missing/empty secret files produce an explicit error;
there is no hardcoded fallback password. Connection strings are constructed with
the SQL client builder so special password characters are handled correctly.

Keep `.env`, `secrets/`, passwords, tokens, and private keys out of Git. Named
volumes preserve SQL Server data (`mssql-data`), Redis data (`redis-data`), and
the built Angular assets (`angular-assets`).

### SQL Server password-file permission errors

If startup reports `dependency mssql failed to start`, inspect the health check
and container logs:

```sh
docker inspect --format '{{json .State.Health}}' mssql
docker compose logs --tail=100 mssql
```

`cat: /run/secrets/db_sa_password: Permission denied` means the container user
cannot read the mounted password file. File-backed Compose secrets retain the
host file's owner, group, and mode. The secret must be group-readable by
`SECRETS_GID`, and the SQL Server/API containers must receive that group.

Check and repair the file and the effective Compose configuration:

```sh
stat -c '%a %U:%G %n' secrets/db_sa_password
make secrets
docker compose config | grep -A2 group_add
docker compose up -d --build
```

`make` exports `SECRETS_GID` from `id -g`, and `gen-secrets.sh` applies that
group with mode `640`. If you changed your primary group or run Compose without
`make`, set `SECRETS_GID` explicitly in the environment or `.env`. Running
`make secrets` now repairs the mode and group of existing files; it does not
rotate an existing password.

After changing permissions or `group_add`, **recreate** the SQL Server and API
containers so the supplementary group takes effect. `docker restart` does not
apply a new `group_add`:

```sh
make up-build
# or:
docker compose up -d --build --force-recreate mssql api
```

## Build and verification

```sh
dotnet build backend/Ecommerce.slnx --configuration Release
docker compose config --quiet
docker compose build api ef-update
```

The workflow in `.github/workflows/build.yml` restores/builds the backend
and installs/builds the Angular production application for PRs targeting `main`
and pushes to `main`. `.github/workflows/discord-pr.yml` provides PR and review
notifications using the repository's `DISCORD_WEBHOOK_URL` secret.

## Remaining work and team documents

Product catalog CRUD is implemented but unauthenticated. Users/authentication
and authorization, the Redis-backed cart, checkout/orders/payments, file
management, 2FA, notifications, status UI, observability, tests, and
backup/restore procedures remain planned. The build-validation workflow is
present; deployment automation is not included.

See [Production readiness review](docs/PRODUCTION_READINESS_REVIEW.md) for the
prioritized production gaps and the recommended sequence.

- [Phase 0 fixes applied](docs/PHASE0_FIXES.md)
- [Auth and cart implementation guide](docs/AUTH_CART_GUIDE.md)
- [Modules and responsibilities](docs/Modules.md)
- [A/E backend split and completion workflow](docs/ROLE_A_E_WORKFLOW.md)
- [Role E workflow](docs/ROLE_E_WORKFLOW.md)
- [Team plan](docs/TEAM_PLAN.md)
- [Course sections](docs/COURSE.md)
- [DevOps/backend handoff report](docs/DEVOPS_BACKEND_REPORT.md)
- [Service explanations](docs/services/)

Update this README when endpoints, configuration, Docker targets, migration
steps, or architecture change. Describe only implemented behavior as complete.
