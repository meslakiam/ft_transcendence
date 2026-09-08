# E — Project Manager · DevOps

**25 items · 21 are ⚑ · 45 lectures.** Fewest lectures, most unassisted work in the team.

Shared prerequisites: [before-the-course.md](before-the-course.md). This file is what E adds.

Numbers are each course's **global lecture number**.

---

## Modules — 3 pts

| Module | Pts |
|---|--:|
| ⚑ File upload and management | Minor 1 |
| ⚑ 2FA | Minor 1 |
| ⚑ Health checks, status page, backups and DR | Minor 1 |

## The spine — 45 lectures

| EC | Lec | |
|---|--:|---|
| Common core | 41 | |
| S19 213 | 1 | Production Angular build |
| S19 214 | 1 | Serving the .NET app, prod config |
| S19 220 | 1 | Continuous integration |
| S19 223 | 1 | Building both parts in a pipeline |

**The rest of EC S19 is Azure portal clicking. Skip it.** You deploy with Docker.

---

## Floor — after the shared floor

| Watch | # | Time |
|---|---|--:|
| **BC S13** Environments — dev / staging / prod, secrets | 143–149 | 58 m |
| **BC S14** Configuration & HttpClient — options pattern | 150–163 | 2 h 50 |
| **BC S20** Logging & Serilog — structured logging | 266–282 | 2 h 33 |
| **b3 ch15 Docker** — concepts **p561**, managing containers **p570**, Testcontainers **p588** | — | — |
| **b2 ch8** Configuring and containerizing ASP.NET Core | — | 3 h |
| **b3 ch5** Logging p206 · **metrics p216** · **OpenTelemetry p224** | — | — |

⚠ **BC has no Docker lecture. b3 ch15 is your chapter** — containerization concepts, managing
containers, and Testcontainers, 36 pages. Read it before you write either Dockerfile. b2 ch8 is the
.NET-specific half; read it second.

## ⚑ File upload — Minor, 1 pt

| Need | Source | # | Time |
|---|---|---|--:|
| `IFormFile`, binding a multipart body, validation | **BC S7** | 63–83 | 4 h |
| Type and size validation on the server | Same — validation half | — | — |
| Storage with access control | ⚑ No lecture | — | — |
| Upload UI, progress, preview, delete | ⚑ No lecture. `FormData`, `reportProgress` | — | — |

**BC S7 is the one section that carries a module for you.** D builds forms on top of your endpoint.

## ⚑ 2FA — Minor, 1 pt

| Need | Source | # | Time |
|---|---|---|--:|
| Identity, users, security stamps | **BC S25** | 332–354 | 5 h 03 |
| **Hashing p321 · signing p326 · secure random p329** | **b3 ch8** | — | — |
| TOTP, QR code, recovery codes | `Otp.NET` / built-in Identity TOTP | — | — |

Built on **B's** Identity setup. Agree the surface before he finishes EC S14.

## ⚑ Health, status, backup, DR — Minor, 1 pt

| Need | Source |
|---|---|
| Health check endpoints | **b2 p267 "Health checks and monitoring"** + `AddHealthChecks()` |
| Status page | **b3 ch5** — metrics **p216**, **OpenTelemetry p224** |
| Backup script scheduled in compose | `pg_dump` in a sidecar · **b4 ch11 p546** timed schedules, **p548** Hangfire |
| Documented restore and DR procedure | ⚑ Written, then **rehearsed once** |

A backup you have never restored is not a backup. Restore it once and write down how long it took.

## ⚑ The delivery chain — no lecture anywhere

| ⚑ Item | Note |
|---|---|
| `Dockerfile` for the API | Multi-stage — SDK build, runtime final |
| `Dockerfile` for Angular + nginx | Multi-stage — node build, nginx final |
| `docker-compose.yml` — api, client, postgres, redis | **One command must bring it all up** |
| nginx config and reverse proxy | Serve the Angular build, proxy `/api`, **SPA fallback** |
| HTTPS with a self-signed certificate | Mandatory |
| `.env` gitignored, `.env.example` committed | |
| GitHub Actions building both projects | EC S19 220 and 223 are the only lectures |
| README | Yours |
| Project board — Issues or Trello | Yours |

**CORS is A's, the proxy is yours.** They break in the same way and look identical. Know which one
you are looking at.

## Worth it if time allows

| Watch | # | Time | Why |
|---|---|--:|---|
| **BC S22** Error Handling | 310–314 | 59 m | Problem details cross the wire; your logs read them |
| **BC S15** xUnit | 164–194 | 6 h | Your CI runs tests. Know what it is running |
| **b3 ch12** Integration and **security** testing | — | — | Security is graded and mandatory |
| **b3 ch14** · **b2 ch7** End-to-end with Playwright | — | — | Proves the whole stack from a browser |
| **b3 ch3** Git | — | — | You own the board and the branch policy |

---

## Coordination

| Who | What |
|---|---|
| **A** | His Postgres setup goes in your compose file. His migrations run on start |
| **B** | Identity surface before you build 2FA |
| **D** | He builds the upload UI on your endpoint |
| **C** | His production Angular build is your first Docker stage |
| **Everyone** | You own the one-command bring-up. It is graded and it is mandatory |

## Done when

- [ ] Shared floor + BC S13, S14, S20 · **b3 ch15 Docker**, b2 ch8, b3 ch5
- [ ] Two Dockerfiles, multi-stage
- [ ] `docker-compose.yml` — one command, four services
- [ ] nginx reverse proxy, SPA fallback, HTTPS self-signed
- [ ] `.env` gitignored, `.env.example` committed
- [ ] GitHub Actions building both projects
- [ ] File upload — validation both sides, storage, preview, delete ⚑
- [ ] **b3 ch8 read** — then 2FA: TOTP, QR, verification, recovery codes ⚑
- [ ] Health checks, status page ⚑
- [ ] Backup scheduled **and restored once** ⚑
- [ ] README + project board
