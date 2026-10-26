# Auth and cart implementation guide

This is a **guide, not an implementation**. Authentication and the cart are intentionally left out of the Phase 0 fixes. The goal is to add them as small vertical slices without breaking the catalog or the deployment.

Read [P0-2 and section 6 of the production readiness review](PRODUCTION_READINESS_REVIEW.md#6-cart--redis-target-design) first. This guide turns those recommendations into an order of work.

---

## Part A — Authentication and authorization

### A1. Choose the session model

For an Angular app served same-origin through nginx, the simplest secure default is:

- ASP.NET Core Identity for users, password hashing, lockout, email confirmation, and 2FA.
- HttpOnly, Secure, SameSite=Lax cookies for the session.
- Antiforgery tokens for state-changing requests.

Choose JWT access/refresh tokens instead only if you need separate mobile/third-party clients or a stateless API tier. Do not mix both without a clear reason.

If you choose cookies:

- Configure `Cookie.SecurePolicy = Always`, `HttpOnly = true`, `SameSite = Lax`.
- Add antiforgery validation and send the token to Angular via a non-HttpOnly cookie or an endpoint.
- Add CSRF protection to `POST`/`PUT`/`PATCH`/`DELETE`.
- Persist Data Protection keys if you run more than one API replica.

If you choose JWT:

- Short-lived access token (10–15 minutes).
- Rotating refresh token stored **hashed** in SQL, with revocation and reuse detection.
- Signing key from a secret manager, with rotation.
- No tokens in `localStorage` if you can avoid it; prefer secure cookies.

### A2. Add the domain model

Start minimal:

```csharp
public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class SellerProfile
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
}
```

Add `SellerId` (or `OwnerId`) to `Product`. Without ownership, every seller can edit every product.

Roles: `Buyer`, `Seller`, `Admin`. Keep authorization policy-based, not scattered role strings.

### A3. Wire Identity into EF Core

- Add `Microsoft.AspNetCore.Identity.EntityFrameworkCore`.
- Make `StoreContext` inherit `IdentityDbContext<AppUser>`.
- Add `DbSet<SellerProfile>` and the `Product.SellerId` relationship.
- Create a migration and apply it through the existing `ef-update` job.
- Seed roles through a controlled migration/seed step, not a hardcoded admin password.

### A4. Register services and middleware

In `Program.cs`, order matters:

```csharp
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
.AddEntityFrameworkStores<StoreContext>()
.AddDefaultTokenProviders();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Catalog.Write", p => p.RequireRole("Seller", "Admin"));
    options.AddPolicy("Catalog.Admin", p => p.RequireRole("Admin"));
});

app.UseAuthentication();
app.UseAuthorization();
```

If you use cookies, add antiforgery middleware and validation. If you use JWT, add the bearer handler and `UseAuthentication` before `UseAuthorization`.

### A5. Protect the catalog

- Keep `GET /api/products` anonymous.
- Add `[Authorize(Policy = "Catalog.Write")]` to `POST`, `PUT`, and `DELETE`.
- Do not rely on the route ID alone. Load the product and check `product.SellerId == User.FindFirstValue(ClaimTypes.NameIdentifier)` unless the user is an admin.
- Return `403` for a non-owner, `404` if you do not want to reveal existence.
- Add an admin-only moderation endpoint for takedown/approval.
- Add rate limits to login, registration, password reset, and product writes.

### A6. Account endpoints

Minimum viable set:

```text
POST /api/auth/register
POST /api/auth/login
POST /api/auth/logout
POST /api/auth/refresh        (JWT)
GET  /api/auth/me
POST /api/auth/confirm-email
POST /api/auth/forgot-password
POST /api/auth/reset-password
POST /api/auth/2fa/enable
POST /api/auth/2fa/verify
```

Requirements:

- Email confirmation before selling.
- Lockout and breached-password checks.
- 2FA for sellers/admins.
- Audit log for login, failed login, role change, and password reset.
- Generic error messages that do not reveal whether an email exists.

### A7. Tests for auth

- Anonymous `POST /api/products` → `401`.
- Buyer `POST` → `403`.
- Seller `POST` → `201`.
- Seller `PUT` another seller's product → `403`.
- Admin `PUT` any product → `204`.
- Expired/revoked token → `401`.
- CSRF missing/invalid (cookie mode) → `400`.
- Rate limit exceeded → `429`.

### A8. Auth milestones

1. Add Identity tables, roles, and migration; verify login works locally.
2. Add `[Authorize]` to writes and ownership checks; add tests.
3. Add refresh/revocation or cookie/CSRF hardening.
4. Add 2FA and email confirmation.
5. Add audit logging and rate limits.

Do not expose the write API publicly until steps 1–2 are done.

---

## Part B — Redis-backed cart

### B1. Decide the source of truth

Recommended default:

- **Redis** is the hot cart store.
- **SQL** is authoritative for orders, order lines, payments, and stock.
- The cart is allowed to be lost on Redis failure; document that RPO.
- If cart loss is unacceptable, persist a cart snapshot to SQL, or make SQL the authoritative cart and use Redis as a read-through cache.

Do not store prices as trusted data. Store product IDs, quantities, and a display snapshot; reprice at checkout.

### B2. Key model

```text
cart:{userId}
cart:guest:{opaqueId}

hash fields:
  "v"           -> "1"
  "updatedAt"   -> ISO-8601
  "<productId>" -> {"qty":2,"unitPrice":19.99,"currency":"USD","addedAt":"..."}

TTL: 14–30 days, sliding on write
```

Rules:

- Cap items per cart (e.g., 100) and quantity per line (e.g., 99).
- Use a key prefix (`marketplace:cart:`).
- Keep carts on a Redis instance separate from the catalog cache if eviction policies differ; eviction is instance-wide, not per logical DB.
- Do not store PII or payment data.
- Use `SCAN`, never `KEYS`, for admin inspection.

### B3. Atomic operations

Use `StackExchange.Redis` and Lua (or `WATCH/MULTI` with retry). Do not use `IDistributedCache` for read-modify-write cart logic.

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

Use the same approach for set-quantity, remove, clear, and guest merge.

### B4. Service shape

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

`RedisCartService` depends on `IConnectionMultiplexer` and a product query service. Keep checkout in a separate `CheckoutService`; do not put SQL transactions inside the Redis cart service.

### B5. Cart endpoints

```text
GET    /api/cart
POST   /api/cart/items              { productId, quantity }
PUT    /api/cart/items/{productId}  { quantity }
DELETE /api/cart/items/{productId}
DELETE /api/cart
POST   /api/cart/merge              (after login, if using guest cart)
POST   /api/checkout                (idempotency key required)
```

Every endpoint must derive the user ID from the authenticated principal. Never accept a `userId` or `cartId` from the request body.

### B6. Checkout transaction

1. Load the cart from Redis.
2. Load all referenced products from SQL in one query.
3. Drop missing/inactive items; clamp quantities to stock; report changes.
4. Reprice every line from the current catalog; recompute totals server-side.
5. Begin a SQL transaction.
6. Check the `Idempotency-Key` (unique per user); return the stored result if it exists.
7. Insert `Order` and `OrderLine` rows with price snapshots.
8. Decrement stock atomically:

```sql
UPDATE Products
SET QuantityInStock = QuantityInStock - @qty
WHERE Id = @id AND QuantityInStock >= @qty;
```

If zero rows are affected, roll back and return `409` with the item details.

9. Insert an outbox message in the same transaction.
10. Commit.
11. Delete/clear the cart after commit. If deletion fails, leave it; the idempotency key prevents duplicate orders.
12. Create the payment intent; handle webhooks idempotently; return stock on cancellation/timeout.

Do not reserve stock when adding to the cart. If the product needs a hold, add an explicit reservation with an expiry.

### B7. Failure behavior

- `AbortOnConnectFail=false` (already configured) so Redis downtime does not crash startup.
- Readiness fails while Redis is down; liveness stays healthy.
- Cart endpoints return `503` with `Retry-After`; catalog remains available.
- Add a circuit breaker/timeout around Redis.
- Cart Redis: `maxmemory-policy noeviction` + replica/AOF if carts are authoritative; `allkeys-lru` only for a disposable cache.
- Keep catalog cache and cart data on separate Redis deployments if their policies conflict.

### B8. Tests for cart

- Add/update/remove with quantity caps.
- Two concurrent increments do not lose an update.
- Expired TTL removes the cart.
- Guest cart merges into user cart on login.
- Price changes between add and checkout are repriced.
- Out-of-stock at checkout returns `409` and does not create an order.
- Retrying checkout with the same idempotency key creates one order.
- Redis down: cart `503`, catalog `200`, liveness `200`, readiness `503`.

### B9. Cart milestones

1. Add `ICartService`, `RedisCartService`, key prefix, TTL, and Lua scripts.
2. Add `CartController` and tests with a real Redis container.
3. Add `Order`/`OrderLine`/idempotency/outbox tables and checkout transaction.
4. Add stock decrement and conflict handling.
5. Add payment webhook and compensation flow.
6. Add cart metrics and alerts.

---

## Suggested delivery order

| Order | Deliverable | Why first |
| --- | --- | --- |
| 1 | Identity tables + login + roles | Nothing else can be owned or authorized without it |
| 2 | `[Authorize]` + seller ownership on product writes | Closes the anonymous write API |
| 3 | Cart service + endpoints + tests | Core marketplace behavior |
| 4 | Checkout + idempotency + stock | Prevents overselling and duplicate orders |
| 5 | Payments + webhooks + refunds | Completes the purchase flow |
| 6 | Observability, rate limits, 2FA, backups | Production hardening |

**Do not build the cart before authentication.** A cart needs a stable, trustworthy user identity; otherwise guest-cart keys become an authorization problem.
