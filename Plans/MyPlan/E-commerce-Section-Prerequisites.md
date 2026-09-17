# E-commerce Angular .NET — what to know before each section

Source: lecture names in `/video/E-commerce_Angular_.Net` + the finished code in `skinet/`.
Names below are copied from [How-To-learn.md](How-To-learn.md).

Rules:
- Each section lists only what is **new**. Everything from earlier sections is assumed done.
- `Uses:` = what the lectures + skinet code actually touch in that section.
- A sub-bullet under an item = only part of it matters.
- `Docs` = topics no book/course in the list covers (Stripe, Material, Redis, SignalR client, EF details…). Links checked 2026-09-13.
- `In depth (optional)` = same topics, one level deeper: extra lectures/chapters from the list, other books, deeper docs. Skip on a first pass; come back when a section is done and you want to hold it up at the defense.
- JS items are placed where the Angular code first needs them (the Angular course assumes them).

---

## Section 01, Introduction
Lectures 1–4. Uses: .NET SDK, VS Code + C# Dev Kit, Node.js, Docker Desktop, course assets/snapshots.

**C# 14 and .NET 10**
- [x] Chapter 01, Hello, C#! Welcome, .NET!

**Tools and Skills for .NET 10**
- [ ] Chapter 02, Making the Most of the Tools in Your Code Editor

**ASP.NET Core**
- [ ] Section 01, Introduction
- [ ] Section 02, Getting Started [MVC and Web API]

**Docs**
- [ ] C# Dev Kit in VS Code: https://code.visualstudio.com/docs/csharp/get-started
- [ ] dotnet CLI (`new`, `sln`, `add reference`): https://learn.microsoft.com/dotnet/core/tools/
- [ ] `dotnet new` templates (`webapi`, `classlib`, `gitignore`): https://learn.microsoft.com/dotnet/core/tools/dotnet-new

**In depth (optional)**
- [ ] Book: Tools Chapter 01 "Setting up your development environment" — the same install, with the reasoning.
- [ ] Book: C# Chapter 01 "Understanding .NET" — runtime vs SDK, why `global.json` matters at Section 23.
- [ ] Course: ASP.NET Section 02 lecture 12 "Kestrel and Other Servers" — what actually listens on port 5001.
- [ ] Docs: VS Code C# docs (full): https://code.visualstudio.com/docs/languages/csharp
- [ ] Docs: .NET SDK versions and support policy: https://dotnet.microsoft.com/platform/support/policy

---

## Section 02, API Basics
Lectures 5–17. Uses: solution with API/Core/Infrastructure projects, `Product : BaseEntity`, `required` props, nullable reference types (`string?`), `DbContext`/`DbSet`, `GetConnectionString` from appsettings, migrations, SQL Server in Docker (`docker-compose.yml`, `docker compose up -d`), `[ApiController]`/`[Route]`, `ActionResult<T>`, `async`/`await`, `NotFound()`/`CreatedAtAction`/`NoContent()`, body + route model binding, Postman, git.

**C# 14 and .NET 10**
- [x] Chapter 02, Speaking C#
- [x] Chapter 03, Controlling Flow, Converting Types, and Handling Exceptions
- [ ] Chapter 04, Writing, Debugging, and Testing Functions
- [ ] Chapter 05, Building Your Own Types with Object-Oriented Programming
- [ ] Chapter 06, Implementing Interfaces and Inheriting Classes
- [ ] Chapter 10, Working with Data Using Entity Framework Core
- [ ] Chapter 12, Introducing Modern Web Development Using .NET
- [ ] Chapter 15, Building and Consuming Web Services

**Real-World Web Development Using .NET**
- [ ] Chapter 01, Introducing Real-World Web Development Using .NET
- [ ] Chapter 09, Building Web Services Using ASP.NET Core Web API

**Tools and Skills for .NET 10**
- [ ] Chapter 03, Source Code Management Using Git
- [ ] Chapter 09, Multitasking and Concurrency
  - "Understanding async and await" — every controller action is async
- [ ] Chapter 15, Containerization Using Docker
  - "Understanding Docker concepts" + "Managing containers with Docker" — lecture 10 runs SQL Server from `docker-compose.yml`; the team runs Postgres the same way

**ASP.NET Core**
- [ ] Section 03, HTTP [MVC and Web API]
- [ ] Section 05, Routing [MVC and Web API]
- [ ] Section 06, Controllers & IActionResult [MVC and Web API]
- [ ] Section 07, Model Binding and Validations [MVC and Web API]
- [ ] Section 14, Configuration & HttpClient [MVC and Web API]
  - configuration half (appsettings, connection strings, user secrets)
- [ ] Section 18, EntityFrameworkCore [MVC and Web API]
- [ ] Section 26, Asp.Net Core Web API [Web API]

**Docs**
- [ ] EF Core migrations (`dotnet ef`): https://learn.microsoft.com/ef/core/managing-schemas/migrations/
- [ ] `required` members: https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/required
- [ ] Nullable reference types (`string?`, `<Nullable>enable</Nullable>`): https://learn.microsoft.com/dotnet/csharp/nullable-references
- [ ] `ActionResult<T>` return types: https://learn.microsoft.com/aspnet/core/web-api/action-return-types
- [ ] Model binding (body / route / query): https://learn.microsoft.com/aspnet/core/mvc/models/model-binding
- [ ] Docker Compose: https://docs.docker.com/compose/
- [ ] SQL Server in a container: https://learn.microsoft.com/sql/linux/quickstart-install-connect-docker
- [ ] Postman: https://learning.postman.com/docs/getting-started/overview/

**In depth (optional)**
- [ ] Course: ASP.NET Section 26 lectures 362–364 (`ProblemDetails`, `IActionResult` vs `ActionResult<T>`, `ControllerBase`) — read twice; this is the shape of every controller in the project.
- [ ] Course: ASP.NET Section 18 lectures 225 ("How EF Query Works"), 229–232 (Fluent API, relations, async) — the parts Section 04 and Section 17 stand on.
- [ ] Course: ASP.NET Section 15, xUnit + Tools Chapter 11, Unit Testing and Mocking — not in the course, but the evaluator can ask how you would test a controller.
- [ ] Book: Real-World Chapter 03, Model Binding, Validation, and Data Using EF Core — a second pass on binding + EF from the web side.
- [ ] Book: Apps and Services Chapter 07, Managing Relational Data Using SQL — what EF generates; read it if you cannot write the SQL for a `Where`/`Include` yourself.
- [ ] Book: Real-World Chapter 10 "Principles of Web API design" — resource URIs, status codes, verbs.
- [ ] Book: *Pro Git* (free): https://git-scm.com/book/en/v2 — Tools Chapter 03 in full length.
- [ ] Book: *Entity Framework Core in Action* (Jon P Smith): https://www.manning.com/books/entity-framework-core-in-action-second-edition
- [ ] Docs: MDN HTTP overview (methods, status codes, headers): https://developer.mozilla.org/docs/Web/HTTP
- [ ] Docs: EF Core docs home (tutorials + reference): https://learn.microsoft.com/ef/core/
- [ ] Docs: Docker "Get started": https://docs.docker.com/get-started/

---

## Section 03, API Architecture
Lectures 18–27. Uses: `IProductRepository` + `ProductRepository(StoreContext)` primary ctor, `AddScoped<I, Impl>()`, seeding from JSON (`File.ReadAllTextAsync` + `JsonSerializer.Deserialize<List<Product>>`, path from `Assembly.GetExecutingAssembly().Location`, `CopyToOutputDirectory` in the csproj), `switch` expression for sorting, LINQ `Where`/`OrderBy`/`Select().Distinct()`, `AsQueryable()`, `IReadOnlyList<T>`, Core → Infrastructure → API layering.

**C# 14 and .NET 10**
- [ ] Chapter 08, Working with Common .NET Types
- [ ] Chapter 09, Working with Files, Streams, and Serialization
- [ ] Chapter 11, Querying and Manipulating Data Using LINQ

**Tools and Skills for .NET 10**
- [ ] Chapter 10, Dependency Injection, Containers, and Service Lifetime
- [ ] Chapter 17, Design Patterns and Principles
- [ ] Chapter 18, Software and Solution Architecture Foundations
  - "Uncle Bob's Clean Architecture" — why Core/Infrastructure/API

**ASP.NET Core**
- [ ] Section 12, Dependency Injection [MVC and Web API]
- [ ] Section 19, Advanced Unit Testing - Moq & Repository Pattern [MVC and Web API]
  - only lectures 251–256 (Repository)
- [ ] Section 23, SOLID Principles [MVC and Web API]
- [ ] Section 24, Clean Architecture [MVC and Web API]

**Docs**
- [ ] Primary constructors (`ProductRepository(StoreContext context)`): https://learn.microsoft.com/dotnet/csharp/whats-new/tutorials/primary-constructors
- [ ] DI + service lifetimes in ASP.NET Core: https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection
- [ ] System.Text.Json: https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/overview
- [ ] EF Core data seeding: https://learn.microsoft.com/ef/core/modeling/data-seeding
- [ ] MSBuild `CopyToOutputDirectory` (why `SeedData/*.json` reaches `bin/`): https://learn.microsoft.com/visualstudio/msbuild/common-msbuild-project-items
- [ ] Repository pattern (Microsoft eShop guide): https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design

**In depth (optional)**
- [ ] Course: ASP.NET Section 12 lectures 134–137, 139 (lifetimes, scope, best practices) — the Singleton-vs-Scoped question comes back at Sections 12 and 22.
- [ ] Course: ASP.NET Section 19 lectures 257–261 — mocking the repository and unit-testing a controller.
- [ ] Book: Tools Chapter 17 "SOLID principles" + "Design patterns" in full — Repository, Unit of Work, Specification are all named there.
- [ ] Book: Real-World Chapter 08 "Configuring dependency services" — injection mechanisms, when exceptions are thrown, disposal.
- [ ] Book: *Clean Architecture* (Robert C. Martin) — the source of the three-project split.
- [ ] Book: *Dependency Injection Principles, Practices, and Patterns* (Seemann, van Deursen): https://www.manning.com/books/dependency-injection-principles-practices-patterns
- [ ] Docs: Microsoft eBook "Architecting Modern Web Applications with ASP.NET Core" (free): https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/
- [ ] Docs: Ardalis Clean Architecture template — the same layering, maintained: https://github.com/ardalis/CleanArchitecture
- [ ] Docs: DI guidelines (captive dependencies, disposal): https://learn.microsoft.com/dotnet/core/extensions/dependency-injection-guidelines
- [ ] Docs: Martin Fowler, "Inversion of Control Containers and the Dependency Injection pattern": https://martinfowler.com/articles/injection.html
- [ ] Docs: LINQ in C# (full guide): https://learn.microsoft.com/dotnet/csharp/linq/

---

## Section 04, The specification pattern
Lectures 28–41. Uses: `IGenericRepository<T> where T : BaseEntity`, open-generic DI `typeof(IGenericRepository<>)`, `context.Set<T>()`, `FindAsync`, `Attach` + `EntityState.Modified` (Update), `Expression<Func<T, bool>>`, `IQueryable<T>`, `Aggregate` + `Include`, `ISpecification<T, TResult>` projection with `Select`/`Cast<TResult>`, VS Code debugger.

**Tools and Skills for .NET 10**
- [ ] Chapter 04, Debugging and Memory Troubleshooting
- [ ] Chapter 07, Observing and Modifying Code Execution Dynamically
  - "Working with expression trees" — `Expression<Func<T,bool>>` is the whole pattern

- [ ] Re-read (already done): C# Chapter 06 "Making types safely reusable with generics", Chapter 11 "Using LINQ with EF Core" (IQueryable, deferred execution).

**Docs**
- [ ] Specification pattern explained: https://deviq.com/design-patterns/specification-pattern
- [ ] Ardalis.Specification — the library version of what the course hand-writes: https://specification.ardalis.com/
- [ ] Expression trees (`Expression<Func<T,bool>>`): https://learn.microsoft.com/dotnet/csharp/advanced-topics/expression-trees/
- [ ] Generic constraints (`where T : BaseEntity`): https://learn.microsoft.com/dotnet/csharp/programming-guide/generics/constraints-on-type-parameters
- [ ] Open generics in DI (`typeof(IGenericRepository<>)`): https://learn.microsoft.com/dotnet/core/extensions/dependency-injection
- [ ] EF Core querying — `IQueryable`, client vs server evaluation: https://learn.microsoft.com/ef/core/querying/
- [ ] EF Core change tracking — `Attach`, `EntityState`, why `Update` works on a detached entity: https://learn.microsoft.com/ef/core/change-tracking/explicit-tracking
- [ ] Debug C# in VS Code: https://code.visualstudio.com/docs/csharp/debugging

**In depth (optional)**
- [ ] Course: ASP.NET Section 18 lecture 225 "How EF Query Works" — what the `IQueryable` becomes.
- [ ] Book: Apps and Services Chapter 08 "Controlling the tracking of entities" — tracking vs `AsNoTracking`, identity resolution.
- [ ] Book: C# Chapter 04 "Debugging during development" — breakpoints, watch, call stack; then Tools Chapter 04 "Understanding stack and heap memory".
- [ ] Docs: EF Core "How queries work" (compilation, caching, evaluation): https://learn.microsoft.com/ef/core/querying/how-query-works
- [ ] Docs: EF Core client vs server evaluation — what cannot go inside `Criteria`: https://learn.microsoft.com/ef/core/querying/client-eval
- [ ] Docs: Generics in C# (full): https://learn.microsoft.com/dotnet/csharp/fundamentals/types/generics
- [ ] Docs: Evans & Fowler, "Specifications" (the original paper): https://www.martinfowler.com/apsupp/spec.pdf

---

## Section 05, Sorting, Filtering, Searching & Pagination
Lectures 42–49. Uses: `ProductSpecParams : PagingParams` (properties with backing fields, `MaxPageSize`), `[FromQuery]`, `string.Split(',')` + `SelectMany`, `ToLower().Contains()`, `Skip`/`Take`, `CountAsync`, `Pagination<T>` returned from a generic `CreatePagedResult<T>` on `BaseApiController`.

Nothing new.
- [ ] Re-read: C# Chapter 05 (properties), Chapter 08 (working with text), Chapter 11 ("Sorting and more"); ASP.NET Section 07 (`[FromQuery]` binding, lecture 78 collection binding).

**Docs**
- [ ] EF Core pagination (`Skip`/`Take`, offset vs keyset): https://learn.microsoft.com/ef/core/querying/pagination
- [ ] EF Core collations and case sensitivity (`ToLower().Contains()` vs the database collation): https://learn.microsoft.com/ef/core/miscellaneous/collations-and-case-sensitivity

**In depth (optional)**
- [ ] Book: Real-World Chapter 10 "Filtering, sorting, and paging" — the API-design side.
- [ ] Docs: EF Core efficient querying (`Select` projections, `AsNoTracking`, N+1): https://learn.microsoft.com/ef/core/performance/efficient-querying
- [ ] Docs: Npgsql EF Core provider — `ILike` and Postgres text search, the team's replacement for `Contains`: https://www.npgsql.org/efcore/
- [ ] Docs: Npgsql full-text search: https://www.npgsql.org/efcore/mapping/full-text-search.html

---

## Section 06, Error handling on the API
Lectures 50–55. Uses: `ExceptionMiddleware(IHostEnvironment, RequestDelegate)` + `InvokeAsync(HttpContext)`, `app.UseMiddleware<>()`, `env.IsDevelopment()`, `HttpStatusCode`, `Response.WriteAsync`, `JsonSerializer` camelCase, `[ApiController]` auto-400 `ProblemDetails`, `ModelState`/`ValidationProblem()`, `[Required]`/`[Range]` on DTOs, `app.UseCors(...)`.

**Real-World Web Development Using .NET**
- [ ] Chapter 08, Configuring and Containerizing ASP.NET Core Projects
  - "Configuring the HTTP pipeline" (middleware order)
- [ ] Chapter 10, Building Clients for Web Services
  - "Relaxing the same-origin security policy using CORS"

**ASP.NET Core**
- [ ] Section 04, Middleware [MVC and Web API]
- [ ] Section 13, Environments [MVC and Web API]
- [ ] Section 22, Error Handling [MVC and Web API]
- [ ] Section 28, Angular and CORS [Web API]
  - lectures 380–383 (CORS); the Angular lectures are covered better by the Angular course

**Docs**
- [ ] Write custom middleware: https://learn.microsoft.com/aspnet/core/fundamentals/middleware/write
- [ ] Handle errors in Web APIs — `ProblemDetails`, automatic 400, `ValidationProblem()`: https://learn.microsoft.com/aspnet/core/web-api/handle-errors
- [ ] CORS: https://learn.microsoft.com/aspnet/core/security/cors
- [ ] Environments (`IsDevelopment`): https://learn.microsoft.com/aspnet/core/fundamentals/environments

**In depth (optional)**
- [ ] Course: ASP.NET Section 04 lectures 34–35 (middleware order, `UseWhen`) — the order in `Program.cs` is a classic defense question.
- [ ] Course: ASP.NET Section 22 lecture 312 `UseExceptionHandler` + Section 21 lecture 297 exception filters — the two built-in alternatives to the hand-written middleware.
- [ ] Course: ASP.NET Section 07 lectures 72–74 (custom validation attributes, `IValidatableObject`).
- [ ] Book: Real-World Chapter 09 "Specifying problem details".
- [ ] Docs: `IExceptionHandler` (built-in since .NET 8): https://learn.microsoft.com/aspnet/core/fundamentals/error-handling
- [ ] Docs: Problem Details for HTTP APIs, RFC 9457: https://www.rfc-editor.org/rfc/rfc9457
- [ ] Docs: CORS from the browser's side (preflight, credentials): https://developer.mozilla.org/docs/Web/HTTP/Guides/CORS
- [ ] Docs: Middleware overview + built-in order table: https://learn.microsoft.com/aspnet/core/fundamentals/middleware/

---

## Section 07, Angular Setup
Lectures 56–62. Uses: `ng new` (SCSS styles), project files, `tsconfig`, `angular.json`, HTTPS dev cert (mkcert, `ssl` options in `angular.json`), Angular Material + Tailwind install, `tailwind.css` with `@import "tailwindcss"`, `@apply`, `@layer`, `styles.scss` with Sass `@use`/`@include`, VS Code extensions, `package.json` + npm, ES modules (`import`/`export`).

**JS**
- [x] Section 01, Welcome
- [x] Section 02, JavaScript Fundamentals – Part 1
- [x] Section 03, JavaScript Fundamentals – Part 2
- [x] Section 04
- [x] Section 07, JavaScript in the Browser DOM and Events
- [x] Section 08, How JavaScript Works Behind the Scenes
- [ ] Section 17, Modern JavaScript Development Modules, Tooling, and Functional
  - Section 17: ES modules, npm, bundling — every Angular file is a module

**TS**
- [ ] Section 01, Getting Started
- [ ] Section 03, The TypeScript Compiler (and its Configuration)

**CSS**
- [ ] Section 03, How CSS Works: A Look Behind the Scenes
  - cascade/specificity — needed to override Material with Tailwind
- [ ] Section 04, Introduction to Sass and NPM
  - lectures 23–25 (what Sass is, variables/nesting, mixins) — every component style is `.scss`, and `styles.scss` uses Material's Sass mixins

**Tailwind**
- [ ] Section 01, Introduction
- [ ] Section 02, Tailwind Fundamentals - Part 1
- [ ] Section 03, Tailwind Fundamentals - Part 2
  - lecture 24 "Config & Customization" is v3 (`tailwind.config.js`); the project is v4 — see Docs

**Angular**
- [ ] Section 01, Getting Started

**Docs**
- [ ] `angular.json` workspace config: https://angular.dev/reference/configs/workspace-config
- [ ] mkcert — local HTTPS certs: https://github.com/FiloSottile/mkcert
- [ ] Angular Material — getting started: https://material.angular.dev/guide/getting-started
- [ ] Tailwind CSS with Angular: https://tailwindcss.com/docs/installation/framework-guides/angular
- [ ] Tailwind directives — `@import "tailwindcss"`, `@apply`, `@layer`, `@theme`: https://tailwindcss.com/docs/functions-and-directives
- [ ] Sass `@use` (how `styles.scss` loads `@angular/material`): https://sass-lang.com/documentation/at-rules/use/
- [ ] Angular component styles (`styleUrl`, scoping): https://angular.dev/guide/components/styling
- [ ] tsconfig reference (`strict`, `target`, `lib`): https://www.typescriptlang.org/tsconfig/

**In depth (optional)**
- [ ] Course: Angular Section 45 lectures 735–742 (`ng new`, config files, CLI commands, `angular.json`, schematics, `ng add`).
- [ ] Course: TS Section 14 lectures 187–191 (ES modules in TS, import/export forms, `import type`).
- [ ] Course: Tailwind Section 04 lecture 27 "Directives & Functions" (`@apply`, `@layer`) — v3 recording, same directives.
- [ ] Course: CSS Section 03 in full (value processing, inheritance, `rem` workflow, BEM).
- [ ] Docs: Sass guide: https://sass-lang.com/guide/
- [ ] Docs: MDN "Cascade, specificity, and inheritance": https://developer.mozilla.org/docs/Learn_web_development/Core/Styling_basics/Handling_conflicts
- [ ] Docs: Tailwind v4 announcement — what changed from v3: https://tailwindcss.com/blog/tailwindcss-v4
- [ ] Docs: Angular CLI reference: https://angular.dev/tools/cli
- [ ] Docs: npm docs (`package.json`, `package-lock.json`, semver ranges): https://docs.npmjs.com/

---

## Section 08, Angular Basics
Lectures 63–73. Uses: standalone components (`imports: [...]` in `@Component`), decorators (`@Component`, `@Injectable`), `inject()`, `ngOnInit`, `HttpClient.get<T>()` + `subscribe`, observables intro, TS type aliases/interfaces (`Product`), generic `Pagination<T>`, `environment.ts`, `provideHttpClient`, zoneless change detection (`provideZoneChangeDetection` → `provideZonelessChangeDetection`), classes, arrow functions / callbacks (`subscribe({ next: ... })`), optional chaining `?.`, destructuring.

**JS**
- [x] Section 09, Data Structures, Modern Operators and Strings
- [x] Section 10, A Closer Look at Functions
- [ ] Section 14, OOP With JavaScript
  - Section 10: arrow functions, closures, `this` — why callbacks in components use arrows
  - Section 14: classes/prototypes — TS classes + Angular decorators sit on top of this

**TS**
- [ ] Section 02, TypeScript Basics & Basic Types
- [ ] Section 05, Next-generation JavaScript & TypeScript
- [ ] Section 06, Classes & Interfaces
- [ ] Section 08, Generic Types
- [ ] Section 11, ECMAScript Decorators
  - lectures 134–136 only — what a decorator is; `@Component`/`@Injectable`/`@Input` are decorators

**Angular**
- [ ] Section 02, Angular Essentials - Components, Templates, Services & More
- [ ] Section 05, Debugging Angular Apps
- [ ] Section 06, Components & Templates - Deep Dive
  - lectures 123–125 (`ngOnInit`, lifecycle interfaces) now; the rest at Section 09
- [ ] Section 10, Making Sense of Change Detection - Deep Dive
- [ ] Section 11, Working with RxJS (Observables) - Deep Dive
- [ ] Section 12, Sending HTTP Requests & Handling Responses

**Docs**
- [ ] DI + `inject()`: https://angular.dev/guide/di
- [ ] HttpClient: https://angular.dev/guide/http
- [ ] Lifecycle hooks (`ngOnInit`, `ngOnDestroy`): https://angular.dev/guide/components/lifecycle
- [ ] Standalone components — `imports` array, importing NgModules like `FormsModule`: https://angular.dev/guide/components#using-components
- [ ] Zoneless change detection: https://angular.dev/guide/zoneless
- [ ] RxJS overview: https://rxjs.dev/guide/overview
- [ ] Build environments (`environment.ts`): https://angular.dev/tools/cli/environments

**In depth (optional)**
- [ ] Course: Angular Section 03 lectures 66–67 (what an `NgModule` is, standalone vs modules) — `MatTableModule`, `FormsModule` are NgModules you import into standalone components.
- [ ] Docs: NgModules overview (read once, to recognise them in third-party code): https://angular.dev/guide/ngmodules/overview
- [ ] Course: Angular Section 39, Standalone Components — the older bonus that explains why standalone replaced modules.
- [ ] Course: Angular Section 09 lectures 182–185 (multiple injectors, element injector) — what `inject()` actually resolves against.
- [ ] Course: Angular Section 11 lecture 216 (an observable from scratch) — `subscribe` stops being magic.
- [ ] Course: TS Section 12, Experimental Decorators — the flavour Angular compiled against for years.
- [ ] Course: JS Section 08 lectures 100–102 (`this`, regular vs arrow functions) — re-watch after Section 14.
- [ ] Docs: TypeScript Handbook (full): https://www.typescriptlang.org/docs/handbook/intro.html
- [ ] Docs: TS decorators reference: https://www.typescriptlang.org/docs/handbook/decorators.html
- [ ] Docs: Angular injection context (where `inject()` is allowed): https://angular.dev/guide/di/dependency-injection-context
- [ ] Docs: Learn RxJS (operator-by-operator with examples): https://www.learnrxjs.io/
- [ ] Book: *Effective TypeScript* (Dan Vanderkam): https://effectivetypescript.com/
- [ ] Book: *Eloquent JavaScript* (free): https://eloquentjavascript.net/
- [ ] Book: *You Don't Know JS Yet* (free): https://github.com/getify/You-Dont-Know-JS

---

## Section 09, Building the User Interface for the shop
Lectures 74–86. Uses: `@Injectable({providedIn:'root'})`, `HttpParams`, `input()`/`@Input`, `@for`/`@if`, `CurrencyPipe`, `MatDialog` open/`afterClosed`, `MAT_DIALOG_DATA` + `MatDialogRef` (DI tokens), `MatSelectionList`, `MatPaginator` + `PageEvent`, `MatCard`/`MatButton`/`MatIcon`/`MatFormField`/`MatInput`/`MatDivider`, Material Icons font, `ShopParams` class, `FormsModule` `[(ngModel)]` + `#searchForm="ngForm"` + `(ngSubmit)` for search, `$event.stopPropagation()`, attribute interpolation `src="{{...}}"`, flex/grid layout with Tailwind, array methods (`join`, `map`, `filter`, `find`), DOM events in templates.

**JS**
- [x] Section 11, Working With Arrays
- [ ] Section 13, Advanced DOM and Events
  - Section 13: event propagation/delegation lectures (202–204) — what `(click)`/`(keyup.enter)` bind to, why `stopPropagation()` on the card button

**CSS**
- [ ] Section 07, Trillo Project — Master Flexbox!
- [ ] Section 08, A Quick Introduction to CSS Grid Layouts

**Tailwind**
- [ ] Section 05, Tailwind CSS Mini-Projects

**Angular**
- [ ] Section 06, Components & Templates - Deep Dive
  - the rest (lectures 96–122, 126–149)
- [ ] Section 08, Transforming Values with Pipes - Deep Dive
- [ ] Section 09, Understanding Services & Dependency Injection - Deep Dive
  - lectures 188–190 (custom DI tokens) — `MAT_DIALOG_DATA` is one
- [ ] Section 13, Handling User Input & Working with Forms (Template-driven & Reactive)
  - template-driven half now (lectures 241–250); reactive half is needed at Section 15

**Docs**
- [ ] Component inputs (`input()`, `input.required`): https://angular.dev/guide/components/inputs
- [ ] Control flow `@for` / `@if`: https://angular.dev/guide/templates/control-flow
- [ ] Event listeners `(click)`, `(keyup.enter)`: https://angular.dev/guide/templates/event-listeners
- [ ] Template reference variables (`#searchForm="ngForm"`): https://angular.dev/guide/templates/variables
- [ ] Template-driven forms (`[(ngModel)]`, `ngSubmit`): https://angular.dev/guide/forms/template-driven-forms
- [ ] `HttpParams`: https://angular.dev/api/common/http/HttpParams
- [ ] Material: Dialog: https://material.angular.dev/components/dialog/overview
- [ ] Material: Paginator: https://material.angular.dev/components/paginator/overview
- [ ] Material: Selection list: https://material.angular.dev/components/list/overview
- [ ] Material: Menu: https://material.angular.dev/components/menu/overview
- [ ] Material: Card: https://material.angular.dev/components/card/overview
- [ ] Material: Button: https://material.angular.dev/components/button/overview
- [ ] Material: Icon: https://material.angular.dev/components/icon/overview
- [ ] Material: Form field + Input: https://material.angular.dev/components/form-field/overview
- [ ] Material: Divider: https://material.angular.dev/components/divider/overview
- [ ] Material Icons (names used in `<mat-icon>`): https://fonts.google.com/icons

**In depth (optional)**
- [ ] Course: Angular Section 06 lectures 103, 107–118 (content projection, host elements, view encapsulation) — how `mat-card` and `mat-form-field` are built.
- [ ] Course: Angular Section 08 lectures 172–174 (how pipes execute, pure vs impure).
- [ ] Course: Angular Section 04, Angular Essentials - Time To Practice — one full small app before this section's 13 lectures.
- [ ] Course: CSS Section 06 lectures 55–57 + Tailwind Section 03 lecture 18 — breakpoints and mobile-first; the shop grid is `grid-cols-5` with no breakpoints, which the defense will notice.
- [ ] Course: JS Section 11 lectures 169–175 (`some`/`every`, `flat`, sorting, non-destructive methods).
- [ ] Docs: MDN Flexbox: https://developer.mozilla.org/docs/Learn_web_development/Core/CSS_layout/Flexbox
- [ ] Docs: CSS-Tricks — a complete guide to Flexbox: https://css-tricks.com/snippets/css/a-guide-to-flexbox/
- [ ] Docs: CSS-Tricks — a complete guide to CSS Grid: https://css-tricks.com/snippets/css/complete-guide-grid/
- [ ] Docs: Angular pipes guide (built-in list, `currency` options): https://angular.dev/guide/templates/pipes
- [ ] Docs: Angular CDK (the layer under Material — overlay, portal, table): https://material.angular.dev/cdk/categories

---

## Section 10, Angular Routing
Lectures 87–92. Uses: `provideRouter(routes)`, `<router-outlet>`, `routerLink`/`routerLinkActive` (+ `routerLinkActiveOptions {exact: true}`), `ActivatedRoute.snapshot.paramMap.get('id')`, `+id` string→number, `**` wildcard + `redirectTo`.

**Angular**
- [ ] Section 14, Routing & Building Multi-page Single Page Applications

**Docs**
- [ ] Routing overview: https://angular.dev/guide/routing
- [ ] Define routes (`routerLink`, params): https://angular.dev/guide/routing/define-routes
- [ ] Read route state (params, query params, snapshot vs observable): https://angular.dev/guide/routing/read-route-state
- [ ] `ActivatedRoute`: https://angular.dev/api/router/ActivatedRoute
- [ ] Unary plus (`+id`): https://developer.mozilla.org/docs/Web/JavaScript/Reference/Operators/Unary_plus

**In depth (optional)**
- [ ] Course: Angular Section 14 lectures 274, 276 (route params via inputs / observables), 277–280 (nested routes), 291–295 (resolvers, titles), 298–299 (`CanDeactivate`).
- [ ] Course: JS Section 12 lecture 181 "Converting and Checking Numbers" — the coercion behind `+id`.
- [ ] Docs: Router reference (navigation lifecycle, events): https://angular.dev/guide/routing/router-reference
- [ ] Docs: `Router` API: https://angular.dev/api/router/Router
- [ ] Docs: MDN History API — what the router does to the address bar: https://developer.mozilla.org/docs/Web/API/History_API

---

## Section 11, Client side error handling and loading
Lectures 93–104. Uses: `HttpInterceptorFn`, `withInterceptors([...])`, `HttpErrorResponse`, `catchError`/`throwError`, `for...in` over `err.error.errors` + `Array.flat()`, `router.navigateByUrl` with `NavigationExtras` state, `Router.getCurrentNavigation()?.extras.state`, `MatSnackBar` with `panelClass`, `BusyService`, `finalize`/`delay`/`identity`, `MatProgressBar`, fixed header, `not-found` route.

Nothing new.
- [ ] Re-read: Angular Section 12 (interceptors + error handling lectures), Section 11 (RxJS operators `pipe`, `catchError`, `finalize`); JS Section 09 lecture 120 (`for...in` / `Object.keys`), Section 11 lecture 170 (`flat`).

**Docs**
- [ ] Functional HTTP interceptors: https://angular.dev/guide/http/interceptors
- [ ] `NavigationExtras.state` (passing the error to `/server-error`): https://angular.dev/api/router/NavigationExtras
- [ ] `Router.getCurrentNavigation()` (reading that state in the component): https://angular.dev/api/router/Router
- [ ] RxJS `catchError`: https://rxjs.dev/api/operators/catchError
- [ ] RxJS `finalize`: https://rxjs.dev/api/operators/finalize
- [ ] RxJS `delay` / `identity` (the dev-only delay in the loading interceptor): https://rxjs.dev/api/operators/delay
- [ ] `for...in`: https://developer.mozilla.org/docs/Web/JavaScript/Reference/Statements/for...in
- [ ] `Array.prototype.flat()`: https://developer.mozilla.org/docs/Web/JavaScript/Reference/Global_Objects/Array/flat
- [ ] Material: Snack bar: https://material.angular.dev/components/snack-bar/overview
- [ ] Material: Progress bar: https://material.angular.dev/components/progress-bar/overview

**In depth (optional)**
- [ ] Course: Angular Section 12 lectures 233–236 (optimistic updating, app-wide error management) — the pattern the interceptor generalises.
- [ ] Course: Angular Section 06 lectures 111–112 (view encapsulation) — why `.snack-error` has to live in the global `styles.scss`, not a component file.
- [ ] Docs: Angular `ErrorHandler` (global handler for non-HTTP errors): https://angular.dev/api/core/ErrorHandler
- [ ] Docs: RxJS error handling operators (`retry`, `catchError` patterns): https://www.learnrxjs.io/learn-rxjs/operators/error_handling
- [ ] Docs: MDN HTTP status codes (what 400/401/403/404/500 actually mean): https://developer.mozilla.org/docs/Web/HTTP/Reference/Status

---

## Section 12, API - Shopping Cart
Lectures 105–112. Uses: Redis service added to `docker-compose.yml`, `StackExchange.Redis` `IConnectionMultiplexer` as **Singleton**, `ConfigurationOptions.Parse`, `IDatabase.StringGetAsync/StringSetAsync` with `TimeSpan` TTL, `KeyDeleteAsync`, `JsonSerializer` round-trip, `ShoppingCart`/`CartItem`, `CartController` with `[FromQuery] id`.

**Real-World Web Development Using .NET**
- [ ] Chapter 06, Performance and Scalability Optimization Using Caching
  - what Redis / a distributed cache is; the actual response caching comes back at Section 22

- [ ] Re-read: Tools Chapter 10 (Singleton vs Scoped — why the multiplexer is Singleton), Chapter 15 (Docker — a second service + volume in Compose), C# Chapter 09 (serialization).

**Docs**
- [ ] Redis docs: https://redis.io/docs/latest/develop/
- [ ] Redis strings + TTL (`SET`, `GET`, `EXPIRE`): https://redis.io/docs/latest/develop/data-types/strings/
- [ ] redis-cli (look at what the API wrote): https://redis.io/docs/latest/develop/tools/cli/
- [ ] StackExchange.Redis basics (`ConnectionMultiplexer`, `IDatabase`): https://stackexchange.github.io/StackExchange.Redis/Basics
- [ ] StackExchange.Redis configuration string: https://stackexchange.github.io/StackExchange.Redis/Configuration
- [ ] Docker Compose: https://docs.docker.com/compose/
- [ ] Docker volumes (why the cart survives `docker compose down`): https://docs.docker.com/engine/storage/volumes/
- [ ] ASP.NET Core distributed caching with Redis (the built-in alternative): https://learn.microsoft.com/aspnet/core/performance/caching/distributed

**In depth (optional)**
- [ ] Book: Apps and Services Chapter 11 "Caching with ASP.NET Core" — in-memory, distributed and hybrid caching side by side.
- [ ] Book: Tools Chapter 15 "Working with Testcontainers" — spin Redis up inside a test.
- [ ] Course: Redis University (free): https://university.redis.io/
- [ ] Docs: StackExchange.Redis — pipelining and multiplexing (why one connection is enough): https://stackexchange.github.io/StackExchange.Redis/PipelinesMultiplexers
- [ ] Docs: Redis persistence (RDB/AOF — what a cart in Redis survives): https://redis.io/docs/latest/operate/oss_and_stack/management/persistence/
- [ ] Docs: System.Text.Json how-to (options, naming policy, ignore nulls): https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/how-to

---

## Section 13, Client - Shopping Cart
Lectures 113–129. Uses: `signal()`, `computed()`, `signal.set/update`, `async`/`await` + `firstValueFrom` (Observable → Promise), `tap`/`map`, type guard `item is Product`, union `CartItem | Product`, `type` aliases + `class Cart implements CartType`, `localStorage`, `nanoid` (a JS package with its own types), `MatBadge`, `input.required<T>()`, `Array.reduce`/`findIndex`/`splice`, order-summary shared component.

**JS**
- [ ] Section 16, Asynchronous JavaScript Promises, Async-Await, and AJAX
  - `addItemToCart`/`removeItemFromCart` are `async` and `await firstValueFrom(...)`; Stripe at Section 16 is all Promises

**TS**
- [ ] Section 07, Advanced Types
  - union types, type guards, `in`/`as` narrowing
- [ ] Section 17, 3rd Party Libraries & TypeScript
  - lectures 215–218 (`@types`, `.d.ts`) — how `nanoid`, `@stripe/stripe-js`, `@microsoft/signalr` get their types

**Angular**
- [ ] Section 40, Angular Signals

**Docs**
- [ ] Signals (`signal`, `computed`, `effect`): https://angular.dev/guide/signals
- [ ] RxJS `firstValueFrom`: https://rxjs.dev/api/index/function/firstValueFrom
- [ ] TS narrowing + type predicates (`item is Product`): https://www.typescriptlang.org/docs/handbook/2/narrowing.html
- [ ] `localStorage`: https://developer.mozilla.org/docs/Web/API/Window/localStorage
- [ ] `Array.prototype.reduce()` (the item count and totals): https://developer.mozilla.org/docs/Web/JavaScript/Reference/Global_Objects/Array/reduce
- [ ] nanoid: https://github.com/ai/nanoid
- [ ] Material: Badge: https://material.angular.dev/components/badge/overview

**In depth (optional)**
- [ ] Course: Angular Section 06 lectures 138–139, 143–149 (effects, signals + inputs, custom two-way binding).
- [ ] Course: Angular Section 11 lectures 212–215 (signals vs observables, `toObservable`, `toSignal`).
- [ ] Course: Angular Section 41, Bonus: Using NgRx For State Management — the "big" alternative to a signal in a service; know why the project does not need it.
- [ ] Course: JS Section 16 lectures 269–270 (the event loop) + 277–278 (`Promise.all`, `allSettled`).
- [ ] Course: TS Section 10 lectures 122–127 (`keyof`, mapped types) — what `Partial<Cart>`-style types are made of.
- [ ] Docs: RxJS interop (`toSignal`/`toObservable`): https://angular.dev/ecosystem/rxjs-interop
- [ ] Docs: NgRx SignalStore — signals-based state, if the cart ever outgrows a service: https://ngrx.io/guide/signals
- [ ] Docs: MDN "Using promises": https://developer.mozilla.org/docs/Web/JavaScript/Guide/Using_promises
- [ ] Docs: Web Storage API (`localStorage` limits, same-origin): https://developer.mozilla.org/docs/Web/API/Web_Storage_API

---

## Section 14, API - Identity
Lectures 130–141. Uses: `AppUser : IdentityUser`, `IdentityDbContext<AppUser>`, `AddIdentityApiEndpoints<AppUser>()`, `MapGroup("api").MapIdentityApi<AppUser>()` (Minimal API route group, cookie auth), `UseAuthentication/UseAuthorization`, `[Authorize]`, `SignInManager`/`UserManager` (`Users` as `IQueryable`), `ClaimsPrincipal` + `ClaimTypes`, `User.Identity?.IsAuthenticated`, static extension methods on `UserManager`/`ClaimsPrincipal`, `AuthenticationException`, `ArgumentNullException.ThrowIfNull`, anonymous types (`new { user.FirstName, ... }`), `ModelState.AddModelError` → `ValidationProblem()`, one-to-one `Address` with `Include(x => x.Address)`.

**Real-World Web Development Using .NET**
- [ ] Chapter 05, Authentication and Authorization
- [ ] Chapter 10, Building Clients for Web Services
  - "Understanding identity services"

**Tools and Skills for .NET 10**
- [ ] Chapter 08, Protecting Data and Apps Using Cryptography
  - "Hashing data" + "Authenticating and authorizing users" — what Identity does with passwords

**ASP.NET Core**
- [ ] Section 25, Identity, Authorization, Security [MVC and Web API]
  - skip the Razor view lectures (334, 338–339, 341, 344–345, 347); the course uses cookie auth, not JWT
- [ ] Section 30, Minimal API [Web API]
  - lectures 403–407 only — `MapGroup("api")` and the Identity endpoints are Minimal API routes, not controllers

- [ ] Re-read: C# Chapter 06 "Inheriting and extending .NET types" (extension methods).

**Docs**
- [ ] Identity API endpoints for SPAs — `AddIdentityApiEndpoints`, `MapIdentityApi`, cookie auth: https://learn.microsoft.com/aspnet/core/security/authentication/identity-api-authorization
- [ ] ASP.NET Core Identity — `UserManager`, `SignInManager`: https://learn.microsoft.com/aspnet/core/security/authentication/identity
- [ ] Cookie authentication (what `useCookies=true` turns on): https://learn.microsoft.com/aspnet/core/security/authentication/cookie
- [ ] Minimal API route groups (`MapGroup`): https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/route-handlers
- [ ] Claims-based authorization: https://learn.microsoft.com/aspnet/core/security/authorization/claims
- [ ] Extension methods: https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/extension-methods
- [ ] Anonymous types: https://learn.microsoft.com/dotnet/csharp/fundamentals/types/anonymous-types
- [ ] EF Core one-to-one (`AppUser` → `Address`): https://learn.microsoft.com/ef/core/modeling/relationships/one-to-one
- [ ] Customize the Identity model (`AppUser : IdentityUser`, table names): https://learn.microsoft.com/aspnet/core/security/authentication/customize-identity-model

**In depth (optional)**
- [ ] Book: Real-World Chapter 05 "Cookie-based authentication", "Password verifier good practices", "Securing APIs with JWT" — cookie vs token, argued.
- [ ] Book: Apps and Services Chapter 10 "Building and Securing Minimal API Web Services" — the Minimal API style in full, plus its "Understanding identity services".
- [ ] Book: Tools Chapter 08 in full — encryption, hashing, signing, random numbers.
- [ ] Course: ASP.NET Section 29, JWT & Web API Authentication — the token flow the project does not use; needed the day a mobile client or a third-party API shows up.
- [ ] Course: ASP.NET Section 25 lectures 350–352 (HTTPS, XSRF) — cookie auth needs an anti-forgery story.
- [ ] Docs: Authorization introduction (authentication vs authorization, schemes): https://learn.microsoft.com/aspnet/core/security/authorization/introduction
- [ ] Docs: External login providers (Google/GitHub) — the OAuth work in TRANSCENDENCE.md has no lecture: https://learn.microsoft.com/aspnet/core/security/authentication/social/
- [ ] Docs: OAuth 2.0: https://oauth.net/2/ and OpenID Connect: https://openid.net/developers/how-connect-works/
- [ ] Docs: Anti-forgery with cookie auth in ASP.NET Core: https://learn.microsoft.com/aspnet/core/security/anti-request-forgery
- [ ] Docs: OWASP Authentication Cheat Sheet: https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html
- [ ] Docs: EF Core relationships (full): https://learn.microsoft.com/ef/core/modeling/relationships

---

## Section 15, Client - Identity
Lectures 142–159. Uses: `ReactiveFormsModule`, `FormBuilder.group`, `Validators` (`required`, `email`), `[disabled]="form.invalid"`, `MatError`, custom `TextInputComponent` implementing `ControlValueAccessor` via `NgControl` + `@Self()`, `CanActivateFn` guards (sync + observable), `returnUrl` query params (`snapshot.queryParams`), `provideAppInitializer` + `lastValueFrom` + `forkJoin`/`of` to restore login and cart (and remove the splash screen), auth interceptor (`withCredentials`) with `.AllowCredentials()` on the API's CORS policy, `MatMenu`, empty-state component.

**Angular**
- [ ] Section 36, Authentication & Route Protection in Angular
  - older API style but the auth-guard / persist-login ideas are the same; optional

- [ ] Finish Angular Section 13 (reactive forms half, lectures 251–265). Guards were in Section 14.

**Docs**
- [ ] Reactive forms: https://angular.dev/guide/forms/reactive-forms
- [ ] Form validation (`Validators`, showing errors): https://angular.dev/guide/forms/form-validation
- [ ] `ControlValueAccessor` (custom `TextInputComponent`): https://angular.dev/api/forms/ControlValueAccessor
- [ ] `NgControl` (what `@Self()` injects): https://angular.dev/api/forms/NgControl
- [ ] DI resolution modifiers (`@Self`, `@Optional`, `@Host`): https://angular.dev/guide/di/hierarchical-dependency-injection
- [ ] Route guards (`CanActivateFn`): https://angular.dev/guide/routing/route-guards
- [ ] `provideAppInitializer` (restore login on startup): https://angular.dev/api/core/provideAppInitializer
- [ ] RxJS `forkJoin` (cart + user in parallel at startup): https://rxjs.dev/api/index/function/forkJoin
- [ ] RxJS `lastValueFrom`: https://rxjs.dev/api/index/function/lastValueFrom
- [ ] Material: Menu: https://material.angular.dev/components/menu/overview

**In depth (optional)**
- [ ] Course: Angular Section 13 lectures 255–256 (custom + async validators), 260–264 (nested groups, form arrays, group validators).
- [ ] Course: Angular Section 14 lectures 286–289 (query params) and 296–299 (guards, `CanDeactivate`).
- [ ] Course: Angular Section 36 in full — token storage, auto-login, auto-logout with timers; compare with the cookie flow here.
- [ ] Docs: MDN cookies — `HttpOnly`, `Secure`, `SameSite`; why the browser sends the auth cookie only with `withCredentials`: https://developer.mozilla.org/docs/Web/HTTP/Guides/Cookies
- [ ] Docs: CORS with credentials (`Access-Control-Allow-Credentials`): https://developer.mozilla.org/docs/Web/HTTP/Guides/CORS
- [ ] Docs: Angular signal forms (v21, experimental — the next forms API): https://angular.dev/essentials/signal-forms

---

## Section 16, API & Client Checkout
Lectures 160–183. Uses backend: `DeliveryMethod` entity + `IEntityTypeConfiguration` (`HasColumnType("decimal(18,2)")`), seed from JSON, Stripe.net (`StripeConfiguration.ApiKey`, `PaymentIntentService` create/update, amounts as `long` cents with `(long)` casts), `IConfiguration["StripeSettings:SecretKey"]` from user secrets, `?? throw`, `int?` + `.HasValue`. Client: `loadStripe` → `Promise<Stripe | null>`, Stripe Elements (address, payment), `element.mount()`/`.on('change')`, `elements.submit()`, `stripe.confirmPayment({ redirect: 'if_required' })`, arrow-function class fields to keep `this`, `MatStepper` + `StepperSelectionEvent`, `MatCheckbox`, `MatRadio`, `MatProgressSpinner`, `output()`, `signal.update`, `ConfirmationToken`, async `ngOnInit`, `ngOnDestroy` cleanup, `try/catch/finally`, `Object.values().every()`, `firstValueFrom`.

**TS**
- [ ] Section 10, Deriving Types From Types
  - indexed access types — `StripeAddressElementOptions['defaultValues']`, `ConfirmationToken['shipping']`

- [ ] Re-read: JS Section 16 (Promises, `async`/`await`, `try/catch` around `await`), JS Section 13 (`element.mount('#address-element')`, `.on('change')`), JS Section 09 lecture 120 + Section 11 lecture 169 (`Object.values`, `every`), Angular Section 06 lecture 126 (`ngOnDestroy`).

**Docs**
- [ ] Stripe Payment Intents: https://docs.stripe.com/payments/payment-intents
- [ ] Stripe Payment Element: https://docs.stripe.com/payments/payment-element
- [ ] Stripe Address Element: https://docs.stripe.com/elements/address-element
- [ ] Stripe Confirmation Tokens (finalize on the server): https://docs.stripe.com/payments/finalize-payments-on-the-server
- [ ] Stripe.js reference: https://docs.stripe.com/js
- [ ] Stripe Elements Appearance API (`appearance: { labels: 'floating' }`): https://docs.stripe.com/elements/appearance-api
- [ ] Stripe API keys (publishable vs secret, test vs live): https://docs.stripe.com/keys
- [ ] Stripe.net (server SDK): https://github.com/stripe/stripe-dotnet
- [ ] Stripe test cards: https://docs.stripe.com/testing
- [ ] User secrets (Stripe keys): https://learn.microsoft.com/aspnet/core/security/app-secrets
- [ ] EF Core model configuration (`IEntityTypeConfiguration`): https://learn.microsoft.com/ef/core/modeling/
- [ ] TS indexed access types (`StripeAddressElementOptions['defaultValues']`): https://www.typescriptlang.org/docs/handbook/2/indexed-access-types.html
- [ ] `Object.values()`: https://developer.mozilla.org/docs/Web/JavaScript/Reference/Global_Objects/Object/values
- [ ] Material: Stepper: https://material.angular.dev/components/stepper/overview
- [ ] Material: Checkbox: https://material.angular.dev/components/checkbox/overview
- [ ] Material: Radio: https://material.angular.dev/components/radio/overview
- [ ] Material: Progress spinner: https://material.angular.dev/components/progress-spinner/overview

**In depth (optional)**
- [ ] Book: Real-World Chapter 08 "Configuring options" + ASP.NET Section 14 lecture 153 "Options Pattern" — `StripeSettings` as a typed options class instead of `config["StripeSettings:SecretKey"]`.
- [ ] Course: Angular Section 06 lectures 125–127 (lifecycle deep dive, `DestroyRef`) — `disposeElements()` is cleanup you have to reason about.
- [ ] Course: TS Section 10 in full (`typeof`, `keyof`, mapped/conditional types, utility types).
- [ ] Docs: PaymentIntent lifecycle (statuses, when `succeeded` happens): https://docs.stripe.com/payments/paymentintents/lifecycle
- [ ] Docs: Strong Customer Authentication / 3D Secure — why `redirect: 'if_required'` exists: https://docs.stripe.com/strong-customer-authentication
- [ ] Docs: Stripe currencies and zero-decimal amounts — why the API sends `long` cents: https://docs.stripe.com/currencies
- [ ] Docs: `decimal` vs `double` for money: https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types
- [ ] Docs: Martin Fowler, Money pattern: https://martinfowler.com/eaaCatalog/money.html
- [ ] Docs: Stripe "Accept a payment" (custom flow, full walkthrough): https://docs.stripe.com/payments/accept-a-payment

---

## Section 17, API - Orders
Lectures 184–197. Uses: order aggregate (`Order`, `OrderItem`, owned `ShippingAddress`/`PaymentSummary`/`ProductItemOrdered`, `enum OrderStatus`, `Enum.TryParse`), `DateTime.UtcNow` + `DateTimeKind`, `null!` (null-forgiving), marker interface `IDtoConvertible`, Fluent API `OwnsOne`, `HasConversion` (enum↔string, UTC dates), `HasMany().WithOne().OnDelete(Cascade)`, `ApplyConfigurationsFromAssembly`, Unit of Work with `ConcurrentDictionary` + reflection (`typeof(GenericRepository<>).MakeGenericType`, `Activator.CreateInstance`), `IDisposable`, spec `AddInclude` eager loading (lambda + string form), DTOs + `ToDto()` mapping extension methods, `Func<T, TDto>` in `CreatePagedResult<T, TDto>`.

**Apps and Services with .NET 10**
- [ ] Chapter 08, Building Entity Models Using EF Core
  - tracking, owned/complex types, mapping hierarchies

**Tools and Skills for .NET 10**
- [ ] Chapter 07, Observing and Modifying Code Execution Dynamically
  - now the "Working with reflection and attributes" part

- [ ] Re-read: Tools Chapter 17 (Unit of Work), C# Chapter 06 "Working with null values" (`null!`), Chapter 08 (collections — `ConcurrentDictionary`), Chapter 11 (`Sum`, `Select`).

**Docs**
- [ ] EF Core owned entity types (`OwnsOne`): https://learn.microsoft.com/ef/core/modeling/owned-entities
- [ ] EF Core value conversions (`HasConversion`): https://learn.microsoft.com/ef/core/modeling/value-conversions
- [ ] EF Core cascade delete: https://learn.microsoft.com/ef/core/saving/cascade-delete
- [ ] EF Core eager loading (`Include` / `ThenInclude`): https://learn.microsoft.com/ef/core/querying/related-data/eager
- [ ] Unit of Work (same eShop page as Repository): https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design
- [ ] Aggregates and the domain model (eShop guide — why `OrderItem` snapshots the product): https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/net-core-microservice-domain-model
- [ ] Reflection with generics (`MakeGenericType`, `Activator.CreateInstance`): https://learn.microsoft.com/dotnet/framework/reflection-and-codedom/how-to-examine-and-instantiate-generic-types-with-reflection
- [ ] `ConcurrentDictionary<TKey,TValue>`: https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentdictionary-2
- [ ] `DateTime` vs `DateTimeOffset`, UTC in the database: https://learn.microsoft.com/dotnet/standard/datetime/choosing-between-datetime
- [ ] Null-forgiving operator `!`: https://learn.microsoft.com/dotnet/csharp/language-reference/operators/null-forgiving
- [ ] `Enum.TryParse`: https://learn.microsoft.com/dotnet/api/system.enum.tryparse

**In depth (optional)**
- [ ] Book: Apps and Services Chapter 06, Handling Dates, Times, and Internationalization — the `OrderDate` UTC conversion, properly.
- [ ] Book: Apps and Services Chapter 05 "Mapping between objects" — AutoMapper/Mapster vs the hand-written `ToDto()`.
- [ ] Book: Tools Chapter 09 "Synchronizing access to shared resources" — why `ConcurrentDictionary` and not `Dictionary`.
- [ ] Book: *Domain-Driven Design* (Eric Evans) — aggregates, entities, value objects; reference page: https://www.domainlanguage.com/ddd/
- [ ] Docs: EF Core transactions — the `SaveChangesAsync` in `Complete()` is one transaction: https://learn.microsoft.com/ef/core/saving/transactions
- [ ] Docs: EF Core concurrency tokens — the "no race conditions" requirement in COURSE.md lives here: https://learn.microsoft.com/ef/core/saving/concurrency
- [ ] Docs: Martin Fowler, Unit of Work: https://martinfowler.com/eaaCatalog/unitOfWork.html and Repository: https://martinfowler.com/eaaCatalog/repository.html
- [ ] Docs: Reflection in .NET (full): https://learn.microsoft.com/dotnet/fundamentals/reflection/reflection
- [ ] Docs: Thread-safe collections: https://learn.microsoft.com/dotnet/standard/collections/thread-safe/

---

## Section 18, Orders & Payments
Lectures 198–211. Uses: orders list/detail components, `DatePipe` formats, custom `@Pipe` with TS type guards (`'address' in value`) + object destructuring, `@if (x(); as order)`, `new StreamReader(Request.Body).ReadToEndAsync()`, Stripe webhook `EventUtility.ConstructEvent` + `Stripe-Signature` header, Stripe CLI, `ILogger<T>` + `LogError(ex, ...)`, `Math.Round(..., MidpointRounding.AwayFromZero)`, SignalR `Hub` with `[Authorize]` (`OnConnectedAsync`/`OnDisconnectedAsync`, `Context.User`, static `ConcurrentDictionary` of connections), `IHubContext<NotificationHub>`, `app.MapHub`, `@microsoft/signalr` `HubConnectionBuilder` with `withCredentials`, `withAutomaticReconnect`, `HubConnectionState`, order-complete guard, `ngOnDestroy` resetting state.

**Apps and Services with .NET 10**
- [ ] Chapter 12, Broadcasting Real-Time Communication Using SignalR

**Tools and Skills for .NET 10**
- [ ] Chapter 05, Logging, Tracing, and Metrics for Observability

**ASP.NET Core**
- [ ] Section 20, Logging and Serilog [MVC and Web API]

- [ ] Re-read: Angular Section 08 (custom pipes), TS Section 07 (type guards), JS Section 09 lecture 110 (object destructuring), C# Chapter 09 "Reading and writing with streams" (`StreamReader`).

**Docs**
- [ ] Stripe webhooks: https://docs.stripe.com/webhooks
- [ ] Stripe webhook signature verification: https://docs.stripe.com/webhooks#verify-official-libraries
- [ ] Stripe event types (`payment_intent.succeeded`): https://docs.stripe.com/api/events/types
- [ ] Stripe CLI (forward webhooks to localhost): https://docs.stripe.com/stripe-cli
- [ ] SignalR intro: https://learn.microsoft.com/aspnet/core/signalr/introduction
- [ ] SignalR hubs: https://learn.microsoft.com/aspnet/core/signalr/hubs
- [ ] SignalR authentication (`[Authorize]` on a hub, cookies on the WebSocket): https://learn.microsoft.com/aspnet/core/signalr/authn-and-authz
- [ ] `IHubContext` (send from a controller): https://learn.microsoft.com/aspnet/core/signalr/hubcontext
- [ ] SignalR JavaScript client (`@microsoft/signalr`): https://learn.microsoft.com/aspnet/core/signalr/javascript-client
- [ ] Custom pipes: https://angular.dev/guide/templates/pipes
- [ ] `DatePipe` formats (`'short'`, `'medium'`): https://angular.dev/api/common/DatePipe
- [ ] Logging (`ILogger<T>`): https://learn.microsoft.com/aspnet/core/fundamentals/logging/
- [ ] `StreamReader`: https://learn.microsoft.com/dotnet/api/system.io.streamreader
- [ ] `MidpointRounding`: https://learn.microsoft.com/dotnet/api/system.midpointrounding

**In depth (optional)**
- [ ] Book: Apps and Services Chapter 12 "Streaming data using SignalR" + the .NET console client — the hub from both sides.
- [ ] Book: Tools Chapter 05 "Introducing OpenTelemetry" — logging is the first third of observability.
- [ ] Book: Real-World Chapter 09 "Caching responses and logging" — HTTP logging and what not to log (webhook bodies).
- [ ] Course: ASP.NET Section 20 lectures 273–280 (Serilog sinks, enrichers, request IDs).
- [ ] Docs: SignalR groups and users — the built-in replacement for the static `ConcurrentDictionary`: https://learn.microsoft.com/aspnet/core/signalr/groups
- [ ] Docs: SignalR Redis backplane — needed the moment the API runs as more than one container: https://learn.microsoft.com/aspnet/core/signalr/redis-backplane
- [ ] Docs: Stripe webhook best practices (idempotency, retries, ordering): https://docs.stripe.com/webhooks#best-practices
- [ ] Docs: .NET logging (categories, levels, structured messages): https://learn.microsoft.com/dotnet/core/extensions/logging
- [ ] Docs: Serilog: https://serilog.net/
- [ ] Docs: MDN WebSockets API — what SignalR negotiates down from: https://developer.mozilla.org/docs/Web/API/WebSockets_API

---

## Section 19, Publishing to Azure
Lectures 212–224. Uses: `ng build` into `API/wwwroot` (`outputPath` + production budgets in `angular.json`), `UseDefaultFiles`/`UseStaticFiles`, `FallbackController : Controller` returning `PhysicalFile(...)` + `MapFallbackToController`, `environment.production` via `fileReplacements`, `dotnet publish`, Azure App Service / Azure SQL / cloud Redis, GitHub Actions workflow in `.github/workflows`.

Team deploys with Docker, not Azure (see `/video/E-commerce_Angular_.Net/COURSE.md` — only E watches 213, 214, 220, 223).

**C# 14 and .NET 10**
- [ ] Chapter 07, Packaging and Distributing .NET Types
  - "Publishing your code for deployment"

**Real-World Web Development Using .NET**
- [ ] Chapter 08, Configuring and Containerizing ASP.NET Core Projects
  - now the "Containerizing" part (the Docker replacement for Azure)

**Angular**
- [ ] Section 16, Deploying Angular Apps - CSR, SSR, SGA

- [ ] Re-read: Tools Chapter 03 (Git — CI branches), Chapter 15 (Docker); ASP.NET Section 05 lecture 48 (`UseStaticFiles`), Section 06 lecture 56 (file results).

**Docs**
- [ ] Docker images for ASP.NET Core (team deploy path): https://learn.microsoft.com/aspnet/core/host-and-deploy/docker/building-net-docker-images
- [ ] Containerize a .NET app (`dotnet publish` + Dockerfile): https://learn.microsoft.com/dotnet/core/docker/build-container
- [ ] `dotnet publish` options (`-c Release`, self-contained): https://learn.microsoft.com/dotnet/core/tools/dotnet-publish
- [ ] Static files + SPA fallback (`UseStaticFiles`, `MapFallbackToController`): https://learn.microsoft.com/aspnet/core/fundamentals/static-files
- [ ] Angular deployment (`ng build`): https://angular.dev/tools/cli/deployment
- [ ] Angular build + size budgets: https://angular.dev/tools/cli/build
- [ ] GitHub Actions: https://docs.github.com/actions
- [ ] GitHub Actions for .NET: https://learn.microsoft.com/dotnet/devops/github-actions-overview
- [ ] actions/setup-dotnet: https://github.com/actions/setup-dotnet
- [ ] nginx as reverse proxy in front of Kestrel (E's HTTPS setup): https://learn.microsoft.com/aspnet/core/host-and-deploy/linux-nginx
- [ ] Forwarded headers behind a proxy (`UseForwardedHeaders`): https://learn.microsoft.com/aspnet/core/host-and-deploy/proxy-load-balancer
- [ ] Docker multi-stage builds (build SDK image → runtime image): https://docs.docker.com/build/building/multi-stage/
- [ ] Compose environment variables + `.env`: https://docs.docker.com/compose/how-tos/environment-variables/
- [ ] Azure App Service quickstart (E only): https://learn.microsoft.com/azure/app-service/quickstart-dotnetcore

**In depth (optional)**
- [ ] Book: Tools Chapter 15 in full + Chapter 16, Cloud-Native Development Using Aspire — Compose today, Aspire is the .NET-native orchestration.
- [ ] Book: Real-World Chapter 08 "Configuration overriding in Docker" — environment variables over `appsettings.json`.
- [ ] Course: Angular Section 16 lectures 319–328 (SSR/SSG) — know why the project is CSR and what SSR would change.
- [ ] Course: Angular Section 45 lecture 744 (`ng deploy`).
- [ ] Docs: The Twelve-Factor App (config, logs, processes): https://12factor.net/
- [ ] Docs: Enforce HTTPS in ASP.NET Core: https://learn.microsoft.com/aspnet/core/security/enforcing-ssl
- [ ] Docs: nginx documentation: https://nginx.org/en/docs/
- [ ] Docs: Let's Encrypt (real certs when the self-signed one is not enough): https://letsencrypt.org/docs/
- [ ] Docs: Dockerfile reference: https://docs.docker.com/reference/dockerfile/

---

## Section 20, The Coupon Challenge
Lecture 225. Uses: `AppCoupon`, `CouponsController`, `ICouponService` over Stripe `PromotionCodeService`, `new Stripe.CouponService()` (fully qualified — the project has its own `CouponService`), `cart.coupon`, discount in `computed()` totals and in the payment intent, `order.Discount`, Angular `Location.path()` to re-create the intent only on `/checkout`.

Nothing new — it is a test of Sections 12–18.

**Docs**
- [ ] Stripe Coupons API: https://docs.stripe.com/api/coupons
- [ ] Stripe Promotion Codes API: https://docs.stripe.com/api/promotion_codes
- [ ] C# namespaces (why `Stripe.CouponService` is written in full): https://learn.microsoft.com/dotnet/csharp/fundamentals/types/namespaces
- [ ] Angular `Location`: https://angular.dev/api/common/Location

**In depth (optional)**
- [ ] Docs: `/video/E-commerce_Angular_.Net/TRANSCENDENCE.md` — what makes the coupon a module worth a point, not a discount field.
- [ ] Docs: `using` alias directives (`using StripeCoupon = Stripe.CouponService;`): https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/using-directive
- [ ] Docs: Stripe idempotent requests — the API re-applies the discount on every intent update: https://docs.stripe.com/api/idempotent_requests
- [ ] Course: Angular Section 06 lectures 143–145 (signals, `computed`, cross-component state) — the totals `computed()` is the whole client side of this challenge.

---

## Section 21, Role based authorization
Lectures 226–241. Uses: `.AddRoles<IdentityRole>()`, `RoleConfiguration` seed with `HasData`, `UserManager.AddToRoleAsync` in the seed, `[Authorize(Roles = "Admin")]` on a controller class, `User.IsInRole`, `ClaimTypes.Role`, `AdminController`, generic constraints `where T : BaseEntity, IDtoConvertible where TDto : class`, Stripe `RefundService`, Angular structural directive `*appIsAdmin` (`@Directive` with attribute selector, `TemplateRef`, `ViewContainerRef`, `effect()`), `adminGuard`, `loadComponent` route, `MatTable` + `MatTableDataSource` + `*matNoDataRow`, `MatTabs`, `MatSelect` + `MatSelectChange`, `MatTooltip`, confirmation dialog returning a `Promise<boolean>`, `Array.map` to replace one row.

**Angular**
- [ ] Section 07, Enhancing Elements with Directives - Deep Dive

- [ ] Re-read: Real-World Chapter 05 (roles), ASP.NET Section 25 lectures 346, 348–349 (roles/policies), Angular Section 40 lecture 682 + Section 06 lectures 138–139 (`effect`).

**Docs**
- [ ] Role-based authorization: https://learn.microsoft.com/aspnet/core/security/authorization/roles
- [ ] Policy-based authorization (the step after roles): https://learn.microsoft.com/aspnet/core/security/authorization/policies
- [ ] EF Core `HasData` seeding (roles): https://learn.microsoft.com/ef/core/modeling/data-seeding
- [ ] Stripe refunds: https://docs.stripe.com/refunds
- [ ] Structural directives (`*appIsAdmin`): https://angular.dev/guide/directives/structural-directives
- [ ] Attribute directives (`@Directive`, selector): https://angular.dev/guide/directives/attribute-directives
- [ ] `TemplateRef`: https://angular.dev/api/core/TemplateRef and `ViewContainerRef`: https://angular.dev/api/core/ViewContainerRef
- [ ] Lazy `loadComponent` route: https://angular.dev/guide/routing/define-routes
- [ ] Material: Table: https://material.angular.dev/components/table/overview
- [ ] Material: Tabs: https://material.angular.dev/components/tabs/overview
- [ ] Material: Select: https://material.angular.dev/components/select/overview
- [ ] Material: Tooltip: https://material.angular.dev/components/tooltip/overview

**In depth (optional)**
- [ ] Book: Real-World Chapter 05 "Securing controller action methods using filters" + "Defining policies".
- [ ] Course: ASP.NET Section 25 lecture 349 (custom authorization policies) in full, then Section 21 lecture 296 (authorization filters).
- [ ] Course: Angular Section 07 lecture 162 (host directives) — composition instead of one directive per concern.
- [ ] Course: Angular Section 15 lectures 303–306 (route-based lazy loading) — `loadComponent` uses it one section before Section 22.
- [ ] Docs: Resource-based authorization (can *this* user refund *this* order): https://learn.microsoft.com/aspnet/core/security/authorization/resourcebased
- [ ] Docs: Material table — sorting, sticky headers, pagination wired to a data source: https://material.angular.dev/components/table/overview
- [ ] Docs: CDK table (what `mat-table` extends): https://material.angular.dev/cdk/table/overview
- [ ] Docs: `RoleManager<TRole>` (roles at runtime, not only via `HasData`): https://learn.microsoft.com/aspnet/core/security/authorization/roles

---

## Section 22, Performance
Lectures 242–248. Uses: `ResponseCacheService` on Redis db 1 (`GetDatabase(1)`), `[AttributeUsage]`, `CachedAttribute : Attribute, IAsyncActionFilter` (`ActionExecutingContext`, `ActionExecutionDelegate`, `context.Result = ContentResult` short-circuit, `OkObjectResult`), `RequestServices.GetRequiredService` (service location inside a filter), cache key from path + sorted query (`StringBuilder`, tuple deconstruction `foreach (var (key, value) in ...)`), `InvalidateCacheAttribute` deleting keys by pattern via `redis.GetServer().Keys()`, Angular `loadChildren` / `loadComponent` lazy routes.

**Apps and Services with .NET 10**
- [ ] Chapter 11, Caching, Queuing, and Resilient Background Services
  - "Caching with ASP.NET Core"

**Tools and Skills for .NET 10**
- [ ] Chapter 13, Benchmarking Performance, Load, and Stress Testing
  - optional — to measure whether caching helped

**ASP.NET Core**
- [ ] Section 21, Filters [MVC and Web API]
  - lectures 283–285, 288, 292–293, 301–302, 304 (action filters, async filters, short-circuiting, service filters, filter attribute classes, filters vs middleware)

**Angular**
- [ ] Section 15, Code Splitting & Deferrable Views

- [ ] Re-read: Tools Chapter 07 (attributes), Real-World Chapter 06 (caching), C# Chapter 05 "Working with methods and tuples" (deconstruction), ASP.NET Section 06 lectures 54–55 (`ContentResult`, `JsonResult`).

**Docs**
- [ ] Filters in ASP.NET Core (`IAsyncActionFilter`, short-circuiting): https://learn.microsoft.com/aspnet/core/mvc/controllers/filters
- [ ] Creating custom attributes: https://learn.microsoft.com/dotnet/csharp/advanced-topics/reflection-and-attributes/creating-custom-attributes
- [ ] Tuple deconstruction (`var (key, value)`): https://learn.microsoft.com/dotnet/csharp/fundamentals/functional/deconstruct
- [ ] StackExchange.Redis — keys & scan (`server.Keys(pattern)`): https://stackexchange.github.io/StackExchange.Redis/KeysScan
- [ ] Redis `SCAN` (what `Keys()` does, and why `KEYS *` is dangerous in production): https://redis.io/docs/latest/commands/scan/
- [ ] Redis `SELECT` — numbered databases (`GetDatabase(1)`): https://redis.io/docs/latest/commands/select/
- [ ] Output caching middleware (built-in alternative to the custom attribute): https://learn.microsoft.com/aspnet/core/performance/caching/output
- [ ] Lazy loading routes (`loadChildren`): https://angular.dev/guide/routing/define-routes
- [ ] `@defer` deferrable views: https://angular.dev/guide/templates/defer

**In depth (optional)**
- [ ] Book: Apps and Services Chapter 11 in full — Polly retries, RabbitMQ, background services; the next steps after caching.
- [ ] Book: Real-World Chapter 06 "Cache invalidation" + "Caching HTTP responses for websites" (`Cache-Control`) — the header-based half the project skips.
- [ ] Book: Tools Chapter 13 "Load and stress testing" (Bombardier, NBomber) — prove the cache with numbers.
- [ ] Course: ASP.NET Section 21 in full (result/resource/exception filters, global filters, ordering).
- [ ] Course: Angular Section 15 lectures 307–312 (`@defer` triggers, prefetching) + Section 10 lectures 199–203 (`OnPush`).
- [ ] Docs: HybridCache (.NET 9+, in-memory + distributed with stampede protection): https://learn.microsoft.com/aspnet/core/performance/caching/hybrid
- [ ] Docs: HTTP caching (MDN — `Cache-Control`, `ETag`, validation): https://developer.mozilla.org/docs/Web/HTTP/Guides/Caching
- [ ] Docs: Response caching middleware: https://learn.microsoft.com/aspnet/core/performance/caching/response
- [ ] Docs: Angular router preloading (`PreloadAllModules`): https://angular.dev/api/router/PreloadAllModules
- [ ] Docs: Angular runtime performance best practices: https://angular.dev/best-practices/runtime-performance
- [ ] Docs: Lighthouse (measure the client): https://developer.chrome.com/docs/lighthouse/overview

---

## Section 23, Updating project to .Net 9, Angular 20, Tailwind 4
Lectures 249–251. Uses: `global.json`/`TargetFramework` bump, NuGet updates, `ng update`, Tailwind 4 config change (`@import "tailwindcss"`, `@tailwindcss/postcss`, no `tailwind.config.js`), Angular Material 20 theming (`mat.*-overrides` Sass mixins in `styles.scss`), Angular 20 file naming.

**Angular**
- [ ] Section 45, Angular as a Platform & Closer Look at the CLI
  - `ng update`

The Tailwind course is v3.
- [ ] Re-read: C# Chapter 07 "The road to .NET 10"; CSS Section 04 lecture 25 (mixins).

**Docs**
- [ ] Angular update guide (`ng update`): https://angular.dev/update-guide
- [ ] Angular style guide (v20 file naming — `shop.ts`, not `shop.component.ts`): https://angular.dev/style-guide
- [ ] Tailwind v4 upgrade guide: https://tailwindcss.com/docs/upgrade-guide
- [ ] Tailwind v4 `@theme` (replaces `tailwind.config.js` `theme.extend`): https://tailwindcss.com/docs/theme
- [ ] Angular Material theming (v20 API): https://material.angular.dev/guide/theming
- [ ] `global.json` (pin the SDK): https://learn.microsoft.com/dotnet/core/tools/global-json
- [ ] `dotnet list package --outdated`: https://learn.microsoft.com/dotnet/core/tools/dotnet-list-package
- [ ] ASP.NET Core 8 → 9 migration: https://learn.microsoft.com/aspnet/core/migration/80-90

**In depth (optional)**
- [ ] Course: Angular Section 45 lectures 740–743 (schematics, `ng add`, `ng update` internals).
- [ ] Docs: Angular versioning and releases (support windows): https://angular.dev/reference/releases
- [ ] Docs: .NET 9 breaking changes: https://learn.microsoft.com/dotnet/core/compatibility/9.0
- [ ] Docs: .NET support policy (STS vs LTS — 9 is STS, 10 is LTS): https://dotnet.microsoft.com/platform/support/policy
- [ ] Docs: Angular Material changelog (what each major breaks): https://github.com/angular/components/blob/main/CHANGELOG.md
- [ ] Docs: Tailwind v4 announcement: https://tailwindcss.com/blog/tailwindcss-v4

---

## Section 24, Updating project to .Net 10, Angular 21 + Zoneless Angular
Lectures 252–254. Uses: same bumps as Section 23, then `provideZonelessChangeDetection()`, removing `zone.js` from `polyfills`, making sure state changes go through signals / `ChangeDetectorRef.markForCheck`.

Nothing new.
- [ ] Re-read: Angular Section 10 (Change Detection, lectures 198–207) and Section 40 (Signals).

**Docs**
- [ ] ASP.NET Core 9 → 10 migration: https://learn.microsoft.com/aspnet/core/migration/90-to-100
- [ ] Angular update guide: https://angular.dev/update-guide
- [ ] Zoneless guide: https://angular.dev/guide/zoneless
- [ ] `provideZonelessChangeDetection`: https://angular.dev/api/core/provideZonelessChangeDetection
- [ ] `ChangeDetectorRef` (`markForCheck` for non-signal state): https://angular.dev/api/core/ChangeDetectorRef

**In depth (optional)**
- [ ] Course: Angular Section 06 lectures 136–137 (`afterRender`, `afterNextRender`) + Section 11 lectures 214–215 (`toSignal`/`toObservable`) — the two tools that replace zone-driven updates.
- [ ] Course: Angular Section 10 lectures 204–205 (manual change detection, RxJS subjects, `async` pipe) — what zoneless removes the need for.
- [ ] Docs: What's new in .NET 10: https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10/overview
- [ ] Docs: What's new in ASP.NET Core 10: https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-10.0
- [ ] Docs: What's new in C# 14: https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14
- [ ] Docs: What's new in EF Core 10: https://learn.microsoft.com/ef/core/what-is-new/ef-core-10.0/whatsnew
- [ ] Docs: .NET 10 breaking changes: https://learn.microsoft.com/dotnet/core/compatibility/10.0
- [ ] Docs: Angular releases on GitHub (release notes for 20/21): https://github.com/angular/angular/releases
