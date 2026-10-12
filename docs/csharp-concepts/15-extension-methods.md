# Extension methods

## What is it?

An extension method lets you add a method to an existing type without modifying that type. This is similar to writing a helper function that feels like a member method.

## Why does C# have it?

You often want to add utility behavior to types you do not own, such as `string`, `DateTime`, or third-party library classes. C# lets you do that cleanly without inheritance or source modification.

## Simple example

```csharp
public static class StringExtensions
{
    public static bool IsNullOrEmpty(this string? value)
        => string.IsNullOrEmpty(value);
}

string name = "";
Console.WriteLine(name.IsNullOrEmpty());
```

## How it works

- The first parameter is marked with `this`.
- That parameter becomes the receiver of the method.
- The compiler translates `name.IsNullOrEmpty()` into a static method call.

This is a very helpful pattern for fluent APIs and helper namespaces.

## C++ comparison

C++ has free functions and helper utilities. Extension methods are similar in spirit, but they look and feel like instance methods when used from C# code.

## What you need to remember

Use extension methods for convenience and readability. Do not use them to hide important business logic or abuse the type system.

## Where you'll see it in .NET

The LINQ methods such as `Where`, `Select`, and `OrderBy` are classic examples of extension methods.
