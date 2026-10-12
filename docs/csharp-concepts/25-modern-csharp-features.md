# Modern C# features

## What is it?

Modern C# includes a set of language features that make code safer, cleaner, and more expressive. Examples include records, pattern matching, nullable reference types, switch expressions, and `async`/`await`.

## Why does C# have it?

The language evolved to address practical problems in real applications: null safety, less boilerplate, more expressive data models, and easier asynchronous code. This is not just syntax for syntax's sake; it is about making code easier to reason about and maintain.

## Simple example

```csharp
public record Person(string Name, int Age);

var person = new Person("Ada", 36);

var label = person switch
{
    { Age: >= 18 } => "adult",
    _ => "minor"
};
```

## How it works

Modern C# combines several ideas together:

- records reduce boilerplate for data-centric classes;
- nullable reference types make nullability explicit;
- pattern matching simplifies conditional logic;
- switch expressions provide a compact expression-based alternative;
- async/await and LINQ keep common operations readable.

A C++ developer will recognize the broad goals: less ceremony, safer code, and clearer intent.

## C++ comparison

C++ has also evolved, but the .NET platform and C# language features are designed around a managed runtime and a very large ecosystem. The result is a very coherent toolchain for enterprise apps, web apps, and cloud services.

## What you need to remember

Modern C# is about expressing intent clearly, reducing repeated boilerplate, and improving safety without losing performance or developer productivity.

## Where you'll see it in .NET

These features are used everywhere in ASP.NET Core, Entity Framework Core, desktop apps, and cloud services.
