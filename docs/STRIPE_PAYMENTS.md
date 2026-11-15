# Stripe payment backend — implementation and integration checklist

This PR is **not production-ready**. It is built on teammate A's `OrdersSchema` via
the order-query integration branch. No live payment was made, and neither
the .NET build nor database migration was executed in this environment.

## What is implemented

| Task | Backend component |
| --- | --- |
| Create order / per-seller split | `POST /api/orders`, `OrderCheckoutService` |
| Checkout idempotency | `CheckoutId` and unique `(BuyerId, CheckoutId)` SQL index |
| PaymentIntent creation | `POST /api/payments/{orderId}/intent` |
| PaymentIntent idempotency | Server-derived key `souqcraft:order:{orderId}:payment:v1` |
| Stripe webhook | `POST /api/stripewebhooks` with raw-body signature verification |
| Deduplication | `StripeProcessedEvents` table keyed by signed Stripe event ID |
| State machine | `PendingPayment`, `PaymentFailed`, `Paid`, `Cancelled`, `Refunded` |
| Webhook-before-redirect | Intent metadata contains order_id + buyer_id, allowing safe attach |
| Missed-webhook reconciliation | Background worker every 15 min, rotates ID cursor in batches of 100 |
| Refunds | Admin-only `POST /api/payments/{orderId}/refund`, full refund, stable Stripe key |
| Server-side validation | Auth identity, order ownership, authoritative SQL amounts, seller split |
| Manual regression cases | `backend/API/StripePayments.http` |

## How the payment flow works

1. Buyer submits checkoutId (one stable UUID per attempt) and shipping address
   including fullName. The API looks up the **authenticated** buyer's Redis
   cart and SQL products. It groups products by actual `OwnerId` to produce
   one `SellerOrder` per seller and snapshots prices/quantities/names.
2. The API persists a **PendingPayment** order; checkout retries with the
   same checkoutId return the same order. Orders are *not* marked Paid by a
   browser redirect or unverified client payload.
3. Buyer requests `POST /api/payments/{orderId}/intent`. The server
   validates the stored order and totals, creates/retrieves exactly one
   Stripe PaymentIntent, and returns only its client secret to that buyer.
4. Stripe sends signed webhook events. API checks the `Stripe-Signature`
   against the unmodified payload and secret. Handler retrieves current
   authoritative Stripe intent state, checks amount/currency/metadata,
   stores the event ID and updates the order **in the same DB transaction**.
5. Out-of-order/duplicate events do not downgrade Paid/Refunded states.
   If a signed webhook precedes local PaymentIntentId persistence, order_id
   metadata identifies the pre-existing order. Missing orders cause 5xx for
   retry rather than acknowledging the event.
6. Reconciliation checks stored intents for missed webhook updates.
   Refunds are limited to full refunds by Admin and use a stable Stripe key;
   order is marked Refunded only after Stripe confirms a full refund.

## Configuration (owned by teammate E / DevOps)

Provide these as secure runtime configuration values (environment variables
can be named `Stripe__SecretKey` and `Stripe__WebhookSecret`; no secrets
should be committed to the repository):

- `Stripe:SecretKey`: Stripe **test** secret for local/CI testing
- `Stripe:WebhookSecret`: signing secret for the registered webhook endpoint

No Docker, reverse-proxy, Nginx, CI or production secret files are modified
by this PR. Teammate E must arrange an HTTPS callback route to the API,
webhook configuration and secure secret injection when deployment is approved.

Stripe SDK: `Stripe.net` 53.1.0 (official stable release at implementation time).

## Database/migration — teammate A review required

This branch includes a **draft** migration,
`20261115114500_AddStripeCheckoutAndEventReceipts`, adding:

- `Orders.CheckoutId uniqueidentifier NOT NULL`
- A unique index on `(BuyerId, CheckoutId)`
- `StripeProcessedEvents(Id nvarchar(255) PRIMARY KEY, ProcessedAtUtc datetime2)`

Existing Orders are assigned unique checkout IDs using SQL `NEWID()` before
adding the unique index. **Do not apply or merge this draft migration
without A's review**. The base `OrdersSchema` PR #77 is itself outdated and
conflicts with newer main migrations/notification models; PR #80 also changes
Address. Regenerate/reconcile migration designer and snapshot after PR #77
is rebased/approved and before any shared database update.

Suggested test-environment commands (after database owner reviews the branch):

```bash
cd backend
dotnet restore
dotnet build Ecommerce.slnx
dotnet ef migrations has-pending-model-changes -s API -p Infrastructure
dotnet ef database update -s API -p Infrastructure
```

Only point `database update` at an isolated/disposable SQL Server database
until the team verifies migration order and existing records.

## Security / failure-path tests required before merge

- Test two users: each can read/pay only their own orders.
- Without auth, POST Orders and PaymentIntent => 401. Ordinary users
  cannot refund => 403.
- Client amount / currency / seller ID are not accepted in requests.
- Use Stripe test mode and provider-signed test webhooks only.
- Same CheckoutId twice / concurrent requests => only one Order.
- Same order PaymentIntent called twice/concurrently => one Stripe intent.
- Replay webhook event ID => no repeated state changes, always 2xx after
  successful first processing. Invalid signatures and modified body => 400.
- Verify webhook arriving before browser redirect/PaymentIntentId attach.
- Failure delivered after success must not change Paid to PaymentFailed.
- Full refund event / refund replay never double-refunds.
- Missing webhook gets corrected by reconciliation, incl. refunds.
- Seller split: one cart with three seller IDs creates three SellerOrders,
  one Order and one PaymentIntent.
- Deleted/ownerless/low-stock products must not produce a valid order.
- Include migration up/down tests and snapshot comparison on clean SQL DB.

## Important limits

- **No stock reservation or decrement is performed** in this PR. Seller
  availability is checked at checkout but may change before payment;
  implement reservation/fulfillment workflow with teammate A *before live
  charges* to avoid overselling.
- No Stripe Connect transfers, seller payouts, or partial refunds are
  provided. `SellerOrder` is the **per-seller fulfillment split only**.
- Reconciliation polls configured PaymentIntents linked to orders from the
  last 90 days in rotating batches; long-term settlement/reporting needs a
  separate operational strategy.
- Stripe idempotency-key retention is time-limited. If Stripe creates an
  intent but the API fails before persisting its ID, an extremely late retry
  after the provider's retention window needs a recovery/operations policy
  (for example, reconciling orphaned intents) rather than assuming the key
  guarantees uniqueness forever. Test that failure path before live launch.
- A successful HTTP response to PaymentIntent creation is not proof of
  payment. Only signed webhook / verified Stripe reconciliation transitions
  to Paid.
- Stripe is intentionally unconfigured in this branch. Real test-mode
  credentials and integration environments are still needed.
