# Dependency injection

## What is it?

Dependency injection is a design pattern where an object receives its dependencies from outside instead of constructing them itself.

## Why does C# have it?

This reduces coupling and makes code easier to replace, test, and reason about. A class can depend on an interface, and a container can provide a concrete implementation at runtime.

## Simple example

```csharp
public interface ILogger
{
    void Log(string message);
}

public class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine(message);
}

public class Service
{
    private readonly ILogger _logger;

    public Service(ILogger logger)
    {
        _logger = logger;
    }
}
```

## How it works

- `Service` does not create its own logger.
- The caller or DI container provides it.
- This makes the service more flexible and easier to test.

This is a classic way to follow inversion of control and dependency inversion principles.

## C++ comparison

C++ developers often do similar things with constructor injection or factory functions. The difference is that ASP.NET Core has a built-in DI container and a standard pattern for wiring services together.

## What you need to remember

Constructor injection is the most common approach in .NET. Keep dependencies explicit and prefer interfaces over concrete implementations.

## Where you'll see it in .NET

ASP.NET Core uses DI for controllers, services, logging, configuration, and database access.
