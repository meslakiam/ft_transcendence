# Lambda expressions

## What is it?

A lambda expression is an inline, anonymous method. It allows you to define a small function in place, usually as an argument to another method.

## Why does C# have it?

In C++, you often write function objects or pass a lambda to algorithms. In C#, lambdas are the standard way to express small operations for LINQ, events, delegates, and async workflows.

## Simple example

```csharp
var numbers = new[] { 1, 2, 3, 4 };
var evens = numbers.Where(n => n % 2 == 0).ToList();
```

## How it works

- `n => n % 2 == 0` is a lambda.
- `n` is the parameter.
- The expression after `=>` is the body.
- `Where` uses the lambda to decide which items to keep.

Lambdas may also have multiple parameters:

```csharp
var total = numbers.Sum((x, y) => x + y);
```

## C++ comparison

C++ lambdas are very similar:

```cpp
auto is_even = [](int n) { return n % 2 == 0; };
```

The core idea is the same: create a small callable inline. C# uses lambdas heavily in LINQ and task pipelines.

## What you need to remember

Lambdas are good for short behavior. If the logic is large or reused, a named method or local function is usually clearer.

## Where you'll see it in .NET

You will see lambdas in LINQ queries, Entity Framework Core filters, event subscriptions, and many asynchronous APIs.
