# LINQ

## What is it?

LINQ stands for Language Integrated Query. It is a set of features that let you query collections using C# syntax instead of writing manual loops and conditionals.

## Why does C# have it?

C# developers work with arrays, lists, XML, databases, and streams all the time. LINQ gives one consistent way to filter, project, order, and aggregate data. This is similar in spirit to algorithms in the C++ STL, but with a more integrated syntax.

## Simple example

```csharp
var names = new[] { "Ada", "Linus", "Grace" };
var result = names
    .Where(name => name.Length > 3)
    .OrderBy(name => name)
    .ToList();
```

## How it works

- `Where` filters the sequence.
- `OrderBy` sorts the filtered items.
- `ToList` materializes the result.
- The pipeline reads like a query expression.

The key is that LINQ works with `IEnumerable<T>`, which is a common abstraction for sequences in .NET.

## C++ comparison

C++ has STL algorithms:

```cpp
std::vector<std::string> names = {"Ada", "Linus", "Grace"};
std::sort(names.begin(), names.end());
```

The ideas overlap, but LINQ is more declarative and more naturally integrated with the language.

## What you need to remember

LINQ is not only for databases. It is a general tool for working with collections and sequences.

## Where you'll see it in .NET

LINQ is everywhere: EF Core queries, ASP.NET Core filtering, and data processing code.
