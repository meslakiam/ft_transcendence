# Chapter 3 — Controlling Flow, Converting Types, and Handling Exceptions (5-min revision)

---

## 1. Operators by arity

| Arity | Shape | Examples |
|---|---|---|
| **Unary** | `operand op` or `op operand` | `x++`, `++x`, `typeof(int)`, `nameof(x)`, `sizeof(int)` |
| **Binary** | `a op b` | `+`, `-`, `*`, `/`, `%`, `&`, `\|`, `^` |
| **Ternary** | `a ? b : c` | the conditional operator — the only one |

```csharp
string result = x > 3 ? "Greater than 3" : "Less than or equal to 3";
```

The ternary is a one-expression `if`/`else`. Experienced devs reach for it because it is concise once you can read it.

---

## 2. `++` and `--`: postfix vs prefix

```csharp
int a = 3;
int b = a++;   // postfix: assign first, THEN increment  → a is 4, b is 3
int c = 3;
int d = ++c;   // prefix:  increment first, THEN assign  → c is 4, d is 4
```

⚠️ **Good practice: never combine `++`/`--` with `=` in one statement.** It is confusing enough that Swift *removed* the operators in version 3. Do the two operations as separate statements.

---

## 3. Binary arithmetic — `/` and `%`

```csharp
int e = 11, f = 3;
e / f  // 3  — integer division truncates
e % f  // 2  — modulo, the remainder

double g = 11.0;
g / f  // 3.6666666666666665
```

Rule: if **either** operand is a floating-point number, `/` returns a floating-point result. Two integers → integer result.

> 11 sweets, 3 friends → 3 each, 2 left over. The 2 is the modulus.

---

## 4. Assignment and null-related operators

```csharp
int p = 6;
p += 3;  p -= 3;  p *= 3;  p /= 3;   // shorthand for p = p + 3; etc.
```

| Operator | Name | Behavior |
|---|---|---|
| `?.` | null-conditional | If the object is `null`, return `null`; else return the member's value |
| `??` | null-coalescing | If the left is `null`, return the right; else do nothing |
| `??=` | null-coalescing assignment | If the left is `null`, **assign** the right; else do nothing |

```csharp
string? authorName = GetAuthorName();      // "Mark" or null
int maxLength = authorName?.Length ?? 30;  // 4 if "Mark", 30 if null
authorName ??= "unknown";                  // becomes "unknown" only if null
```

`?.` is what stops a `NullReferenceException` — without it you'd need a five-line `if`/`else`.

### C# 14: null-conditional **assignment**

New in C# 14 — assign to a property/field only if the containing instance exists:

```csharp
// Before:                          // C# 14:
if (customer is not null)           customer?.Age = newAge;
    customer.Age = newAge;
```

---

## 5. Logical vs conditional logical (short-circuiting)

On **`bool` operands**, `&` `|` `^` are logical operators:

| p | q | `p & q` | `p \| q` | `p ^ q` |
|---|---|---|---|---|
| true | true | true | true | **false** |
| true | false | false | true | true |
| false | false | false | false | false |

`^` (XOR) = true when **exactly one** side is true.

Doubling the symbol gives the **conditional / short-circuiting** version:

```csharp
p & DoStuff()    // DoStuff() ALWAYS runs
p && DoStuff()   // if p is false, DoStuff() is NEVER called
```

⚠️ Short-circuiting makes apps faster but introduces subtle bugs when you assume the function always runs. **Avoid `&&`/`||` with functions that have side effects.**

---

## 6. Bitwise and binary shift

⚠️ Same symbols, different job: on **integers**, `&` `|` `^` are **bitwise**; on **`bool`**, they are **logical**.

```
Expression | Decimal |   Binary
x          |      10 | 00001010
y          |       6 | 00000110
x & y      |       2 | 00000010
x | y      |      14 | 00001110
x ^ y      |      12 | 00001100
x << 3     |      80 | 01010000   ← same as x * 8, but faster
y >> 1     |       3 | 00000011   ← same as y / 2
```

Left-shift by *n* = multiply by 2ⁿ. Right-shift by *n* = divide by 2ⁿ. CPUs do bit-shifts faster than multiplication.

**Format codes used above:** `:B8` = binary padded to 8 digits · `,7` = right-align in 7 columns · `,-5` = left-align in 5 columns · `:X2` = 2-digit hex.

---

## 7. Miscellaneous operators

```csharp
int age = 50;
WriteLine($"The {nameof(age)} variable uses {sizeof(int)} bytes of memory.");
```

- `nameof` → the **short name** (no namespace) of a variable/type/member, as a `string`. Great for exception messages.
- `sizeof` → size in bytes. Technically needs `unsafe`, but the C#-aliased value types (`int`, `double`, …) are hardcoded constants by the compiler, so they don't.

How many operators here?

```csharp
char firstDigit = age.ToString()[0];
//              ^=  assignment   ^. member access   ^() invocation   ^[] indexer access
```

Four.

---

## 8. `if` — braces, guard clauses, pattern matching

**Always use braces.** A block (`{ }`) is a *compound statement*; a single statement without braces is also a legal *embedded statement* — but:

> The **#gotofail bug**: for 18 months after iOS 6 (Sept 2012), Apple's SSL code had a brace-less `if` that accidentally skipped a critical check. Anyone using Safari to reach their bank was not properly secure.

⚠️ Code without braces is **not** more efficient — just harder to read and more dangerous.

### Guard clauses / early return

```csharp
// Traditional (else)                  // Guard clause (no else)
if (score >= 50) return "Pass";        if (score < 50) return "Fail";
else             return "Fail";        return "Pass";
```

Benefits: less nesting, edge cases exit early, the "happy path" stays flat and prominent. Ubiquitous in ASP.NET Core:

```csharp
if (order == null)      return BadRequest();
if (!order.IsValid())   return UnprocessableEntity();
_orderService.Save(order);
return Ok();
```

> **Good practice: if you see an `else`, try refactoring to a guard clause.**

### Pattern matching with `is` (C# 7+)

```csharp
object o = 3;
if (o is int i)   // does TWO things: type-checks o, and assigns to i if true
{
    WriteLine($"{i} x {j} = {i * j}");
}
```

Safer than using `o` directly, because `i` is guaranteed to be an `int`.

---

## 9. `switch` statement and `switch` expression

Unlike `if`, every `case` compares against **one single expression**. Each section must end with `break`, `goto case`, `goto label`, `return`, or have **no statements at all** (fall-through grouping).

```csharp
int number = Random.Shared.Next(minValue: 1, maxValue: 7); // lower incl., upper EXCL.
switch (number)
{
    case 1: WriteLine("One");           break;
    case 2: WriteLine("Two");           goto case 1;
    case 3:                                            // multiple case section:
    case 4: WriteLine("Three or four"); goto case 1;   // no statements = falls through
    case 5: goto A_label;
    default: WriteLine("Default");      break;
}
A_label: WriteLine("After A_label");
```

> `Random.Shared` (since .NET 6) is **thread-safe**; `new Random()` is not.

### Pattern matching with `switch`

`case` values can be **patterns**, not just literals, and `when` adds extra filtering:

```csharp
case Cat fourLeggedCat when fourLeggedCat.Legs == 4:  // type + when
case Cat { Legs: 4 } fourLeggedCat:                    // same, property pattern
```

⚠️ **Always put `default` last.** The compiler *accepts* it in the middle and silently moves it to the end — but readers won't expect that.

### `switch` expression (C# 8+)

Same intent, far less typing, when every branch sets one value. Drops `case` and `break`, uses a lambda `=>`, and `_` (a **discard**) replaces `default`:

```csharp
message = animal switch
{
    Cat fourLeggedCat when fourLeggedCat.Legs == 4
        => $"The cat named {fourLeggedCat.Name} has four legs.",
    Cat cat            => $"The cat is named {cat.Name}.",
    Spider s when s.IsVenomous => $"The {s.Name} spider is venomous. Run!",
    null               => "The animal is null.",
    _                  => $"{animal.Name} is a {animal.GetType().Name}.",  // ← trailing comma is legal
};
```

**Trailing commas** are allowed after the last item (arrays, collection initializers, enums, anonymous objects, switch expressions) so you can reorder lines without fixing up commas.

---

## 10. Iteration statements

| Statement | Condition checked | Use for |
|---|---|---|
| `while` | **top** of block | loop while a Boolean is true |
| `do…while` | **bottom** of block | same, but body **always runs at least once** |
| `for` | top, with initializer + iterator | counter-driven loops |
| `foreach` | n/a | every item in a sequence |

```csharp
int x = 0;
while (x < 10) { WriteLine(x); x++; }

do { Write("Enter your password: "); password = ReadLine(); }
while (password != actualPassword);

for (int y = 0; y <= 10; y += 3) { WriteLine(y); }  // 0, 3, 6, 9
```

All three parts of `for` are **optional** — `for ( ; ; ) ;` compiles and loops forever.

### How `foreach` works internally

`foreach` works on any type that follows these rules (the `IEnumerable`/`IEnumerable<T>` interfaces formalize them, but the compiler does **not** require them):

- a method `GetEnumerator()` that returns an object,
- that object has a property `Current` and a method `MoveNext()`,
- `MoveNext()` updates `Current` and returns `true` while items remain.

The compiler rewrites it roughly as:

```csharp
IEnumerator e = names.GetEnumerator();
while (e.MoveNext())
{
    string name = (string)e.Current;  // Current is READ-ONLY
}
```

⚠️ That read-only `Current` is why **you cannot modify the loop variable's item** inside `foreach`. Modifying the sequence itself (adding/removing) during iteration throws.

> If it's an **array** rather than a collection, the compiler is smart enough to skip `IEnumerable<T>` and emit a plain `for` loop over `.Length` — slightly more efficient.

---

## 11. Arrays

```csharp
string[] names = new string[4];              // fixed size, decided at allocation
names[0] = "Kate"; /* … */
string[] names2 = { "Kate", "Jack", "Rebecca", "Tom" };  // initializer syntax
```

Indexes are **zero-based**, so the last index is `Length - 1`.

> Do not assume all arrays count from zero. `szArray` (single-dimensional, zero-indexed, the normal `[]` syntax) is the common one, but .NET also has `mdArray`, which need not have a lower bound of zero. Rare — but know it exists.

### Multi-dimensional vs jagged

```csharp
string[,] grid1 =                     // rectangular grid — every row same width
{
    { "Alpha", "Beta", "Gamma", "Delta" },
    { "Anne",  "Ben",  "Charlie", "Doug" },
};

string[][] jagged =                   // array of arrays — rows can differ in length
[
    [ "Alpha", "Beta", "Gamma" ],     // C# 12 collection expressions
    [ "Anne", "Ben", "Charlie", "Doug" ],
];
```

Bounds: `grid1.GetLowerBound(0)` / `GetUpperBound(0)` for the 1st dimension, `(1)` for the 2nd. For jagged, ask each inner array: `jagged[row].GetUpperBound(0)`.

⚠️ `new string[3,4]` specifies **lengths, not upper bounds** — 3 items (upper bound 2) × 4 items (upper bound 3). You must supply a value for every cell of a multi-dimensional initializer; use `string.Empty` or declare it `string?[,]` for gaps.

| Type of array | Syntax |
|---|---|
| One dimension | `string[]` |
| Two dimensions | `string[,]` |
| Three dimensions | `string[,,]` |
| Two-dimensional **jagged** | `string[][]` |
| Three-dimensional jagged | `string[][][]` |

> **Good practice:** if you don't need to add/remove items dynamically, prefer an array over `List<T>` — arrays use memory more efficiently and store items contiguously.

### List pattern matching (C# 11+)

Works on any type with a public `Length`/`Count` and an `int`/`System.Index` indexer.

| Pattern | Matches |
|---|---|
| `[]` | an empty array/collection |
| `[..]` | **any** number of items, including zero |
| `[_]` | any single item |
| `[var item1]` | any single item, usable as `item1` |
| `[7, 2]` | exactly two items, those values, that order |
| `[_, _, _]` | any three items |
| `[var first, .., var last]` | two or more items; binds first and last |
| `[.., var last]` | one or more items; binds the last |

⚠️ **Order matters — most specific first**, or the general pattern shadows the specific one and the compiler flags it as unreachable.

```csharp
static string CheckSwitch(int[] values) => values switch
{
    [] => "Empty array",
    [1, 2, _, 10] => "Contains 1, 2, any single number, 10.",
    [1, 2, .., 10] => "Contains 1, 2, any range including empty, 10.",
    [1, 2] => "Contains 1 then 2.",
    [2, .. int[] others] => $"Starts with 2, then {others.Length} more numbers.",
    [..] => "Any items in any order.",
};
```

**Inline arrays** (C# 12) are an advanced perf feature used by the .NET runtime team — you benefit from them without writing them.

---

## 12. Casting and converting

| | Meaning |
|---|---|
| **Implicit** | Automatic and safe — no information can be lost (`int` → `double`) |
| **Explicit** | Manual via the cast operator `(type)` — may lose data; you accept the risk |

```csharp
int a = 10;
double b = a;        // implicit, safe

double c = 9.8;
int d = c;           // ERROR CS0266: cannot implicitly convert
int d = (int)c;      // 9 — the .8 is TRIMMED, silently
```

### Overflow when narrowing

```csharp
long e = long.MaxValue;  int f = (int)e;  // f is -1
e = 5_000_000_000;       f = (int)e;      // f is 705,032,704
```

Casting wide → narrow **truncates the most significant bits** and keeps the LSBs. `long.MaxValue` gives `-1` because negative numbers use the first bit as the sign flag, and `-1` is all-ones in binary:

```
 2147483647  01111111111111111111111111111111   ← positives start with 0
          0  00000000000000000000000000000000
         -1  11111111111111111111111111111111   ← negatives start with 1
-2147483648  10000000000000000000000000000000
```

### `System.Convert`

Casting only works between *similar* types (whole numbers, or a class and its subclasses) — you cannot cast a `long` to a `string`. `System.Convert` can, and handles all number types, `bool`, `string`, and dates.

```csharp
using static System.Convert;
double g = 9.8;
int h = ToInt32(g);  // 10  — ROUNDS, not trims
```

Two differences from casting: **converting rounds** (casting trims) and **converting throws on overflow** (casting silently wraps).

### Banker's rounding ⚠️

C# does **not** use the primary-school rule. `ToInt32` / `Math.Round` default to:

- decimal part **< .5** → toward zero
- decimal part **> .5** → away from zero
- decimal part **exactly .5** → away from zero if the whole part is **odd**, toward zero if **even**

So `9.5 → 10`, but `10.5 → 10`. And `11.5 → 12`, but `12.5 → 12`.

This is **Banker's rounding**, preferred because alternating removes statistical bias. (JavaScript uses the primary-school rule — hence cross-language bugs.) Override it:

```csharp
Math.Round(value: n, digits: 0, mode: MidpointRounding.AwayFromZero);
```

.NET names the modes `AwayFromZero`, `ToZero`, `ToEven`, `ToPositiveInfinity`, `ToNegativeInfinity` — deliberately avoiding "up"/"down", which are meaningless for negative numbers.

> **Good practice: check the rounding rules of every language you use.**

### To/from `string`

Every type inherits `ToString()` from `System.Object`. Passing an object to `WriteLine` calls it implicitly — but calling it explicitly **avoids a boxing operation**, which matters in Unity game dev (GC pressure).

**Base64** — safe transport of binary data as text, via `Convert.ToBase64String` / `FromBase64String`. Because `+` and `/` are problematic in URLs, .NET 9 added the **`Base64Url`** class:

```csharp
string encoded = Base64Url.EncodeToString(bytes);
```

### `Parse` vs `TryParse`

```csharp
int friends = int.Parse("27");
DateTime birthday = DateTime.Parse("4 June 1980");  // culture-sensitive!
int count = int.Parse("abc");   // 💥 FormatException
```

`TryParse` returns a `bool` and uses `out` instead of throwing — **exceptions are relatively expensive, so avoid them where you can**:

```csharp
if (int.TryParse(input, out int count))
    WriteLine($"There are {count} eggs.");
else
    WriteLine("I could not parse the input.");
```

**The `Try` naming convention:** for any `Something` returning type `T`, `TrySomething` returns `bool` and moves the result to an `out` parameter.

```csharp
bool success = Uri.TryCreate("https://localhost:5000/api/customers",
                             UriKind.Absolute, out Uri serviceUrl);
```

---

## 13. Handling exceptions

.NET uses exceptions rather than error codes — richer, and designed purely for failure reporting. When one is thrown, the thread suspends and the runtime walks **up the call stack** looking for a `try`/`catch`. Unhandled in a console app → message + stack trace, then terminate. That's *better* than continuing in a corrupt state.

```csharp
try
{
    int age = int.Parse(input!);   // ! = null-forgiving operator, silences the
}                                  //     compiler warning; NO effect at runtime
catch (OverflowException)          // most specific first
{
    WriteLine("Your age is valid but too big or too small.");
}
catch (FormatException)
{
    WriteLine("The age you entered is not a valid number format.");
}
catch (Exception ex)               // most general last
{
    WriteLine($"{ex.GetType()} says {ex.Message}");
}
```

⚠️ Order follows the **inheritance hierarchy** — specific to general. Get it wrong and the compiler errors.

### Catch filters — `when`

```csharp
catch (FormatException) when (amount.Contains('$'))
{
    WriteLine("Amounts cannot use the dollar sign!");
}
catch (FormatException)
{
    WriteLine("Amounts must only contain digits!");
}
```

> `string.Contains` has both a `string` and a `char` overload — use single quotes (`'$'`) for one character; it's more efficient.

### Good practice

- ⚠️ **Never use an empty `catch { }` in production** — it swallows exceptions and hides problems. At minimum log it, or rethrow.
- **Avoid over-catching.** Let exceptions propagate to a level that knows enough context to actually decide what to do.
- Prefer preventing the exception (`if` checks, `TryParse`) over catching it.

> .NET 9+ reimplemented exception handling on the **NativeAOT** model — 2–4× faster in the team's benchmarks.

---

## 14. `checked` and `unchecked`

These are **two different things**, easy to confuse:

| | When | Does |
|---|---|---|
| `checked` | **runtime** | Throws `OverflowException` instead of silently wrapping |
| `unchecked` | **compile time** | Switches **off** the compiler's overflow error for constants |

By default C# is **unchecked at runtime** — for performance.

```csharp
int x = int.MaxValue - 1;
x++;  // 2147483647
x++;  // -2147483648  ← silently wraps around!
```

```csharp
checked
{
    int x = int.MaxValue - 1;
    x++; x++;   // 💥 System.OverflowException
}
```

```csharp
int y = int.MaxValue + 1;   // compiler ERROR — it can see this overflows
unchecked
{
    int y = int.MaxValue + 1;   // compiles; y is -2147483648
}
```

Wrap `checked` in a `try`/`catch (OverflowException)` to report it nicely.

---

## 15. What's actually in this folder

Six console projects in `Chapter03.slnx`. All six build clean. The style throughout: each book section lives in a `#region` with the body **commented out**, so you can uncomment one at a time and re-run.

### `Operators/`
All of section 1–7 in regions. Notable divergences from the book:

- The truth tables and the bitwise table are rendered with **Spectre.Console `Table`** instead of aligned `WriteLine` format strings.
- `<PublishAot>true</PublishAot>` is set in the `.csproj` — the only project here that does.
- `sizeof(int)` is reported in **bits** too, computed as `4 << 3` — using the shift operator to multiply by 8, which is the section's own lesson applied.
- The `Customer` class with `customer?.Age = newAge;` (the C# 14 null-conditional assignment) is preserved in the trailing comment block, along with `GetAuthorName()` and `DoStuff()`.

> ⚠️ In the unary region, the second pair reads `int c = 3; int d = a++;` — that increments **`a`**, not `c`. It should be `int d = ++c;` to show the prefix operator. As written, both lines demo postfix on the same variable. Similarly the AND table's second row is `{q & q}` twice; the first should be `{q & p}`.

### `SelectStatements/`
`Program.cs` covers `if`, guard clauses, `is` pattern matching, `switch` with `goto`, and both the switch statement *and* switch expression over the animal array.

`Animal.cs` defines the hierarchy in a `namespace SelectStatements;` — hence the `using SelectStatements;` at the top of `Program.cs`. Two deliberate changes from the book: **`Spider` is renamed `Snake`**, and `Name` is declared **`public required string Name;`** instead of `public string? Name;`. `required` forces every object initializer to set `Name`, which is why the two build warnings are only about `IsDomestic`/`IsVenomous` (CS0649, never assigned — true, because the code that assigns them is commented out).

The book's password `if` is upgraded to read from `ReadLine() ?? ""` rather than a hardcoded string.

`ToWrite.txt` is a scratch file holding the two syntax variants worth memorizing — `case Cat { Legs: 4 }` vs the `when` form, and `goto case 1;` / `A_label:`.

### `IterationStatements/`
`while`, `do`, `for`, `foreach`. The `do` loop **completes the book's optional challenge** — it tracks a `fails` counter and gives up after three attempts instead of looping forever.

> Note the `.csproj` here writes `<Using Include="System.Console" static="true"/>` with a **lowercase `static`**. It still works — MSBuild attribute *names* are case-insensitive. Confirmed in `obj/Debug/net10.0/IterationStatements.GlobalUsings.g.cs`, which contains `global using static System.Console;`. (Contrast with Chapter 2's misspelled `System.Treading`, which silently did nothing — that was a *value*, not an attribute name.)

### `Arrays/`
Single-dimensional, multi-dimensional, jagged, and the list-pattern `CheckSwitch` (the only region left uncommented). The grid and jagged array are rendered as Spectre tables — the jagged one **nests a `Table` inside a cell** per row, so each row's differing width is visible at a glance. Jagged uses the **C# 12 collection expression** form (`[ [...], [...] ]`), not the book's legacy `new[] { }`.

`main.c` is a stray C file with an empty `main` sitting in the project folder — ignored by the C# build.

### `CastingConverting/`
Implicit/explicit casts, the signed-binary table, `long`→`int` truncation, `System.Convert`, the Banker's-rounding grid, `Math.Round` with `MidpointRounding.AwayFromZero`, `ToString`, Base64, `Parse`/`TryParse`. Only two statements actually run: the `doubles` array declaration (which produces no output on its own) and the final `Uri.TryCreate`.

> The two `using` directives sit at the **top and middle** of the file (`System.Globalization`, then `using static System.Convert;` further down). That is only legal because everything between them is commented out — using directives must precede all statements in a top-level program.

### `HandlingExceptions/`
The full catch ladder, catch filters with `when`, and `checked`/`unchecked`. The `checked` version is improved on the book's: it puts `checked { x++; }` **inside the loop** with its own `try`, so it catches and reports the overflow **on every iteration** instead of stopping at the first one.

> ⚠️ The live statement at the bottom of the file is `for (;;);` — which is **exercise question 8**. It compiles (all three `for` parts are optional) and hangs forever. Ctrl+C to exit.

---

## 16. Practicing and exploring

- **Result types vs throwing exceptions** (optional online section): https://github.com/markjprice/cs14net10/blob/main/docs/ch03-result-types.md
- **List patterns:** https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns#list-patterns
- **`Math.Round`:** https://learn.microsoft.com/en-us/dotnet/api/system.math.round
- **Date/time format specifiers:** https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-date-and-time-format-strings#table-of-format-specifiers
- **Base64Url:** https://base64.guru/standards/base64url
- **Null-conditional assignment design:** https://github.com/dotnet/csharplang/discussions/8676
- Chapter links: https://github.com/markjprice/cs14net10/blob/main/docs/book-links.md#chapter-3--controlling-flow-converting-types-and-handling-exceptions

**Exercises still to do:** `Exercise_LoopsAndOverflow` (what happens with `byte i` vs `int max = 500`?), `Exercise_FizzBuzz`, `Exercise_Exceptions`, `Exercise_Operators`.

---

## 17. Self-check questions

1. What happens when you divide an `int` by 0? What about a `double` by 0?
2. What happens when you overflow an `int` — and what are the *two* keywords that change that behavior, and at which stage does each apply?
3. What's the difference between `x = y++;` and `x = ++y;`?
4. What's the difference between `break`, `continue`, and `return` inside a loop?
5. What are the three parts of a `for` statement — and which are required?
6. Does `for ( ; ; ) ;` compile?
7. What's the difference between `=` and `==`?
8. What does `_` represent in a switch expression?
9. What interface must a type "implement" to be used with `foreach` — and does the compiler actually require it?
10. When are `&` and `|` bitwise, and when are they logical?
11. Why does casting `long.MaxValue` to an `int` give `-1`?
12. `ToInt32(9.5)` is 10 but `ToInt32(10.5)` is 10. Why?
13. What's the difference between casting and converting when the value overflows?
14. In what order must `catch` blocks appear, and why?
15. What does the `!` null-forgiving operator do at runtime?

> **Operators quiz** — what are `x` and `y` after each?
> `x = 3; y = 2 + ++x;` · `x = 3 << 2; y = 10 >> 1;` · `x = 10 & 8; y = 10 | 7;`
