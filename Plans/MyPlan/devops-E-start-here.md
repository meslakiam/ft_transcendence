# E — Project Manager · DevOps

Rules, books, docs and the shared floor: **[before-the-course.md](before-the-course.md)** — read once, not repeated here.

**Modules — 3 pts:** File upload and management (1) · 2FA (1) · Health checks, status page, backups and DR (1)

**21 of your 25 items have no lecture.** Most of your time is building, not watching.

Tick a line when you have watched it **and** can explain it without notes.

---

## 1 · Floor — weeks 01–02, tail in 04–05 · 17 h 56

**The floor proper is weeks 01–02** — environments, Docker, containerizing, configuration. Those four gate the walking skeleton, which is due end of week 02, and the Docker chapter cannot come after the Dockerfile.

**The other three are not floor and are labelled where they are really needed:** Serilog and observability in week 04, when there is something running to instrument; memory troubleshooting in week 05.

- [ ] **BC S13** #143–149 · 58 m · **week 01** — environments, dev/staging/prod, secrets
- [ ] **BC S14** #150–163 · 2 h 50 · **week 02** — configuration, options pattern
- [ ] **BC S20** #266–282 · 2 h 33 · **week 04** — logging and Serilog
- [ ] **b3 ch15** p555–591 · 3 h 05 · **week 01** — **Docker**: concepts p561, containers p570, Testcontainers p588
- [ ] **b2 ch8** · 3 h · **week 01** — configuring and containerizing ASP.NET Core
- [ ] **b3 ch5** · 2 h 30 · **week 04** — logging p206, **metrics p216**, **OpenTelemetry p224**
- [ ] **b3 ch4** · 3 h · **week 05** — debugging and memory troubleshooting

⚠ BC has **no Docker lecture**. b3 ch15 is your chapter — read it before you write either Dockerfile.

## 2 · ⚑ File upload — Minor, 1 pt · week 03 · 4 h 45

- [ ] **BC S7** #63–83 · 4 h · **week 03** — `IFormFile`, binding a multipart body, **validation**
- [ ] [mvc/models/file-uploads](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads) · 45 m · **week 03** — size and type limits

**BC S7 is the one section that carries a module for you.** D builds the UI on your endpoint.

Storage with access control, preview and delete are yours. **D** builds the UI on your endpoint.

## 3 · ⚑ 2FA — Minor, 1 pt · weeks 05–06 · 8 h 38

- [ ] **BC S25** #332–354 · 5 h 03 · **week 05** — Identity, users, security stamps
- [ ] **b3 ch8** p309–339 · 2 h 35 · **week 05** — hashing p321, signing p326, **secure random p329**
- [ ] [identity-enable-qrcodes](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-enable-qrcodes) · 30 m · **week 06** — **Identity supports TOTP but ships no QR generator**
- [ ] [security/authentication/mfa](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/mfa) · 30 m · **week 06**

## 4 · ⚑ Health, status, backup, DR — Minor, 1 pt · week 06 · 1 h 40

- [ ] [host-and-deploy/health-checks](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks) · **b2 p267** · 1 h · **week 06**
- [ ] **b4 ch11** p546–553 · 40 m · **week 06** — timed schedules, Hangfire — your `pg_dump` job

Status page and the documented restore procedure are yours. No doc.

## 5 · ⚑ The delivery chain · weeks 01–02 · 4 h

- [ ] [Docker multi-stage](https://docs.docker.com/build/building/multi-stage/) · 45 m · **week 01** — node build, nginx final
- [ ] [docs.docker.com/compose](https://docs.docker.com/compose/) · 1 h · **week 01** — api, client, postgres, redis
- [ ] [host-and-deploy/linux-nginx](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/linux-nginx) · 45 m · **week 02** — proxy `/api`, **SPA fallback**
- [ ] [docs.github.com/actions](https://docs.github.com/en/actions) · `actions/setup-dotnet` · 1 h · **week 02**
- [ ] **EC S19** #220, 223 · 30 m · **week 02** — the only lectures worth taking from that section

HTTPS self-signed, `.env` / `.env.example`, README and the project board are yours.

## 6 · Worth it if time allows · weeks 04 & 07 · 14 h 59

- [ ] **BC S22** #310–314 · 59 m · **week 04** — problem details cross the wire; your logs read them
- [ ] **BC S15** #164–194 · 6 h · **week 04** — xUnit. Your CI runs tests
- [ ] **b3 ch12** · 2 h 10 · **week 07** — integration and **security** testing (graded, mandatory)
- [ ] **b3 ch14** · **b2 ch7** · 5 h 50 · **week 07** — end-to-end with Playwright

---

## Coordination

- **A** — his Postgres setup goes in your compose file; his migrations run on start
- **B** — Identity surface before you build 2FA. Agree it before he finishes EC S14
- **C** — his production Angular build is your first Docker stage
- **D** — he builds the upload UI on your endpoint
- **Everyone** — you own the one-command bring-up. Graded and mandatory

---

## Time — 101 h 36

| | Video | Books · docs | Total |
|---|--:|--:|--:|
| Shared floor — [before-the-course.md](before-the-course.md) | 39 h 28 | 10 h 10 | 49 h 38 |
| 1 · Floor | 6 h 21 | 11 h 35 | 17 h 56 |
| 2 · ⚑ File upload | 4 h | 45 m | 4 h 45 |
| 3 · ⚑ 2FA | 5 h 03 | 3 h 35 | 8 h 38 |
| 4 · ⚑ Health, status, backup, DR | — | 1 h 40 | 1 h 40 |
| 5 · ⚑ The delivery chain | 30 m | 3 h 30 | 4 h |
| 6 · Worth it if time allows | 6 h 59 | 8 h | 14 h 59 |
| **Total** | **62 h 21** | **39 h 15** | **101 h 36** |

**~5 weeks at 20 h a week · ~3 ½ at 30.** Add **b1 ch1–ch5 · ~24 h** if C# is new.

**Drop stage 6 and it is 86 h 37.** Two of your three modules cost under 9 h of study each; 21 of your 25 items have no lecture — the delivery chain is 4 h of reading and then a week of Docker. That is the project, on top.

### By week — shared floor included

| Week | Study | The block |
|---|--:|---|
| **01** | 31 h 11 | Shared floor · **b3 ch15 Docker, b2 ch8, multi-stage, compose** · environments |
| **02** | 28 h 20 | Shared floor · nginx, GitHub Actions, EC S19 · config and options — **walking skeleton due** |
| **03** | 8 h 45 | Stage 2 — BC S7 and `IFormFile`. The one section that carries a module for you |
| **04** | 12 h 02 | Serilog, observability, problem details, xUnit for CI |
| **05** | 10 h 38 | Debugging and memory · stage 3 — Identity and cryptography for 2FA |
| **06** | 2 h 40 | TOTP and QR docs · health checks · scheduled `pg_dump` |
| **07** | 8 h | Security testing · Playwright end-to-end |
| **08** | — | Nothing. README, clone from scratch, rehearsal |

**Weeks 01–02 are 31 h and 28 h — the worst two weeks anyone on the team has.** They are unavoidable in shape: the walking skeleton is due end of week 2 and the Docker reading cannot come after the Dockerfile. If you have to cut, push **BC S31 and BC S18** (10 h 53 of the shared floor) into week 03 — nothing you build in weeks 01–02 needs either.

After that you are the lightest file in the team from week 03 on, which is correct: **21 of your 25 items have no lecture.** That time goes into building.
