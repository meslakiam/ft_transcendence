# EF Core Migrations

Reference for `dotnet ef migrations add InitialCreate -s API -p Infrastructure/`.

- [1. What EF Core is](#1-what-ef-core-is)
- [2. What a migration is](#2-what-a-migration-is)
- [3. The command, piece by piece](#3-the-command-piece-by-piece)
- [4. `-s` and `-p`](#4--s-and--p)
- [5. Setup tutorial](#5-setup-tutorial)
- [6. Generated files](#6-generated-files)
- [7. Applying migrations](#7-applying-migrations)
- [8. Command reference](#8-command-reference)
- [9. Workflows](#9-workflows)
- [10. Errors](#10-errors)
- [11. Reading the generated SQL](#11-reading-the-generated-sql)
- [12. Production](#12-production)
- [13. Cheat sheet](#13-cheat-sheet)

---

## 1. What EF Core is

Entity Framework Core is Microsoft's ORM for .NET. It maps C# classes to database tables
and translates LINQ into SQL.

| C# | Database |
| --- | --- |
| class | table |
| property | column |
| object | row |
| navigation property | foreign key |
| LINQ query | `SELECT` |

Without it you write the mapping yourself:

```csharp
using var conn = new SqlConnection(cs);
var cmd = new SqlCommand("SELECT Id, Name, Price FROM Products WHERE Price > @p", conn);
cmd.Parameters.AddWithValue("@p", 100);
await conn.OpenAsync();
using var reader = await cmd.ExecuteReaderAsync();
var products = new List<Product>();
while (await reader.ReadAsync())
    products.Add(new Product { Id = reader.GetInt32(0), Name = reader.GetString(1), Price = reader.GetDecimal(2) });
```

With it:

```csharp
var products = await context.Products.Where(p => p.Price > 100).ToListAsync();
```

What you get: LINQ querying, change tracking (`SaveChangesAsync` generates the
INSERT/UPDATE/DELETE), migrations, relationship loading, swappable database providers,
parameterised SQL by default, and `FromSql` when you need raw SQL.

What it costs: overhead versus hand-written SQL, and it's easy to write bad queries
(N+1 loads, filtering in memory instead of in SQL) without noticing — see
[Reading the generated SQL](#11-reading-the-generated-sql). Complex reporting is often better as raw SQL or a view.

Three pieces make it work:

```csharp
// Entity — maps to a table
public class Product
{
    public int Id { get; set; }               // "Id" or "ProductId" => primary key by convention
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public int BrandId { get; set; }          // foreign key by convention
    public Brand Brand { get; set; } = null!; // navigation property
}

// DbContext — the database session and the model definition
public class StoreContext(DbContextOptions<StoreContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }   // each DbSet<T> => a table

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Product>().Property(p => p.Price).HasColumnType("decimal(18,2)");
    }
}

// Registration
builder.Services.AddDbContext<StoreContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

---

## 2. What a migration is

A generated C# file describing how to change the database schema to match the current
model, plus how to undo that change. Migrations are files in your repo, reviewed in pull
requests, and replayable in order against an empty database — which is how every
environment (your machine, a teammate's, CI, staging, production) ends up with the same
schema without anyone running SQL by hand.

**How EF detects changes.** EF stores a *model snapshot* — a generated file describing the
schema as of the last migration. `migrations add` builds your project, loads the
`DbContext`, computes the current model, diffs it against the snapshot, writes the
difference as `Up()`/`Down()`, and overwrites the snapshot. That's why the snapshot must
never be hand-edited: it is EF's record of the previous state.

**How the database tracks what's applied.** EF creates a `__EFMigrationsHistory` table with
one row per applied migration:

| MigrationId | ProductVersion |
| --- | --- |
| `20260907213000_InitialCreate` | 9.0.0 |
| `20260910114500_AddProductDescription` | 9.0.0 |

`database update` reads that table and runs only the missing migrations, in timestamp order.

---

## 3. The command, piece by piece

```
dotnet ef  migrations  add  InitialCreate  -s API  -p Infrastructure/
└──┬───┘   └───┬────┘  └┬┘  └──────┬────┘  └──┬─┘  └───────┬───────┘
   tool     group    command     name      startup       target
```

- **`dotnet ef`** — the EF Core CLI. Not part of the SDK; installed separately.
- **`migrations`** — command group. The others are `database` and `dbcontext`.
- **`add`** — create a migration from the model diff.
- **`InitialCreate`** — the name. Becomes the class and file name; `InitialCreate` is the
  convention for the first one. Use PascalCase and describe the change:
  `AddProductDescription`, `RenameBrandToVendor`.
- **`-s API`** — `--startup-project`.
- **`-p Infrastructure/`** — `--project`. Takes a directory or a `.csproj` path; the
  trailing slash makes no difference.

Flags are order-independent.

---

## 4. `-s` and `-p`

Two different projects are involved, and in a layered solution they aren't the same one.

**`-p` / `--project`** — the project that contains the `DbContext`. EF writes the
`Migrations/` folder here.

**`-s` / `--startup-project`** — the project EF builds and *runs* to get a configured
`DbContext`. EF needs to know the provider (SQL Server and PostgreSQL generate different
SQL) and often the connection string. That lives in `Program.cs`, `appsettings.json`, user
secrets, or environment variables — i.e. in the web app. EF starts that host, pulls the
registered `DbContext` out of the DI container, and inspects it.

Typical layout:

```
API/              Program.cs, appsettings.json          -> -s
  -> Infrastructure/  DbContext, config, Migrations/    -> -p
       -> Core/       entities, interfaces (no EF)
```

Dependencies point inward. `Infrastructure` is a class library — it can't be started and
has no connection string. `API` can be started but isn't where schema code belongs. Hence
one flag each.

**Omitting them.** In a single-project app both default to the current directory, so
`dotnet ef migrations add InitialCreate` works. If you pass `-p` but not `-s`, the startup
project defaults to `-p` — which is why a class library alone fails with *"Unable to create
a DbContext"*.

**Paths are relative to your working directory:**

```bash
# from the solution root
dotnet ef migrations add InitialCreate -s API -p Infrastructure

# from inside Infrastructure/
dotnet ef migrations add InitialCreate -s ../API -p .

# explicit csproj files
dotnet ef migrations add InitialCreate -s API/API.csproj -p Infrastructure/Infrastructure.csproj
```

---

## 5. Setup tutorial

### Install the CLI

```bash
dotnet tool install --global dotnet-ef
dotnet tool update  --global dotnet-ef   # later
dotnet ef                                # verify
```

If it's "not found" afterwards, add the tools folder to PATH:

```bash
export PATH="$PATH:$HOME/.dotnet/tools"   # put in ~/.bashrc or ~/.zshrc
```

To pin the version per repo instead of globally:

```bash
dotnet new tool-manifest        # .config/dotnet-tools.json
dotnet tool install dotnet-ef
dotnet tool restore             # teammates and CI
```

Keep the tool version aligned with the EF Core package version.

### Create the projects

```bash
dotnet new sln -n MyShop
dotnet new webapi   -o API
dotnet new classlib -o Core
dotnet new classlib -o Infrastructure
dotnet sln add API Core Infrastructure

dotnet add API reference Infrastructure
dotnet add Infrastructure reference Core
```

### Install the packages

```bash
dotnet add Infrastructure package Microsoft.EntityFrameworkCore
dotnet add Infrastructure package Microsoft.EntityFrameworkCore.SqlServer
dotnet add API package Microsoft.EntityFrameworkCore.Design
```

| Package | Project | Why |
| --- | --- | --- |
| `Microsoft.EntityFrameworkCore` | the one with the `DbContext` | runtime, `DbContext`, LINQ provider |
| provider (`.SqlServer`, …) | same | generates the dialect's SQL |
| `Microsoft.EntityFrameworkCore.Design` | **startup project** | design-time services the CLI requires |
| `Microsoft.EntityFrameworkCore.Tools` | startup project | only for the Visual Studio Package Manager Console |

`Design` is a `PrivateAssets="all"` package, so it does not flow transitively from
Infrastructure to API. Putting it only in Infrastructure produces *"Your startup project
'API' doesn't reference Microsoft.EntityFrameworkCore.Design."*

Other providers:

```bash
dotnet add Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add Infrastructure package Microsoft.EntityFrameworkCore.Sqlite
dotnet add Infrastructure package Pomelo.EntityFrameworkCore.MySql
```

### Entities (Core)

```csharp
namespace Core.Entities;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public required string PictureUrl { get; set; }
    public required string Brand { get; set; }
    public int QuantityInStock { get; set; }
}
```

No EF attributes, no EF package reference — `Core` stays persistence-ignorant.

### DbContext (Infrastructure)

```csharp
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class StoreContext(DbContextOptions<StoreContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreContext).Assembly);
    }
}
```

`ApplyConfigurationsFromAssembly` picks up per-entity configuration classes:

```csharp
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Price).HasColumnType("decimal(18,2)");
        builder.HasIndex(p => p.Name);
    }
}
```

### Connection string (API)

`appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=myshop;User Id=sa;Password=Your_Password123;TrustServerCertificate=True"
  }
}
```

Locally, prefer user secrets or environment variables over committing credentials:

```bash
dotnet user-secrets init --project API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=..." --project API
# or: ConnectionStrings__DefaultConnection=...
```

### Registration (API/Program.cs)

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<StoreContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();
app.MapControllers();
app.Run();
```

This registration is what `-s API` exists to reach.

### Create and apply

```bash
dotnet ef migrations add InitialCreate -s API -p Infrastructure/
dotnet ef database update              -s API -p Infrastructure/
dotnet ef migrations list              -s API -p Infrastructure/
```

`database update` creates the database if missing, creates `__EFMigrationsHistory`, runs
`Up()`, and records the migration. In `migrations list`, entries without `(Pending)` are
applied.

---

## 6. Generated files

```
Infrastructure/Migrations/
├── 20260907213000_InitialCreate.cs            the migration
├── 20260907213000_InitialCreate.Designer.cs   snapshot at this migration  (generated)
└── StoreContextModelSnapshot.cs               snapshot at the latest one  (generated)
```

```csharp
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)   // applied
    {
        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(maxLength: 100, nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Products", x => x.Id));
    }

    protected override void Down(MigrationBuilder migrationBuilder) // reverted
    {
        migrationBuilder.DropTable(name: "Products");
    }
}
```

- The filename timestamp determines order, not the class name.
- `Up()`/`Down()` are ordinary C# and can be edited — e.g. `migrationBuilder.Sql("UPDATE …")`
  to backfill data, or replacing a drop-and-add with a real `RenameColumn`.
- The `.Designer.cs` and snapshot files are generated. Don't edit them.
- Remove migrations with `dotnet ef migrations remove`, not by deleting files.
- Don't edit a migration that has been applied anywhere but your own machine; add a new one.
- Read every generated migration before applying it. EF sometimes models a rename as
  drop + add, which destroys the column's data.

---

## 7. Applying migrations

**CLI** — development:

```bash
dotnet ef database update -s API -p Infrastructure/
```

**At startup** — convenient for dev and demos:

```csharp
using var scope = app.Services.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<StoreContext>();
await context.Database.MigrateAsync();
```

Avoid this in multi-instance production: instances race each other, the app needs
schema-altering permissions at runtime, and a failure takes it down at boot.

**SQL script** — the usual production route:

```bash
dotnet ef migrations script --idempotent -o migrate.sql -s API -p Infrastructure/
```

`--idempotent` guards each migration with an existence check, so the script is safe against
a database at any version.

**Migration bundle** — a self-contained executable for CI/CD; no SDK, source, or EF tool
needed on the target:

```bash
dotnet ef migrations bundle -s API -p Infrastructure/
./efbundle --connection "Server=...;Database=..."
```

`Database.EnsureCreated()` is not migrations — it creates the schema once and bypasses the
migrations system. Fine for throwaway tests, never mixed with migrations.

---

## 8. Command reference

### `dotnet ef migrations`

| Command | Does |
| --- | --- |
| `add <Name>` | create a migration from the model diff |
| `remove` | delete the last migration (only if unapplied) and roll back the snapshot |
| `list` | list migrations, marking `(Pending)` ones |
| `script` | generate SQL |
| `bundle` | build an executable that applies migrations |
| `has-pending-model-changes` | exit non-zero if the model changed since the last migration (EF 8+) |

Options for `add`:

```bash
-o, --output-dir <PATH>   # default: Migrations/
    --namespace <NS>
-c, --context <NAME>      # when there are several DbContexts
    --no-build
```

`script` targets:

```bash
dotnet ef migrations script                        # empty DB -> latest
dotnet ef migrations script AddProducts            # AddProducts -> latest
dotnet ef migrations script AddProducts AddOrders  # a range
dotnet ef migrations script 0 InitialCreate        # 0 means "empty database"
dotnet ef migrations script --idempotent -o out.sql
```

### `dotnet ef database`

| Command | Does |
| --- | --- |
| `update` | apply all pending migrations |
| `update <Migration>` | migrate to that version, forward or backward |
| `update 0` | revert every migration |
| `drop` | drop the database (`-f` skips the prompt) |

### `dotnet ef dbcontext`

| Command | Does |
| --- | --- |
| `info` | provider, connection string, context details |
| `list` | every `DbContext` the tool can find |
| `scaffold` | database-first: generate entities and context from an existing DB |
| `optimize` | compiled model, for faster startup with large models (EF 8+) |

```bash
dotnet ef dbcontext scaffold \
  "Server=localhost;Database=legacy;User Id=sa;Password=..." \
  Microsoft.EntityFrameworkCore.SqlServer \
  -s API -p Infrastructure/ \
  --output-dir Entities --context-dir Data --context LegacyContext \
  --no-onconfiguring --use-database-names --force
```

`-t Products -t Orders` limits it to specific tables.

### Global options

| Option | Meaning |
| --- | --- |
| `-p`, `--project` | project with the `DbContext` and migrations |
| `-s`, `--startup-project` | project to build and run for config and DI |
| `-c`, `--context` | which `DbContext` |
| `--connection <STR>` | override the connection string |
| `-e`, `--environment <NAME>` | sets `ASPNETCORE_ENVIRONMENT` |
| `--configuration <CFG>` | Debug / Release |
| `-f`, `--framework <TFM>` | for multi-targeting projects |
| `--no-build` | skip the build |
| `-v`, `--verbose` | full diagnostics — the debugging flag |
| `--json` | machine-readable output |

---

## 9. Workflows

**Add a property**

```bash
# add the property to the entity, then:
dotnet ef migrations add AddProductIsFeatured -s API -p Infrastructure/
# read the generated file, then:
dotnet ef database update -s API -p Infrastructure/
```

**Undo a migration you haven't applied**

```bash
dotnet ef migrations remove -s API -p Infrastructure/
```

**Undo one you have applied** (local only)

```bash
dotnet ef database update PreviousMigrationName -s API -p Infrastructure/
dotnet ef migrations remove -s API -p Infrastructure/
```

**Reset the local database**

```bash
dotnet ef database drop -f -s API -p Infrastructure/
dotnet ef database update  -s API -p Infrastructure/
```

**Squash into a fresh `InitialCreate`** — only while the schema isn't deployed anywhere:

```bash
rm -rf Infrastructure/Migrations
dotnet ef database drop -f -s API -p Infrastructure/
dotnet ef migrations add InitialCreate -s API -p Infrastructure/
dotnet ef database update -s API -p Infrastructure/
```

**Rename a column without losing data** — EF generates `DropColumn` + `AddColumn`, so
replace it by hand:

```csharp
protected override void Up(MigrationBuilder migrationBuilder) =>
    migrationBuilder.RenameColumn(name: "OldName", table: "Products", newName: "NewName");

protected override void Down(MigrationBuilder migrationBuilder) =>
    migrationBuilder.RenameColumn(name: "NewName", table: "Products", newName: "OldName");
```

**Multiple DbContexts** — give each its own output directory:

```bash
dotnet ef migrations add InitialIdentity -c AppIdentityDbContext -o Identity/Migrations \
  -s API -p Infrastructure/
dotnet ef database update -c AppIdentityDbContext -s API -p Infrastructure/
```

**Merge conflicts.** Two branches each added a migration from the same base, so the
snapshot conflicts. Remove your migration before merging if you can. Otherwise take their
snapshot, delete your migration files, and regenerate yours on top. Don't hand-merge the
snapshot.

---

## 10. Errors

**`Could not execute because the specified command or file was not found: dotnet-ef`**
Tool not installed or not on PATH. `dotnet tool install --global dotnet-ef`, then add
`$HOME/.dotnet/tools` to PATH.

**`Your startup project 'API' doesn't reference Microsoft.EntityFrameworkCore.Design`**
`dotnet add API package Microsoft.EntityFrameworkCore.Design`

**`Unable to create a 'DbContext' of type ''`**
EF couldn't build a context at design time. Usually: `-s` missing so it targeted a class
library; `AddDbContext` not registered; or the host throws during startup (missing config,
failing service). Run with `-v` for the real exception. Alternatively bypass host startup
entirely with a design-time factory — when this class exists EF uses it and never boots the
startup project:

```csharp
public class StoreContextFactory : IDesignTimeDbContextFactory<StoreContext>
{
    public StoreContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<StoreContext>()
            .UseSqlServer("Server=localhost;Database=myshop;User Id=sa;Password=...;TrustServerCertificate=True")
            .Options;
        return new StoreContext(options);
    }
}
```

**`More than one DbContext was found`** — add `-c StoreContext`.

**`No DbContext was found in assembly 'Infrastructure'`** — wrong `-p`, or the context
isn't `public`.

**`The migration 'X' has already been applied to the database`** — roll the database back
first: `dotnet ef database update <PreviousMigration>`.

**Changes don't show up** — you didn't run `migrations add`. If it generates an *empty*
migration, the change isn't in the model: missing `DbSet<T>`, wrong assembly, or a
configuration class that `ApplyConfigurationsFromAssembly` doesn't reach.

**`A network-related or instance-specific error … SQL Server`** — the database isn't
reachable. Check the container/service, host and port, and add `TrustServerCertificate=True`
for local self-signed certificates.

**`The seed entity for entity type 'X' cannot be added because …`** — `HasData` seeding
needs explicit primary key values.

---

## 11. Reading the generated SQL

EF decides what SQL to emit. When a query is slow, look at that SQL before guessing.

### `ToQueryString()`

Prints the SQL for an `IQueryable` without executing it — no database connection needed
(EF Core 5+):

```csharp
var query = context.Products
    .Where(p => p.Price > 100)
    .OrderBy(p => p.Name);

Console.WriteLine(query.ToQueryString());
```

```sql
DECLARE @__price_0 decimal(18,2) = 100.0;

SELECT [p].[Id], [p].[Name], [p].[Price]
FROM [Products] AS [p]
WHERE [p].[Price] > @__price_0
ORDER BY [p].[Name]
```

It includes the parameter declarations, so you can paste the output straight into SSMS,
psql, or a JetBrains DB console and run it. It only works on `IQueryable` — call it before
`ToListAsync()`/`FirstAsync()`, not after.

### Log every command to the console

```csharp
builder.Services.AddDbContext<StoreContext>(opt =>
{
    opt.UseSqlServer(cs);

    if (builder.Environment.IsDevelopment())
    {
        opt.LogTo(Console.WriteLine, LogLevel.Information);
        opt.EnableSensitiveDataLogging();   // shows parameter VALUES
        opt.EnableDetailedErrors();         // per-property errors on materialization failures
    }
});
```

`EnableSensitiveDataLogging` puts real parameter values — passwords, emails, tokens — into
the log. Development only.

To log only SQL and drop EF's other chatter:

```csharp
opt.LogTo(Console.WriteLine,
          new[] { DbLoggerCategory.Database.Command.Name },
          LogLevel.Information);
```

Or filter by event, which also gives you the duration:

```csharp
opt.LogTo(Console.WriteLine, new[] { RelationalEventId.CommandExecuted });
```

### Or turn it on through logging config, with no code change

`appsettings.Development.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  }
}
```

That category is the executed SQL plus its elapsed time. Setting
`Microsoft.EntityFrameworkCore.Query` to `Debug` additionally shows how the LINQ expression
was translated.

### Tag queries so you can find them

```csharp
var featured = await context.Products
    .TagWith("ProductsController.GetFeatured")
    .Where(p => p.IsFeatured)
    .ToListAsync();
```

The tag is emitted as a leading SQL comment, so it shows up in the EF log *and* in
server-side traces and query stores — the quickest way to attribute a slow query in
production to a line of C#.

### Intercept commands (e.g. log only slow ones)

```csharp
public class SlowQueryInterceptor : DbCommandInterceptor
{
    public override ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command, CommandExecutedEventData eventData,
        DbDataReader result, CancellationToken cancellationToken = default)
    {
        if (eventData.Duration.TotalMilliseconds > 200)
            Console.WriteLine($"SLOW {eventData.Duration.TotalMilliseconds:n0}ms\n{command.CommandText}");

        return base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
    }
}

// registration
opt.AddInterceptors(new SlowQueryInterceptor());
```

### From the database side

Catches everything, including traffic EF didn't send, and is the only option once you're
looking at a running production system:

- SQL Server — Extended Events, Profiler, or Query Store
- PostgreSQL — `pg_stat_statements`, or `log_min_duration_statement = 200`
- MySQL — the slow query log

### What to look for

| Symptom in the log | Cause | Fix |
| --- | --- | --- |
| One query, then one more per row | N+1 from lazy loading or a loop | `Include(...)`, or project what you need |
| One huge join, row count explodes | multiple collection `Include`s | `AsSplitQuery()` |
| `SELECT` of every column | materialising whole entities | `Select(...)` into a DTO |
| Query returns everything, filtering happens after | `ToList()`/`AsEnumerable()` too early | keep it `IQueryable` until the end |
| Correct but slow, plan shows a scan | missing index | `HasIndex(...)` in configuration + a migration |
| Read-only query, high CPU/memory | change tracking | `AsNoTracking()` |
| `Skip`/`Take` returning inconsistent pages | no `OrderBy` | order by something unique |

### Then read the execution plan

Take the SQL from `ToQueryString()` and run it in your database tool:

```sql
-- SQL Server (SSMS / Azure Data Studio: Ctrl+M for the actual plan)
SET STATISTICS IO, TIME ON;

-- PostgreSQL
EXPLAIN (ANALYZE, BUFFERS) SELECT ...;

-- MySQL
EXPLAIN ANALYZE SELECT ...;
```

EF's job ends at generating the SQL. If the SQL is reasonable and it's still slow, the
problem is indexing or the data model, not EF.

---

## 12. Production

- Review every generated migration in the PR. It's schema code.
- Apply with `--idempotent` scripts or a bundle from the pipeline, not
  `Database.Migrate()` at startup.
- For zero-downtime deploys, make each migration backwards-compatible: add the column
  nullable, deploy code that writes it, backfill, make it non-nullable in a later
  migration. Don't drop a column in the same release that stops using it.
- Never rewrite an applied migration — roll forward with a new one.
- Back up before anything destructive.
- Add `dotnet ef migrations has-pending-model-changes` to CI so nobody forgets a migration.
- Keep the CLI tool and EF packages on the same version.
- Test `Down()` if you rely on rollback; many generated ones destroy data.
- Keep credentials in user secrets locally, environment variables or a vault when deployed.

---

## 13. Cheat sheet

```bash
# setup
dotnet tool install --global dotnet-ef
dotnet add API package Microsoft.EntityFrameworkCore.Design

# migrations
dotnet ef migrations add InitialCreate   -s API -p Infrastructure/
dotnet ef migrations list                -s API -p Infrastructure/
dotnet ef migrations remove              -s API -p Infrastructure/
dotnet ef migrations script --idempotent -o migrate.sql -s API -p Infrastructure/
dotnet ef migrations bundle              -s API -p Infrastructure/
dotnet ef migrations has-pending-model-changes -s API -p Infrastructure/

# database
dotnet ef database update                -s API -p Infrastructure/   # apply pending
dotnet ef database update SomeMigration  -s API -p Infrastructure/   # go to a version
dotnet ef database update 0              -s API -p Infrastructure/   # revert all
dotnet ef database drop -f               -s API -p Infrastructure/

# inspect
dotnet ef dbcontext info                 -s API -p Infrastructure/
dotnet ef dbcontext list                 -s API -p Infrastructure/

# flags
-p  project with the DbContext + Migrations/
-s  app to boot for config and DI
-c  pick a DbContext when there are several
-o  output directory
-v  show the real error
```

Visual Studio Package Manager Console (needs `Microsoft.EntityFrameworkCore.Tools`; set the
console's *Default project* to Infrastructure and the solution's startup project to API):

| CLI | PMC |
| --- | --- |
| `migrations add X` | `Add-Migration X` |
| `migrations remove` | `Remove-Migration` |
| `migrations list` | `Get-Migration` |
| `database update` | `Update-Database` |
| `migrations script` | `Script-Migration` |
| `dbcontext scaffold` | `Scaffold-DbContext` |

Docs: <https://learn.microsoft.com/ef/core/managing-schemas/migrations/> ·
CLI: <https://learn.microsoft.com/ef/core/cli/dotnet>
