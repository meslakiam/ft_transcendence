# Garbage Collection

## What is it?

Garbage collection (GC) is a feature of .NET that automatically frees memory used by objects that your program can no longer access.

You don't need to manually free this memory. The .NET runtime manages it for you.

## Why does C# have it?

In languages like C++, you often manage dynamically allocated memory yourself using `new` and `delete`.

If you forget to free memory, your program may keep using more and more memory. If you free it incorrectly, you can cause serious bugs.

C# uses garbage collection to handle most memory cleanup automatically, making memory management easier and safer.

## Simple example

```csharp
byte[] buffer = new byte[1024 * 1024];

buffer = null;
```

- `new byte[1024 * 1024]` creates a byte array that uses approximately 1 MB of memory.
- `buffer` holds a reference to that array, meaning it lets you access the array.
- `buffer = null` removes that reference.
- If no other references can reach the array, it becomes eligible for garbage collection.

**Important:** The GC does not necessarily free the memory immediately. It decides when to collect unused objects.

## How does it work?

1. **Memory allocation:** When you create an object using `new`, .NET usually allocates memory for it on the managed heap.
2. **References:** Your variables and other objects can hold references to that object.
3. **Reachability:** The GC checks which objects can still be reached through references from active parts of your program.
4. **Garbage detection:** Objects that are no longer reachable are considered garbage.
5. **Memory cleanup:** During a garbage collection cycle, the GC reclaims memory occupied by those objects so it can be reused.

## C++ comparison

In C++, you often need to manage dynamically allocated memory manually or use tools such as smart pointers.

In C#, the GC automatically manages the memory of most objects.

For example:

**C++:**

```cpp
int* number = new int(42);

delete number;
```

**C#:**

```csharp
int[] numbers = new int[100];
```

In C#, you don't need to manually free the array's memory. Once it becomes unreachable, the GC can reclaim its memory.

## Does garbage collection clean up everything?

No. The GC manages memory, but it does not guarantee the immediate release of external resources such as open files, database connections, or sockets.

For these resources, use `IDisposable` and `using` when the type supports disposal.

For example:

```csharp
using var stream = new FileStream("data.txt", FileMode.Open);
```

The `using` statement ensures that the file stream is disposed of when its scope ends, rather than waiting for garbage collection.

## What you need to remember

- **Garbage Collector (GC):** Automatically manages and reclaims memory occupied by unreachable objects.
- **Managed heap:** The area of memory where .NET usually allocates objects.
- **Unreachable object:** An object that your program can no longer access through active references.
- **Garbage collection is not immediate:** The GC decides when to reclaim memory.
- **`IDisposable` and `using`:** Help release resources that require explicit cleanup.

## Where will you see it in .NET?

Garbage collection is built into the .NET runtime. It works in ASP.NET Core applications, desktop applications, and other managed .NET programs without requiring you to start it manually.