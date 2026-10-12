# IEnumerable and collection interfaces

## What is it?

`IEnumerable<T>` is the core interface for a sequence of items that can be enumerated. It is the standard contract for many collection types in .NET.

## Why does C# have it?

A lot of code needs to work with a sequence of items without caring exactly which collection type it came from. This is the same general philosophy as iterators in C++: abstract the container behind a common interface.

## Simple example

```csharp
IEnumerable<int> numbers = new[] { 1, 2, 3 };

foreach (var n in numbers)
{
    Console.WriteLine(n);
}
```

## How it works

- `IEnumerable<T>` means ?this object can produce a sequence of `T`.?
- `foreach` uses the enumerator behind the scenes.
- More specific interfaces like `IList<T>`, `ICollection<T>`, and `IDictionary<TKey, TValue>` add features such as indexing, mutation, and lookup.

This lets algorithms and LINQ work across many collection implementations.

## C++ comparison

C++ uses iterators and container interfaces. The idea is similar, but C# standardizes this in a very strong and unified way via interfaces and generic types.

## What you need to remember

`IEnumerable<T>` is generally the read-only sequence contract. If you need mutation or indexed access, use something stronger like `IList<T>`.

## Where you'll see it in .NET

Most .NET collection APIs expose `IEnumerable<T>`, and LINQ works directly on it.
