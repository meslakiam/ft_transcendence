# Orders API — draft backend implementation

This feature adds persisted, buyer-owned **pending-payment** orders to the existing
ASP.NET Core API. It does **not** charge a card, reserve/decrement stock, or finalize payment.

## Endpoints

All endpoints require an authenticated buyer (existing Identity cookie/bearer scheme).

| Method | URL | Behavior |
| --- | --- | --- |
| POST | `/api/orders` | Create an order from the user's server-side Redis cart; return 201. A retry with the same checkoutId returns 200 and the same order. |
| GET | `/api/orders` | Return buyer's orders, newest first, paginated (`page=1&pageSize=20`, maximum pageSize 100). |
| GET | `/api/orders/{id}` | Return an owned order, or 404 for missing/another user's order. |

Example POST body:

```json
{
  "checkoutId": "2358a95b-c337-4eba-a79b-e40966432881",
  "shippingAddress": {
    "fullName": "Recipient Example",
    "line1": "Example street",
    "city": "Example city",
    "state": "Example region",
    "postalCode": "10000",
    "country": "MA"
  }
}
```

The frontend must generate a UUID **once per checkout attempt** and reuse it
when retrying. Never generate a new UUID for a network retry.

Checkout checks the authenticated user's Redis cart, duplicates/quantities,
current product availability/stock/price, **seller ownership**, and current delivery method/price.
The buyer supplies `shippingAddress.fullName` (required, max 200 characters).
Order items snapshot product, seller and price; shipping address and delivery
values are also snapshotted. No price, product, user or payment fields are accepted
from the client. On successful persistence the cart is cleared (best effort).

Orders stay `PendingPayment`. **Only a trusted payment webhook flow** should mark
them `Paid`. The payment phase still needs an idempotent PaymentIntent, webhook
signature verification and deduplication, inventory reservation or transactional
stock deduction, payment reconciliation and refund handling. A PendingPayment
order does not guarantee product stock will remain available.

## Cross-PR integration blocker

This branch is **not merge-ready** until the team agrees on the Order aggregate in
[PR #77](https://github.com/meslakiam/ft_transcendence/pull/77).

Our API currently uses `Order.CheckoutId`, `Order.Items`, `OrderAddress`,
`DeliveryPrice`, and `Core.Entities.OrderStatus`. Teammate A's schema instead
uses `Order.SellerOrders` with nested items, `DeliveryFee`, a string shipping
address, and `Core.Enums.OrderStatus`. **Do not merge the duplicate Order
entities/configurations from both PRs unchanged.** We will adapt our controller,
service and DTOs after the schema contract is finalized, without editing
Teammate A's branch.

All purchasable products must have an `OwnerId`; legacy or seeded products
without a seller are rejected at checkout rather than silently creating
unfulfillable seller orders. Teammate A owns the source-data policy/backfill.

## Database — action for Teammate A

The branch includes `Order` / `OrderItem` / `OrderAddress` entities,
`OrderConfiguration`, `OrderItemConfiguration`, and `StoreContext` DbSets.
**No migration was generated or applied**, because all migrations are owned
by Teammate A.

On a development database after reviewing this branch:

```bash
cd backend
dotnet ef migrations add AddOrders -s API -p Infrastructure
# Inspect generated migration and snapshot, then on a disposable/test DB:
dotnet ef database update -s API -p Infrastructure
dotnet build Ecommerce.slnx
```

Do not run this against a shared/production database without the team's review.

## Suggested regression tests

1. No auth => 401 on all endpoints.
2. Empty cart => 400. Missing/invalid delivery method => 400.
3. Valid cart and shipping address (including fullName) => 201, pending order and product snapshots.
4. Same checkoutId after cart clear => 200 with the same order ID.
5. Another user's order ID => 404. Order list excludes other users' data.
6. Invalid quantity / product removed / low stock / missing seller => 400/409, no order created.
7. Simultaneous duplicate checkoutId requests => one persisted order,
   second returns it (unique `BuyerId+CheckoutId` SQL constraint).
8. Product price edited after order => old order remains at snapshot price.
9. Cart removal failure after successful DB write => order still returned.
10. Confirm no inventory is decremented and no payment marked successful.

**Validation status:** source changes were inspected against the current `main`
branch, but no .NET SDK, SQL Server or Redis runtime was available in the
editing environment, so build/integration tests have not yet been executed.

## Manual API regression requests

See `backend/API/Orders.http` for authenticated request examples, retry
checks and ownership-negative tests. These are manual scenarios, not executed
integration tests.
