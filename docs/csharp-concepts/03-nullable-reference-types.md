# Nullable reference types

## What is it?

Nullable reference types are a C# feature that tells the compiler whether a reference type may be `null` or not. In C++ there is no direct equivalent in the same way; you usually just rely on pointer semantics and convention.

## Why does C# have it?

With reference types, `null` is a very common source of bugs. Without annotations, a method may accept a pointer-like object that can be null, and the compiler cannot warn you. Nullable reference types help you express intent and catch mistakes earlier.

## Simple example

```csharp
string name = "Alice";
string? middleName = null;

Console.WriteLine(name.Length);
Console.WriteLine(middleName?.Length ?? 0);
```

## How it works

- `string` means ?this reference cannot be null.?
- `string?` means ?this reference may be null.?
- The compiler warns if you dereference a nullable reference without checking it.
- `?.` is the null-conditional operator, which means ?only access the member if the object is not null.?

This is different from a C++ raw pointer, where nullability is possible but not expressed in the type system in a strong, checked way.

## C++ comparison

In C++ you often write:

```cpp
std::string* name = nullptr;
if (name != nullptr) {
    std::cout << name->length();
}
```

In C# the same idea is usually more explicit and safer:

```csharp
string? name = null;
Console.WriteLine(name?.Length ?? 0);
```

## What you need to remember

A reference type is not automatically nullable. `string` means non-nullable by default in modern C# when nullable context is enabled. Add `?` when a value may be absent.

## Where you'll see it in .NET

You will see this all over ASP.NET Core request models, configuration classes, and EF Core entity members when a value may be missing from the database or incoming request.
