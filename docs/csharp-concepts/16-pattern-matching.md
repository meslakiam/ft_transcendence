# Pattern matching

## What is it?

Pattern matching is a way to test whether an expression matches a pattern and, if so, extract useful information from it. It is a cleaner way to handle type checks and branching logic.

## Why does C# have it?

Traditional code often uses `if` chains and casts. Pattern matching makes the intent clearer and reduces the risk of missed checks. It is especially helpful when working with polymorphism, unions, and complex object shapes.

## Simple example

```csharp
object value = "hello";

if (value is string s)
{
    Console.WriteLine(s.ToUpper());
}
```

## How it works

- `value is string s` checks whether `value` is a `string`.
- If it is, it assigns the value to `s` and the `if` body runs.
- You can match on type, constant values, tuples, and records.

Pattern matching also works in `switch` expressions:

```csharp
var kind = value switch
{
    string s => s.Length,
    int i => i,
    _ => 0
};
```

## C++ comparison

C++ has `switch`, `dynamic_cast`, and type checks, but C# pattern matching is more expressive and easier to read for common type-based logic.

## What you need to remember

Pattern matching makes control flow clearer. It is especially useful when dealing with multiple possible types or object shapes.

## Where you'll see it in .NET

Pattern matching appears in switch expressions, deserialization logic, endpoint models, and many application-level type checks.
