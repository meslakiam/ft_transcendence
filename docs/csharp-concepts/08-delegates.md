# Delegates

## What is it?

A delegate is a type-safe function pointer. It represents a method that matches a specific signature.

## Why does C# have it?

C# has a strong type system, so method references should also be typed. Delegates let you pass methods around as values, just as function pointers or functors can be used in C++. This is essential for callbacks and event handling.

## Simple example

```csharp
public delegate void Notify(string message);

public class EmailSender
{
    public void Send(string message)
    {
        Console.WriteLine($"Email: {message}");
    }
}

Notify notify = new EmailSender().Send;
notify("Hello");
```

## How it works

- `Notify` defines the method signature.
- The delegate instance can point to any method with that signature.
- Calling the delegate executes the target method.

This makes callback logic very clean and type-safe.

## C++ comparison

C++ has function pointers and `std::function`:

```cpp
using Notify = std::function<void(std::string)>;
```

The idea is the same: store a callable object or function and invoke it later. C# delegates are more integrated with the language and runtime, especially for events.

## What you need to remember

Delegates are method references. They are foundational for event-driven code and callback patterns.

## Where you'll see it in .NET

`Action`, `Func`, and event handlers use delegates everywhere. They are central in UI frameworks, async APIs, and library hooks.
