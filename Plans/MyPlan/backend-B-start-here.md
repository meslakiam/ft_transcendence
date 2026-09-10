# B — backend features

Rules, books, docs and the shared floor: **[before-the-course.md](before-the-course.md)** — read once, not repeated here.

**Modules — 6 pts:** Standard user management (2) · Advanced permissions — roles, user CRUD (2) · Stripe payments (2)

Tick a line when you have watched it **and** can explain it without notes.

---

## 1 · Floor — after the shared floor · week 03 · 8 h 34

**All three come before BC S25**, which starts stage 2 in the same week. DI and model binding are what Identity is built on.

- [ ] **BC S12** #128–142 · 3 h 35 · **week 03** — dependency injection
- [ ] **BC S7** #63–83 · 4 h · **week 03** — model binding and validation
- [ ] **BC S22** #310–314 · 59 m · **week 03** — error handling

**BC S7 decides your grade.** *"Server-side validation on every endpoint he owns"* is your line in the module list.

## 2 · EC S14 — Identity · your biggest block · weeks 03–04 · 13 h 48

- [ ] **BC S25** #332–354 · 5 h 03 · **week 03** — Identity, roles, how a password is stored
- [ ] **BC S29** #390–402 · 4 h 10 · **week 04** — JWT, refresh, checking a token per request
- [ ] **b3 ch8** p309–339 · 2 h 35 · **week 04** — hashing, signing, secure random
- [ ] **b2 ch5** · 2 h · **week 04** — authentication and authorization, claims and policies

## 3 · EC S16 · S18 — Stripe and webhooks · weeks 05–07 · 13 h 18

- [ ] **BC S13** #143–149 · 58 m · **week 05** — environments; the Stripe secret is not in the file
- [ ] **BC S14** #150–163 · 2 h 50 · **week 05** — configuration, options pattern, `HttpClient`
- [ ] **b2 ch10** · 3 h · **week 06** — typed `HttpClient`, retries, timeouts
- [ ] **b4 ch5** · 4 h 30 · **week 06** — third-party libraries in .NET
- [ ] **b4 ch11** p516–524 · 45 m · **week 06** — retry, circuit breaker, transient faults
- [ ] **b4 ch11** p539–553 · 1 h 15 · **week 07** — background services, timed schedules — **your reconciliation job**

**EC S16 is half the job.** The other half is the out-of-band work in [TRANSCENDENCE.md](../teamPlan/TRANSCENDENCE.md).

## 4 · EC S21 226–231 — roles, admin, refunds · week 05 · 8 h 54

- [ ] **BC S21** #283–309 · 8 h 09 · **week 05** — filters, all five types
- [ ] **b2 p222–230** · 45 m · **week 05** — the five interfaces in depth

## 5 · EC S18 206 — SignalR on the API · 1 lecture · week 06 · 3 h 30

- [ ] **b4 ch12** p561–590 · 2 h 30 · **week 06** — hub **p565**, streaming p582
- [ ] [signalr/hubs](https://learn.microsoft.com/en-us/aspnet/core/signalr/hubs) · [groups](https://learn.microsoft.com/en-us/aspnet/core/signalr/groups) · 1 h · **week 06**

Read b4 ch12 with **C** — he takes the JS client half (p570–578).

## 6 · Also worth it · weeks 04 & 07 · 13 h 58

- [ ] **BC S15** #164–194 · 6 h · **week 04** — xUnit. Untested payments is a defense risk
- [ ] **BC S19** #244–265 · 5 h 48 · **week 07** — Moq; testing Stripe without calling Stripe
- [ ] **b3 ch12** · 2 h 10 · **week 07** — integration and **security** testing (graded, mandatory)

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

---

## Time — 111 h 40

| | Video | Books · docs | Total |
|---|--:|--:|--:|
| Shared floor — [before-the-course.md](before-the-course.md) | 39 h 28 | 10 h 10 | 49 h 38 |
| 1 · Floor | 8 h 34 | — | 8 h 34 |
| 2 · EC S14 — Identity | 9 h 13 | 4 h 35 | 13 h 48 |
| 3 · EC S16 · S18 — Stripe | 3 h 48 | 9 h 30 | 13 h 18 |
| 4 · EC S21 — roles, admin | 8 h 09 | 45 m | 8 h 54 |
| 5 · EC S18 206 — SignalR | — | 3 h 30 | 3 h 30 |
| 6 · Also worth it | 11 h 48 | 2 h 10 | 13 h 58 |
| **Total** | **81 h** | **30 h 40** | **111 h 40** |

**~5 ½ weeks at 20 h a week · ~3 ¾ at 30.** Add **b1 ch1–ch5 · ~24 h** if C# is new.

Stripe is your longest block and only 3 h 48 of it is video. The ⚑ table carries no hours — that is the project, on top.

### By week — shared floor included

| Week | Study | The block |
|---|--:|---|
| **01** | 22 h 23 | Shared floor — C#, HTTP, middleware, routing, controllers |
| **02** | 23 h 15 | Shared floor — EF Core, the JS/TS floor |
| **03** | 17 h 37 | Stage 1 floor · BC S25 Identity — your biggest block starts · b3 ch11 |
| **04** | 14 h 45 | JWT, cryptography, claims and policies · xUnit |
| **05** | 12 h 42 | Stage 4 filters · Stripe config and secrets |
| **06** | 11 h 45 | SignalR hub · typed HttpClient, third-party libraries, retry |
| **07** | 9 h 13 | Background services · Moq · security testing |
| **08** | — | Nothing. README and rehearsal |

**Identity is week 03–04 and Stripe is week 05–07 — they do not overlap, and that is deliberate.** Phase 3 says you start Stripe in week 06; the reading in week 05 is what makes that possible. Only 3 h 48 of the Stripe block is video.
