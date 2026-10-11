# ft_transcendence — the project

Roster: [TEAM_PLAN.md](TEAM_PLAN.md). Who builds what: [Modules.md](Modules.md). Lecture assignments: [COURSE.md](COURSE.md).

**Time: 37 days.** Day 1 is the day the team starts. On day 37 the project is ready for defense.

## What we build

A classified-ads marketplace on the course's e-commerce domain, like Avito, Leboncoin or Vinted. Any user can post a listing. Buyers search, open the seller's profile and contact the seller with the contact info the seller chose to show.

Two differences from the course:

| Course | Us | Why |
|---|---|---|
| A product belongs to the shop | A listing belongs to a user | Every claimed module makes sense: following, online status, roles, file upload, public API |
| Cart, checkout, orders, Stripe | Not built | No claimed module needs them. That is S12, S16, S17, S20 and most of S18 that nobody watches. |

How the modules fit the marketplace:

| Module | In the marketplace |
|---|---|
| Standard user management | Profile with contact info and avatar. Follow the sellers you trust and see when they are online. |
| Real-time features | A seller's online dot, a price change and a "sold" badge appear live for everyone viewing the listing. |
| Advanced permissions | Admin manages users and roles. Moderator hides bad listings. User posts and edits their own listings. Guest only browses. |
| File upload | Every seller uploads their own photos and PDF documents. |
| Public API | A seller manages their listings from their own script with an API key. |

**Following is the subject's "friends".** The Standard user management module asks that users "add other users as friends and see their online status". In a marketplace, a friend is a seller you follow. The page says "Following"; at defense, say it covers the friends requirement: add, remove, list, online status.

Give it your own name, palette and seed data. Credit the course in the README's Resources section — the subject requires that section anyway.

## Stack

.NET API, Angular client, PostgreSQL. All in Docker, behind nginx with HTTPS.

No Redis. The course uses it for the cart and the response cache, and we build neither.

**Versions:** A watches S23 + S24 before anyone starts. S24 moves the course to .NET 10 and Angular 21. A checks the finished course project, then pins the .NET / Angular / Tailwind versions in the README. Everyone uses those exact versions.

## The finished course project

We have the course's finished code. Use it like this:

- **Run it locally from day 1.** C and D build pages against the course API until the team API has the same endpoint. Nobody waits for A.
- **Keep the course's routes and JSON shapes** for everything the course already has. Then moving C and D to the team API is a base-URL change, not a rewrite.
- **Read it, don't paste it.** Code along in a scratch repo, then write it again in the team repo yourself. Code you cannot explain fails the defense, and the git history must show commits from every member.
- **E practices Docker on it** before the team repo has an API worth containerizing.

## PostgreSQL — A sets this up on days 1–3

1. Replace `Microsoft.EntityFrameworkCore.SqlServer` with `Npgsql.EntityFrameworkCore.PostgreSQL`.
2. `opt.UseSqlServer(...)` → `opt.UseNpgsql(...)`.
3. Connection string: `Host=postgres;Port=5432;Database=storedb;Username=store;Password=...`, read from `.env`.
4. Delete the `Migrations` folder, then `dotnet ef migrations add InitialCreate`.
5. E adds a pinned `postgres:17-alpine` service with a named volume to compose.

Identity, the repository pattern and the specification pattern are unaffected.

**Two things break silently.** Nothing warns you at build time.

**Search stops matching.** SQL Server compares strings case-insensitively, PostgreSQL does not. The course's search (S5, lecture 48) uses `.Contains(...)`, so `board` will not find `Board`. Use `EF.Functions.ILike(p.Name, $"%{search}%")`. Search is part of a claimed module.

**`DateTime.Now` throws at runtime.** Npgsql refuses a non-UTC `DateTime` in `timestamp with time zone`. Use `DateTime.UtcNow` everywhere. Make it a review rule.

String sorting follows PostgreSQL's collation, so alphabetical order differs slightly from the videos. Not a bug.

**`docs/course-deltas.md`** — one line for every place the project differs from the video. A owns it. Five people watching the same videos at different speeds need it.

## Modules — 16 points

**Owner** demos the module at defense and answers for it. **With** builds part of it.

| Module | Category | Pts | Owner | With |
|---|---|---|---|---|
| Frontend + backend framework (Angular + ASP.NET Core) | Web major | 2 | A + C | everyone |
| ORM (EF Core) | Web minor | 1 | A | |
| Public API — API key, rate limiting, docs, 5+ endpoints | Web major | 2 | A | D (API key page) |
| Advanced search — filters, sorting, pagination | Web minor | 1 | C | A (search specs) |
| Real-time features (SignalR) | Web major | 2 | C | B (hub) |
| Standard user management | UM major | 2 | D | B (backend) |
| Advanced permissions — roles, user CRUD | UM major | 2 | B | D (admin UI) |
| File upload & management | Web minor | 1 | E | C (upload UI) |
| Health checks, status page, backups & DR | DevOps minor | 1 | E | C (status page) |
| **Core** | | **14** | | |
| OAuth 2.0 — *buffer* | UM minor | 1 | D | B (backend pairing) |
| 2FA — *buffer* | UM minor | 1 | E | C (2FA screens) |
| **Core + buffer** | | **16** | | |

### Why 16

14 passes. A module that half-works scores 0, so 14 points that work beat 25 points that half-work.

Bonus is scored only if the mandatory part is perfect. A `docker compose up` that needs a manual step, or a placeholder ToS page, deletes all bonus points. Priority order: mandatory perfect, then the 14 core points, then the buffer.

**The buffer is insurance.** If one core module is rejected at defense — even a major — the 2 buffer points keep the team at 14 or more.

**The buffer starts only if all 14 core points pass their "Done when" by day 28.** If not, days 29–33 go to the core. OAuth and 2FA are the buffer because both plug into login at the end without touching anything else.

A module that is not finished comes out of the README. Never claim it.

### Done when

The PO (D) checks each module against this list before it goes in the README.

**Frameworks (Angular + ASP.NET Core)** — the whole app runs on them. Every member can explain one component, one controller, and how a request travels from one to the other.

**ORM (EF Core)** — every database access goes through EF Core. Migrations are in the repo. Show one entity configuration and the SQL that EF generates for one query (turn on EF logging). The SQL is parameterized — that also answers the SQL-injection question.

**Public API** — the user generates an API key in the app. It is stored hashed, shown once, and can be revoked. 5 endpoints under `/api/public/v1/listings`: GET list, GET one, POST, PUT, DELETE. No key → 401. Someone else's listing → 403. Over the limit → 429 with `Retry-After`. An OpenAPI docs page where the evaluator can try every endpoint with a key.

**Advanced search** — a search box that ignores case (`board` finds `Board`), filters by brand and type, sort by price and name, pagination. The server does the work; the page only sends the parameters.

**Real-time features** — two browsers side by side. A seller changes a price or marks a listing sold → the other browser updates without reload. A user logs out → their online dot turns off for their followers. Cut the network in DevTools → a reconnection banner shows → network back → the page catches up. A user with 3 tabs open stays online until the last tab closes.

**Standard user management** — edit your profile; upload an avatar, with a default avatar when there is none; follow and unfollow users; see who you follow online or offline; a profile page for any user.

**Advanced permissions** — roles: admin, moderator, user. A visitor who is not logged in is a guest. Admin views, edits and deletes users and changes their role. Moderator hides and unhides any listing. User posts and edits only their own listings. Guest only browses. Each role sees different pages and buttons. The server refuses a forbidden action with 403 even when it is called directly with curl — demo that.

**File upload & management** — listing photos (jpg, png, webp) and PDF documents (for example a product manual). Type and size checked in the browser and on the server. Progress bar, preview, delete. Only the owner adds or deletes files on a listing. The server generates file names; it never uses the name the user sent.

**Health checks, status page, backups & DR** — `/health` reports the API and the database. A status page shows it. A compose service runs `pg_dump` on a schedule and keeps the last 7 backups. A written restore procedure, tested once into an empty database. Show the restore at defense.

**OAuth 2.0 (buffer)** — log in with GitHub or 42. The account links to an Identity user; logging in a second time does not create a second user.

**2FA (buffer)** — TOTP with an authenticator app: QR code setup, a code asked at login once 2FA is on, recovery codes, turning it off.

### Two modules show online status

Standard user management asks for the online status of the users you follow. Real-time features shows online status too. An evaluator may ask whether it is one feature claimed twice. Keep the demos separate:

- **Standard user management** — the profile, the avatar, the Following list. Online status is one line of it.
- **Real-time features** — two browsers: live price and "sold" updates, the online dot flipping, the reconnection after cutting the network.

### Not claimed

| Module | Pts | Why not |
|---|---|---|
| Stripe payments (module of choice) | 2 | The course gives a checkout, but the points need webhook work no lecture covers — about a week on top of 24 lectures. |
| User interaction — chat, profiles, friends | 2 | No lecture covers chat. |
| Notification system | 1 | "All create, update and delete actions" is a strict bar, and it would be a third module on SignalR. |
| Coupons (module of choice) | 1 | Needs a cart and a checkout. |
| 3 languages | 1 | Every string goes through translation from the first component. Too heavy for a team still learning Angular. |
| RTL support | 1 | Needs Arabic and a layout rule on every component from day 1. |
| Data export / import | 1 | Lowest value for the time. |

## Rules from day 1

- **Course routes and JSON shapes** for everything the course already has.
- **`DateTime.UtcNow`** everywhere. Never `DateTime.Now`.
- **`EF.Functions.ILike`** for text search. Never `.Contains(...)` on strings.
- **Migrations only from A.**
- **No secrets in git.** `.env` is ignored, `.env.example` is committed. A credential found anywhere in git history is immediate failure.
- **Validation on both sides.** Every form checks in Angular, every endpoint checks in .NET.

## Team rules

**API contract by day 5.** A and B write the endpoint list, the DTO shapes and the SignalR event names — only for what the course does not have: listing ownership, profiles, following, online status, admin users, moderator, files, API keys, health. C and D build against mocks until the endpoint exists.

**One branch per person, PR into `main`, one reviewer.** A reviews backend PRs, C reviews frontend PRs. Commit in your own name, in real sentences, regularly. The evaluation checks that commits come from every member.

**Walking skeleton by day 16.** `docker compose up`, site on HTTPS, register, log in, one listings page from Postgres. Teams that containerize last, fail.

**One 15-minute sync, three times a week.** Track it in GitHub Issues or Trello — the README must name the tool.

**Feature freeze on day 34.** After that, only fixes.

## Phases

| Phase | Days | Work |
|---|---|---|
| **0** | 1–3 | A pins versions, swaps to Postgres, starts `course-deltas.md`. E sets up the repo, branch rules, board and the postgres container. Everyone runs the finished course project locally and starts the common core. |
| **1** | 4–12 | Learn: common core + your track. API contract by day 5. C and D build pages against the course API. E dockerizes the finished course project. D writes the Privacy Policy and ToS. |
| **2** | 13–28 | Build the 14 core points. Walking skeleton by day 16. Every core module passes its "Done when" by day 28. |
| **3** | 29–33 | All 14 pass → OAuth (D + B) and 2FA (E + C). Not all pass → finish the core. Everyone: validation tested with empty fields, wrong formats, SQL injection and XSS; three browsers logged in at once; mobile; clean console. |
| **4** | 34–37 | Feature freeze. README. Secret scan of the whole git history. Clone from scratch into an empty folder and run it. Defense rehearsal: each person explains their role, their modules, and one part they did not write. |

## Work the course does not teach

| Task | Owner |
|---|---|
| Docker + compose, one command | E |
| HTTPS on the deployed app | E |
| `.env` ignored, `.env.example` committed | E |
| Privacy Policy + Terms of Service pages | D |
| Following, online status | B + C + D |
| Profile page + avatar | B + D |
| Listing ownership | A |
| Public API — API key, rate limiting, docs | A + D |
| Moderator role, admin user CRUD | B + D |
| Live listing updates, reconnection | B + C |
| File upload — validation both sides, storage, preview, delete | E + C |
| Health checks, status page, backups, restore | E + C |
| OAuth 2.0 | D + B |
| 2FA | E + C |
| Zero console errors in Chrome | C |
| Responsive on desktop and mobile | C |
| README, all required sections | E, each member writes their own part |

Missing or placeholder Privacy Policy / ToS is rejection.

## Evaluation traps

| Trap | Prevented by |
|---|---|
| A member cannot explain their contribution | everyone — that is what the common core is for |
| Two members cannot explain the project coherently | A + E, in rehearsal |
| Git history shows one person committing everything | everyone, daily |
| README missing a required section | E |
| `docker compose up` needs manual steps | E |
| Console errors during the demo | C |
| No HTTPS | E |
| Credentials in git | E — check history, not just current files |
| Privacy Policy / ToS missing or placeholder | D |
| Validation only on the frontend | B + D |
| A claimed module half-works | its owner, checked by D |
| "Following" questioned as not being friends | D — explain it covers add, remove, list and online status |
| Multi-user breaks with two simultaneous users | B + C |
