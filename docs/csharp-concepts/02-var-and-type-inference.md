# var and type inference

## What is it?

`var` is a local variable declaration that tells the compiler: ?infer the type from the initializer.? In C++ terms, this is closest to `auto`, but it is used only for local variables in C#.

## Why does C# have it?

C# is strongly typed, but some types are obvious. Writing them repeatedly adds noise. `var` keeps code shorter while preserving type safety. The compiler still checks the type. It does not become dynamic.

## Simple example

```csharp
var message = "Hello";
var count = 42;
var numbers = new[] { 1, 2, 3 };
```

## How it works

- The compiler reads the initializer.
- It infers the type from the right-hand side.
- `message` becomes `string`.
- `count` becomes `int`.
- `numbers` becomes `int[]`.

This means the variable is still strongly typed. The compiler knows the exact type. `var` is just syntax sugar for the developer.

## C++ comparison

C++:

```cpp
auto message = std::string("Hello");
auto count = 42;
```

C#:

```csharp
var message = "Hello";
var count = 42;
```

The idea is the same: let the compiler deduce the type. However, in C# you cannot use `var` for every declaration, only for local variables with an initializer.

## What you need to remember

Use `var` when the type is clear and the code stays readable. Do not use it when the type is unclear or the code becomes harder to understand.

## Where you'll see it in .NET

`var` is common in LINQ, Entity Framework Core, and ASP.NET Core code, especially when dealing with query results, service objects, and local variables.
