# Reflection

## What is it?

Reflection is the ability of a program to inspect metadata about types, methods, properties, and assemblies at runtime.

## Why does C# have it?

A program sometimes needs to discover types dynamically, load plugins, or inspect object metadata without knowing the concrete type in advance. This is especially useful for frameworks that work with user-defined classes or external components.

## Simple example

```csharp
var type = typeof(string);
Console.WriteLine(type.FullName);
Console.WriteLine(type.GetMethods().Length);
```

## How it works

- `typeof(string)` gives a `Type` object.
- That `Type` can reveal method names, properties, constructors, and more.
- Frameworks like serialization libraries and dependency injection containers often use reflection to discover members automatically.

This gives runtime flexibility, but it is slower than direct compiled calls.

## C++ comparison

C++ has RTTI, which gives some runtime type information, but C# reflection is more complete and more central to how the .NET runtime works.

## What you need to remember

Reflection is powerful and flexible, but it is slower and less type-safe than normal compile-time code. Use it when you really need runtime discovery.

## Where you'll see it in .NET

Dependency injection, serializers, validation frameworks, and ORMs all use reflection internally.
