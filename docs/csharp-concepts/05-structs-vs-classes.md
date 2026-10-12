# Structs vs classes

## What is it?

Both `struct` and `class` are user-defined types in C#, but they behave differently in memory and assignment semantics. A `struct` is a value type; a `class` is a reference type.

## Why does C# have it?

C# needs both value semantics and reference semantics. Small data types are often better as value types because copying them is cheap and predictable. Large object graphs are usually reference types, because they have identity and their lifetime is managed by the heap.

## Simple example

```csharp
public struct Point
{
    public int X { get; set; }
    public int Y { get; set; }
}

public class Person
{
    public string Name { get; set; } = "";
}
```

## How it works

```csharp
Point p1 = new Point();
Point p2 = p1; // copy the value

Person a = new Person();
Person b = a; // same object reference
```

- `Point` is stored as a value.
- Copying `p1` to `p2` creates a separate copy.
- `Person` is a reference type.
- `a` and `b` point to the same object instance.

This is conceptually similar to how C++ value types work vs pointer/reference semantics, but C# makes the distinction part of the type model.

## C++ comparison

C++ has `struct` and `class`, but their semantic difference is mostly about default access control. In C#, the major difference is not access control but value-vs-reference behavior.

## What you need to remember

Use `struct` for small, simple value-like data. Use `class` for objects that represent identity, stateful behavior, or larger object graphs.

## Where you'll see it in .NET

`DateTime`, `Guid`, and numeric types are often structs. ASP.NET Core controllers, services, and application models are usually classes.
