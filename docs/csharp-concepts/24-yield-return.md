# yield return

## What is it?

`yield return` lets a method generate a sequence of values one at a time. It is a lazy iterator pattern.

## Why does C# have it?

Sometimes you do not want to build an entire collection in memory before returning it. `yield return` allows a method to produce items on demand and keep its state between iterations.

## Simple example

```csharp
public static IEnumerable<int> GetNumbers()
{
    for (int i = 1; i <= 5; i++)
    {
        yield return i;
    }
}
```

## How it works

- The method returns an `IEnumerable<int>`.
- Each `yield return` produces the next item.
- The caller can iterate over the sequence lazily.
- Execution resumes from where it left off when the next value is requested.

This is similar in spirit to streaming data or generator patterns, but built into the language.

## C++ comparison

C++ has generator-like patterns and custom iterators, but C# `yield return` is a straightforward, built-in lazy sequence mechanism.

## What you need to remember

`yield return` is great for lazy iteration, large streams, and sequences you do not want to materialize upfront.

## Where you'll see it in .NET

It is used in custom iterator methods, data pipelines, and many LINQ-like patterns.
