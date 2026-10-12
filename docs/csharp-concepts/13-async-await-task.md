# async, await, and Task

## What is it?

`async` and `await` are C# features for asynchronous programming. A `Task` represents work that may complete later, without blocking the calling thread.

## Why does C# have it?

A server or UI thread should not block just because a file, database, or HTTP call is slow. Async programming keeps the application responsive by letting the thread return to other work while waiting.

## Simple example

```csharp
public async Task<string> DownloadAsync()
{
    await Task.Delay(1000);
    return "done";
}

var result = await DownloadAsync();
```

## How it works

- `async` marks the method as asynchronous.
- `await` pauses execution until the awaited task finishes.
- The calling thread is free to do other work while the task runs.
- `Task<T>` means the operation will eventually produce a value.

This is a very common pattern in .NET server code and desktop apps.

## C++ comparison

C++ has futures and asynchronous tasks, but C# `async`/`await` is easier to read and is tightly integrated with the runtime and the thread pool.

## What you need to remember

`await` does not mean ?make work parallel in another thread immediately.? It means ?pause this method until the task completes, but do not block the thread.?

## Where you'll see it in .NET

You will see it in ASP.NET Core request handling, EF Core database calls, HTTP clients, and background workers.
