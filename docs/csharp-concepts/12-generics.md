# Generics

## What is it?

Generics let you write a type-safe algorithm or container once, then reuse it with many different types. In C++ terms, this is closest to templates, but the C# model is more tightly integrated with the runtime and the type system.

## Why does C# have it?

Without generics, you often have to use `object` and cast manually, which is both unsafe and slower. Generics preserve type information at compile time and avoid unnecessary boxing.

## Simple example

```csharp
public class Box<T>
{
    public T Value { get; set; }
}

var intBox = new Box<int> { Value = 42 };
var stringBox = new Box<string> { Value = "hello" };
```

## How it works

- `T` is a type parameter.
- `Box<int>` and `Box<string>` are different closed generic types.
- The compiler validates assignments and method calls for each specialization.
- This avoids the need for runtime casts and boxing in many cases.

Generics are one of the biggest reasons .NET collections are fast and type-safe.

## C++ comparison

In C++:

```cpp
template <typename T>
class Box {
public:
    T value;
};
```

This is the same general idea: write one implementation that works for many types. In C#, generic constraints and runtime behavior are more explicit and easier to reason about in normal application code.

## What you need to remember

Use generics when a component should work with many types while keeping compile-time safety.

## Where you'll see it in .NET

`List<T>`, `Dictionary<TKey, TValue>`, EF Core generic repositories, and many service interfaces all rely on generics.
