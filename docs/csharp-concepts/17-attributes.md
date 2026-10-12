# Attributes

## What is it?

Attributes are metadata attached to a type, member, method, parameter, or assembly. They add extra information that compilers, runtimes, or libraries can inspect.

## Why does C# have it?

C# needs a declarative way to describe additional information. Attributes allow frameworks to know things like: ?this method is obsolete,? ?this member should be serialized,? or ?this method is a test.?

## Simple example

```csharp
[Obsolete("Use NewMethod instead")]
public void OldMethod() { }
```

## How it works

- The compiler reads `[Obsolete(...)]`.
- It can issue warnings or errors based on it.
- Other frameworks can use reflection to inspect attributes at runtime.

Attributes are not code by themselves; they are metadata.

## C++ comparison

C++ has attributes too, but the .NET ecosystem uses attributes much more centrally for runtime metadata and framework integration.

## What you need to remember

Attributes are annotations for code. They are not the code itself. The runtime or framework decides what to do with them.

## Where you'll see it in .NET

ASP.NET Core, EF Core, JSON serialization, dependency injection, and unit testing all use attributes heavily.
