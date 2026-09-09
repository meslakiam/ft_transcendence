# B — backend features

Rules, books, docs and the shared floor: **[before-the-course.md](before-the-course.md)** — read once, not repeated here.

**Modules — 6 pts:** Standard user management (2) · Advanced permissions — roles, user CRUD (2) · Stripe payments (2)

Tick a line when you have watched it **and** can explain it without notes.

---

## 1 · Floor — after the shared floor

- [ ] **BC S12** #128–142 · 3 h 35 — dependency injection
- [ ] **BC S7** #63–83 · 4 h — model binding and validation
- [ ] **BC S22** #310–314 · 59 m — error handling

**BC S7 decides your grade.** *"Server-side validation on every endpoint he owns"* is your line in the module list.

## 2 · EC S14 — Identity · your biggest block

- [ ] **BC S25** #332–354 · 5 h 03 — Identity, roles, how a password is stored
- [ ] **BC S29** #390–402 · 4 h 10 — JWT, refresh, checking a token per request
- [ ] **b3 ch8** p309–339 — hashing, signing, secure random
- [ ] **b2 ch5** · 2 h — authentication and authorization, claims and policies

## 3 · EC S16 · S18 — Stripe and webhooks

- [ ] **BC S13** #143–149 · 58 m — environments; the Stripe secret is not in the file
- [ ] **BC S14** #150–163 · 2 h 50 — configuration, options pattern, `HttpClient`
- [ ] **b2 ch10** · 3 h — typed `HttpClient`, retries, timeouts
- [ ] **b4 ch5** — third-party libraries in .NET
- [ ] **b4 ch11** p516–524 — retry, circuit breaker, transient faults
- [ ] **b4 ch11** p539–553 — background services, timed schedules — **your reconciliation job**

**EC S16 is half the job.** The other half is the out-of-band work in [TRANSCENDENCE.md](../teamPlan/TRANSCENDENCE.md).

## 4 · EC S21 226–231 — roles, admin, refunds

- [ ] **BC S21** #283–309 · 8 h 09 — filters, all five types
- [ ] **b2 p222–230** — the five interfaces in depth

## 5 · EC S18 206 — SignalR on the API · 1 lecture

- [ ] **b4 ch12** p561–590 — hub **p565**, streaming p582
- [ ] [signalr/hubs](https://learn.microsoft.com/en-us/aspnet/core/signalr/hubs) · [groups](https://learn.microsoft.com/en-us/aspnet/core/signalr/groups)

Read b4 ch12 with **C** — he takes the JS client half (p570–578).

## 6 · Also worth it

- [ ] **BC S15** #164–194 · 6 h — xUnit. Untested payments is a defense risk
- [ ] **BC S19** #244–265 · 5 h 48 — Moq; testing Stripe without calling Stripe
- [ ] **b3 ch12** — integration and **security** testing (graded, mandatory)

---

## Build — your ⚑

| ⚑ | Source |
|---|---|
| **Idempotency keys on PaymentIntent** | [api/idempotent_requests](https://docs.stripe.com/api/idempotent_requests) — UUID or `customerId+orderId`, every POST |
| **Webhook signature + deduplication** | [webhooks/signature](https://docs.stripe.com/webhooks/signature) — needs the **raw body**; any manipulation fails it |
| Reconciliation job for missed webhooks | **b4 ch11** p539 background, p546 scheduled, p548 Hangfire |
| Order state machine, webhook-before-redirect | **b3 ch9 p363** shared state · [EF Core concurrency](https://learn.microsoft.com/en-us/ef/core/saving/concurrency) |
| Per-seller order split | Your domain model. No doc |
| Friends endpoints, presence tracking | `OnConnectedAsync` / `OnDisconnectedAsync` + your own store |
| Chat groups, message routing, persistence | [signalr/groups](https://learn.microsoft.com/en-us/aspnet/core/signalr/groups) — transport only, feature is yours |
| Avatar endpoint, admin user CRUD | [mvc/models/file-uploads](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads) |

## Coordination

- **A** — API contract before EC S14. He stops at the controller on EC S17
- **C** — hub contract before his EC S18; token scheme before his auth interceptor
- **D** — token scheme and every endpoint he calls; he pairs with you on the checkout stepper
- **Coupons are cart-level and finish before payment.** Payment consumes a computed total and knows nothing about coupons. D demos coupons, you demo payments
