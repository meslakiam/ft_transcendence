# Records

## What is it?

A record is a special kind of reference type designed for data modeling. It gives value-based equality by default, which means two records with the same data are considered equal.

## Why does C# have it?

A plain class often needs a lot of boilerplate to compare values. Records reduce that boilerplate and make data-centric types clearer. They are especially useful when the class is mostly about its data, not behavior.

## Simple example

```csharp
public record Person(string FirstName, string LastName);

var p1 = new Person("Ada", "Lovelace");
var p2 = new Person("Ada", "Lovelace");

Console.WriteLine(p1 == p2); // True
```

## How it works

- A record automatically generates equality members.
- The compiler compares the values of all primary constructor parameters.
- This is useful for DTOs, API payloads, and immutable data models.
- Records are often used with `with` expressions to create modified copies.

A C++ developer can think of this as ?a class with value semantics built in,? but with less manual code.

## C++ comparison

C++ does not have an exact built-in type like `record`. You would usually write custom equality operators and constructors manually. In C#, records make value semantics a first-class concept.

## What you need to remember

Use records for data containers and immutable value objects. Use classes when the object is more about behavior or identity.

## Where you'll see it in .NET

Records are common in API DTOs, configuration objects, event payloads, and minimal API models. They are very common in modern .NET code.
