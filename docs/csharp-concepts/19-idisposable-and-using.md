# IDisposable and `using`

## What is it?

`IDisposable` is an interface that allows an object to define how its resources should be cleaned up.

`using` makes C# clean up those resources automatically when you're done using the object.

## Why does C# have it?

Some objects use resources such as files, database connections, and network connections. These resources should be released when they are no longer needed.

The garbage collector cleans up memory, but it does not guarantee that these resources will be released immediately. That's why C# provides `IDisposable` and `using`.

## Example 1: Using `FileStream`

```csharp
using var stream = new FileStream("data.txt", FileMode.Open);

// Use the file here
```

- `FileStream` opens a file so your program can work with it.
- `using` ensures that the file is closed when the variable's scope ends.
- You don't need to call `stream.Dispose()` yourself.

## Example 2: Creating your own `IDisposable` class

You can implement `IDisposable` in your own class when it needs to release resources.

```csharp
using System;

class MyResource : IDisposable
{
    public MyResource()
    {
        Console.WriteLine("Resource created");
    }

    public void DoWork()
    {
        Console.WriteLine("Working...");
    }

    public void Dispose()
    {
        Console.WriteLine("Resource cleaned up");
    }
}

class Program
{
    static void Main()
    {
        using (MyResource resource = new MyResource())
        {
            resource.DoWork();
        }

        Console.WriteLine("Outside using");
    }
}
```

**Output:**

```text
Resource created
Working...
Resource cleaned up
Outside using
```

### How does it work?

1. `MyResource` implements `IDisposable`, so it must provide a `Dispose()` method.
2. `new MyResource()` creates the object.
3. `resource.DoWork()` uses the object.
4. When execution leaves the `using` block, C# automatically calls `resource.Dispose()`.
5. The program continues executing outside the block.

In this example, `Dispose()` only prints a message. In a real class, it would release resources that need explicit cleanup.

## Remember

- `IDisposable` defines how an object can clean up its resources.
- `Dispose()` performs the cleanup.
- `using` calls `Dispose()` automatically when the scope ends.
- Cleanup still happens if an exception occurs inside the `using` block.
// Use the file here
```

- `FileStream` opens a file so your program can work with it.
- `using` ensures that the file is closed when the variable's scope ends.
- You don't need to call `stream.Dispose()` yourself.

## Remember

- `IDisposable` defines how an object can clean up its resources.
- `using` ensures that cleanup happens automatically at the end of the scope.

## How it works

- A type implementing `IDisposable` exposes a `Dispose()` method.
- The `using` statement ensures that `Dispose()` is called at the end of the block.
- This helps prevent resource leaks and keeps system resources under control.

## C++ comparison

C++ has RAII: resource cleanup is tied to object lifetime. The C# `using` pattern provides a similar idea for managed code, especially around disposable objects.

## What you need to remember

Use `using` for objects that wrap resources or require cleanup. Do not rely on the garbage collector for unmanaged resources.

## Where you'll see it in .NET

File streams, database contexts, HTTP clients, and EF Core contexts frequently use `IDisposable` and `using`.
