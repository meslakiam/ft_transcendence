# Object boxing and unboxing

## What is it?

Boxing is the process of converting a value type like `int`, `bool`, or `char` into an `object` reference. Unboxing converts it back to the original value type.

## Why does C# have it?

In .NET, everything ultimately derives from `object`. This is similar in spirit to a common base type in C++, but not identical. Boxing is needed when a value type must be treated as a reference type, such as when stored in a collection of `object`.

## Simple example

```csharp
int number = 42;
object boxed = number;   // boxing
int unboxed = (int)boxed; // unboxing
```

## How it works

- The value type is stored in a small value form.
- Boxing wraps it in an object on the heap.
- The runtime then stores a reference to that object.
- Unboxing requires a cast back to the original type.

This means boxing creates extra memory traffic and CPU overhead. It is not free.

## C++ comparison

C++ does not have a built-in boxing mechanism. A value like `int` is just a value. If you want to store many different types in one container, you usually use polymorphism, templates, or a custom variant-like mechanism, which is different from .NET boxing.

## What you need to remember

Boxing is useful when interacting with `object`-based APIs, but it is expensive compared to working with the original value type. Prefer generics and strongly typed collections where possible.

## Where you'll see it in .NET

Older non-generic collections such as `ArrayList` store `object`, so boxing happens automatically for value types. Newer generic collections like `List<int>` do not box each `int`.
