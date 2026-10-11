# What each person builds

Modules earn points. Everything else earns none but fails the project if missing.

**⚑ = not in the course.** No lecture covers it — you design and build it yourself.

**Team-wide: Frameworks (Angular + ASP.NET Core) — Major, 2 pts.** Counted once, not per person.

Claimed: **14 core + 2 buffer = 16 pts.** 14 to pass. Buffer work starts only when all 14 core points pass their "Done when" in [TRANSCENDENCE.md](TRANSCENDENCE.md).

**Owns** = you demo it at defense and answer for it. **Builds part of** = someone else owns it; you build a piece.

Across the whole project, 62 of 110 items are ⚑ — the course covers 44% of what you ship.

---

## A — Tech Lead · backend core · database

*11 of 23 items ⚑*

**Owns — 3 pts**
- ORM (EF Core) — Minor, 1
- ⚑ Public API — API key, rate limiting, docs, 5+ endpoints — Major, 2

**Builds part of:** Frameworks (backend) · Advanced search (search specs)

**Also builds**
- .NET solution structure — API, Core, Infrastructure projects
- All entity models and EF entity configurations
- DbContext
- ⚑ PostgreSQL setup — Npgsql provider, connection string from `.env`, a fresh `InitialCreate` migration
- Every migration in the project — including B's Identity and following tables and E's file tables
- Seed data — your own listings, names and photos
- Generic repository
- Specification pattern classes
- Pagination, sorting, filtering and search specs — with `EF.Functions.ILike`
- Base API controller
- Listing CRUD endpoints
- ⚑ Listing ownership — only the owner edits or deletes a listing
- ⚑ API key entity — stored as a SHA-256 hash, shown to the user once, can be revoked
- ⚑ API key authentication handler — reads the `X-Api-Key` header
- ⚑ Rate limiting per API key — 429 with `Retry-After`
- ⚑ OpenAPI docs page with an API-key Authorize button
- ⚑ 5 public endpoints — `/api/public/v1/listings`: GET list, GET one, POST, PUT, DELETE
- ⚑ Database schema diagram for the README
- ⚑ `docs/course-deltas.md`
- ⚑ API contract for the endpoints the course does not have *(with B)*
- Code review on backend PRs

**Order of work**
- Days 1–3: watch S23 + S24 and pin versions. Create the solution and the repo. Postgres swap. Start `course-deltas.md`.
- Days 4–12: backend lectures first — S2, S3, S6, S4, S5. Entities, seed, repository, specs, listing CRUD with ownership. API contract with B by day 5.
- Days 13–20: API running in E's compose. Migrations for B's and E's tables. Search specs ready for C. Angular part of the common core — S7, S8, S10.
- Days 21–28: Public API module.
- Days 29–37: schema diagram, validation on every endpoint A owns, a review sweep for `DateTime.UtcNow` and `ILike`, defense rehearsal.

---

## B — backend features

*7 of 20 items ⚑*

**Owns — 2 pts**
- Advanced permissions — roles, user CRUD — Major, 2

**Builds part of:** Standard user management (all the backend — D owns it) · Real-time features (the hub — C owns it) · OAuth 2.0 (backend pairing with D, buffer)

**Also builds**
- ASP.NET Identity setup
- Register, login and logout endpoints
- Password hashing and salting — know how Identity does it for the defense
- Cookie authentication
- User profile endpoints — get and update
- ⚑ Public profile endpoint — any user's profile and the contact info they chose to show
- ⚑ Avatar endpoint — a default avatar when none is set, files stored through E's storage
- ⚑ Following endpoints — follow, unfollow, list *(the subject's "friends")*
- Roles — admin, moderator, user — seeded
- Role management endpoints
- Admin controller
- ⚑ Admin user CRUD endpoints — list, view, edit, delete
- ⚑ Moderator endpoints — hide and unhide any listing
- Authorization policies on every endpoint
- SignalR hub with `[Authorize]`
- Connection tracking in the hub
- ⚑ Online and offline events to followers — a user with 3 tabs open stays online until the last tab closes
- ⚑ Live listing events — price change, sold, hidden — sent to everyone viewing that listing
- Server-side validation on every endpoint B owns

**Order of work**
- Days 1–3: API contract with A — endpoints, DTOs and SignalR event names. Start the common core.
- Days 4–12: S2, S3, S6, S14. Identity: register, login, logout, profile.
- Days 13–20: public profile, avatar, following. S21 226–231: roles, admin controller, admin user CRUD, moderator endpoints.
- Days 21–28: S18 206: the hub, connection tracking, online events, live listing events. Two-user tests with C.
- Days 29–37: authorization and validation check on every endpoint B owns. OAuth backend with D if the buffer starts. Defense rehearsal.

---

## C — frontend core

*9 of 26 items ⚑*

**Owns — 3 pts**
- Real-time features (SignalR) — Major, 2
- Advanced search — filters, sorting, pagination — Minor, 1

**Builds part of:** Frameworks (frontend) · File upload (the UI — E owns it) · Health checks (the status page — E owns it) · 2FA (the screens — E owns it, buffer)

**Also builds**
- Angular application structure and folder layout
- Routing, including lazy-loaded routes
- Auth HTTP interceptor
- Error HTTP interceptor
- Loading HTTP interceptor and progress bar
- Toast / snackbar service
- 404 and server error pages
- API base service
- Signals-based state stores — user, online status
- Listing list page
- Listing detail page
- Filter dialog, sort control, pagination, search box
- SignalR client service
- ⚑ Reconnection banner and disconnect handling
- ⚑ Online dot on seller cards, profiles and the Following list
- ⚑ Live price, "sold" and "hidden" updates on the list and detail pages
- ⚑ Upload component — type and size checked before upload, progress bar, preview, delete
- ⚑ Status page
- ⚑ 2FA screens — QR code setup, code check at login, recovery codes *(buffer)*
- ⚑ Responsive layouts and mobile breakpoints
- ⚑ Custom Tailwind theme — colour palette and typography
- Shared components — button, input, card, empty state
- ⚑ Console error and warning cleanup
- Code review on frontend PRs

**Order of work**
- Days 1–3: run the finished course project locally — API and client. Start the common core.
- Days 4–12: S7, S8, S10, S9, S11. App structure, interceptors, list page, detail page, search — against the course API.
- Days 13–20: switch to the team API. S13 for signals. State stores, shared components, theme.
- Days 21–28: S18 207–208: SignalR client, online dot, live updates, reconnection banner. Upload component and status page for E.
- Days 29–37: responsive, clean console, 2FA screens if the buffer starts, defense rehearsal.

---

## D — Product Owner · frontend features

*15 of 21 items ⚑*

**Owns — 2 pts**
- Standard user management — Major, 2

**Owns — buffer**
- ⚑ OAuth 2.0 — Minor, 1

**Builds part of:** Advanced permissions (the admin and moderator UI — B owns it) · Public API (the API key page — A owns it)

**Also builds**
- Login and register forms with validation
- Reusable form input components
- Auth guard and role guards
- ⚑ Profile page — your own and other users', with contact info and a Follow button
- ⚑ Edit-profile form
- ⚑ Avatar change, using C's upload component
- ⚑ Following list — unfollow, online dot from C's state store
- ⚑ Listing form — create and edit, photos and PDFs through C's upload component
- ⚑ "My listings" page — edit, mark as sold, delete
- ⚑ Admin users table — edit, delete, change role
- ⚑ Moderator view — hide and unhide listings
- Confirmation dialogs
- Role-based display directive
- ⚑ API key page — generate, show once, revoke
- ⚑ Privacy Policy page
- ⚑ Terms of Service page
- ⚑ OAuth backend — GitHub or 42 login linked to the Identity user *(pair with B, buffer)*
- ⚑ OAuth login buttons and callback handling *(buffer)*
- ⚑ The "Done when" check on every module before it goes in the README

**Order of work**
- Days 1–3: run the finished course project locally. Start the common core.
- Days 4–12: S15. Login and register forms against the course API. Write the Privacy Policy and ToS pages.
- Days 13–20: S9, S11. Profile page, edit-profile form, avatar, Following list, listing form, "My listings".
- Days 21–28: S21 232–241: role directive, admin users table, moderator view, confirmation dialogs. API key page.
- Days 29–37: "Done when" check on every module. OAuth with B if the buffer starts. Defense rehearsal.

---

## E — Project Manager · DevOps

*20 of 20 items ⚑*

**Owns — 2 pts**
- ⚑ File upload & management — Minor, 1
- ⚑ Health checks, status page, backups & DR — Minor, 1

**Owns — buffer**
- ⚑ 2FA — Minor, 1

**Also builds**
- ⚑ `Dockerfile` for the API
- ⚑ `Dockerfile` for the Angular build served by nginx
- ⚑ `docker-compose.yml` — api, client, postgres, backup
- ⚑ nginx configuration and reverse proxy
- ⚑ HTTPS with a self-signed certificate
- ⚑ `.env`, `.env.example`, `.gitignore` entries
- ⚑ GitHub Actions pipeline building both projects
- ⚑ File upload endpoints — images (jpg, png, webp) and PDF, type and size checked on the server
- ⚑ File storage on a Docker volume — server-generated file names, only the owner deletes
- ⚑ File delete endpoint
- ⚑ Health check endpoints — API and database
- ⚑ Backup service in compose — scheduled `pg_dump`, keeps the last 7
- ⚑ Restore procedure — written down and tested once on an empty database
- ⚑ TOTP 2FA backend — Identity authenticator key, QR code data, recovery codes *(buffer)*
- ⚑ Secret scan of the whole git history before the defense
- ⚑ README
- ⚑ Project board — GitHub Issues or Trello

**Order of work**
- Days 1–3: repo, branch rules, board. Postgres container. `.env`, `.env.example`, `.gitignore`.
- Days 4–12: common core + S14. Dockerize the finished course project: API Dockerfile, client + nginx Dockerfile, HTTPS. S19 213, 214, 220, 223: production build and CI.
- Days 13–20: move the Docker files to the team repo — walking skeleton by day 16. File upload endpoints and storage.
- Days 21–28: health checks, backup service, restore test.
- Days 29–37: 2FA backend if the buffer starts. Secret scan. README. Clone from scratch into an empty folder and run it.

Production build and CI concepts come from S19 lectures 213, 214, 220 and 223. Nothing else in E's list has a lecture.

---

## Everyone

- Commits under their own name, in meaningful messages, throughout the project
- Their own section of the README — features built, modules owned, challenges faced
- Ability to explain the frontend, the backend and the database at defense
- Ability to explain one part of the project they did not write
