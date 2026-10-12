# Properties

## What is it?

A property is a special kind of member that looks like a variable from the outside, but internally it is implemented with methods. In C++ terms, it is closest to a private data member plus a getter/setter pair, but with cleaner syntax.

## Why does C# have it?

C# wants to support encapsulation naturally. A property lets a class expose a value while keeping the actual storage and validation logic hidden. This is the same idea as `private` data plus `getX()`/`setX()` in C++, but the syntax is more readable and easier to use.

## Simple example

```csharp
public class Person
{
    private string _name;

    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            if (value == null)
                throw new ArgumentNullException("value");
            _name = value;
        }
    }
}
```

## How it works

- `Name` is a property member.
- The `get` accessor runs when code reads `person.Name`.
- The `set` accessor runs when code writes `person.Name = "Ada"`.
- The actual data is stored in the private member `_name`.
- The class controls what values are valid and how data is exposed.

Important detail: `value` is a special variable that exists only inside the setter. It is automatically filled by the compiler with the right-hand side of the assignment. So in this line:

```csharp
person.Name = "Ada";
```

inside the setter, `value` is the string `"Ada"`.

This is the closest C++ equivalent to a setter parameter: the value that is being assigned is passed to the setter automatically.

Also, `nameof` is a convenience feature that gives you the name of a symbol as a string. For example, `nameof(Name)` produces `"Name"`. It is often used in error messages and reflection. In older C# code, developers often wrote the string manually instead of using `nameof`.

In C++ terms, a field is basically a data member. A property is not the data member itself; it is a controlled interface over that data. In other words, the class owns the storage, but the property decides how that storage is read and written.

## C++ comparison

In C++, the usual pattern is:

```cpp
class Person {
private:
    std::string name_;
public:
    const std::string& name() const { return name_; }
    void set_name(std::string value) { name_ = std::move(value); }
};
```

C# properties serve the same purpose but are more natural to read and use in client code:

```csharp
person.Name = "Ada";
Console.WriteLine(person.Name);
```

## What you need to remember

Use properties for public data that should be controlled. Use private members for storage. Keep validation and business rules inside the property or inside the class.

## Where you'll see it in .NET

In ASP.NET Core, model classes usually expose properties like `Id`, `Title`, `Email`, and `IsActive`. Model binding reads those properties from HTTP requests and maps them to class members.
