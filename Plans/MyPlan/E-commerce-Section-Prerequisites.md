# E-commerce Angular .NET — what to know before each section

Source: lecture names in `/video/E-commerce_Angular_.Net` + the finished code in `skinet/`.
Names below are copied from [How-To-learn.md](How-To-learn.md).

Rules:
- Each section lists only what is **new**. Everything from earlier sections is assumed done.
- `Uses:` = what the lectures + skinet code actually touch in that section.
- A sub-bullet under an item = only part of it matters.
- `Docs` = topics no book/course in the list covers (Stripe, Material, Redis, SignalR client, EF details…). Links checked 2026-09-12.
- JS items are placed where the Angular code first needs them (the Angular course assumes them).

---

## Section 01, Introduction
Lectures 1–4. Uses: .NET SDK, VS Code + C# Dev Kit, course assets/snapshots.

**C# 14 and .NET 10**
- [x] Chapter 01, Hello, C#! Welcome, .NET!

**Tools and Skills for .NET 10**
- [ ] Chapter 02, Making the Most of the Tools in Your Code Editor

**ASP.NET Core**
- [ ] Section 01, Introduction
- [ ] Section 02, Getting Started [MVC and Web API]

**Docs**
- C# Dev Kit in VS Code: https://code.visualstudio.com/docs/csharp/get-started
- dotnet CLI (`new`, `sln`, `add reference`): https://learn.microsoft.com/dotnet/core/tools/

---

## Section 02, API Basics
Lectures 5–17. Uses: solution with API/Core/Infrastructure projects, `Product : BaseEntity`, `required` props, `DbContext`/`DbSet`, `GetConnectionString` from appsettings, migrations, `[ApiController]`/`[Route]`, `ActionResult<T>`, `async`/`await`, `NotFound()`/`CreatedAtAction`/`NoContent()`, body + route model binding, Postman, git.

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
- EF Core migrations (`dotnet ef`): https://learn.microsoft.com/ef/core/managing-schemas/migrations/
- `required` members: https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/required
- `ActionResult<T>` return types: https://learn.microsoft.com/aspnet/core/web-api/action-return-types
- Model binding (body / route / query): https://learn.microsoft.com/aspnet/core/mvc/models/model-binding
- Postman: https://learning.postman.com/docs/getting-started/overview/

---

## Section 03, API Architecture
Lectures 18–27. Uses: `IProductRepository` + `ProductRepository(StoreContext)` primary ctor, `AddScoped<I, Impl>()`, seeding from JSON (`File.ReadAllTextAsync` + `JsonSerializer.Deserialize<List<Product>>`), LINQ `Where`/`OrderBy`/`Select().Distinct()`, `IReadOnlyList<T>`, Core → Infrastructure → API layering.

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
- Primary constructors (`ProductRepository(StoreContext context)`): https://learn.microsoft.com/dotnet/csharp/whats-new/tutorials/primary-constructors
- DI + service lifetimes in ASP.NET Core: https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection
- System.Text.Json: https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/overview
- EF Core data seeding: https://learn.microsoft.com/ef/core/modeling/data-seeding
- Repository pattern (Microsoft eShop guide): https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design

---

## Section 04, The specification pattern
Lectures 28–41. Uses: `IGenericRepository<T> where T : BaseEntity`, open-generic DI `typeof(IGenericRepository<>)`, `Expression<Func<T, bool>>`, `IQueryable<T>`, `Aggregate` + `Include`, `ISpecification<T, TResult>` projection with `Select`/`Cast<TResult>`, VS Code debugger.

**Tools and Skills for .NET 10**
- [ ] Chapter 04, Debugging and Memory Troubleshooting
- [ ] Chapter 07, Observing and Modifying Code Execution Dynamically
  - "Working with expression trees" — `Expression<Func<T,bool>>` is the whole pattern

Re-read (already done): C# Chapter 06 "Making types safely reusable with generics", Chapter 11 "Using LINQ with EF Core" (IQueryable, deferred execution).

**Docs**
- Specification pattern explained: https://deviq.com/design-patterns/specification-pattern
- Ardalis.Specification — the library version of what the course hand-writes: https://specification.ardalis.com/
- Expression trees (`Expression<Func<T,bool>>`): https://learn.microsoft.com/dotnet/csharp/advanced-topics/expression-trees/
- Generic constraints (`where T : BaseEntity`): https://learn.microsoft.com/dotnet/csharp/programming-guide/generics/constraints-on-type-parameters
- Open generics in DI (`typeof(IGenericRepository<>)`): https://learn.microsoft.com/dotnet/core/extensions/dependency-injection
- EF Core querying — `IQueryable`, client vs server evaluation: https://learn.microsoft.com/ef/core/querying/
- Debug C# in VS Code: https://code.visualstudio.com/docs/csharp/debugging

---

## Section 05, Sorting, Filtering, Searching & Pagination
Lectures 42–49. Uses: `ProductSpecParams : PagingParams` (properties with backing fields, `MaxPageSize`), `[FromQuery]`, `string.Split(',')`, `ToLower().Contains()`, `Skip`/`Take`, `CountAsync`, `Pagination<T>` returned from a generic `CreatePagedResult<T>` on `BaseApiController`.

Nothing new. Re-read: C# Chapter 05 (properties), Chapter 08 (working with text), Chapter 11 ("Sorting and more"); ASP.NET Section 07 (`[FromQuery]` binding).

**Docs**
- EF Core pagination (`Skip`/`Take`, offset vs keyset): https://learn.microsoft.com/ef/core/querying/pagination

---

## Section 06, Error handling on the API
Lectures 50–55. Uses: `ExceptionMiddleware(IHostEnvironment, RequestDelegate)` + `InvokeAsync(HttpContext)`, `app.UseMiddleware<>()`, `env.IsDevelopment()`, `JsonSerializer` camelCase, `[ApiController]` auto-400 `ProblemDetails`, `ModelState`/`ValidationProblem()`, `[Required]` on DTOs, `app.UseCors(...)`.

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
- Write custom middleware: https://learn.microsoft.com/aspnet/core/fundamentals/middleware/write
- Handle errors in Web APIs — `ProblemDetails`, automatic 400, `ValidationProblem()`: https://learn.microsoft.com/aspnet/core/web-api/handle-errors
- CORS: https://learn.microsoft.com/aspnet/core/security/cors
- Environments (`IsDevelopment`): https://learn.microsoft.com/aspnet/core/fundamentals/environments

---

## Section 07, Angular Setup
Lectures 56–62. Uses: `ng new`, project files, `tsconfig`, `angular.json`, HTTPS dev cert (mkcert), Angular Material + Tailwind install, VS Code extensions, `package.json` + npm, ES modules (`import`/`export`).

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

**Tailwind**
- [ ] Section 01, Introduction
- [ ] Section 02, Tailwind Fundamentals - Part 1
- [ ] Section 03, Tailwind Fundamentals - Part 2

**Angular**
- [ ] Section 01, Getting Started

**Docs**
- `angular.json` workspace config: https://angular.dev/reference/configs/workspace-config
- mkcert — local HTTPS certs: https://github.com/FiloSottile/mkcert
- Angular Material — getting started: https://material.angular.dev/guide/getting-started
- Tailwind CSS with Angular: https://tailwindcss.com/docs/installation/framework-guides/angular

---

## Section 08, Angular Basics
Lectures 63–73. Uses: standalone components, `inject()`, `HttpClient.get<T>()` + `subscribe`, observables intro, TS interfaces (`Product`), generic `Pagination<T>`, `environment.ts`, `provideHttpClient`, zoneless change detection (`provideZoneChangeDetection` → `provideZonelessChangeDetection`), classes + decorators, arrow functions / callbacks (`subscribe({ next: ... })`), optional chaining `?.`, destructuring.

**JS**
- [ ] Section 09, Data Structures, Modern Operators and Strings
- [ ] Section 10, A Closer Look at Functions
- [ ] Section 14, OOP With JavaScript
  - Section 10: arrow functions, closures, `this` — why callbacks in components use arrows
  - Section 14: classes/prototypes — TS classes + Angular decorators sit on top of this

**TS**
- [ ] Section 02, TypeScript Basics & Basic Types
- [ ] Section 05, Next-generation JavaScript & TypeScript
- [ ] Section 06, Classes & Interfaces
- [ ] Section 08, Generic Types

**Angular**
- [ ] Section 02, Angular Essentials - Components, Templates, Services & More
- [ ] Section 05, Debugging Angular Apps
- [ ] Section 10, Making Sense of Change Detection - Deep Dive
- [ ] Section 11, Working with RxJS (Observables) - Deep Dive
- [ ] Section 12, Sending HTTP Requests & Handling Responses

**Docs**
- DI + `inject()`: https://angular.dev/guide/di
- HttpClient: https://angular.dev/guide/http
- Zoneless change detection: https://angular.dev/guide/zoneless
- RxJS overview: https://rxjs.dev/guide/overview
- Build environments (`environment.ts`): https://angular.dev/tools/cli/environments

---

## Section 09, Building the User Interface for the shop
Lectures 74–86. Uses: `@Injectable({providedIn:'root'})`, `HttpParams`, `input()`/`@Input`, `@for`/`@if`, `CurrencyPipe`, `MatDialog` open/`afterClosed`, `MatSelectionList`, `MatPaginator` + `PageEvent`, `ShopParams` class, `FormsModule` `[(ngModel)]` + `(keyup.enter)` for search, flex/grid layout with Tailwind, array methods (`join`, `map`, `filter`, `find`), DOM events in templates.

**JS**
- [ ] Section 11, Working With Arrays
- [ ] Section 13, Advanced DOM and Events
  - Section 13: event propagation/delegation lectures — what `(click)`/`(keyup.enter)` bind to

**CSS**
- [ ] Section 07, Trillo Project — Master Flexbox!
- [ ] Section 08, A Quick Introduction to CSS Grid Layouts

**Tailwind**
- [ ] Section 05, Tailwind CSS Mini-Projects

**Angular**
- [ ] Section 06, Components & Templates - Deep Dive
- [ ] Section 08, Transforming Values with Pipes - Deep Dive
- [ ] Section 09, Understanding Services & Dependency Injection - Deep Dive
- [ ] Section 13, Handling User Input & Working with Forms (Template-driven & Reactive)
  - template-driven half now (lectures 241–250); reactive half is needed at Section 15

**Docs**
- Component inputs (`input()`, `input.required`): https://angular.dev/guide/components/inputs
- Control flow `@for` / `@if`: https://angular.dev/guide/templates/control-flow
- Event listeners `(click)`, `(keyup.enter)`: https://angular.dev/guide/templates/event-listeners
- `HttpParams`: https://angular.dev/api/common/http/HttpParams
- Material: Dialog: https://material.angular.dev/components/dialog/overview
- Material: Paginator: https://material.angular.dev/components/paginator/overview
- Material: Selection list: https://material.angular.dev/components/list/overview
- Material: Menu: https://material.angular.dev/components/menu/overview

---

## Section 10, Angular Routing
Lectures 87–92. Uses: `provideRouter(routes)`, `<router-outlet>`, `routerLink`/`routerLinkActive`, `ActivatedRoute.snapshot.paramMap.get('id')`, `+id` string→number.

**Angular**
- [ ] Section 14, Routing & Building Multi-page Single Page Applications

**Docs**
- Routing overview: https://angular.dev/guide/routing
- Define routes (`routerLink`, params): https://angular.dev/guide/routing/define-routes
- `ActivatedRoute`: https://angular.dev/api/router/ActivatedRoute

---

## Section 11, Client side error handling and loading
Lectures 93–104. Uses: `HttpInterceptorFn`, `withInterceptors([...])`, `catchError`/`throwError`, `router.navigateByUrl` with `NavigationExtras` state, `MatSnackBar`, flattening validation errors, `finalize`/`delay`/`identity`, `BusyService`, `MatProgressBar`, fixed header.

Nothing new. Re-read: Angular Section 12 (interceptors + error handling lectures), Section 11 (RxJS operators `pipe`, `catchError`, `finalize`).

**Docs**
- Functional HTTP interceptors: https://angular.dev/guide/http/interceptors
- `NavigationExtras.state` (passing the error to `/server-error`): https://angular.dev/api/router/NavigationExtras
- RxJS `catchError`: https://rxjs.dev/api/operators/catchError
- RxJS `finalize`: https://rxjs.dev/api/operators/finalize
- Material: Snack bar: https://material.angular.dev/components/snack-bar/overview
- Material: Progress bar: https://material.angular.dev/components/progress-bar/overview

---

## Section 12, API - Shopping Cart
Lectures 105–112. Uses: Redis in Docker (`docker-compose.yml`), `StackExchange.Redis` `IConnectionMultiplexer` as **Singleton**, `ConfigurationOptions.Parse`, `IDatabase.StringGetAsync/StringSetAsync` with `TimeSpan` TTL, `JsonSerializer` round-trip, `ShoppingCart`/`CartItem`, `CartController` with `[FromQuery] id`.

**Real-World Web Development Using .NET**
- [ ] Chapter 06, Performance and Scalability Optimization Using Caching
  - what Redis / a distributed cache is; the actual response caching comes back at Section 22

**Tools and Skills for .NET 10**
- [ ] Chapter 15, Containerization Using Docker

Re-read: Tools Chapter 10 (Singleton vs Scoped — why the multiplexer is Singleton), C# Chapter 09 (serialization).

**Docs**
- Redis docs: https://redis.io/docs/latest/develop/
- StackExchange.Redis basics (`ConnectionMultiplexer`, `IDatabase`): https://stackexchange.github.io/StackExchange.Redis/Basics
- Docker Compose: https://docs.docker.com/compose/
- ASP.NET Core distributed caching with Redis (the built-in alternative): https://learn.microsoft.com/aspnet/core/performance/caching/distributed

---

## Section 13, Client - Shopping Cart
Lectures 113–129. Uses: `signal()`, `computed()`, `signal.set/update`, `async`/`await` + `firstValueFrom` (Observable → Promise), `tap`/`map`, type guard `item is Product`, union `CartItem | Product`, `localStorage`, `nanoid`, `MatBadge`, `input.required<T>()`, `Array.reduce`/`findIndex`/`splice`, order-summary shared component.

**JS**
- [ ] Section 16, Asynchronous JavaScript Promises, Async-Await, and AJAX
  - `addItemToCart`/`removeItemFromCart` are `async` and `await firstValueFrom(...)`; Stripe at Section 16 is all Promises

**TS**
- [ ] Section 07, Advanced Types
  - union types, type guards, `in`/`as` narrowing

**Angular**
- [ ] Section 40, Angular Signals

**Docs**
- Signals (`signal`, `computed`, `effect`): https://angular.dev/guide/signals
- RxJS `firstValueFrom`: https://rxjs.dev/api/index/function/firstValueFrom
- TS narrowing + type predicates (`item is Product`): https://www.typescriptlang.org/docs/handbook/2/narrowing.html
- `localStorage`: https://developer.mozilla.org/docs/Web/API/Window/localStorage
- nanoid: https://github.com/ai/nanoid
- Material: Badge: https://material.angular.dev/components/badge/overview

---

## Section 14, API - Identity
Lectures 130–141. Uses: `AppUser : IdentityUser`, `IdentityDbContext<AppUser>`, `AddIdentityApiEndpoints<AppUser>()`, `MapGroup("api").MapIdentityApi<AppUser>()` (cookie auth), `UseAuthentication/UseAuthorization`, `[Authorize]`, `SignInManager`/`UserManager`, `ClaimsPrincipal` + `ClaimTypes`, static extension methods on `UserManager`/`ClaimsPrincipal`, `ModelState.AddModelError` → `ValidationProblem()`, one-to-one `Address` with `Include(x => x.Address)`.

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

Re-read: C# Chapter 06 "Inheriting and extending .NET types" (extension methods).

**Docs**
- Identity API endpoints for SPAs — `AddIdentityApiEndpoints`, `MapIdentityApi`, cookie auth: https://learn.microsoft.com/aspnet/core/security/authentication/identity-api-authorization
- ASP.NET Core Identity — `UserManager`, `SignInManager`: https://learn.microsoft.com/aspnet/core/security/authentication/identity
- Claims-based authorization: https://learn.microsoft.com/aspnet/core/security/authorization/claims
- Extension methods: https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/extension-methods
- EF Core one-to-one (`AppUser` → `Address`): https://learn.microsoft.com/ef/core/modeling/relationships/one-to-one

---

## Section 15, Client - Identity
Lectures 142–159. Uses: `ReactiveFormsModule`, `FormBuilder.group`, `Validators`, custom `TextInputComponent` implementing `ControlValueAccessor` via `NgControl` + `@Self()`, `CanActivateFn` guards (sync + observable), `returnUrl` query params, `provideAppInitializer` + `lastValueFrom` to restore login, auth interceptor (`withCredentials`), `MatMenu`, empty-state component.

**Angular**
- [ ] Section 36, Authentication & Route Protection in Angular
  - older API style but the auth-guard / persist-login ideas are the same; optional

Finish Angular Section 13 (reactive forms half, lectures 251–265). Guards were in Section 14.

**Docs**
- Reactive forms: https://angular.dev/guide/forms/reactive-forms
- `ControlValueAccessor` (custom `TextInputComponent`): https://angular.dev/api/forms/ControlValueAccessor
- Route guards (`CanActivateFn`): https://angular.dev/guide/routing/route-guards
- `provideAppInitializer` (restore login on startup): https://angular.dev/api/core/provideAppInitializer
- Material: Menu: https://material.angular.dev/components/menu/overview

---

## Section 16, API & Client Checkout
Lectures 160–183. Uses backend: `DeliveryMethod` entity + `IEntityTypeConfiguration` (`HasColumnType("decimal(18,2)")`), seed from JSON, Stripe.net (`PaymentIntentService` create/update, amounts as `long` cents), `IConfiguration["StripeSettings:SecretKey"]` from user secrets, `?? throw`. Client: `loadStripe` → `Promise<Stripe | null>`, Stripe Elements (address, payment), `element.mount()`/`.on('change')`, arrow-function class fields to keep `this`, `MatStepper` + `StepperSelectionEvent`, `MatCheckbox`, `output()`, `signal.update`, `ConfirmationToken`, async `ngOnInit`, `firstValueFrom`.

**TS**
- [ ] Section 10, Deriving Types From Types
  - indexed access types — `StripeAddressElementOptions['defaultValues']`, `ConfirmationToken['shipping']`

Re-read: JS Section 16 (Promises, `async`/`await`, `try/catch` around `await`), JS Section 13 (`element.mount('#address-element')`, `.on('change')`).

**Docs**
- Stripe Payment Intents: https://docs.stripe.com/payments/payment-intents
- Stripe Payment Element: https://docs.stripe.com/payments/payment-element
- Stripe Address Element: https://docs.stripe.com/elements/address-element
- Stripe Confirmation Tokens (finalize on the server): https://docs.stripe.com/payments/finalize-payments-on-the-server
- Stripe.js reference: https://docs.stripe.com/js
- Stripe.net (server SDK): https://github.com/stripe/stripe-dotnet
- Stripe test cards: https://docs.stripe.com/testing
- User secrets (Stripe keys): https://learn.microsoft.com/aspnet/core/security/app-secrets
- EF Core model configuration (`IEntityTypeConfiguration`): https://learn.microsoft.com/ef/core/modeling/
- TS indexed access types (`StripeAddressElementOptions['defaultValues']`): https://www.typescriptlang.org/docs/handbook/2/indexed-access-types.html
- Material: Stepper: https://material.angular.dev/components/stepper/overview
- Material: Checkbox: https://material.angular.dev/components/checkbox/overview

---

## Section 17, API - Orders
Lectures 184–197. Uses: order aggregate (`Order`, `OrderItem`, owned `ShippingAddress`/`PaymentSummary`/`ProductItemOrdered`, `enum OrderStatus`), Fluent API `OwnsOne`, `HasConversion` (enum↔string, UTC dates), `HasMany().WithOne().OnDelete(Cascade)`, Unit of Work with `ConcurrentDictionary` + reflection (`typeof(GenericRepository<>).MakeGenericType`, `Activator.CreateInstance`), `IDisposable`, spec `AddInclude` eager loading, DTOs + `ToDto()` mapping extension methods, `Func<T, TDto>` in `CreatePagedResult<T, TDto>`.

**Apps and Services with .NET 10**
- [ ] Chapter 08, Building Entity Models Using EF Core
  - tracking, owned/complex types, mapping hierarchies

**Tools and Skills for .NET 10**
- [ ] Chapter 07, Observing and Modifying Code Execution Dynamically
  - now the "Working with reflection and attributes" part

Re-read: Tools Chapter 17 (Unit of Work), C# Chapter 08 (collections — `ConcurrentDictionary`), Chapter 11 (`Sum`, `Select`).

**Docs**
- EF Core owned entity types (`OwnsOne`): https://learn.microsoft.com/ef/core/modeling/owned-entities
- EF Core value conversions (`HasConversion`): https://learn.microsoft.com/ef/core/modeling/value-conversions
- EF Core cascade delete: https://learn.microsoft.com/ef/core/saving/cascade-delete
- EF Core eager loading (`Include` / `ThenInclude`): https://learn.microsoft.com/ef/core/querying/related-data/eager
- Unit of Work (same eShop page as Repository): https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design
- Reflection with generics (`MakeGenericType`, `Activator.CreateInstance`): https://learn.microsoft.com/dotnet/framework/reflection-and-codedom/how-to-examine-and-instantiate-generic-types-with-reflection
- `ConcurrentDictionary<TKey,TValue>`: https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentdictionary-2

---

## Section 18, Orders & Payments
Lectures 198–211. Uses: orders list/detail components, `DatePipe`, custom `@Pipe` with TS type guards (`'address' in value`), `new StreamReader(Request.Body).ReadToEndAsync()`, Stripe webhook `EventUtility.ConstructEvent` + signature header, Stripe CLI, `ILogger<T>`, `Math.Round(..., MidpointRounding.AwayFromZero)`, SignalR `Hub` (`OnConnectedAsync`, `Context.User`, static `ConcurrentDictionary` of connections), `IHubContext<NotificationHub>`, `app.MapHub`, `@microsoft/signalr` `HubConnectionBuilder` with `withCredentials`, `withAutomaticReconnect`, order-complete guard.

**Apps and Services with .NET 10**
- [ ] Chapter 12, Broadcasting Real-Time Communication Using SignalR

**Tools and Skills for .NET 10**
- [ ] Chapter 05, Logging, Tracing, and Metrics for Observability

**ASP.NET Core**
- [ ] Section 20, Logging and Serilog [MVC and Web API]

Re-read: Angular Section 08 (custom pipes), TS Section 07 (type guards).

**Docs**
- Stripe webhooks: https://docs.stripe.com/webhooks
- Stripe CLI (forward webhooks to localhost): https://docs.stripe.com/stripe-cli
- SignalR intro: https://learn.microsoft.com/aspnet/core/signalr/introduction
- SignalR hubs: https://learn.microsoft.com/aspnet/core/signalr/hubs
- `IHubContext` (send from a controller): https://learn.microsoft.com/aspnet/core/signalr/hubcontext
- SignalR JavaScript client (`@microsoft/signalr`): https://learn.microsoft.com/aspnet/core/signalr/javascript-client
- Custom pipes: https://angular.dev/guide/templates/pipes
- Logging (`ILogger<T>`): https://learn.microsoft.com/aspnet/core/fundamentals/logging/
- `MidpointRounding`: https://learn.microsoft.com/dotnet/api/system.midpointrounding

---

## Section 19, Publishing to Azure
Lectures 212–224. Uses: `ng build` into `API/wwwroot`, `UseDefaultFiles`/`UseStaticFiles`, `FallbackController` + `MapFallbackToController`, `environment.production`, `dotnet publish`, Azure App Service / Azure SQL / cloud Redis, GitHub Actions workflow in `.github/workflows`.

Team deploys with Docker, not Azure (see `/video/E-commerce_Angular_.Net/COURSE.md` — only E watches 213, 214, 220, 223).

**C# 14 and .NET 10**
- [ ] Chapter 07, Packaging and Distributing .NET Types
  - "Publishing your code for deployment"

**Real-World Web Development Using .NET**
- [ ] Chapter 08, Configuring and Containerizing ASP.NET Core Projects
  - now the "Containerizing" part (the Docker replacement for Azure)

**Angular**
- [ ] Section 16, Deploying Angular Apps - CSR, SSR, SGA

Re-read: Tools Chapter 03 (Git — CI branches), Chapter 15 (Docker).

**Docs**
- Docker images for ASP.NET Core (team deploy path): https://learn.microsoft.com/aspnet/core/host-and-deploy/docker/building-net-docker-images
- Containerize a .NET app (`dotnet publish` + Dockerfile): https://learn.microsoft.com/dotnet/core/docker/build-container
- Static files + SPA fallback (`UseStaticFiles`, `MapFallbackToController`): https://learn.microsoft.com/aspnet/core/fundamentals/static-files
- Angular deployment (`ng build`): https://angular.dev/tools/cli/deployment
- GitHub Actions: https://docs.github.com/actions
- actions/setup-dotnet: https://github.com/actions/setup-dotnet
- Azure App Service quickstart (E only): https://learn.microsoft.com/azure/app-service/quickstart-dotnetcore

---

## Section 20, The Coupon Challenge
Lecture 225. Uses: `AppCoupon`, `CouponsController`, `ICouponService` over Stripe `PromotionCodeService`, `cart.coupon`, discount in `computed()` totals and in the payment intent, `order.Discount`.

Nothing new — it is a test of Sections 12–18.

**Docs**
- Stripe Coupons API: https://docs.stripe.com/api/coupons
- Stripe Promotion Codes API: https://docs.stripe.com/api/promotion_codes

---

## Section 21, Role based authorization
Lectures 226–241. Uses: `.AddRoles<IdentityRole>()`, `RoleConfiguration` seed with `HasData`, `[Authorize(Roles = "Admin")]`, `User.IsInRole`, `ClaimTypes.Role`, `AdminController`, generic constraints `where T : BaseEntity, IDtoConvertible where TDto : class`, Stripe `RefundService`, Angular structural directive `*appIsAdmin` (`TemplateRef`, `ViewContainerRef`, `effect()`), `adminGuard`, `loadComponent` route, `MatTable` + `MatTableDataSource`, `MatTabs`, `MatSelect`, `MatTooltip`, confirmation dialog returning a `Promise<boolean>`.

**Angular**
- [ ] Section 07, Enhancing Elements with Directives - Deep Dive

Re-read: Real-World Chapter 05 (roles), ASP.NET Section 25 lectures 346, 348–349 (roles/policies), Angular Section 40 (`effect`).

**Docs**
- Role-based authorization: https://learn.microsoft.com/aspnet/core/security/authorization/roles
- EF Core `HasData` seeding (roles): https://learn.microsoft.com/ef/core/modeling/data-seeding
- Stripe refunds: https://docs.stripe.com/refunds
- Structural directives (`*appIsAdmin`): https://angular.dev/guide/directives/structural-directives
- Lazy `loadComponent` route: https://angular.dev/guide/routing/define-routes
- Material: Table: https://material.angular.dev/components/table/overview
- Material: Tabs: https://material.angular.dev/components/tabs/overview
- Material: Select: https://material.angular.dev/components/select/overview
- Material: Tooltip: https://material.angular.dev/components/tooltip/overview

---

## Section 22, Performance
Lectures 242–248. Uses: `ResponseCacheService` on Redis db 1, `[AttributeUsage]`, `CachedAttribute : Attribute, IAsyncActionFilter` (`ActionExecutingContext`, `ActionExecutionDelegate`, `context.Result = ContentResult` short-circuit, `OkObjectResult`), `RequestServices.GetRequiredService`, cache key from path + sorted query (`StringBuilder`), `InvalidateCacheAttribute` deleting keys by pattern via `redis.GetServer().Keys()`, Angular `loadChildren` / `loadComponent` lazy routes.

**Apps and Services with .NET 10**
- [ ] Chapter 11, Caching, Queuing, and Resilient Background Services
  - "Caching with ASP.NET Core"

**Tools and Skills for .NET 10**
- [ ] Chapter 13, Benchmarking Performance, Load, and Stress Testing
  - optional — to measure whether caching helped

**ASP.NET Core**
- [ ] Section 21, Filters [MVC and Web API]
  - lectures 283–285, 288, 292–293, 302, 304 (action filters, async filters, short-circuiting, filter attribute classes, filters vs middleware)

**Angular**
- [ ] Section 15, Code Splitting & Deferrable Views

Re-read: Tools Chapter 07 (attributes), Real-World Chapter 06 (caching).

**Docs**
- Filters in ASP.NET Core (`IAsyncActionFilter`, short-circuiting): https://learn.microsoft.com/aspnet/core/mvc/controllers/filters
- Creating custom attributes: https://learn.microsoft.com/dotnet/csharp/advanced-topics/reflection-and-attributes/creating-custom-attributes
- StackExchange.Redis — keys & scan (`server.Keys(pattern)`): https://stackexchange.github.io/StackExchange.Redis/KeysScan
- Output caching middleware (built-in alternative to the custom attribute): https://learn.microsoft.com/aspnet/core/performance/caching/output
- Lazy loading routes (`loadChildren`): https://angular.dev/guide/routing/define-routes
- `@defer` deferrable views: https://angular.dev/guide/templates/defer

---

## Section 23, Updating project to .Net 9, Angular 20, Tailwind 4
Lectures 249–251. Uses: `global.json`/`TargetFramework` bump, NuGet updates, `ng update`, Tailwind 4 config change (`@import "tailwindcss"`, no `tailwind.config.js`), Angular Material 20 theming.

**Angular**
- [ ] Section 45, Angular as a Platform & Closer Look at the CLI
  - `ng update`

The Tailwind course is v3. Re-read: C# Chapter 07 "The road to .NET 10".

**Docs**
- Angular update guide (`ng update`): https://angular.dev/update-guide
- Tailwind v4 upgrade guide: https://tailwindcss.com/docs/upgrade-guide
- Angular Material theming (v20 API): https://material.angular.dev/guide/theming
- ASP.NET Core 8 → 9 migration: https://learn.microsoft.com/aspnet/core/migration/80-90

---

## Section 24, Updating project to .Net 10, Angular 21 + Zoneless Angular
Lectures 252–254. Uses: same bumps as Section 23, then `provideZonelessChangeDetection()`, removing `zone.js`, making sure state changes go through signals / `ChangeDetectorRef.markForCheck`.

Nothing new — re-read Angular Section 10 (Change Detection) and Section 40 (Signals).

**Docs**
- ASP.NET Core 9 → 10 migration: https://learn.microsoft.com/aspnet/core/migration/90-to-100
- Angular update guide: https://angular.dev/update-guide
- Zoneless guide: https://angular.dev/guide/zoneless
