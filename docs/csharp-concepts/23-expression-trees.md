# Expression trees

## What is it?

Expression trees represent executable code as a tree of data. They can be inspected, transformed, or translated before execution.

## Why does C# have it?

Some frameworks need to reason about a query before it runs. For example, LINQ providers like EF Core need to inspect the expression tree and translate it into SQL or another query language.

## Simple example

```csharp
using System.Linq.Expressions;

Expression<Func<int, bool>> expr = x => x > 5;
Console.WriteLine(expr);
```

## How it works

- The compiler builds an expression tree instead of executing the lambda immediately.
- The runtime can inspect the tree of nodes.
- A provider can translate that tree into SQL or another form.

This is very different from simply executing a delegate.

## C++ comparison

C++ has some metaprogramming and compile-time expression machinery, but expression trees are a very specific feature of .NET used to inspect and transform queries.

## What you need to remember

Expression trees are for representing code as data. They are especially important for LINQ providers and deferred query translation.

## Where you'll see it in .NET

EF Core, `IQueryable`, and LINQ provider implementations heavily rely on expression trees.
