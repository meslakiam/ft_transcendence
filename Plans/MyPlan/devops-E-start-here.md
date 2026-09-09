# E — Project Manager · DevOps

Rules, books, docs and the shared floor: **[before-the-course.md](before-the-course.md)** — read once, not repeated here.

**Modules — 3 pts:** File upload and management (1) · 2FA (1) · Health checks, status page, backups and DR (1)

**21 of your 25 items have no lecture.** Most of your time is building, not watching.

Tick a line when you have watched it **and** can explain it without notes.

---

## 1 · Floor — after the shared floor

- [ ] **BC S13** #143–149 · 58 m — environments, dev/staging/prod, secrets
- [ ] **BC S14** #150–163 · 2 h 50 — configuration, options pattern
- [ ] **BC S20** #266–282 · 2 h 33 — logging and Serilog
- [ ] **b3 ch15** p555–591 — **Docker**: concepts p561, containers p570, Testcontainers p588
- [ ] **b2 ch8** · 3 h — configuring and containerizing ASP.NET Core
- [ ] **b3 ch5** — logging p206, **metrics p216**, **OpenTelemetry p224**
- [ ] **b3 ch4** — debugging and memory troubleshooting

⚠ BC has **no Docker lecture**. b3 ch15 is your chapter — read it before you write either Dockerfile.

## 2 · ⚑ File upload — Minor, 1 pt

- [ ] **BC S7** #63–83 · 4 h — `IFormFile`, binding a multipart body, **validation**
- [ ] [mvc/models/file-uploads](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads) — size and type limits

**BC S7 is the one section that carries a module for you.** D builds the UI on your endpoint.

Storage with access control, preview and delete are yours. **D** builds the UI on your endpoint.

## 3 · ⚑ 2FA — Minor, 1 pt

- [ ] **BC S25** #332–354 · 5 h 03 — Identity, users, security stamps
- [ ] **b3 ch8** p309–339 — hashing p321, signing p326, **secure random p329**
- [ ] [identity-enable-qrcodes](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-enable-qrcodes) — **Identity supports TOTP but ships no QR generator**
- [ ] [security/authentication/mfa](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/mfa)

## 4 · ⚑ Health, status, backup, DR — Minor, 1 pt

- [ ] [host-and-deploy/health-checks](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks) · **b2 p267**
- [ ] **b4 ch11** p546–553 — timed schedules, Hangfire — your `pg_dump` job

Status page and the documented restore procedure are yours. No doc.

## 5 · ⚑ The delivery chain

- [ ] [Docker multi-stage](https://docs.docker.com/build/building/multi-stage/) — node build, nginx final
- [ ] [docs.docker.com/compose](https://docs.docker.com/compose/) — api, client, postgres, redis
- [ ] [host-and-deploy/linux-nginx](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/linux-nginx) — proxy `/api`, **SPA fallback**
- [ ] [docs.github.com/actions](https://docs.github.com/en/actions) · `actions/setup-dotnet`
- [ ] **EC S19** #220, 223 — the only lectures worth taking from that section

HTTPS self-signed, `.env` / `.env.example`, README and the project board are yours.

## 6 · Worth it if time allows

- [ ] **BC S22** #310–314 · 59 m — problem details cross the wire; your logs read them
- [ ] **BC S15** #164–194 · 6 h — xUnit. Your CI runs tests
- [ ] **b3 ch12** — integration and **security** testing (graded, mandatory)
- [ ] **b3 ch14** · **b2 ch7** — end-to-end with Playwright

---

## Coordination

- **A** — his Postgres setup goes in your compose file; his migrations run on start
- **B** — Identity surface before you build 2FA. Agree it before he finishes EC S14
- **C** — his production Angular build is your first Docker stage
- **D** — he builds the upload UI on your endpoint
- **Everyone** — you own the one-command bring-up. Graded and mandatory
