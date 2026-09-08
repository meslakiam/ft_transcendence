# B — backend features

**29 items · 11 are ⚑ · 109 lectures · 6 module pts — the heaviest load on the team.**

Shared prerequisites: [before-the-course.md](before-the-course.md). This file is what B adds.

Numbers are each course's **global lecture number**.
⚠ **EC S14 = Identity. BC S14 = Configuration & HttpClient.** Never read a bare number.

---

## Modules — 6 pts

| Module | Pts |
|---|--:|
| Standard user management | Major 2 |
| Advanced permissions — roles, user CRUD | Major 2 |
| Stripe payments | Major 2 |

## The spine — 109 lectures

| EC | Lec | |
|---|--:|---|
| Common core | 41 | |
| S3 API Architecture | 10 | |
| S6 Error handling | 6 | |
| S14 Identity | 12 | Auth, register, user endpoints |
| **S16 Checkout & Stripe** | 24 | **Half the job — the rest is in TRANSCENDENCE.md** |
| S17 191–197 | 7 | Order controller, queries, eager loading, DTO shaping |
| S18 204–205 | 2 | Webhook endpoint, Stripe CLI |
| S18 206 | 1 | SignalR on the API |
| S21 226–231 | 6 | Roles, admin controller, refunds |

---

## Floor — after the shared floor

| Watch | # | Time |
|---|---|--:|
| **BC S12** Dependency Injection | 128–142 | 3 h 35 |
| **BC S7** Model Binding and Validation | 63–83 | 4 h |
| **BC S22** Error Handling | 310–314 | 59 m |

**BC S7 is the section that decides your grade.** *"Server-side validation on every endpoint he
owns"* is your item, and validation is a mandatory graded requirement.

## EC S14 — Identity · your biggest module block

| Concept | Watch | # | Time |
|---|---|---|--:|
| **Identity, roles, how a password is stored** | **BC S25** | 332–354 | 5 h 03 |
| **JWT, refresh, checking a token per request** | **BC S29** | 390–402 | 4 h 10 |
| Claims and policies | **b2 ch5** | — | 2 h |
| **Hashing, signing, secure random** | **b3 ch8** | — | — |

skinet uses **cookies with `withCredentials: true`**, not `localStorage` tokens. Decide this and
tell **C** and **D** before they write their interceptors and guards.

## EC S16 · S18 — Stripe and webhooks

| Concept | Watch | # | Time |
|---|---|---|--:|
| **Configuration, options pattern, HttpClient** | **BC S14** | 150–163 | 2 h 50 |
| Typed `HttpClient`, retries, timeouts, resilience | **b2 ch10** | — | 3 h |
| **Retry and circuit breaker p516 · transient faults p524** | **b4 ch11** | — | — |
| Third-party libraries in .NET | **b4 ch5** | — | — |
| Environments — the Stripe secret is not in the file | **BC S13** | 143–149 | 58 m |

**EC S16 is half the job.** The 2 points rest on out-of-band work in
[TRANSCENDENCE.md](../teamPlan/TRANSCENDENCE.md):

| ⚑ | |
|---|---|
| Idempotency keys on PaymentIntent creation | **b2 p388** defines idempotency as a REST principle — one paragraph, not the payment pattern. The key mechanics stay yours |
| Webhook event deduplication | Stripe retries. Same event, once |
| Order state machine tolerant of **webhook-before-redirect** | The webhook often wins the race |
| Per-seller order split | Marketplace, not a single shop |
| Reconciliation job for missed webhooks | **b4 ch11** — background services **p539**, timed schedule **p546**, Hangfire **p548** |

## EC S21 226–231 — Roles, admin, refunds

| Concept | Watch | # | Time |
|---|---|---|--:|
| Authorization policies on every endpoint | **BC S25** ✔ *(above)* | — | — |
| **Filters** — a check written once, run around actions | **BC S21** | 283–309 *(first 2 h)* | 2 h |

## EC S18 206 — SignalR on the API · 1 lecture

**One lecture. C's whole real-time module depends on your hub.**

| Need | Source |
|---|---|
| **SignalR end to end — server hub, clients, streaming** | **b4 ch12**, p561–590 |

**Read b4 ch12 with C.** It is the only real teaching of SignalR either of you has — he takes the
JavaScript client half (**p570–578**), you take the hub half (**p565**). Streaming is p582.

| ⚑ | Start from |
|---|---|
| Chat groups and message routing | `Hub`, `Groups.AddToGroupAsync`. No lecture beyond the one |
| Presence tracking | skinet's `NotificationHub.cs` already tracks `UserConnections` by email |
| Message persistence and endpoints | Your schema, A's migrations |

Give **C** the hub contract before he reaches EC S18. He cannot start without it.

## ⚑ The rest — no lecture anywhere

| ⚑ Item | Note |
|---|---|
| Avatar endpoint | E owns storage; you own the endpoint |
| Friends — add, remove, list | **Invented from scratch.** No lecture |
| Online status and presence | With C |
| Admin user CRUD endpoints | Extends EC S21 |
| OAuth 2.0 | **D's module, your endpoints.** No lecture in either course |

## Also worth it

| Watch | # | Time | Why |
|---|---|--:|---|
| **BC S15** xUnit | 164–194 | 6 h | You own the most endpoints. Untested payments is a defense risk |
| **BC S19** Moq & Repository | 244–265 | 5 h 48 | Testing Stripe without calling Stripe |
| **b3 ch11 · ch12** Mocking · security testing | — | — | Payments untested is a defense risk |

---

## Coordination

| Who | What |
|---|---|
| **A** | API contract before EC S14. He stops at the controller on EC S17 |
| **C** | Hub contract before his EC S18. Token scheme before his auth interceptor |
| **D** | Token scheme, and every endpoint he calls — auth, profile, friends, roles, admin CRUD |
| **D** | Pairs with you on the checkout stepper UI |
| **D** | Coupons are **cart-level and finish before payment.** Payment consumes a computed total and knows nothing about coupons. Two owners, two demos |

## Done when

- [ ] Shared floor + BC S12, S7, S22
- [ ] BC S25 + S29 — then EC S14
- [ ] Token scheme decided and told to C and D
- [ ] API contract agreed with A
- [ ] EC S16 — Stripe, plus idempotency, dedup, state machine, seller split, reconciliation ⚑
- [ ] EC S17 191–197 — order controller, DTO shaping
- [ ] **b4 ch12 read with C** — then EC S18: webhook with signature verification, SignalR hub
- [ ] Hub contract handed to C
- [ ] EC S21 — roles, admin controller, refunds
- [ ] Friends, presence, avatar endpoints ⚑
- [ ] Server-side validation on every endpoint you own
