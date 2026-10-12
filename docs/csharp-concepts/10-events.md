# Events

## What is it?

An event is a specialized delegate that allows one object to notify other objects when something important happens. This is basically a publish/subscribe pattern.

## Why does C# have it?

A class should be able to expose notifications without allowing arbitrary code to invoke them. Events give you the safety of a delegate while controlling access. In C++ terms, this is conceptually similar to callbacks or signals, but with a cleaner model and tighter encapsulation.

## Simple example

```csharp
using System;

public class Button
{
    public event EventHandler? Clicked;

    public void Press()
    {
        Clicked?.Invoke(this, EventArgs.Empty);
    }
}

class Program
{
    static void Main()
    {
        Button button = new Button();

        button.Clicked += (sender, e) =>
            Console.WriteLine("Button pressed!"); // That's a lambda expression
        button.Press();
    }
}
```

## How it works

- `Clicked` is an event member.
- Other objects can subscribe using `+=`.
- Only the declaring type can invoke the event.
- The event can be used to notify listeners without exposing the delegate directly.
- `sender` is the sender of the notifier, our `sender` here is `this` means the object of the class Button itself.
- `e` extra information, here `EventArgs.Empty` means no extra informations.

This means external code cannot call `Clicked(...)` by accident. It can only subscribe or unsubscribe.

## C++ comparison

In C++, a callback is often stored in a function pointer or observer pattern object. The C# event system is similar, but it is more structured and safer because the event is encapsulated.

## What you need to remember

Use events when one object needs to notify many listeners without giving those listeners direct control over the internal state.

## Where you'll see it in .NET

Events are common in UI frameworks, background task monitors, and custom application-level notification systems.
```csharp
using System;

public class Button
{
    public event EventHandler? Clicked;

    public void Press()
    {
        Clicked?.Invoke(this, EventArgs.Empty);
    }
}

class Program
{
    static void Main()
    {
        Button button = new Button();

        // Subscribe to the event
        button.Clicked += (sender, e) =>
            Console.WriteLine("Button pressed!");

        Console.WriteLine("Press Enter to click the button.");
        Console.WriteLine("Press Escape to exit.");

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Escape)
                break;

            if (key.Key == ConsoleKey.Enter)
                button.Press();
        }
    }
}
```