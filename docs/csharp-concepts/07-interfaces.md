# Interfaces

## What is it?

An interface is a contract. It defines a set of members that implementing types must provide. This is analogous to an abstract base class with no implementation, but interfaces are more flexible because a type can implement multiple interfaces.

## Why does C# have it?

C# encourages loose coupling. If code depends on an interface instead of a concrete class, it can work with any implementation that satisfies the contract. This is similar to the C++ idea of abstract base classes and virtual functions, but more common and easier to compose.

## Simple example

```csharp
public interface IShape
{
    double Area { get; }
}

public class Circle : IShape
{
    public double Radius { get; }

    public Circle(double radius) => Radius = radius;

    public double Area => Math.PI * Radius * Radius;
}
```

## How it works

- `IShape` declares the required member(s).
- `Circle` implements the interface.
- A method can accept `IShape` and work with any object that implements it.

This gives runtime polymorphism without forcing a class hierarchy.

## C++ comparison

In C++, the closest concept is a pure abstract base class:

```cpp
struct IShape {
    virtual double area() const = 0;
};
```

C# interfaces are similar in purpose, but they are lighter and easier to implement across unrelated class hierarchies.

## What you need to remember

Interfaces define capability, not data layout. They are a powerful way to reduce coupling and improve testability.

## Where you'll see it in .NET

ASP.NET Core uses interfaces everywhere: logging services, repositories, application services, and dependency injection registrations.
