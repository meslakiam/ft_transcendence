# DI lifetimes

## What is it?

Dependency injection lifetimes control how long a service instance is kept alive in the container.

## Why does C# have it?

Not all services should have the same lifetime. Some are expensive to create, some are safe to share, and some must be unique per request or per operation.

## Simple example

```csharp
builder.Services.AddSingleton<IMemoryCache, MemoryCache>();
builder.Services.AddScoped<ILogService, LogService>();
builder.Services.AddTransient<IOrderService, OrderService>();
```

## How it works

- `Singleton`: one instance for the whole application.
- `Scoped`: one instance per request or scope.
- `Transient`: a new instance every time one is requested.

The correct choice depends on state and resource lifetime.

## C++ comparison

C++ does not have a built-in DI system like ASP.NET Core. The general idea is still similar to ownership and lifetime management, but .NET makes the lifetime explicit and standardized.

## What you need to remember

Choose the lifetime based on state and cost. Shared state belongs in singletons; request-scoped state belongs in scoped services; short-lived components often use transient lifetime.

## Where you'll see it in .NET

You will see this in ASP.NET Core `Program.cs` configuration and service registrations.
