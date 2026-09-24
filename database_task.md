# TopoEase — ft_transcendence Database Task

> Status: **Task — ready to build** · v1.15 · 2026-08-16
> Build the whole TopoEase database: one command brings up PostgreSQL with every table, constraint
> and index, plus its seed.
> **Why each line is the way it is:** `architecture/data-model.md in devhub docs` ·
> `architecture/archive/data-model-social.md in devhub docs` (the auth and profile columns on
> `Users`) · `architecture/policy.md in devhub docs` (permissions).
> **XP:** `Tasks/Database/xp_table.md in devhub docs`.
> Anything still undecided is in `architecture/open.md in devhub docs`, parked with a
> recommendation. **Apply the recommendation; do not reopen the question.**

## 0. Read this first

1. **One database.** Social, auth, projects, templates, export — all of it lives in one PostgreSQL
   database. The two diagrams below are two views of that one database, split so each is easier to
   read.

2. **`Users` is one table.** It appears in both diagrams, each showing the columns its own layer
   cares about. You write **one** `CREATE TABLE users` holding all of them.

3. **A user's workspaces are not a column on `Users`.** They are rows in **`WorkspaceMembers`**,
   which also carries that person's `Role` and `PolicyId` **for that workspace**. One user can be
   in many workspaces, because those are three different rows, not three different logins.

4. **`WorkspaceMembers.PolicyId` is never null.** Every member — the owner included — points at a
   real `Policy` row. There is no "null means owner" case: being an owner is `Role = 'owner'`, a
   separate column. So registration writes **four** rows in one transaction — the user, their first
   workspace, that workspace's Owner `Policy`, and the owner membership pointing at it.

5. **Build every table and column, even the ones nothing uses yet.** Some have no ft_t feature
   behind them (`TokenBalance`, `TokensCharged`, `SharedTemplates`, export signing). Create them
   anyway. Adding a column to a busy table later is the expensive thing; an empty column costs
   nothing, and the missing features will arrive as code, not as migrations. **`Policy` is not one
   of these** — it is used from day one, because every permission check reads it. This is
   **Rule 5**, and the rest of the page refers to it by that name.

6. **Registration is the first slice built on this schema.** It uses `Users`, `Workspaces`,
   `Policy` and `WorkspaceMembers`, in one transaction. Sessions, OAuth, contacts, projects and
   templates come later.

7. **What you deliver:** Docker + a Makefile + the database files, so one command starts Postgres
   and builds the whole schema with its seed (§5).

---

## 1. The Social/Auth Layer

```mermaid
erDiagram
    Workspaces ||--o{ WorkspaceMembers : "has members"
    Users      ||--o{ WorkspaceMembers : "belongs to"
    Users    ||--o{ UserIdentities : "signs in via"
    Users    ||--o{ Contacts : has
    Users    ||--o{ Contacts : "is contact of"
    Users         ||--o{ ConversationMembers : "member of"
    Conversations ||--o{ ConversationMembers : has
    Conversations ||--o{ Messages            : contains
    Users         ||--o{ Messages            : sends
    Users         ||--o{ Notifications       : receives
    Users         ||--o{ UserSessions        : "signed in from"
    Projects      ||--o{ Conversations       : "context of (group, optional)"
    Conversations ||--o{ ConversationNotes   : has
    Users         ||--o{ ConversationNotes   : writes

    Workspaces {
        int    Id PK
        string Name
        int    CreatedBy FK "the user who created the workspace"
        bigint TokenBalance "billing unit (token-per-command)"
        string StampImageRef "nullable - shared office stamp (signing)"
        datetime CreatedAt
    }
    WorkspaceMembers {
        int      UserId FK "PK with WorkspaceId"
        int      WorkspaceId FK "a workspace the user belongs to"
        string   Role "owner | admin | member"
        int      PolicyId FK "NOT NULL - every member has one policy, incl. the owner"
        datetime CreatedAt
    }
    UserIdentities {
        int      Id PK
        int      UserId FK
        string   Provider "google | 42 - rows, not schema"
        string   ProviderSubject "the Provider's stable user Id; unique with Provider"
        datetime CreatedAt
    }
    Users {
        int      Id PK
        string   FirstName
        string   LastName
        string   DisplayName "nullable - fallback: first + last"
        string   Email "unique - THE login; no username column"
        string   Phone "nullable"
        string   Country "nullable, ISO code"
        string   Availability "nullable - user-set status line, e.g. On site | Sector B"
        string   PasswordHash "nullable - OAuth-only users"
        string   AvatarUrl "nullable - default avatar if none"
        string   Role "professional Role, e.g. topographer"
        string   Organization "free-text professional Organization; workspace Name is separate"
        string   LicenseNumber "nullable"
        string   ReportName "nullable - the Name the Report engine prints"
        string   OfficeAddress "nullable"
        string   SignatureImageRef "nullable - uploaded once; placed on signed deliverables"
        jsonb    Preferences "UI defaults + notification toggles"
        string   TotpSecret "nullable, encrypted"
        bool     TotpEnabled "secret issued != confirmed"
        bigint   TotpLastUsedStep "replay guard - last accepted 30s step"
        datetime DeletionRequestedAt "nullable - GDPR grace State"
        datetime LastSeenAt "written on SignalR disconnect"
        datetime CreatedAt
    }
    Contacts {
        int      Id PK
        int      UserId FK "the list owner"
        int      ContactUserId FK "unique with UserId"
        datetime CreatedAt
    }
    Conversations {
        int      Id PK
        string   Type "direct | group"
        string   Name "group only; null for direct"
        string   Description "group only, nullable - the details pane"
        int      ProjectId FK "nullable - the group's project context"
        jsonb    Display "styling: icon, accent, Type badge - UI-interpreted"
        string   DirectKey "sorted user-Id pair; unique - direct only"
        int      CreatedBy FK "group: the manager"
        datetime CreatedAt
    }
    ConversationNotes {
        int      Id PK
        int      ConversationId FK
        int      AuthorId FK
        string   Title "nullable"
        string   Body
        datetime CreatedAt
    }
    ConversationMembers {
        int      ConversationId FK "PK with UserId"
        int      UserId FK
        bigint   LastReadMessageId "the unread mechanism"
        datetime JoinedAt
    }
    Messages {
        bigint   Id PK
        int      ConversationId FK "index (ConversationId, Id)"
        int      SenderId FK "nullable - GDPR anonymize"
        string   Kind "text | object - default text"
        string   Body "nullable - null for object cards"
        jsonb    Payload "object card: Title, meta, badge, ref - UI-interpreted"
        datetime PinnedAt "nullable - pinned to the conversation"
        int      PinnedBy FK "nullable"
        datetime CreatedAt
    }
    Notifications {
        bigint   Id PK
        int      UserId FK "the recipient"
        string   Type "namespaced action, e.g. project.created"
        jsonb    Payload "Display data - actor, entity Name, nav ref"
        datetime ReadAt "nullable - unread until set"
        datetime CreatedAt
    }
    UserSessions {
        int      Id PK
        int      UserId FK
        string   RefreshTokenHash "the credential - stored hashed"
        string   Device "user-agent Label for the sessions panel"
        string   IpAddress "nullable - Location derived for Display"
        datetime CreatedAt
        datetime LastActiveAt
        datetime RevokedAt "nullable - revoke = set, next refresh denied"
        datetime ExpaireAt
    }
```

### The tables, one by one

#### `Workspaces` — where work, ownership, and billing live
A workspace is the Slack-like container around projects, templates, members, billing, and shared
office assets. Login never happens here — people log in as `Users`; everything ownable points at a
workspace (`OwnerWorkspaceId`), so the workspace keeps the projects its members create even after
those members leave.
- There is **no workspace type**. A workspace can begin with one member and add more members later.
- `Name` — the workspace name shown in the workspace chooser and workspace-owned surfaces.
- `CreatedBy` — the user who created the workspace.
- `TokenBalance` — billing unit for token-per-command metering. **No ft_t feature yet; column
  ships anyway** (Rule 5).
- `StampImageRef` — the workspace's shared office stamp image (export signing). Nullable.
**Demo pages:** `register.html` creates the user's first workspace implicitly. Adding and switching
workspaces comes later.

#### `WorkspaceMembers` — which users belong to which workspaces
The **many-to-many** link between `Users` (global logins) and `Workspaces` (working containers).
Registration creates one row: the new user becomes `owner` of their default workspace.
When another workspace adds the same user later, it adds another row for that workspace
without changing the user's login identity. PK `(UserId, WorkspaceId)`.

`Role` is the workspace role (`owner | admin | member`) and `PolicyId` is that person's policy
(§0.4). Both live here rather than on `Users`, because one person can have a different role and a
different policy in each workspace they belong to.
**Demo pages:** none yet — adding and switching workspaces is structure-first.

#### `Users` — the person who logs in (ONE table — merge both diagrams)
- **Identity:** `FirstName`, `LastName`, `DisplayName` (nullable; UI falls back to
  first + last — registration's single "Full name" field writes *only* `DisplayName`),
  `Email` (**unique — this IS the login**; there is deliberately no username), `Phone`,
  `Country`, `AvatarUrl`, `Availability` (a user-set status line — *not* presence;
  online/away/offline is runtime SignalR state, never stored).
- **Auth:** `PasswordHash` (nullable — OAuth-only users have none), `TotpSecret` (encrypted) +
  `TotpEnabled` (separate because a secret can be issued but not yet confirmed) +
  `TotpLastUsedStep` (replay guard: the same 30-second code is never accepted twice).
- **Professional:** `Role` (topographer, survey-engineer, …), `Organization` (free-text profile
  value; the active workspace name comes separately from `Workspaces.Name`), `LicenseNumber`, `ReportName` (the
  formal name the Report engine prints on documents), `OfficeAddress`, `SignatureImageRef`
  (handwritten-signature image, uploaded once, placed on signed export deliverables).
- **`Preferences` (jsonb):** language/date-format/theme, survey defaults (units, angle,
  precision, coordinate system + zone), and the five notification toggles. The engine never
  reads this — it's UI-interpreted.
- **Lifecycle:** `DeletionRequestedAt` (GDPR deletion is a *requested state* with a grace
  period), `LastSeenAt` (written on SignalR disconnect), `CreatedAt`.
- **Membership is NOT on `Users`** — a user carries no single `WorkspaceId`. Which workspaces they
  belong to is the **`WorkspaceMembers`** join table. Registration creates a default workspace and
  an owner membership; later workspace memberships are added as more rows.
**Demo pages:** `login.html` · `register.html` · `Template/profile/profile.html` (workspace/profile form,
professional form, defaults, notification settings, security panel, sessions, danger zone) ·
the Profile tab inside `Template/contacts/contacts.html`.

#### `UserIdentities` — OAuth sign-ins
One row per linked provider. `ProviderSubject` is the provider's **stable id** (the token's
`sub`) — never the email, emails change. `unique(Provider, ProviderSubject)`. A user can link
more than one provider; new providers are new *rows*, not schema changes.
**Demo pages:** the "Continue with Google / Microsoft" buttons on `login.html` / `register.html`.

#### `UserSessions` — per-device sessions / refresh tokens
One row per signed-in device. `RefreshTokenHash` is stored **hashed like a password**. Revoke =
set `RevokedAt` → next token refresh is denied. `Device`, `IpAddress`, `LastActiveAt` are
exactly what the sessions panel displays.
**Demo pages:** `Template/profile/profile.html` → the **Active Sessions** panel (per-device cards
with a revoke button).

#### `Contacts` — the contact list
A simple directed edge: I added you. Insert = add, delete = remove —
`unique(UserId, ContactUserId)`, **no status column** (no request/accept flow exists in scope
or prototype).
**Demo pages:** `Template/contacts/contacts.html` (note: the add/remove UI doesn't exist yet —
the model is scope-grounded; the page currently only has "New message" + search).

#### `Conversations` — one model for 1:1 chat AND groups
`Type` splits them. A **direct** conversation has exactly two members, no name, and is created
lazily on first message — `DirectKey` (the sorted user-id pair, e.g. `"7:42"`, unique where
`Type='direct'`) guarantees one thread per pair. A **group** is a named room: `Name`,
`Description`, optional `ProjectId` (a group *about* a project), `Display` (icon/accent/badge
styling blob), `CreatedBy` = the group's manager.
**Demo pages:** `Template/contacts/contacts.html` (direct) · `Template/groups/groups.html`
(chat groups — a chat group IS a row here, not a separate table). **Not the same "group" as the
`Groups` table above** — that one is a reusable bundle of project-template SidebarEntries, unrelated to chat.

#### `ConversationMembers` — who is in a conversation + unread
Composite PK `(ConversationId, UserId)`. `LastReadMessageId` is the **unread watermark**:
unread count = messages with a higher id. One bigint per member instead of a receipt per message.
**Demo pages:** member lists and unread badges on both chat pages.

#### `Messages` — every chat message, both kinds
`Kind` = `text` (default; `Body` holds the text) or `object` (`Body` null; `Payload` holds the
card: title, meta, badge, and a ref into a project surface). `PinnedAt`/`PinnedBy` — the pinned
panel is just `WHERE PinnedAt IS NOT NULL`. `SenderId` is **nullable** so GDPR deletion can
anonymize an author without destroying others' history. Hot index: `(ConversationId, Id)`.
**Demo pages:** message threads in `Template/contacts/contacts.html` and
`Template/groups/groups.html` (the object cards and pinned items you see there are `Kind='object'`
and `PinnedAt` rows).

#### `ConversationNotes` — the context panel's annotations
Small authored notes on a conversation (not messages). Visibility (private vs shared) is a parked
question — build it shared.
**Demo pages:** the context/details panels on both chat pages.

#### `Notifications` — persisted live notices
Written by the backend **inside** the real create/update/delete action, then broadcast over
SignalR — persistence is why the badge survives refresh and reaches offline users. `read_at IS
NULL` = unread. `type` stays a real column (badge queries never open the JSON); `payload` is
display data. **Chat is not a notification** — messages are never duplicated here.
**Demo pages:** the notification toggles in `Template/profile/profile.html`; the notices
themselves fire on project/team/template actions (no dedicated feed page in the demo yet).

---

## 2. The Platform Layer

```mermaid
erDiagram
    Workspaces       ||--o{ WorkspaceMembers  : "has members"
    Users            ||--o{ WorkspaceMembers  : "belongs to"
    Workspaces       ||--o{ Policy             : defines
    Policy           ||--o{ WorkspaceMembers  : "applies to"
    Workspaces       ||--o{ Projects           : owns
    Projects         ||--o{ ExportRuns         : "delivers via"
    ExportRuns       ||--o{ ExportRunOutputs   : produces
    Users            ||--o{ ExportRuns         : starts
    Projects         ||--o{ ProjectFiles       : "holds uploads"
    Users            ||--o{ ProjectFiles       : uploads
    Workspaces       ||--o{ Templates       : owns
    Users            ||--o{ Templates       : "authored by"
    TemplateKinds         ||--o{ Templates       : "is-Kind-of"
    Templates     ||--o{ SharedTemplates      : "shared as"
    Workspaces       ||--o{ SharedTemplates      : "shared with"
    Workspaces       ||--o{ Groups             : owns
    Users            ||--o{ Groups             : "authored by"
    Projects         ||--o{ ProjectBindings   : binds
    Templates     ||--o{ ProjectBindings   : "bound as (source)"
    Users            ||--o{ ProjectTeamMembers : "member of"
    Projects         ||--o{ ProjectTeamMembers : has
    Workspaces       ||--o{ Team               : owns
    Team             ||--o{ TeamMember         : has
    Users            ||--o{ TeamMember         : "is in"
    Policy           ||--o{ TeamMember         : "applies to"
    Team             ||--o{ ProjectTeamMembers : "expanded into (SourceTeamId)"
    Projects         ||--o{ ProjectCommands    : "command log (event source)"
    ProjectBindings ||--o{ ProjectCommands    : "targets"

    Policy {
        int      Id PK
        int      WorkspaceId FK "unique(Id, WorkspaceId) - blocks cross-workspace assignment"
        string   Name "the workspace's reusable member policy, e.g. Owner | Viewer | Editor"
        bigint   TokenQuota "how many tokens this member may use - no ft_t feature, ships anyway (Rule 5)"
        jsonb    Permissions "five PolicyRules (level + actions), the required mine block, and per-TemplateKind exceptions"
        datetime CreatedAt
        datetime UpdatedAt
    }
    TemplateKinds {
        int    Id PK
        string Name "9 kinds: Project · Data · Tables · Calculation · Design · Report · QualityControl · Export · Settings"
    }
    Templates {
        int    Id PK
        int    OwnerWorkspaceId FK "owner workspace"
        int    CreatedBy FK "the user who authored it"
        int    TemplateKindId FK
        string Name "library card + search"
        string Description "nullable"
        string Country "MA | DZ | TN | FR | GENERAL - library filter"
        bool   IsOfficial "admin publish-official"
        int    Version "bumped by the owner; bound copies record what they copied"
        jsonb  Tags "library filter chips, e.g. Cadastral, Boundary"
        jsonb  JsonTemplate
    }
    SharedTemplates {
        int    Id PK
        int    TemplateId FK
        int    SharedWithWorkspaceId FK
        string Permissions
    }
    Groups {
        int    Id PK
        int    OwnerWorkspaceId FK "owner workspace - Library ownership, same as Templates"
        int    CreatedBy FK "the user who authored it"
        string Name "library card + search"
        string Description "nullable"
        string Country "MA | DZ | TN | FR | GENERAL - library filter"
        bool   IsOfficial "admin publish-official"
        jsonb  CompositionJson "the bundled SidebarEntries - same SidebarEntry dialect as ProjectBindings.CompositionJson; not tied to one kind"
    }
    Projects {
        int      Id PK
        int      OwnerWorkspaceId FK "workspace owns projects its members create"
        int      CreatedBy FK "the user who created it"
        string   Name "Project Name"
        string   Client "nullable - Client Name or agency"
        date     ProjectDate "nullable - the survey date, not CreatedAt"
        string   Description "nullable"
        string   Location "nullable - search by Name, Location"
        string   StorageMode "topoease | user-storage"
        string   StorageProvider "user-storage only: googledrive | onedrive | local"
        string   StorageRef "user-storage only: Drive folder/file ref"
        datetime CreatedAt
    }
    ProjectBindings {
        int    Id PK
        int    ProjectId FK
        int    TemplateId FK
        jsonb  CompositionJson "the bound program — SidebarEntries + sub-template logic (working copy)"
        jsonb  DataJson        "snapshot of the filled values"
        int    SnapshotSeq     "commands the snapshot includes up to"
    }
    ProjectTeamMembers {
        int      Id PK
        int      UserId FK
        int      ProjectId FK
        jsonb    Permissions "base level (may be absent) + overrides naming a TemplateKind or one Context; a ContextPage is never a target"
        int      SeededFromPolicyId FK "nullable - which policy the values were first copied from"
        int      SourceTeamId FK "nullable - which team this line was expanded from"
        datetime LastOpenedAt "per-user recency - the Recent list"
        datetime CreatedAt
    }
    Team {
        int      Id PK
        int      WorkspaceId FK "workspace-level access object, same family as Policy"
        string   Name "unique per workspace"
        string   Description
        int      CreatedBy FK
        datetime CreatedAt
    }
    TeamMember {
        int      Id PK
        int      TeamId FK "unique with UserId"
        int      UserId FK
        int      WorkspaceId "carried so the compound FKs can fire"
        int      PolicyId FK "each member carries their own access"
        datetime CreatedAt
    }
    ProjectCommands {
        int      Id PK
        int      ProjectId FK
        int      ProjectBindingId FK "target: which bound template's State it mutates"
        string   ContextKey "which Context it ran in - the name the ProjectTemplate gave"
        int      ContextPageIndex "nullable - which page inside that Context"
        int      Seq "ordered per project"
        jsonb    CommandJson
        int      TokensCharged "per-command token cost (metering)"
        int      CreatedBy FK
        datetime CreatedAt
    }
    ProjectFiles {
        int      Id PK
        int      ProjectId FK "TopoEase-managed projects only - user-storage files live outside TopoEase"
        int      UploadedBy FK
        string   FileRef "bytes in file storage; uploads are immutable"
        string   Name
        string   Kind "instrument-file | pdf | image | dxf | ..."
        bigint   SizeBytes
        datetime CreatedAt
    }
    ExportRuns {
        int      Id PK
        int      ProjectId FK "TopoEase-managed projects only - user-storage runs live outside TopoEase"
        string   Label "e.g. Run - 28 May 2026"
        int      StartedBy FK
        datetime CreatedAt
        datetime FinalizedAt "nullable while saved-as-you-go; rows never overwritten"
    }
    ExportRunOutputs {
        int      Id PK
        int      RunId FK
        string   OutputRef "which output of which bound export template"
        string   WindowTitle
        string   State "ready | pending"
        bool     Photo "Signature-image flag - independent of Signature"
        bool     Signature "Digital ID (PAdES) flag"
        jsonb    Anchors "x,y percent placements for Photo / Id"
        string   Comments "nullable"
        string   Format "csv | json | pdf | dxf | ..."
        string   FileRef "byte-identical artifact in file storage"
        jsonb    Signers "Role -> resolved user, method, placement, signed_at"
        datetime CreatedAt
    }
```

### The tables, one by one

#### `Policy` — a workspace's reusable rules for members
A named, reusable rule sheet owned by one workspace. `TokenQuota` is how much a member may spend
(no ft_t feature, ships per Rule 5). `Permissions` is one small JSON document. **Postgres stores it
as opaque `jsonb`** — the shape below is what the server writes and validates, and the only thing
this task needs from it is the seed's Owner row:

```json
{ "v": 1,
  "policy":  { "level": "hidden" },
  "members": { "level": "read-only" },
  "teams":   { "level": "read-only" },
  "templateBuilder": { "level": "read-only", "can": ["create", "duplicate"] },
  "projects":        { "level": "hidden",    "can": ["create"] },
  "mine":  { "project": "edit", "builder": "edit" },
  "kinds": { "Report": { "mine": { "project": "edit" }, "workspace": { "project": "edit" } } } }
```

Five **PolicyRules** and **`mine`** are required; **`kinds`** is optional and sparse, and every kind
key must be one of the nine. An unknown key makes the document malformed, and a malformed document
denies. A policy names no single project and no Context.

**The seed's Owner policy** (§0.4's four-row transaction) is the widest one: all five PolicyRules at
`edit` with every action they offer, `mine` at `edit` on both sides, `kinds` empty. **This table and
its first row are an ft_t feature**, because every permission check reads it. Full contract:
`architecture/policy.md in devhub docs`.
**Demo pages:** none yet — `front-end/policy/index.html in devhub docs` is the design reference for the
policy-management screen; no runnable demo page exists for it today.

#### `TemplateKinds` — the kind registry (rows, not schema)
Exactly **9 rows**, PascalCase (§4 Naming): Project · Data · Tables · Calculation · Design · Report ·
QualityControl · Export · Settings. Adding a kind later = INSERT, never ALTER. Three things that are
**not** rows: **Pre-Survey** (a Context of kind `Design`), **group** (a Library authoring
convenience, see `Groups`) and **team** (not a template — it has `Team` + `TeamMember`).
**Demo pages:** the TemplateKind filters in `Template/project/projectTemplates.html`.

#### `Templates` — authored template logic, the Library's content
One row = one authored template of one kind. The **logic** lives in `JsonTemplate` (each kind
has its own JSON dialect — the engine interprets it; Postgres just stores it). The **library
metadata** is real columns because the Library filters on them: `Name`, `Description`, `Country`
(MA | DZ | TN | FR | GENERAL), `IsOfficial` (admin-published built-ins), `Version` (the owner
bumps it; bound copies record which version they copied — that's how "update available" works),
`Tags`.
**Demo pages:** `Template/project/projectTemplates.html` (Library + Editor tabs — its ~30
country-tagged official items are your **seed catalog**) · `Template/project/folders.html`
(the template browser when creating a project) · `Template/export/templates.html` and
`Template/control/templates.html` (export/check authored sides).

#### `SharedTemplates` — workspace-to-workspace template sharing
Who shared which template with which workspace, with what permissions. **No demo surface yet** —
ships per Rule 5.

#### `Groups` — a reusable, named bundle of SidebarEntries (not a kind)
One row = one saved SidebarEntry list an admin can drop into a ProjectTemplate while building it —
"the usual six Report SidebarEntries" as one click instead of six. `CompositionJson` uses the same
SidebarEntry dialect (kind + name + sub-template binding + position) as
`ProjectBindings.CompositionJson`, but a Group isn't tied to one kind and isn't a `TemplateKinds`
row: it has no page, is never opened, and a policy can never name it. Picking a Group **copies** its
SidebarEntries into the ProjectTemplate being built —
editing the Group afterward does not reach templates that already used it, same rule as every other
binding in this table. Library metadata mirrors `Templates`: `Name`, `Description`, `Country`
(MA | DZ | TN | FR | GENERAL), `IsOfficial`.
**Demo pages:** the "Groups" tab in `Template/project/projectTemplates.html`'s "Add to template"
picker.

#### `Projects` — the container everything hangs on
`OwnerWorkspaceId` (the workspace owns what its members create) + `CreatedBy` (the person). The
creation form's fields: `Name`, `Client`, `ProjectDate` (the survey date — not `CreatedAt`),
`Description`, `Location`. **`StorageMode`** says where project files/state live:
`topoease` → stored in this platform database/storage under the owning workspace; `user-storage` →
stored in the user's own drive (`StorageProvider`: googledrive | onedrive | local,
`StorageRef` = where). Workspace membership decides who can access it; project membership decides
who can collaborate inside that project.
**Demo pages:** `Template/project/project.html` (New Project form + Recent list).

#### `ProjectBindings` — a project's bound working copy of a template
Binding **copies** the source (`TemplateId` is provenance, not a live link — the user can
re-sync from the source at any time, deliberately): `CompositionJson` = the bound program
(SidebarEntries + sub-template logic), `DataJson` = the filled values, snapshotted every N
commands (`SnapshotSeq` = the last command included). **Current state = data_json + replay of
newer commands.** The whole project workspace renders from this row.
**Demo pages:** the project sidebar's variable zone, and EVERY workspace page's content —
`Template/data/coordinate.html`, `observation.html`, `import.html`,
`Template/calculations/calculations.html`, `Template/design/design-board.html`,
`Template/pre-survey/pre-survey.html`, `Template/Report/*`, `Template/control/runs.html` —
all of their per-project state lives in `DataJson`.

#### `ProjectTeamMembers` — who is on a TopoEase-managed project, with which rights
One row = one **line** saying what that person may do in that project. `Permissions` holds a base
`level` (`hidden | read-only | edit`) plus `overrides`, each naming a **TemplateKind** (key
`templateKind`) or one **Context** (key `context`, holding the name the sidebar shows); the most
specific one wins:

```json
{ "v": 1, "level": "read-only",
  "overrides": [ { "templateKind": "Report",     "level": "edit" },
                 { "context":      "Pre-Survey", "level": "edit" } ] }
```

A **ContextPage** is never a target. **`level` may be absent**, and that is not a broken row:
creating a project writes the creator a row with no level, which records the project as theirs while
their access answers from the policy's `mine.project`. The project owns no role of its own. Members are added directly by email — no invite state. `LastOpenedAt` powers the
per-user Recent list. Full contract: `architecture/policy.md in devhub docs` §4 · §5.
The two nullable columns say where the values came from: `SeededFromPolicyId` is the policy they
were first copied from, so the page can offer *reset to policy*, and `SourceTeamId` is the team
the person was expanded from, so the page can still group them under its name.
**Demo pages:** `Template/project/team.html` (member cards, permissions panel — its eight flat
booleans are not this model; the shape above is).

#### `Team` + `TeamMember` — a saved crew you can drop on a project
A team is a **named list of people**, owned by a workspace — the same family as `Policy`, not the
same family as `Projects`. You build one once and reuse it.

`TeamMember.PolicyId` is the access each person **starts with** when the crew is dropped on a
project. It is a **seed and nothing more**: no permission check ever reads it. Adding a team to a
project writes one `ProjectTeamMembers` row per member with `SourceTeamId` set, the user adjusts
anyone before saving, and editing the team afterwards never touches a project that already used it.
It is a one-time copy, like a bound template.

`TeamMember` repeats `WorkspaceId` so a compound FK can refuse a person who is not in the
workspace at all — the same trick that stops a member being handed another workspace's `Policy`.
**Demo pages:** none yet. Teams are built on the Members page (Teams tab), which is not built.

#### `ProjectCommands` — the event log (the heart of persistence)
Every change to project state = **one appended row**, never an UPDATE of the blob. `Seq` is
ordered **per project** (`unique(ProjectId, Seq)`, the server assigns it — that's what makes
team collaboration converge), `ProjectBindingId` = which bound template's state it mutates,
`CommandJson` = the command itself, `TokensCharged` = the billing ledger (Rule 5 — no ft_t
feature). **Undo never deletes rows** — it appends an inverse command; this log is replay source,
collaboration stream, audit, and ledger at once.

**`ContextKey` + `ContextPageIndex` say where the command ran** — which Context, and which page
inside it. That pair is what the undo/redo history is filed under, so it must be stored, not
derived. **`ContextPageIndex` is nullable:** a command that acts on the whole Context files under
the ContextKey alone. Both values arrive on the command; neither is typed twice.
Why two columns and not one joined key: `architecture/context.md in devhub docs` §6.
**Demo pages:** the command line / Ctrl+K palette on every workspace page; Undo/Redo on the
design board. Invisible behind every other action.

#### `ProjectFiles` — uploaded binary files (TopoEase-managed projects)
Bytes live in file storage; this row is the reference (`FileRef`, `Name`, `Kind`, `SizeBytes`).
**Uploads are immutable** — replacing a file = a new id; that's what keeps command replay
deterministic. `DataJson` references files by id.
**Demo pages:** `Template/data/import.html` (the upload tab — instrument files, PDFs, images) ·
`Template/design/design-board.html` (Import DXF).

#### `ExportRuns` — one delivery walk across the project's export templates
Labeled ("Run · 28 May 2026"), `StartedBy`, **saved as the surveyor goes** (`FinalizedAt` null
while open). **Append-only: rows are never overwritten** — history must prove what was delivered,
by whom, when. TopoEase-managed projects only (user-storage runs live outside TopoEase).
**Demo pages:** `Template/export/runs.html` (the run header + history list).

#### `ExportRunOutputs` — one produced deliverable inside a run
`State` (ready | pending), the **two independent signing flags** (`Photo` = signature image,
`Signature` = cryptographic Digital ID), `Anchors` (where the signatures sit on the page),
`Format`, `FileRef` (**the byte-identical artifact** — re-download without re-running), and
`Signers` (who actually signed, resolved by role at run time). Certificates are **never** stored
— the cryptographic proof lives inside the PDF itself.
**Demo pages:** `Template/export/runs.html` (outputs tree + template dashboard + preview).

---

## 3. Constraints & indexes checklist

Enforce these in the DDL — the smoke tests in §6 must prove each one rejects bad data:

- `Users.Email` **unique** · `Contacts(UserId, ContactUserId)` **unique**
- `WorkspaceMembers` PK = `(UserId, WorkspaceId)` (a user joins a workspace at most once)
- `WorkspaceMembers.PolicyId` **NOT NULL** · `Policy(Id, WorkspaceId)` **unique** ·
  `(WorkspaceMembers.PolicyId, WorkspaceMembers.WorkspaceId)` **references**
  `(Policy.Id, Policy.WorkspaceId)` — a compound FK, so a member can never be handed a policy
  that belongs to another workspace (`architecture/policy.md in devhub docs` §4)
- `Team(WorkspaceId, Name)` **unique** · `Team(Id, WorkspaceId)` **unique** ·
  `TeamMember(TeamId, UserId)` **unique**
- `TeamMember(UserId, WorkspaceId)` **references** `WorkspaceMembers(UserId, WorkspaceId)` and
  `TeamMember(TeamId, WorkspaceId)` **references** `Team(Id, WorkspaceId)` — two more compound
  FKs, so a team can never hold somebody who is not in the workspace
- `ProjectTeamMembers(UserId, ProjectId)` **unique** (one line per person per project)
- `UserIdentities(Provider, ProviderSubject)` **unique**
- `Conversations.DirectKey` **unique WHERE type = 'direct'** (a partial unique index)
- `ConversationMembers` PK = `(ConversationId, UserId)`
- `Messages(ConversationId, Id)` **index** (the hot chat-history path)
- `ProjectCommands(ProjectId, Seq)` **unique** (the sequencer's guarantee)
- `ProjectCommands.ContextKey` **NOT NULL**, `ContextPageIndex` **nullable** — every state command
  runs in a Context; only the page is optional. No index on them for now: replay reads a project's
  log in `Seq` order and splits the histories in memory, so an index would earn nothing yet
- Every FK above, with sensible `ON DELETE` (think GDPR: `Messages.SenderId` → `SET NULL`;
  most others → `RESTRICT` or `CASCADE` per the docs' §0 GDPR recommendation)
- `CHECK` constraints for the enum-like columns (`WorkspaceMembers.Role`, `Conversations.Type`,
  `Messages.Kind`, `Projects.StorageMode`, states/formats)

## 4. Type mapping (diagram → Postgres)

`int` → `integer GENERATED ALWAYS AS IDENTITY` (PKs) / `integer` (FKs) · `bigint` → `bigint` ·
`string` → `text` (no arbitrary varchar limits) · `bool` → `boolean` · `datetime` →
`timestamptz` · `date` → `date` · `jsonb` → `jsonb`.

### Naming — C# style everywhere except the SQL itself

**We follow the C# naming convention.** Not "what our code happens to do today" — the standard.
Parts of the current code break it and will be corrected; do not copy from them.

| Thing | Form | Example |
|---|---|---|
| Type — class, record, enum. **A table is a type.** | **PascalCase** | `WorkspaceMembers` · `TemplateKinds` |
| Public member — property, method, constant. **A column is a property.** | **PascalCase** | `PolicyId` · `CreatedAt` · `IsOfficial` |
| Parameter, local variable | camelCase | `userId` |
| Private field | `_camelCase` | `_loginRepository` |
| Interface | `I` + PascalCase | `ILoginRepository` |

`Id` is a word, not initials: **`PolicyId`, never `PolicyID`**. A boolean reads as a question:
`IsOfficial`, `TotpEnabled`.

**The DDL is the one exception, and it is not a C# question.** SQL has its own convention, and
PostgreSQL folds an unquoted `WorkspaceMembers` to `workspacemembers` — a capitalised identifier
only survives if **every** mention is double-quoted forever, and one missed pair breaks the query.

| Where | Form | Example |
|---|---|---|
| This document, the diagrams, the C# code | **PascalCase** | `WorkspaceMembers.PolicyId` |
| The `schema.sql` you write | **`snake_case`**, never quoted | `workspace_members.policy_id` |

Dapper bridges the two by renaming on the way out — `SELECT policy_id AS PolicyId` — which is what
the existing repositories already do.

## 5. Deliverables

1. **`docker-compose.yml`** — a PostgreSQL service with a named volume and env-file credentials
   (`.env` git-ignored, `.env.example` committed — house rule).
2. **`Makefile`** — at minimum: `make up` (start DB), `make down`, `make db` (apply schema +
   seed), `make reset` (drop + recreate), `make psql` (open a shell).
3. **Database files** — `schema.sql` (all tables, constraints, indexes — ordered so FKs resolve)
   and `seed.sql` (the 9 `TemplateKinds` kinds + ONE official ProjectTemplate skeleton + a handful
   of dev fixtures). **The full ~30-template cadastral catalog is NOT this task** — content comes
   later.
4. **`analysis.md` — the analysis of the database you created** (this is what the 20-day T pays
   for beyond the build). For **every table**:
   - **Why it is built like this** — one short paragraph in your own words, traceable to the
     model docs (why no `username` · why `Seq` is unique per project · why export got tables and
     calculations didn't · why `DirectKey` is a partial unique · …).
   - **How the backend gets and stores data in it** — the actual access patterns: which
     operations INSERT / UPDATE / SELECT it, with the real queries. Examples of what this must
     cover: `ProjectCommands` = append-only INSERT + ordered replay SELECT (never UPDATE/DELETE);
     `ProjectBindings` = `DataJson` UPDATE only at snapshot time; `Messages` = INSERT + range
     reads on `(ConversationId, Id)` + the watermark unread count; `Notifications` = INSERT
     inside the action, `ReadAt` UPDATE; `UserSessions` = lookup by hash, revoke = one UPDATE;
     `jsonb` columns = moved as opaque bytes by Dapper, never queried into.
   - **Evidence:** `EXPLAIN` on the two hot paths (`Messages` history · `ProjectCommands`
     replay) showing the indexes are used, and which constraints fired during the §6 smoke flows.

## 6. Definition of done

- [ ] `make up && make db` on a clean machine creates the entire database, no errors.
- [ ] All 24 tables exist with their constraints; `make reset` works repeatedly.
- [ ] Seed loads: 9 kinds + the official ProjectTemplate skeleton, and the Owner `Policy` row
      carries all five PolicyRules at `edit` with `mine` set on both sides.
- [ ] Smoke flows pass (plain SQL inserts): register (user + workspace + Owner `Policy` row +
      `WorkspaceMembers` row with a non-null `PolicyId`) → add a contact → start a
      direct conversation (direct_key blocks a duplicate) → create a TopoEase-managed project → bind the
      official template → append 3 commands, each with a `ContextKey` and two of them with a
      `ContextPageIndex` (duplicate `(ProjectId, Seq)` is rejected; a null `ContextKey` is rejected) →
      snapshot (`DataJson` + `SnapshotSeq` updated).
- [ ] Each constraint in §3 demonstrably rejects bad data, **including**: inserting a
      `WorkspaceMembers` row with `PolicyId = null` is rejected, and assigning a `Policy` from a
      different workspace is rejected.
- [ ] **`analysis.md` complete (§5.4): every table has its *why* and its backend read/write
      patterns, with the `EXPLAIN` evidence** — if you created the data, you must know why it's
      built like this and how the backend gets and stores it.
- [ ] No secrets in git; `.env.example` documents every variable.
---

## 7. XP

`Tasks/Database/xp_table.md in devhub docs`.
