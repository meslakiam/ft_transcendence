# Phase 0 fixes applied

**Date:** 23 October 2026  
**Scope:** release-blocking build/setup defects and low-risk production hardening.  
**Not in scope:** authentication, authorization, the Redis cart, and checkout — these are guided in [P0-2 and section 6 of the production readiness review](PRODUCTION_READINESS_REVIEW.md#6-cart--redis-target-design).

## 1. Summary

| Problem | Fix | Verified |
| --- | --- | --- |
| Merge markers in Dockerfile, Makefile, API.http | Resolved; Dockerfile restore/copy/build/publish order restored | `docker build --target build` and `--target runtime` pass |
| Makefile duplicate `env`, broken `test` port | Clean rewrite; `SECRETS_GID` export; tests go through nginx HTTPS | `make -n up` parses |
| `gen-secrets.sh` syntax error + broken connection-string block | Rewritten; `sh -n` passes; stale files removed | `sh -n gen-secrets.sh` passes |
| Secrets world-readable (`644`) | Directories `700`; password/key `640`; group `SECRETS_GID`; Compose `group_add` | UID 10001 and 1654 can read with group 1000 |
| Compose API healthcheck hardcodes 8080 | `${API_PORT:-8080}` used consistently for env, expose, healthcheck | `docker compose config` passes |
| SQL Server reported healthy before `Ecommerce` finished recovery | Healthcheck waits for all user databases to be `ONLINE` | `make up` passes |
| Host port 80 already occupied | Local `.env` uses the documented `HTTP_PORT=8081` / `HTTPS_PORT=8443` | nginx healthy on 8081/8443 |
| `MSSQL_PID` hardcoded Developer | `${MSSQL_PID:-Developer}`; local default unchanged | `docker compose config` passes |
| No liveness/readiness split | `/health/live`, `/health/ready`, `/health` alias | `dotnet build` passes |
| Redis startup crash if unavailable | `AbortOnConnectFail=false`, timeouts, client name | `dotnet build` passes |
| No SQL transient retry | `EnableRetryOnFailure` + command timeout | `dotnet build` passes |
| Unhandled exceptions not logged | `ILogger` + client-disconnect handling | `dotnet build` passes |
| `DB_USER` silently defaulted to `sa` | Startup fails if `DB_USER` is missing; local `.env` still says `sa` | `dotnet build` passes |
| Missing nginx security/caching/proxy headers | Added safe headers, gzip, static caching, forwarded host/port; removed bogus `Connection: upgrade` | `nginx -t` passes |
| No CI guard for merge markers | Added marker and shell-syntax checks | Workflow updated |
| Stale README/service docs | Updated catalog, secrets, health, and status sections | Manual review |

## 2. Build unblocked

### Dockerfile

The conflict markers were removed, but the resolved version was also missing `COPY . .` before the build. The fixed build stage is:

```dockerfile
COPY API/API.csproj API/
COPY Core/Core.csproj Core/
COPY Infrastructure/Infrastructure.csproj Infrastructure/

RUN dotnet restore API/API.csproj

COPY . .

RUN dotnet build API/API.csproj \
    --configuration Release \
    --no-restore

FROM build AS efupdate
ARG EF_VERSION=10.0.11
RUN dotnet tool install dotnet-ef \
    --tool-path /tools \
    --version ${EF_VERSION}

FROM build AS publish
RUN dotnet publish API/API.csproj \
    --configuration Release \
    --no-build \
    --output /app/publish
```

Verified with the legacy builder (BuildKit could not write its state file in this sandbox):

```sh
DOCKER_BUILDKIT=0 docker build -f backend/API/Dockerfile backend --target build
DOCKER_BUILDKIT=0 docker build -f backend/API/Dockerfile backend --target runtime
```

Both completed successfully. The `efupdate` stage also installed `dotnet-ef 10.0.11` successfully during the runtime build.

### Makefile

- Removed the duplicate `env` target and the conflict markers.
- Added `SECRETS_GID` export so Compose and the secret generator use the same group.
- Fixed `make test` to use the public nginx HTTPS port instead of the unpublished API port.
- Added `--insecure` for the self-signed development certificate and `host.docker.internal` for the Postman container.

```make
HTTPS_PORT ?= 8443
SECRETS_GID ?= $(shell id -g)
export SECRETS_GID

test: up
	@for i in $$(seq 1 30); do \
		if curl -kfsS "https://localhost:$(HTTPS_PORT)/health" > /dev/null; then \
			break; \
		fi; \
		sleep 1; \
	done
	docker run --rm \
		--add-host=host.docker.internal:host-gateway \
		-v "$(PWD)/test/postman:/etc/newman" \
		postman/newman:alpine \
		run /etc/newman/transcendence.postman_collection.json \
		--insecure \
		--env-var baseUrl=https://host.docker.internal:$(HTTPS_PORT)
```

### API.http

The file now targets the nginx HTTPS endpoint and includes health, pagination, product reads, brands/types, and CRUD requests:

```http
@API_SCHEME = https
@API_HOST = localhost
@API_PORT = 8443
@API_HostAddress = {{API_SCHEME}}://{{API_HOST}}:{{API_PORT}}
```

## 3. Secret generator and permissions

The old script had an orphaned `if` block, an unclosed `if`, and a dead block that wrote a connection string from undefined lowercase variables. The new script:

- passes `sh -n`;
- uses `umask 077`;
- creates `secrets/` and `secrets/certs/` with mode `700`;
- creates the password and TLS key with mode `640`;
- group-owns them with `SECRETS_GID`;
- removes the broken connection-string generation entirely.

```sh
umask 077

SECRETS_GID="${SECRETS_GID:-$(id -g)}"
chgrp "$SECRETS_GID" "$PASSWORD_FILE" "$KEY_FILE"
chmod 640 "$PASSWORD_FILE" "$KEY_FILE"
chmod 644 "$CERT_FILE"
chmod 700 "$SECRETS_DIR" "$CERT_DIR"
```

Compose gives the SQL Server and API containers the same supplementary group:

```yaml
secrets:
  - db_sa_password

group_add:
  - "${SECRETS_GID:-1000}"
```

This replaces world-readable `644` files without requiring ACLs. The current files are:

```text
700 secrets
700 secrets/certs
640 secrets/db_sa_password
640 secrets/certs/dev.key
644 secrets/certs/dev.crt
```

Verified by running Alpine as the actual container UIDs with the supplementary group:

```sh
docker run --rm --user 10001:10001 --group-add 1000 \
  -v "$PWD/secrets/db_sa_password:/run/secrets/db_sa_password:ro" \
  alpine sh -c 'test -r /run/secrets/db_sa_password && echo readable'

docker run --rm --user 1654:1654 --group-add 1000 \
  -v "$PWD/secrets/db_sa_password:/run/secrets/db_sa_password:ro" \
  alpine sh -c 'test -r /run/secrets/db_sa_password && echo readable'
```

Both printed `readable`.

Removed stale files:

- `secrets/db_password`
- `secrets/connection_string`
- `CONNECTION_STRING_FILE` from the local `.env`

**Rotation:** the old password and private key were readable by every local user. They were not rotated automatically, because changing the SQL Server password requires a coordinated restart and a database credential update. Rotate them before treating this machine as trusted:

```sh
./gen-secrets.sh --regenerate-certs   # new TLS certificate/key
# Change the SQL Server password separately, then update secrets/db_sa_password.
```

For a disposable local database, `make fclean && make up-build` regenerates everything, but deletes the database and Redis data.

## 4. Compose alignment

```yaml
environment:
  ASPNETCORE_HTTP_PORTS: ${API_PORT:-8080}
  ...
expose:
  - "${API_PORT:-8080}"
...
healthcheck:
  test: ["CMD-SHELL", "curl --fail --silent http://127.0.0.1:${API_PORT:-8080}/health >/dev/null || exit 1"]
```

If `API_PORT` changes, the server, exposed port, and healthcheck now stay in sync.

The SQL Server healthcheck used to be `SELECT 1`, which can pass while the
existing `Ecommerce` database is still recovering after a container restart.
`ef-update` then tried `CREATE DATABASE [Ecommerce]` and failed with error 1801.
The healthcheck now waits for user databases to be online:

```yaml
test:
  [
    "CMD-SHELL",
    "/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P \"$$(cat /run/secrets/db_sa_password)\" -C -b -Q \"IF EXISTS (SELECT 1 FROM sys.databases WHERE database_id > 4 AND state_desc <> 'ONLINE') BEGIN RAISERROR('A user database is not online', 16, 1); END ELSE SELECT 1;\" >/dev/null || exit 1"
  ]
```

`-b` makes `sqlcmd` return a non-zero exit code on `RAISERROR`. On a first run
with no user database, the condition is false and the healthcheck passes.

`MSSQL_PID` is configurable instead of hardcoded:

```yaml
MSSQL_PID: ${MSSQL_PID:-Developer}
```

The local default remains Developer; a production deployment must set a licensed edition and a non-`sa` application login.

## 5. Runtime hardening

### SQL Server retry and timeout

`backend/API/Program.cs`:

```csharp
builder.Services.AddDbContext<StoreContext>(options =>
    options.UseSqlServer(databaseConnection, sql =>
    {
        sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
        sql.CommandTimeout(30);
    }));
```

### Redis reconnect-friendly options

```csharp
var redisOptions = ConfigurationOptions.Parse(redisConnection);
redisOptions.AbortOnConnectFail = false;
redisOptions.ConnectRetry = 3;
redisOptions.ConnectTimeout = 5000;
redisOptions.SyncTimeout = 5000;
redisOptions.AsyncTimeout = 5000;
redisOptions.ClientName = "marketplace-api";

builder.Services.AddSingleton<IConnectionMultiplexer>(
    _ => ConnectionMultiplexer.Connect(redisOptions));
```

This means a Redis restart no longer crashes API startup; readiness reports the dependency as unavailable instead.

### Health split

```csharp
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});
app.MapHealthChecks("/health/ready");
app.MapHealthChecks("/health"); // compatibility alias for Compose/nginx
```

SQL Server and Redis checks are tagged `ready`; the liveness endpoint runs no dependency checks.

### Exception logging

`ExceptionMiddleware` now:

- logs the method, path, and exception;
- returns without writing when the client has disconnected (`OperationCanceledException` + `RequestAborted`);
- still avoids overwriting a response that has already started.

### No silent `sa` default

`DatabaseConnection` now throws if `DB_USER` is missing instead of silently using `sa`, and adds `ApplicationName`/`ConnectTimeout`:

```csharp
if (string.IsNullOrWhiteSpace(user))
{
    throw new InvalidOperationException(
        "DB_USER must be configured; the application must not default to sa.");
}
```

The local `.env` still sets `DB_USER=sa` for bootstrap; production must create a least-privilege login.

## 6. Nginx hardening

Added:

- `server_tokens off`;
- gzip with `gzip_proxied any`;
- `X-Content-Type-Options`, `Referrer-Policy`, `X-Frame-Options`, `Permissions-Policy`;
- `X-Forwarded-Host` and `X-Forwarded-Port`;
- one-year caching for hashed static assets and no-cache for `index.html`/SPA fallback;
- removed `Connection: upgrade` from every REST request (it disabled upstream keep-alive and was only appropriate for WebSockets).

HSTS is intentionally left commented out until a CA-issued certificate replaces the self-signed development certificate.

Validated with:

```sh
mkdir -p .nginx-test
sed 's/__HTTPS_PORT__/8443/g' nginx/nginx.conf > .nginx-test/nginx.conf
docker run --rm --add-host api:127.0.0.1 \
  -v "$PWD/.nginx-test:/tmp/nginx-test:ro" \
  -v "$PWD/secrets/certs:/etc/nginx/certs:ro" \
  nginx:alpine sh -c \
  'cp /tmp/nginx-test/nginx.conf /etc/nginx/nginx.conf && nginx -t'
rm -rf .nginx-test
```

Result: `syntax is ok` / `test is successful`.

## 7. CI guards

`.github/workflows/build.yml` now rejects merge markers and checks shell syntax before building:

```yaml
- name: Reject merge conflict markers
  run: |
    if grep -RInE '^(<<<<<<<|=======$|>>>>>>>)' \
      --exclude-dir=.git --exclude-dir=bin --exclude-dir=obj \
      --exclude-dir=node_modules .; then
      echo "::error::Merge conflict markers found"
      exit 1
    fi

- name: Validate shell scripts
  run: sh -n gen-secrets.sh
```

## 8. Verification

| Check | Result |
| --- | --- |
| `dotnet build backend/Ecommerce.slnx -c Release --no-restore` | Passed, 0 warnings / 0 errors |
| `sh -n gen-secrets.sh` | Passed |
| `make -n up` | Passed (Makefile parses) |
| `docker compose config --quiet` | Passed |
| `docker build --target build` | Passed |
| `docker build --target runtime` | Passed |
| `nginx -t` | Passed |
| Secret readable by UID 10001 with group 1000 | Passed |
| Secret readable by UID 1654 with group 1000 | Passed |
| Merge-marker grep | No matches |
| `make up` end-to-end | Passed; all long-running services healthy, `ef-update`/`client` exited 0 |
| `https://localhost:8443/health` | `Healthy` |
| `https://localhost:8443/api/Products` | `200`, seeded catalog returned |
| `http://localhost:8081/` | `301` redirect to `https://localhost:8443/` |

**Stack status:** `make up` completed after two environment findings:

1. Host port `80` was already occupied, so the local `.env` uses the documented
   `HTTP_PORT=8081` and `HTTPS_PORT=8443`.
2. The SQL Server healthcheck passed before the existing `Ecommerce` database
   finished recovery; the migration job raced it with `CREATE DATABASE`. The
   healthcheck now waits for user databases to be `ONLINE`.

The running stack is healthy:

```text
api        healthy
mssql      healthy
redis      healthy
nginx      healthy (8081/8443)
client     exited 0
ef-update  exited 0
```

Use `make up-build` after code changes so the API image is rebuilt. The
`group_add` change is already applied to the recreated SQL Server/API
containers; recreate them again only if you change `SECRETS_GID`.

## 9. What was intentionally left for guidance

These were not implemented because they need product decisions or production infrastructure, and the user asked not to implement the auth/cart slice yet:

- **Authentication/authorization** — P0-2 of the review; recommended: Identity/OIDC + JWT/cookies, RBAC, seller ownership, `[Authorize]` on writes.
- **Cart/Redis** — section 6 of the review; recommended: Redis hot cart, SQL-authoritative orders, Lua atomic mutations, TTL, reprice at checkout, idempotent checkout, conditional stock update, Redis HA/eviction policy.
- **Least-privilege SQL** — create `app_user` and `migrator`, remove `sa` from the API, validate SQL TLS, use a licensed production edition.
- **Backups/DR** — automated SQL backups, PITR, restore drills, RPO/RTO.
- **EF data integrity** — `rowversion`, indexes, check constraints, max lengths, soft delete/audit, `AsNoTracking`, cancellation tokens.
- **API validation/contract** — DTOs, validation, ProblemDetails, API versioning, rate limiting.
- **Tests/observability** — unit/integration/E2E tests, structured logs, traces, metrics, dashboards, alerts.

See [PRODUCTION_READINESS_REVIEW.md](PRODUCTION_READINESS_REVIEW.md) for the detailed plan.
