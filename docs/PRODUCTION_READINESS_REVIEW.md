# Production Readiness Review — Marketplace Backend

**Repository:** `ft_transcendence` marketplace  
**Reviewed:** 23 October 2026, working tree at `/home/mbousset/transcendence`  
**Stack:** ASP.NET Core 10, EF Core 10, SQL Server, StackExchange.Redis 2.8, Docker Compose, nginx  
**Verdict:** **Not production-ready.** The layered foundation is sensible, but there are build-blocking merge conflicts, no authentication, no cart implementation, and several production security, data-integrity, observability, and recovery gaps.

> **Important scope note:** the working tree contains **no cart code**. `grep -ri cart backend` returns nothing, and Redis is used only by `RedisHealthCheck` and registered in `Program.cs`. The cart/Redis section below is a **target design review**, not a review of an existing cart implementation. If the cart lives on another branch, share it and the same review can be applied line by line.

> **Phase 0 update:** the merge markers, Makefile/API.http breakage, secret-generator syntax, secret permissions, Compose healthcheck alignment, and CI merge-marker guard have been fixed in the working tree. The sections below describe the pre-fix state and remain the roadmap for the open work: authentication/authorization, cart/checkout, least-privilege SQL access, backups/DR, observability, and tests.

---

## 1. Executive summary

### 1.1 What is good

The project has a better foundation than many early-stage .NET codebases:

- Clear three-project split (`API` → `Infrastructure` → `Core`) with the dependency direction pointing inward.
- EF Core migrations are run in a dedicated `ef-update` job, not hidden inside API startup.
- The connection string is built from a mounted password file with fail-fast behavior; no password is hardcoded.
- SQL Server and Redis are health-checked, and Compose gates API startup on migrations and dependencies.
- SQL Server and Redis are not published to the host; nginx is the only public entry point.
- The API container runs as a non-root user (`USER $APP_UID`).
- Pagination is capped (`MaxPageSize = 50`), the sort field is whitelisted, and the specification pattern keeps query logic out of controllers.
- The backend compiles cleanly: `dotnet build backend/Ecommerce.slnx --configuration Release --no-restore` succeeds with 0 warnings and 0 errors.

Keep these decisions. The problems below are mostly about finishing the production envelope, not throwing the architecture away.

### 1.2 Informal scorecard

| Area | Current state | Production bar | Status |
| --- | --- | --- | --- |
| Build and deploy | `dotnet build` passes; Docker and Make are broken by merge markers | Reproducible image and one-command startup | **Blocker** |
| Architecture | Clean layered monolith | Modular monolith with application services | **Good foundation** |
| Authentication / authorization | None | OIDC/JWT, RBAC, ownership checks | **Missing** |
| Catalog API | CRUD + paging + filtering | Validated DTOs, auth on writes, versioning | **Partial** |
| Cart / Redis | Health ping only | Redis-backed cart, checkout, stock safety | **Missing** |
| Data integrity | Basic EF mapping | Constraints, indexes, concurrency, audit | **Partial** |
| Secrets / DB security | 644 secrets, `sa`, trusted cert | Vault, least privilege, real TLS | **High risk** |
| Observability | Console logs | Structured logs, metrics, traces, alerts | **Missing** |
| Testing | No backend tests in the solution | Unit, integration, E2E, load tests | **Missing** |
| Backup / DR | Named volume only | Automated backups, PITR, restore drills | **Missing** |
| Documentation | Describes an earlier state | Current runbooks and API docs | **Partial** |

**Bottom line:** foundation ≈ 6/10, production readiness ≈ 2/10. The gap is closable, but not by adding one or two features. The release blockers must be fixed first.

### 1.3 The six release blockers

1. **The container build and Make workflow are broken by unresolved merge conflict markers** in `backend/API/Dockerfile`, `Makefile`, and `backend/API/API.http`. `docker build` fails at Dockerfile line 16; `make` fails at Makefile line 53. The .NET compilation itself succeeds.
2. **There is no authentication or authorization.** Anyone who can reach the API can create, modify, or delete products.
3. **There is no cart implementation.** Redis is only pinged by a health check; there is no cart service, repository, endpoint, or Redis read/write path.
4. **The application connects as SQL Server `sa` and trusts any server certificate**, while Compose uses the Developer edition. This is unacceptable for a production deployment.
5. **Secrets are world-readable and the secret generator is syntactically broken.** The DB password and TLS private key are mode `644`; `gen-secrets.sh` fails with `Syntax error: end of file unexpected`.
6. **There is no backup, restore, or disaster-recovery procedure.** A lost Docker volume means lost marketplace data.

---

## 2. Scope and method

Reviewed:

- All backend C# source, project files, EF configuration, migrations, and seed data.
- `docker-compose.yml`, both Dockerfiles, nginx configuration, nginx/sqlServer entrypoints.
- `Makefile`, `gen-secrets.sh`, `.env.example`, `.gitignore`.
- GitHub Actions workflow, Postman collection, test project, README, and DevOps report.

Commands run and results:

| Command | Result |
| --- | --- |
| `dotnet build backend/Ecommerce.slnx --configuration Release --no-restore` | **Passed**, 0 warnings, 0 errors |
| `docker compose config --quiet` | **Passed** |
| `make -n up` | **Failed:** `Makefile:53: *** missing separator. Stop.` |
| `DOCKER_BUILDKIT=0 docker build -f backend/API/Dockerfile backend --target runtime ...` | **Failed:** `dockerfile parse error on line 16: unknown instruction: <<<<<<<` |
| `sh -n gen-secrets.sh` / `bash -n gen-secrets.sh` | **Failed:** `Syntax error: end of file unexpected (expecting "fi")` |
| `grep -ri cart backend --include="*.cs"` | **No matches** |
| `grep -E "Authorize|AddAuthentication|AddAuthorization|UseAuthentication|UseAuthorization" backend --include="*.cs"` | **No matches** |

Caveats:

- The local `.git` object store is damaged (`git status` reports `fatal: bad object HEAD`), so this review is against the working tree, not a commit diff. It also means I could not verify whether secrets were ever committed. Check the remote history and rotate if there is any doubt.
- The Docker build failure was reproduced with the legacy builder. With BuildKit enabled, the sandbox blocked writing to `~/.docker/buildx`, but the Dockerfile parse error is independent of the builder.
- The cart assessment is a design review because no cart code exists in this tree.

---

## 3. P0 — release blockers

### P0-1. Build and startup are broken by merge conflicts

**Status: fixed in Phase 0.** The Dockerfile now restores and copies the source before building, the Makefile and `API.http` are clean, and CI rejects merge markers. The historical evidence is below.

**Evidence**

`backend/API/Dockerfile`:

```text
16  <<<<<<< HEAD
...
21  =======
...
39  >>>>>>> origin/main
```

`Makefile`:

```text
53  <<<<<<< HEAD
55  =======
57  >>>>>>> origin/main
```

`backend/API/API.http`:

```text
1   <<<<<<< HEAD
51  =======
59  >>>>>>> origin/main
```

**Impact**

- `docker compose build api ef-update` cannot build the API or migration image.
- `make up`, `make secrets`, `make test`, and `make re` cannot run.
- The GitHub Actions `deployment` job would fail on this tree: it runs `bash ./gen-secrets.sh` and `docker compose build`.
- Local onboarding is broken even though `dotnet build` succeeds.

**Fix**

1. Resolve the Dockerfile by keeping the `build` → `efupdate`/`publish` structure and ensuring the source is copied and built before `publish --no-build`:

```dockerfile
ARG DOTNET_VERSION=10.0

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
WORKDIR /src
COPY API/API.csproj API/
COPY Core/Core.csproj Core/
COPY Infrastructure/Infrastructure.csproj Infrastructure/
RUN dotnet restore API/API.csproj
COPY . .
RUN dotnet build API/API.csproj --configuration Release --no-restore

FROM build AS efupdate
ARG EF_VERSION=10.0.11
RUN dotnet tool install dotnet-ef --tool-path /tools --version ${EF_VERSION}

FROM build AS publish
RUN dotnet publish API/API.csproj \
    --configuration Release \
    --no-build \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS runtime
WORKDIR /app
RUN apt-get update \
    && apt-get install --no-install-recommends --yes curl \
    && rm -rf /var/lib/apt/lists/*
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080
COPY --from=publish /app/publish ./
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "API.dll"]
```

2. Resolve the Makefile: keep **one** `env` target, one `.PHONY` line (including `test` and `up-build`), and remove the duplicate `env` definition.
3. Resolve `API.http`: keep the product CRUD requests and add the health request, pointing at the public nginx URL rather than the unpublished API port.
4. Add a CI guard so this cannot recur:

```sh
! grep -RInE '^(<<<<<<<|=======$|>>>>>>>)' \
  --exclude-dir=.git --exclude-dir=bin --exclude-dir=obj .
```

5. After resolving, verify all of:

```sh
dotnet build backend/Ecommerce.slnx --configuration Release
docker compose config --quiet
docker compose build api ef-update
make up
```

**Definition of done:** a clean checkout can run `make up`, the API becomes healthy through nginx, and CI builds the same images.

---

### P0-2. No authentication or authorization

**Evidence**

- `ProductsController` exposes `POST`, `PUT`, and `DELETE` with no `[Authorize]` attribute.
- `Program.cs` has no `AddAuthentication`, `AddAuthorization`, `UseAuthentication`, or `UseAuthorization`.
- No user, role, token, or ownership model exists.
- `grep` for `Authorize|AddAuthentication|Identity|Jwt|Bearer` finds nothing outside EF identity-column annotations.

**Impact**

- Anyone who can reach `/api/products`, directly or through nginx, can create, alter, or delete catalog data.
- There is no seller ownership, no admin moderation, and no audit trail of who changed what.
- A marketplace cannot launch with an anonymous write API. This is the most serious functional security gap.

**Fix**

- Add authentication. The pragmatic .NET path is ASP.NET Core Identity for users/roles/password hashing plus JWT access tokens and rotating refresh tokens, or an OIDC provider (Duende/OpenIddict/Auth0/Entra ID).
- Add policies:
  - `Catalog.Read` — anonymous or authenticated buyers.
  - `Catalog.Write` — `Seller` or `Admin`.
  - `Catalog.Admin` — `Admin`.
- Add ownership checks: a seller may only modify their own products. Do not rely on the route ID alone; load the product and compare `SellerId` with the authenticated user.
- Keep public GETs anonymous, but add rate limits.
- Add `UseAuthentication()` before `UseAuthorization()` and map controllers after both.
- Return RFC 7807 `401`/`403` responses; do not leak whether a resource exists.
- Add a user/role migration and seed an initial admin through a controlled process, not a hardcoded password.
- Add integration tests for anonymous, buyer, seller, and admin access to each verb.

**Definition of done:** `POST/PUT/DELETE /api/products` return `401` without a valid token, `403` for a non-owner seller, and succeed only for the owner or an admin.

---

### P0-3. The cart/Redis feature does not exist

**Evidence**

- `grep -ri cart backend --include="*.cs"` returns no matches.
- Redis appears only in:
  - `Program.cs:18` — `REDIS_CONNECTION` configuration.
  - `Program.cs:23` — `IConnectionMultiplexer` registration.
  - `RedisHealthCheck.cs:12` — `PingAsync()`.
- There is no `Cart` entity, `ICartService`, `CartController`, cart repository, or cart Redis key.

**Impact**

- The central feature described in the brief (“Redis to cache the cart system”) is not present. There is nothing to cache or review.
- There is also no authenticated user identity with which to associate a cart.
- Adding Redis caching without defining cart ownership, concurrency, pricing, and checkout semantics will create data-loss and overselling bugs.

**Fix**

Implement the cart as a small vertical slice, not as an afterthought:

1. Define the ownership model: authenticated `userId`, or a signed guest cart ID that is merged on login.
2. Define the source of truth: Redis-only cart with a documented RPO, or SQL-authoritative cart with Redis as a read-through cache. See section 7.
3. Add `Cart`/`CartItem` contracts in `Core` (or a new `Application` project) and a `RedisCartService` in `Infrastructure`.
4. Add `CartController` endpoints: get, add item, set quantity, remove item, clear.
5. Add checkout in SQL with idempotency, price revalidation, stock decrement, and an order/outbox transaction.
6. Add tests for concurrency, price changes, out-of-stock, guest merge, and Redis outage.

**Definition of done:** an authenticated user can add/update/remove items, see a server-priced cart, and check out exactly once even under retries.

---

### P0-4. The application uses `sa`, trusts any SQL Server certificate, and runs Developer edition

**Evidence**

`backend/Infrastructure/Configuration/DatabaseConnection.cs`:

```csharp
DataSource = server ?? "mssql,1433",
InitialCatalog = database ?? "Ecommerce",
UserID = user ?? "sa",
Password = password,
Encrypt = true,
TrustServerCertificate = true
```

`docker-compose.yml:15`:

```yaml
MSSQL_PID: Developer
```

`.env.example:7` also sets `MSSQL_PID=Developer`.

**Impact**

- A compromised API process has full SQL Server administrative rights (`sa`), including the ability to drop databases, read every schema, and create logins.
- `TrustServerCertificate=true` disables certificate validation, so the “encrypted” connection is vulnerable to a man-in-the-middle on the network.
- Developer edition is not licensed for production use.
- Migrations and the runtime use the same high-privilege login, so an application bug can execute DDL.

**Fix**

- Create a least-privilege application login, for example:
  - `app_user`: `db_datareader`, `db_datawriter`, plus `EXECUTE` on approved procedures if you add them. No `db_ddladmin`, no `db_owner`, no `sa`.
  - `migrator`: `db_ddladmin` (or a controlled `db_owner` only for the migration job). Used only by `ef-update`.
- Remove `sa` from the API configuration. Fail startup in Production if `DB_USER` is `sa` or empty.
- Use `Encrypt=true; TrustServerCertificate=false` with a real CA. On Azure SQL, prefer managed identity and `Authentication=Active Directory Managed Identity`.
- Run a supported production edition (Standard/Enterprise) or a managed service. Do not ship `MSSQL_PID=Developer`.
- Add `Application Name=marketplace-api`, `Connect Timeout=5`, `Max Pool Size=100`, and `EnableRetryOnFailure` for transient faults.
- Rotate the existing `sa` password after switching; treat it as exposed if the 644 file was readable by other local users.

**Definition of done:** the API cannot perform DDL; the migration job uses a separate login; SQL traffic validates a trusted certificate; production uses a licensed edition.

---

### P0-5. Secrets are exposed and the generator is broken

**Status: fixed in Phase 0.** `gen-secrets.sh` passes `sh -n`; secrets are now mode `640` with a dedicated `SECRETS_GID` supplementary group rather than `644`; the broken connection-string block and stale secret files were removed. Rotation of any previously exposed credential is still recommended. The historical evidence is below.

**Evidence**

`gen-secrets.sh`:

```sh
9      if [ -s "$file" ]; then      # $file is undefined; this block is orphaned
10         return                    # return outside a function
11     fi
...
26     chmod 644 "$PASSWORD_FILE"
...
58     chmod 644 "$CERT_FILE"
59     chmod 644 "$KEY_FILE"
...
61 desired_connection_string="Server=${db_server};...;Password=${db_password};...;Encrypt=False;"
```

- `sh -n gen-secrets.sh` and `bash -n gen-secrets.sh` both fail with `Syntax error: end of file unexpected (expecting "fi")`; the `if` opened at line 40 is never closed.
- The block at lines 61–72 uses undefined lowercase variables (`db_server`, `db_name`, `db_user`, `db_password`), so if the syntax error is fixed it will overwrite `secrets/connection_string` with empty credentials and `Encrypt=False`.
- Current permissions:

```text
644 secrets/db_sa_password
644 secrets/db_password
644 secrets/connection_string
644 secrets/certs/dev.crt
644 secrets/certs/dev.key
```

**Impact**

- Any local user or process can read the SQL Server `sa` password and the TLS private key.
- `make secrets` fails, so a fresh checkout cannot generate the files Compose expects.
- The generator can create a misleading connection string with empty credentials.
- Stale `db_password` and `connection_string` files increase the blast radius and make rotation ambiguous.

**Fix**

- Add `umask 077` at the top of `gen-secrets.sh`; create password and key files with mode `600`.
- Do not use `644` for secrets. If container UIDs must read them, use a dedicated group plus `640`, or ACLs as the README already describes (`setfacl -m u:10001:r,u:1654:r`). For production, use Docker/Swarm/Kubernetes secrets or a managed vault instead of host files.
- Remove the orphaned lines 9–11.
- Delete or rewrite lines 61–72. If `secrets/connection_string` is unused, remove it. If it is used, generate it from the same validated configuration and never with empty values.
- Close the unclosed `if` block; run `sh -n gen-secrets.sh` in CI.
- Rotate the current DB password and TLS key/certificate; assume they were readable.
- Remove stale secret files and document one source of truth.
- Add `gitleaks`/`git-secrets` to CI.
- Confirm the secrets never entered Git history. The local `.git` is corrupt, so check the remote.

**Definition of done:** `sh -n gen-secrets.sh` passes; generated secrets are `600` (or `640` with an explicit group/ACL); `make secrets` succeeds on a clean checkout; no secret is readable by unrelated local users.

---

### P0-6. No backup, restore, or disaster recovery

**Evidence**

- `docker-compose.yml` stores SQL Server data in the named volume `mssql-data`.
- No backup service, cron job, retention policy, or restore script exists.
- No Redis backup/restore plan exists beyond `appendonly yes`.
- README and the DevOps report list backups as remaining work.

**Impact**

- A deleted volume, corrupted database, failed migration, or ransomware event loses the marketplace.
- There is no defined RPO/RTO, so the team cannot say how much data or downtime is acceptable.
- A backup that has never been restored is not a backup.

**Fix**

- Automated SQL Server backups (full weekly, differential daily, transaction log every 15 minutes), encrypted, copied to object storage in a different failure domain, with retention.
- Document and test restore into a clean environment. Run a restore drill before launch and quarterly afterward.
- Define RPO/RTO with the product owner. For a marketplace, an RPO of 15 minutes and RTO of 1–4 hours is a reasonable starting point.
- For Redis: if carts are ephemeral, document that loss is acceptable. If cart durability matters, enable AOF + replica and test failover; or persist cart snapshots to SQL.
- Add monitoring for backup failures and restore-test results.
- Prefer a managed SQL offering with point-in-time restore for production if the budget allows.

**Definition of done:** a documented restore procedure has been executed successfully against a fresh database, and the measured RPO/RTO meet the agreed targets.

---

## 4. P1 — fix before production

### 4.1 EF Core and data integrity

**Current behavior**

- `BaseEntity` and `Product` have no concurrency token, timestamps, or soft-delete marker.
- `ProductConfiguration` defines only the key, `Name` length, and price type. `Type`, `Brand`, and `PictureUrl` are `nvarchar(max)` in the migration.
- There are no indexes beyond the primary key, no check constraints, and no unique business key.
- Reads use tracking by default; `GetByIdAsync` uses `FindAsync` even for read-only requests.
- `Exists` is synchronous and is used in a check-then-act pattern.
- `Update` attaches the entity and marks **all** properties modified, which encourages lost updates and mass assignment.
- `SaveAllAsync` returns `false` when zero rows change, and controllers translate that to `400 Bad Request`.
- Actions and repository methods accept no `CancellationToken`.
- The DbContext has no transient-fault retry policy.
- Startup seeding uses `AnyAsync()` and then inserts demo data with no idempotency guard across replicas.

**Recommended changes**

1. Add a `rowversion` concurrency token:

```csharp
public class BaseEntity
{
    public int Id { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
```

```csharp
builder.Property(p => p.RowVersion).IsRowVersion();
```

Map `DbUpdateConcurrencyException` to `409 Conflict` with a ProblemDetails body.

2. Add constraints and lengths:

```csharp
builder.Property(p => p.Brand).IsRequired().HasMaxLength(80);
builder.Property(p => p.Type).IsRequired().HasMaxLength(80);
builder.Property(p => p.PictureUrl).IsRequired().HasMaxLength(2048);
builder.HasIndex(p => p.Brand);
builder.HasIndex(p => p.Type);
builder.HasIndex(p => p.Price);
builder.HasIndex(p => new { p.Name, p.Id });
builder.ToTable(t =>
{
    t.HasCheckConstraint("CK_Products_Price", "[Price] >= 0");
    t.HasCheckConstraint("CK_Products_Quantity", "[QuantityInStock] >= 0");
});
```

3. Add `CreatedAt`, `UpdatedAt`, and either `IsDeleted`/`DeletedAt` or a separate history table. Use a global query filter for soft delete if you adopt it.
4. Add a unique business key (SKU or slug) if the marketplace needs stable product identity.
5. Use `AsNoTracking()` for read-only catalog queries.
6. Replace `Exists` with `AnyAsync(id, ct)` or, better, an atomic operation that does not perform check-then-act.
7. Return `204` for a no-op update instead of `400`; or use `ExecuteUpdateAsync` and report affected rows deliberately.
8. Add `CancellationToken` to controllers, repositories, and EF calls.
9. Configure retry-on-failure and a command timeout:

```csharp
builder.Services.AddDbContext<StoreContext>(options =>
    options.UseSqlServer(connection, sql =>
    {
        sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
        sql.CommandTimeout(30);
    }));
```

10. Move demo seeding out of production startup. Use a migration/seed job gated by configuration (`Seed:Enabled=false` in Production), or `HasData` for fixed reference data. Make it idempotent and concurrency-safe.

**Definition of done:** concurrent updates return `409` rather than silently overwriting; negative prices/stock are rejected by the database; catalog reads do not track; all I/O is cancellable.

### 4.2 API correctness, validation, and error handling

**Current behavior**

- `POST`/`PUT` bind the `Product` entity directly, not `CreateProductDto`. `CreateProductDto` exists but is unused.
- There is no server-side validation for negative price, negative stock, empty strings, or maximum lengths. The database will reject some of these as a `500`.
- `ExceptionMiddleware` catches every exception, does not log it, and returns `500` for cases that should be `400`, `409`, or `499` (client disconnect).
- There is no correlation ID, no ProblemDetails contract, and no consistent error shape between `[ApiController]` validation errors and the custom middleware.
- `UseForwardedHeaders` is missing. Behind nginx, `CreatedAtAction` can generate a `Location` header with `http://` and without the public port.
- CORS is hardcoded to `localhost:4200`.
- There is no API versioning, no response DTO, and no OpenAPI security scheme.
- Health checks are mixed: `/health` fails if SQL or Redis is down, which makes it unsuitable as a liveness probe.

**Recommended changes**

1. Use DTOs for input and output. Map explicitly (manual mapping is fine) and validate with DataAnnotations or FluentValidation. Keep `CreateProductDto` or delete it if it is not the chosen contract.
2. Enforce lengths, ranges, and required fields before touching EF. Return `400` with a ProblemDetails body.
3. Replace the custom middleware with the built-in pipeline, or at least add logging and exception mapping:

```csharp
builder.Services.AddProblemDetails();

app.UseExceptionHandler();
app.UseStatusCodePages();
```

If keeping the custom middleware, inject `ILogger<ExceptionMiddleware>`, add a trace ID, and map:
- `BadHttpRequestException` → `400`
- `DbUpdateConcurrencyException` → `409`
- `DbUpdateException` caused by a unique/check constraint → `409`
- `OperationCanceledException` when `RequestAborted` is cancelled → no response/log noise
- everything else → `500`, logged with the stack trace, generic body in Production

4. Add forwarded headers and make nginx send the right values:

```csharp
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor
        | ForwardedHeaders.XForwardedProto
        | ForwardedHeaders.XForwardedHost
});
```

In nginx, set `X-Forwarded-Host $http_host` and `X-Forwarded-Port $server_port`. Restrict `KnownNetworks`/`KnownProxies` to the Compose/private network rather than clearing them blindly.

5. Make CORS configuration-driven per environment. In production the Angular app is same-origin through nginx, so a narrow policy is enough. If cookies are used later, `AllowCredentials` requires explicit origins, not `*`.
6. Add API versioning (`/api/v1/...`) and a response DTO. Do not expose EF entities directly; it couples the public contract to the schema.
7. Split health checks:
   - `/health/live` — process only, no dependencies.
   - `/health/ready` — SQL and Redis, used by the load balancer.
   - Keep detailed output private; expose only aggregate status publicly.
8. Add `RequestTimeouts`, Kestrel limits, and `AllowedHosts` restrictions:

```csharp
builder.WebHost.ConfigureKestrel(o =>
{
    o.AddServerHeader = false;
    o.Limits.MaxRequestBodySize = 10 * 1024 * 1024;
    o.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(30);
});
```

9. Return `Location` correctly behind the proxy and test it through nginx, not just against the container.

**Definition of done:** invalid product input returns a structured `400`; a stale update returns `409`; client disconnects do not produce `500`; `Location` points at the public HTTPS URL; `/health/live` stays up while Redis is down.

### 4.3 Redis and cart reliability

The current Redis setup is a single unauthenticated instance with AOF enabled and no memory policy. That is acceptable for a development cache, not for a cart store.

- `ConnectionMultiplexer.Connect(redisConnection)` is synchronous and uses the default `AbortOnConnectFail=true`. If Redis is unavailable during a rolling restart or failover, the API crashes at startup.
- There is no password/ACL, TLS, key prefix, database separation, or memory limit.
- There is no replica, Sentinel, or cluster; Redis is a single point of failure.
- The health check pings Redis but does not test a write, latency, or memory pressure.

Configure the connection explicitly:

```csharp
var options = ConfigurationOptions.Parse(redisConnection);
options.AbortOnConnectFail = false;
options.ConnectRetry = 3;
options.ConnectTimeout = 5000;
options.SyncTimeout = 5000;
options.AsyncTimeout = 5000;
options.ClientName = "marketplace-api";

builder.Services.AddSingleton<IConnectionMultiplexer>(
    _ => ConnectionMultiplexer.Connect(options));
```

Then:

- Use `/health/live` for process liveness and `/health/ready` for Redis readiness.
- Add a circuit breaker/timeout around cart operations; return `503` with `Retry-After` rather than throwing.
- Use a separate Redis instance (or at least a separate deployment) for carts vs catalog cache if eviction policies differ. Redis eviction is instance-wide, not per logical database.
- If the cart is the source of truth, use `maxmemory-policy noeviction`, monitor memory, and add a replica. If the cart is disposable, document the data-loss behavior and use a TTL.
- Require authentication in production (`requirepass` or ACLs) and TLS. Do not expose Redis publicly.
- Add metrics for hit ratio, memory, evictions, connected clients, and cart operation latency.

See section 7 for the cart data model and checkout flow.

### 4.4 Security hardening

- **Rate limiting:** add ASP.NET Core rate limiting and nginx `limit_req` for login, writes, search, and cart operations. Without it, product creation and search are trivial denial-of-service vectors.
- **Security headers:** nginx currently sends none. Add HSTS (HTTPS only), `X-Content-Type-Options: nosniff`, `Referrer-Policy`, `Permissions-Policy`, `frame-ancestors`/`X-Frame-Options`, and a CSP tuned for Angular.
- **TLS:** the only certificate is a self-signed development certificate (`secrets/certs/dev.crt`, 365 days). Production needs a CA-issued certificate, automated renewal, TLS 1.2/1.3, session cache, and OCSP stapling.
- **CORS:** replace hardcoded localhost origins with environment configuration.
- **CSRF:** if authentication uses cookies, add antiforgery tokens and `SameSite`/`HttpOnly`/`Secure` cookies.
- **Input validation:** cap search/brand/type counts; validate `PictureUrl` scheme and length; do not fetch arbitrary URLs server-side (SSRF).
- **File uploads (when added):** validate content type by magic bytes, enforce size limits, scan for malware, store in object storage, serve through a CDN, and never trust the client filename.
- **Secrets:** use a vault, rotate credentials, and keep secrets out of images, logs, and crash dumps.
- **Dependency and image scanning:** add `dotnet list package --vulnerable`, Dependabot/Renovate, Trivy/Grype, SBOM generation, and image signing.
- **Container hardening:** API is non-root, which is good. Add `read_only: true`, `tmpfs` for writable paths, `cap_drop: [ALL]`, `security_opt: [no-new-privileges:true]`, and resource limits where compatible.
- **Database/Redis isolation:** use separate frontend/backend networks; only nginx should be on both. Redis and SQL Server should be on the backend network only.
- **Remove dead code/packages:** verify whether `System.Security.Cryptography.Pkcs` is actually needed; remove it if not. Remove unused DTOs or use them.

### 4.5 Observability

There is currently no way to answer “what is failing, for whom, and how slowly” in production.

Add:

- **Structured logs:** Serilog (JSON console) or the built-in JSON console formatter. Include timestamp, level, service, trace ID, request path, status code, duration, and a hashed user ID. Never log passwords, tokens, or full connection strings.
- **Request logging:** `UseSerilogRequestLogging` or a custom middleware with a correlation ID (`X-Request-ID`/`TraceIdentifier`).
- **Tracing:** OpenTelemetry for ASP.NET Core, EF Core, `HttpClient`, and Redis; export via OTLP to Jaeger/Tempo/App Insights.
- **Metrics:** request rate/errors/duration, DB connection pool, query latency, Redis hit ratio/memory/evictions, cart operation outcomes, checkout success/failure, outbox lag.
- **Dashboards and alerts:** p95 latency, 5xx rate, readiness failures, Redis memory > 80%, SQL disk/CPU, backup failures, payment webhook failures.
- **Audit logging:** append-only records for product changes, auth events, admin actions, refunds, and order state transitions.
- **Error tracking:** Sentry or Application Insights with release/version tagging.
- **Slow-query visibility:** EF Core `LogTo` with a filter in non-production, or database Query Store in production.

### 4.6 Testing and CI

**Current state**

- `backend/Ecommerce.slnx` contains only `API`, `Core`, and `Infrastructure`. There is no test project in the solution.
- `test/` is a separate weather-forecast sample, not a marketplace test suite.
- `make test` calls `http://localhost:8080/api/Products`, but Compose publishes nginx on `8081`/`8443` and only `expose`s API `8080` internally. The test path cannot work as written.
- GitHub Actions restores/builds the backend, builds Angular, and builds Docker images. It does not run tests, migrations, a compose smoke test, or security scans.

**Add**

1. **Unit tests:** `ProductSpecParams` clamping, `ProductSpecification` filtering/sorting, DTO validation, cart merge rules, price rounding, stock rules.
2. **Integration tests:** `WebApplicationFactory<Program>` + Testcontainers for SQL Server and Redis. Cover migrations, product CRUD, authorization, cart concurrency, checkout idempotency, and Redis-down behavior. Use Respawn or a fresh database per test.
3. **E2E/smoke tests:** `docker compose up`, wait for health, exercise catalog + auth + cart + checkout through nginx. Fix `make test` to use the public HTTPS port and certificate, or add a test-only Compose override that publishes the API.
4. **Contract tests:** OpenAPI schema diff and frontend/backend contract checks.
5. **Load tests:** k6 or NBomber for catalog browse, search, cart writes, and checkout. Establish p95/p99 targets before launch.
6. **CI gates:** build, test, format/analyzers, merge-marker check, Docker build, Compose validation, migration dry-run, dependency/container scan, secret scan.
7. **Reproducibility:** add `global.json`, NuGet lock files, central package management, `.editorconfig`, and analyzers. Consider `TreatWarningsAsErrors` for the backend.

### 4.7 Containers and operations

- **Resource limits:** no CPU/memory limits exist. SQL Server can consume the host; Redis has no `maxmemory`; the API can be starved. Add `deploy.resources` or Compose `mem_limit`/`cpus` for a single-host setup.
- **Log rotation:** no `logging.options.max-size`/`max-file`; Docker JSON logs can fill the disk.
- **Graceful shutdown:** add `stop_grace_period` and ensure in-flight requests drain. .NET handles SIGTERM, but the default 10-second Compose timeout may cut long requests.
- **Image pinning:** `mssql:2025-latest`, `redis:8-alpine`, `nginx:1.29-alpine`, and `dotnet:10.0` are floating tags. Pin patch versions or digests and update deliberately.
- **Migration image:** `ef-update` uses the SDK image and runs as root. For a smaller production artifact, build an EF migration bundle and run it from the runtime image (or a dedicated minimal image) as a non-root user.
- **Compose healthcheck:** the API healthcheck hardcodes `127.0.0.1:8080` while `ASPNETCORE_HTTP_PORTS` is `${API_PORT}`. If `API_PORT` changes, the healthcheck breaks. Align them or remove the configurable port.
- **Scaling:** fixed `container_name` values prevent `docker compose up --scale api=2`. Remove them if horizontal scaling is planned; the cart is in Redis, so the API can be stateless. If you adopt cookie authentication, persist Data Protection keys (Redis/SQL) and share JWT signing keys and rotation across replicas.
- **Network segmentation:** all services share the `backend` network, including the one-shot `client` build container. Split into `frontend` and `backend` networks; attach nginx to both, and only API/SQL/Redis to `backend`.
- **Nginx proxy hygiene:** `nginx/nginx.conf:53-54` sets `Connection "upgrade"` for every `/api/` request. That is only appropriate for WebSocket upgrades; for REST it disables upstream keep-alive and can confuse proxies. Use a `map $http_upgrade $connection_upgrade` or remove the header. Also add `X-Forwarded-Host $http_host` and `X-Forwarded-Port $server_port`, align `client_max_body_size` with Kestrel, and add `X-Request-ID` plus explicit proxy timeouts.
- **Static asset caching:** `location /` has no cache policy. Serve hashed JS/CSS/fonts with `Cache-Control: public, max-age=31536000, immutable` and `index.html` with `no-store` (or a short max-age), otherwise every page load revalidates assets.
- **Local startup:** `make up` uses `docker compose up -d` without a readiness step, so the next command can run before the API is healthy. Add an explicit readiness loop (or verify `--wait` handles the one-shot `client`/`ef-update` services), and use `Development` in the local `.env` if you want OpenAPI and detailed developer errors; `.env.example` currently sets `API_ENVIRONMENT=Production`.
- **Backups and DR:** see P0-6.
- **Deployment:** there is no CD, staging environment, rollback plan, or IaC. Add a staging environment, a migration runbook (expand/contract), blue/green or rolling deployment, and automated rollback.

### 4.8 Documentation

The README and DevOps report describe an earlier state:

- README says `ProductsController` has no actions, there is no product entity, and the initial migration creates no tables. In reality, the controller has full CRUD, `Product` exists, and the migration creates `Products`.
- README references `AppDbContext.cs`; the actual context is `StoreContext.cs`.
- The “No product API to test yet” section is obsolete.
- The DevOps report says the context and migration are empty.

This matters for handoff and for anyone evaluating production readiness. Update:

- Architecture and endpoint list.
- Configuration/secrets matrix.
- Health-check semantics (`live` vs `ready`).
- Migration/deployment/rollback runbook.
- Backup/restore runbook.
- Cart/Redis design and failure behavior.
- Known limitations and SLOs.

---

## 5. P2 — scale and quality backlog

### 5.1 Catalog performance and search

- `ProductSpecification` uses `x.Name.ToLower().Contains(p.Search)`. This is non-sargable (leading wildcard), ignores indexes, and duplicates case-folding that SQL Server’s default collation often already performs. At scale, use SQL Server full-text search or a search service (OpenSearch/Azure AI Search), and use `EF.Functions.Contains`/`Like` appropriately.
- Add a deterministic tie-breaker to every paginated sort (`ThenBy(x => x.Id)`). Sorting by `Name` or `Price` alone can produce unstable pages when duplicates exist.
- The base specification supports only one `OrderBy`; add `ThenBy`/`ThenByDescending` if the API needs multi-key sorts.
- Cache `brands` and `types` (short TTL, explicit invalidation on product writes). Consider `HybridCache` for catalog reads.
- Add response compression at nginx or via `AddResponseCompression`.
- Add ETag/`If-None-Match` for product GETs if clients poll.
- Consider keyset pagination for very large catalogs; offset paging gets slower deeper in the list.
- Add a `CountAsync` optimization or cached counts for expensive filters.

### 5.2 Marketplace completeness

The current API is a product catalog, not a marketplace. Production needs:

- **Users/sellers:** registration, login, email verification, password reset, 2FA, roles, seller profiles, suspension.
- **Product ownership and moderation:** `SellerId`, approval status, reports, admin takedown.
- **Orders:** order and order-line tables, state machine (`Pending → Paid → Shipped → Delivered → Cancelled/Refunded`), price snapshots, shipping address, tax.
- **Payments:** Stripe/Adyen integration, PaymentIntents, webhook signature verification, idempotency keys, refunds, disputes, PCI scope.
- **Inventory:** reservation table with expiry, atomic stock decrement, oversell prevention, restock on cancellation.
- **Images:** object storage (S3/Azure Blob), presigned uploads, image validation/resizing, CDN, not arbitrary external URLs.
- **Notifications:** email/order updates, outbox pattern, retries, dead-letter handling.
- **Search and reviews:** full-text search, ratings, moderation.
- **Money:** currency code, minor units for payment APIs, rounding policy, multi-currency if needed. `decimal(18,2)` is fine for storage but is not a complete money model.
- **Abuse/fraud:** rate limits, bot protection, duplicate-account detection, payment risk checks.
- **Privacy:** GDPR export/delete, retention policy, PII classification, encryption at rest/in transit.

### 5.3 API evolution

- Version the API (`/api/v1`).
- Use response DTOs, not EF entities.
- Add pagination metadata (`totalPages`, `hasNext`, links).
- Add `Idempotency-Key` support for order/payment creation.
- Publish OpenAPI in staging/production behind auth or a docs portal; add examples and security schemes.
- Add `ProducesResponseType` annotations and contract tests.
- Standardize on ProblemDetails for all errors.
- Add `HEAD`/`OPTIONS` behavior and cache headers where appropriate.

### 5.4 Code quality

- Introduce an `Application` layer (or feature folders) for cart, checkout, and catalog use cases. Controllers should orchestrate, not contain business rules. Keep the modular monolith; do not split microservices prematurely.
- Use dedicated repositories/services for complex aggregates (cart, order). The generic repository is fine for simple CRUD but becomes leaky for checkout.
- Remove or use `CreateProductDto`; remove unused `System.Security.Cryptography.Pkcs` if it is not required.
- Make `Pagination<T>` and `ApiErrorResponse` immutable records; avoid public setters.
- Put `RedisHealthCheck` in a proper namespace (`API.HealthChecks`).
- Rename `Infrastructure.Config` to `Infrastructure.Data.Configurations` (or similar) for consistency.
- Add `.editorconfig`, analyzers, `global.json`, and lock files.
- Replace the informal comment in `StoreContext` with a neutral explanation or remove it.
- Add `ArgumentNullException.ThrowIfNull`/validation to specification helpers.
- Guard `ProductSpecParams.Brands`/`Types` setters against null values from model binding.

### 5.5 Frontend integration

`client/src/environments/environment.development.ts` points at `http://localhost:5000/api/`, while `launchSettings.json` uses `http://localhost:5215` and Docker uses `http://api:8080`. The CORS allow-list includes `localhost:4200`, but the API URL in development does not match any running profile. Align the dev proxy/config so `ng serve` can reach the API, and document the expected ports.

---

## 6. Cart + Redis target design

This section assumes the cart will be implemented. It is deliberately opinionated; adjust to the product’s durability requirements.

### 6.1 Decide the source of truth first

| Model | Pros | Cons | Use when |
| --- | --- | --- | --- |
| **Redis-only cart** | Fast, simple, TTL cleanup, natural for anonymous carts | Cart lost on Redis loss/eviction; no audit/query history | Cart loss is acceptable; orders are SQL-authoritative |
| **SQL cart + Redis cache** | Durable, queryable, auditable | More writes; cache invalidation; slower | Cart must survive Redis failure or support support/audit |
| **Redis hot + SQL snapshot** | Fast reads, durable enough, replayable | Dual-write complexity, reconciliation | High-value carts, cross-device expectations |

**Recommendation:** use Redis as the hot cart store, but make **orders** the SQL source of truth. Document the cart RPO explicitly. If the product requires “my cart is never lost,” use SQL as the authoritative cart and Redis as a read-through cache, or persist a cart snapshot to SQL on every mutation/at intervals.

### 6.2 Key and value model

```text
cart:{userId}                     # authenticated user
cart:guest:{opaqueId}             # guest, signed cookie
  hash fields:
    "v"            -> "1"
    "updatedAt"    -> "2026-10-23T22:00:00Z"
    "<productId>"  -> {"qty":2,"unitPrice":19.99,"currency":"USD","addedAt":"..."}
  TTL: 14-30 days, sliding on write
```

Guidelines:

- Store only product ID, quantity, and a **display snapshot** of price/currency. Reprice at checkout; never trust the snapshot or any client-supplied total.
- Cap items per cart (e.g., 100) and quantity per line (e.g., 99). Validate server-side.
- Use a key prefix (`marketplace:cart:`) and a dedicated Redis instance/DB for carts. Remember that Redis eviction is instance-wide, not per database.
- Do not store PII, payment data, or full product JSON in the cart.
- Use `System.Text.Json` with an explicit schema version; tolerate missing/extra fields.
- Use `SCAN`, never `KEYS`, for administrative inspection.

### 6.3 Atomic operations

Do not use `IDistributedCache` for cart mutations: its get/set API cannot express atomic read-modify-write. Use `StackExchange.Redis` and a Lua script (or `WATCH/MULTI` retry).

Example add/increment script:

```lua
local key   = KEYS[1]
local field = ARGV[1]
local delta = tonumber(ARGV[2])
local max   = tonumber(ARGV[3])
local ttl   = tonumber(ARGV[4])

local current = tonumber(redis.call('HGET', key, field) or '0')
local updated = current + delta

if updated < 1 then
  redis.call('HDEL', key, field)
  updated = 0
elseif updated > max then
  return -1
else
  redis.call('HSET', key, field, updated)
end

redis.call('EXPIRE', key, ttl)
return updated
```

Use the same pattern for:
- set quantity (validate 1..max, otherwise delete),
- remove item,
- clear cart,
- merge guest cart (sum quantities, cap at max, keep the earliest `addedAt`).

Pipeline bulk reads (`HashGetAll`) rather than issuing one round trip per item. For multi-key operations across cart and catalog, prefer one Lua call or a transaction; otherwise accept eventual consistency and reconcile.

### 6.4 Checkout flow

1. Authenticate the user and load the cart by the **server-derived** user ID. Never accept an arbitrary cart ID from the request body.
2. Load all referenced products from SQL in one query. Drop missing/inactive items; clamp quantities to available stock; report changes to the client.
3. Reprice every line from the current catalog price. Recompute totals, tax, and shipping server-side.
4. Begin a SQL transaction.
5. Check the idempotency key (unique per user + key). If it exists, return the stored result; do not create a second order.
6. Insert `Order` and `OrderLine` rows with a **price snapshot** and the shipping address.
7. Decrement stock atomically:

```sql
UPDATE Products
SET QuantityInStock = QuantityInStock - @qty
WHERE Id = @id AND QuantityInStock >= @qty;
```

If `@@ROWCOUNT = 0`, roll back and return `409 Conflict` with the affected item. Do this inside the same transaction as the order insert, or use a reservation table with expiry.
8. Insert an outbox message in the same transaction (`OrderPlaced`).
9. Commit.
10. Delete/clear the cart **after** the commit. If the delete fails, leave it; the idempotency key prevents duplicate orders.
11. Create the payment intent and store its ID. Handle webhooks idempotently; verify signatures.
12. On payment failure/timeout, transition the order to `Cancelled` and return stock via the outbox/saga.

Do **not** reserve stock when adding to the cart. Cart additions are intent, not a hold. If the business wants holds, use an explicit reservation with a short expiry and show the countdown.

### 6.5 Guest carts and login merge

- Issue an opaque, signed, `HttpOnly`, `Secure`, `SameSite=Lax` cookie for guests. Do not put a raw sequential ID in the cookie.
- On login, merge the guest cart into the user cart: sum quantities, cap at max/stock, keep the earliest `addedAt`, then delete the guest key.
- Prevent cart fixation: rotate the guest ID on login and on privilege changes.
- Expire guest carts aggressively (e.g., 7 days) and authenticated carts later (e.g., 30 days).
- On account deletion, delete the cart (GDPR).

### 6.6 Failure, eviction, and high availability

- Set `AbortOnConnectFail=false` and configure connect/sync/async timeouts; do not crash the API if Redis is unavailable at startup.
- Use readiness checks for Redis; keep liveness independent.
- Add a circuit breaker/timeout around cart calls. Return `503` with `Retry-After` for cart endpoints while catalog remains available.
- Decide the degradation mode: fail cart writes, fall back to SQL, or queue? Document it.
- If the cart is authoritative, use `maxmemory-policy noeviction`, monitor memory, and add a replica + Sentinel/Cluster or a managed Redis with HA.
- If the cart is disposable, `allkeys-lru` is acceptable but carts will disappear under pressure; use a separate instance from the catalog cache.
- Enable AOF (`appendfsync everysec`) and test failover. RDB snapshots alone can lose minutes of data.
- Capacity: estimate bytes per cart (~0.5–2 KB), multiply by peak carts, add 30–50% headroom, and alert at 70–80% memory.
- Never expose Redis publicly; use ACLs, TLS, and a private network.

### 6.7 Security and privacy

- Authorize every cart/order operation against the authenticated user; prevent IDOR.
- Do not accept prices, totals, or user IDs from the client.
- Rate-limit cart writes and checkout attempts per user/IP.
- Store no payment card data. Use the payment provider’s hosted fields/elements and keep PCI scope minimal.
- Redact cart contents from logs if they can contain sensitive items; log IDs and quantities, not full payloads.
- Delete carts on account deletion and honor retention policies.

### 6.8 Observability

Track:

- `cart_operations_total{operation,result}` — add/update/remove/clear, success/conflict/error.
- `cart_size_items` histogram and `cart_ttl_seconds`.
- Redis command latency, errors, timeouts, connected clients.
- Redis memory used, evictions, keyspace hits/misses.
- Checkout conversion: carts created, checkouts started, orders paid, stock conflicts, payment failures.
- Trace cart → SQL product lookup → checkout transaction → payment provider.

Alert on Redis memory > 80%, eviction rate > 0 for the cart instance, cart error rate, checkout failure rate, and p95 latency above the SLO.

### 6.9 Minimal C# shape

```csharp
public interface ICartService
{
    Task<Cart> GetAsync(string userId, CancellationToken ct);
    Task<Cart> AddItemAsync(string userId, int productId, int quantity, CancellationToken ct);
    Task<Cart> SetQuantityAsync(string userId, int productId, int quantity, CancellationToken ct);
    Task RemoveItemAsync(string userId, int productId, CancellationToken ct);
    Task ClearAsync(string userId, CancellationToken ct);
    Task<Cart> MergeGuestAsync(string userId, string guestId, CancellationToken ct);
}
```

`RedisCartService` should depend on `IConnectionMultiplexer` and a read-only product query service (or `StoreContext`) for validation, and should return domain results rather than throwing raw Redis exceptions. Keep checkout in a separate `CheckoutService` with a SQL transaction and idempotency.

### 6.10 Redis configuration baseline

For a production cart instance (illustrative):

```conf
appendonly yes
appendfsync everysec
maxmemory 2gb
maxmemory-policy noeviction
protected-mode yes
# requirepass / ACL from a secret, not a command-line argument
# tls-port / tls-cert-file / tls-key-file for TLS
```

For a pure cache instance, `maxmemory-policy allkeys-lru` is appropriate, but do not mix it with authoritative carts. Use separate deployments.

---

## 7. Recommended target architecture

Keep the modular monolith; do not split into microservices until scale or team boundaries justify it.

```text
Browser
  │ HTTPS
  ▼
nginx (TLS, HSTS, rate limit, static assets, security headers)
  │ /api/*, /health
  ▼
ASP.NET Core API
  ├── Auth (Identity/OIDC, JWT/cookies, RBAC)
  ├── Catalog module (products, search, images)
  ├── Cart module (Redis, TTL, merge)
  ├── Orders module (SQL, state machine, idempotency)
  ├── Payments module (provider, webhooks, outbox)
  └── Admin/moderation
        │
        ├── SQL Server (catalog, users, orders, outbox, audit)
        ├── Redis (cart, cache, rate limits)
        ├── Object storage + CDN (images)
        └── Background worker (outbox, reservations, email, cleanup)

Observability: OpenTelemetry → OTLP/Prometheus/Grafana or App Insights
Secrets: Key Vault/Secrets Manager, not files in the repo
```

Add a small `Application` project or feature folders when cart/checkout logic arrives. Controllers should not talk to Redis or EF directly for complex flows.

---

## 8. Roadmap

### Phase 0 — unblock (hours)

- Resolve merge conflicts in `Dockerfile`, `Makefile`, `API.http`.
- Fix `gen-secrets.sh` syntax and remove broken/undefined-variable blocks.
- Set secret file permissions to `600`/`640` with ACLs; rotate exposed credentials.
- Add a CI merge-marker check and `sh -n gen-secrets.sh`.
- Verify `make up`, `docker compose build`, and `/health` through nginx.

### Phase 1 — production MVP (1–2 weeks)

- Authentication/authorization and RBAC; lock down product writes.
- Cart + checkout + stock concurrency + idempotency; Redis design per section 6.
- EF concurrency token, constraints, indexes, DTO validation, cancellation tokens, retry policy.
- Split liveness/readiness; add structured logs, correlation IDs, basic metrics, and alerts.
- Rate limiting and security headers; real TLS certificate in staging.
- Backups + restore drill; define RPO/RTO.
- Unit/integration tests and CI gates; fix `make test`.

### Phase 2 — hardening and scale (2–6 weeks)

- HA SQL/Redis (managed services or replicas), private networking, Key Vault/managed identity.
- CDN, response caching, full-text search, image pipeline.
- Load tests and SLOs; capacity planning.
- Payments, refunds, tax/shipping, notifications, outbox worker.
- IaC, staging/prod environments, blue/green or rolling deploys, rollback runbook.
- SAST/DAST, dependency/container scanning, SBOM, pen test.
- GDPR/data retention, audit review, incident response, on-call.

---

## 9. Production release checklist

### Build and deploy

- [ ] No merge markers anywhere; CI guard in place.
- [ ] `dotnet build` and `dotnet test` pass.
- [ ] `docker compose config` and `docker compose build` pass.
- [ ] `make up` works on a clean checkout.
- [ ] Images pinned by version/digest; SBOM generated.
- [ ] Migration job is separate, least-privilege, and tested against a production-like database.
- [ ] Rollback/forward-fix plan for migrations documented and rehearsed.

### Security

- [ ] Authentication and RBAC on all writes.
- [ ] Ownership checks for seller resources.
- [ ] Rate limiting for auth, writes, search, and cart.
- [ ] HSTS, CSP, `nosniff`, `Referrer-Policy`, `Permissions-Policy`.
- [ ] CA-issued TLS certificate with automated renewal.
- [ ] Secrets in a vault; 600/640/ACL; rotated.
- [ ] SQL least privilege; `sa` not used by the app; certificate validation enabled.
- [ ] Redis ACL/TLS; not publicly exposed.
- [ ] Dependency/container/secret scans clean or triaged.
- [ ] Audit logging for sensitive actions.

### Data

- [ ] `rowversion`/concurrency handling on mutable aggregates.
- [ ] Check constraints and max lengths.
- [ ] Indexes for catalog filters/sorts and order lookups.
- [ ] Backup/PITR configured; restore drill passed.
- [ ] Soft delete/audit strategy for products and orders.
- [ ] Money/currency model agreed.
- [ ] GDPR export/delete and retention policy.

### Cart and checkout

- [ ] Cart ownership and guest merge defined.
- [ ] Atomic add/update/remove; TTL and caps.
- [ ] Server-side repricing; never trust client totals.
- [ ] Stock decrement atomic; no oversell.
- [ ] Checkout idempotency; duplicate requests safe.
- [ ] Payment webhooks verified and idempotent.
- [ ] Redis outage behavior documented and tested.

### Operations

- [ ] Liveness/readiness split; probes configured.
- [ ] Structured logs, traces, metrics, dashboards, alerts.
- [ ] Resource limits and log rotation.
- [ ] Network segmentation; only nginx public.
- [ ] Graceful shutdown and connection draining.
- [ ] Runbooks: deploy, rollback, migration failure, Redis down, DB failover, payment outage.
- [ ] Staging environment mirrors production.
- [ ] Load test meets the SLO.

---

## Appendix A — Verification commands

```sh
# Build (passes today)
dotnet build backend/Ecommerce.slnx --configuration Release --no-restore

# Compose syntax (passes today)
docker compose config --quiet

# Makefile parse (fails today)
make -n up

# Dockerfile parse (fails today)
DOCKER_BUILDKIT=0 docker build \
  -f backend/API/Dockerfile backend \
  --target runtime -t marketplace-api-check

# Secret script syntax (fails today)
sh -n gen-secrets.sh

# Feature presence checks
grep -ri cart backend --include="*.cs"
grep -rE "Authorize|AddAuthentication|AddAuthorization" backend --include="*.cs"
grep -rE "RateLimiter|ForwardedHeaders|ProblemDetails|AddResponseCompression" backend --include="*.cs"

# Secret permissions (inspect, do not print contents)
stat -c '%a %U:%G %n' secrets secrets/* secrets/certs/*
```

## Appendix B — Key file/line index

| Finding | Location |
| --- | --- |
| Dockerfile merge markers | `backend/API/Dockerfile:16-39` |
| Makefile merge markers | `Makefile:53-57` |
| API.http merge markers | `backend/API/API.http:1-59` |
| Secret script syntax / 644 | `gen-secrets.sh:9-11, 24-26, 40-72` |
| No auth on writes | `backend/API/Controllers/ProductsController.cs:34-82` |
| No auth registration | `backend/API/Program.cs:10-32` |
| `sa` / trust cert | `backend/Infrastructure/Configuration/DatabaseConnection.cs:23-31` |
| Developer edition | `docker-compose.yml:15`, `.env.example:7` |
| Startup seeding | `backend/API/Program.cs:42-52`, `backend/Infrastructure/Data/StoreContextSeed.cs:9-32` |
| Sync `Exists` | `backend/Infrastructure/Data/GenericRepository.cs:36-39` |
| All-column update | `backend/Infrastructure/Data/GenericRepository.cs:25-29` |
| No indexes/constraints | `backend/Infrastructure/Config/ProductConfiguration.cs:9-15`, `backend/Infrastructure/Migrations/20260924101131_InitialCreate.cs:13-30` |
| No `AsNoTracking` | `backend/Infrastructure/Data/GenericRepository.cs:10-18, 46-68` |
| Search `ToLower().Contains` | `backend/Core/Specifications/ProductSpecification.cs:9-12` |
| No `ThenBy` | `backend/Core/Specifications/BaseSpecification.cs:14-26, 38-64` |
| Error middleware | `backend/API/Middleware/ExceptionMiddleware.cs:7-41` |
| Redis sync connect | `backend/API/Program.cs:23` |
| Redis only health | `backend/API/RedisHealthCheck.cs:4-19` |
| Nginx header/security gaps | `nginx/nginx.conf:19-59` |
| Healthcheck port mismatch | `docker-compose.yml:109, 119-120, 137-142` |
| CI no tests | `.github/workflows/build.yml:39-57` |
| Broken `make test` | `Makefile:12-30` |
| Stale README | `README.md:114-155` |
| Stale DevOps report | `docs/DEVOPS_BACKEND_REPORT.md:271-286` |

---

## Appendix C — The five changes with the highest production impact

If the team can only do five things next, do these in order:

1. **Resolve the build blockers and make `make up` work again.** Nothing else matters until the image builds and the secret generator runs.
2. **Add authentication and lock down product writes.** This turns an open catalog into a marketplace with accountable actors.
3. **Implement the cart and checkout vertical slice with stock safety and idempotency.** This is the core product; Redis is an implementation detail, not a substitute for the checkout design.
4. **Move off `sa`, fix secret permissions, and enable real TLS.** This removes the most severe security exposure.
5. **Add backups, a restore drill, structured logs, and tests.** These are the minimum controls that let you operate and improve the system without guessing.
