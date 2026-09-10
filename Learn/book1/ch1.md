# Chapter 1 — Hello, C#! Welcome, .NET! (5-min revision)

---

## 1. Terminology: modern vs legacy .NET

| Term | Means |
|---|---|
| **Modern .NET** | .NET 10 and its predecessors (.NET 5–9) that derive from **.NET Core** |
| **Legacy .NET** | .NET Framework, Mono, Xamarin, .NET Standard |

Modern .NET is the **unification** of all those legacy platforms.

---

## 2. Code editors

| Editor | Platforms | Notes |
|---|---|---|
| **Visual Studio** (2026 = v18) | Windows only | Most popular for .NET, esp. beginners. Community Edition is free. VS **for Mac is dead** (EOL Aug 2024). |
| **VS Code** | Windows, macOS, Linux, ARM | Lightweight, cross-platform, >75% of all devs use it. Needs **C# Dev Kit** extension. |
| **Rider** (JetBrains) | Win/macOS/Linux | Free for non-commercial use since Oct 2024. Popular with experienced devs. |
| **GitHub Codespaces** | Browser | VS Code in the cloud, has a license cost. |

Key idea: **all editors are just GUIs over plain text files** (`.csproj` + `.cs`). Ultimately the `dotnet` CLI compiles them into a `.dll` / `.exe`.

---

## 3. Useful VS Code extension commands

```bash
code --list-extensions
code --install-extension ms-dotnettools.csdevkit
code --uninstall-extension <extension-id>
```

Main extension: **C# Dev Kit** (`ms-dotnettools.csdevkit`) — bundles the `C#` extension (Roslyn-powered IntelliSense).

---

## 4. .NET support: LTS vs STS

| Type | Support length |
|---|---|
| **LTS** (Long-Term Support) | 3 years after GA (or 1 year after next LTS, whichever is longer) |
| **STS** (Standard-Term Support) | **24 months** after GA (extended from 18 in Sept 2025) |
| **Preview** | Not supported (except "Go Live" RCs) |

⚠️ **No quality difference** between LTS and STS. The *only* difference is how long Microsoft supports it.

- .NET 10 = **LTS** (Nov 2025 → Nov 2028)
- .NET 11 = STS, .NET 12 = LTS (Nov 2027)
- You must install **monthly patches** (Patch Tuesday, 2nd Tuesday) to keep support.

---

## 5. .NET support phases

`Preview` → `Go Live` → **`Active`** (bug + security fixes) → **`Maintenance`** (security fixes only, last 6 months) → **`EOL`**

For .NET 10: Active Nov 2025–May 2028, Maintenance May 2028–Nov 2028, EOL Nov 2028.

---

## 6. Runtime vs SDK

- **.NET Runtime** = minimum needed to *run* an app.
- **.NET SDK** = Runtime + compilers + tools, needed to *build*.

**Versioning:**
- Runtime uses **semantic versioning**: `major.minor.patch` (10.0.1)
- SDK does **not**: 3rd number starts at `100`; 1st digit = minor bumps, last 2 digits = patch bumps.

| Change | Runtime | SDK |
|---|---|---|
| Initial release | 10.0.0 | 10.0.100 |
| SDK bug fix | 10.0.0 | 10.0.101 |
| Runtime + SDK bug fix | 10.0.1 | 10.0.102 |
| SDK new feature | 10.0.1 | 10.0.200 |

---

## 7. Listing installed versions

```bash
dotnet --list-sdks
dotnet --list-runtimes
dotnet --info
```

Newer SDKs can build **older** target frameworks → it is safe to delete old SDKs once you install a newer one.

---

## 8. How C# and .NET relate (two-step compilation)

```
C# source  --[Roslyn compiler]-->  IL code in an assembly (.dll/.exe)
IL code    --[CoreCLR + JIT]---->  native CPU instructions  --> executed
```

- **CIL / IL** = Common Intermediate Language.
- **CLR / CoreCLR** = the .NET virtual machine that loads IL.
- **JIT** = Just-In-Time compilation, happens at runtime.
- **AOT** (Ahead-Of-Time) is the alternative (Chapter 7).

Why two steps? The **same IL runs everywhere** — only step 2 is OS/CPU specific.

Other languages compiling to IL: **F#**, **Visual Basic**. (99% of .NET devs use C#, 7% VB, 3% F#.)

> You can build .NET projects without C#, but **C# can only build for .NET**.

---

## 9. Compiler-generated folders

| Folder | Contains |
|---|---|
| `obj` | One compiled object file per source file (not yet linked) |
| `bin` | The final binary executable / class library |

- Safe to delete — they're recreated on next build.
- `dotnet clean` (CLI) = **Build | Clean Solution** (Visual Studio).
- Files with **`.g.`** in the name are **generated** — never edit them.

---

## 10. Top-level programs

Modern template (`Program.cs` in .NET 6+):

```csharp
Console.WriteLine("Hello, World!");
```

Old style (still available):

```csharp
using System;
namespace HelloCS
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
```

To get the old style:
- Visual Studio: tick **Do not use top-level statements**
- CLI: `dotnet new console --use-program-main`

---

## 11. Rules for top-level programs

- Only **one file** per project can use top-level code.
- `using` statements must be at the **top**.
- Any classes/types you declare must be at the **bottom**.
- The compiler-generated entry point is named **`<Main>$`** with an `args` parameter.
- The generated `Program` class has **no namespace** (`typeof(Program).Namespace` returns `null`).

Trick to reveal it: `throw new Exception();` → stack trace shows `Program.<Main>$(String[] args)`.

---

## 12. Implicit / global namespace imports

C# 10 + .NET 6 feature. The compiler generates `obj/Debug/net10.0/<Project>.GlobalUsings.g.cs`:

```csharp
// <autogenerated />
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
```

That's why `Console.WriteLine` works without writing `using System;`.

---

## 13. Handy snippets from the chapter

```csharp
// null-coalescing operator ?? : if left is null, use right
string name = typeof(Program).Namespace ?? "<null>";
Console.WriteLine($"Namespace: {name}");

Console.WriteLine(Environment.CurrentDirectory);
Console.WriteLine(Environment.OSVersion.VersionString);
```

**Code snippet tip:** type `cw` + <kbd>Tab</kbd> → `Console.WriteLine()`.

---

## 14. Running & debugging in Visual Studio

- Prefer **Debug | Start Without Debugging** (green **outline** triangle) — faster, and doesn't auto-close the console.
- Attaching a debugger limits you to **one startup project** per VS instance (Rider has no such limit).
- Stop the console auto-closing: **Tools | Options | Debugging | General** → untick *Automatically close the console when debugging stops*.
- Easy startup switching: right-click solution → **Configure Startup Projects…** → set to **Current selection**.
- VS runs the app from `<project>\bin\Debug\net10.0` — remember this for filesystem work later.

---

## 15. Solution file formats

| Extension | Format |
|---|---|
| `.sln` | Legacy, proprietary, verbose, uses GUIDs |
| `.slnx` | **New XML format**, simpler and readable |

Set the default in **Tools | Options | Projects and Solutions | General**.

---

## 16. File-based apps (NEW in C# 14 / .NET 10)

Run a single `.cs` file with **no `.csproj`** — like `python app.py`:

```bash
dotnet run hello.cs
```

- Supports top-level statements; filename need **not** be `Program.cs`.
- Great for prototyping, scripting, and learning.
- **Not supported in Visual Studio** (it's a command-line feature).
- **Only one `.cs` file** currently; multi-file planned for .NET 11.

---

## 17. `#:` directives for file-based apps

```csharp
#:package Humanizer@2.14.1              // NuGet package reference
#:project ../MyClassLib/MyClassLib.csproj  // project reference
#:sdk Microsoft.NET.Sdk.Web             // specify the SDK (@ for version)
#:property LangVersion=preview          // set an MSBuild property
#:property PublishAot=false             // disable default AOT on publish
```

On Linux, a **shebang** lets you run the file directly (after `chmod +x`):

```csharp
#!/usr/bin/dotnet run
```
```bash
./hello.cs
```

---

## 18. Converting & publishing a file-based app

```bash
dotnet project convert app.cs   # turn it into a real project
dotnet publish app.cs           # publishes as native AOT by default
```

---

## 19. Deployment targets for .NET 10

- **Windows:** 10 v1607+, 11 v22000+, Server 2012 R2 SP1+
- **Linux:** Alpine 3.22, Debian 12/13, Fedora 42, RHEL 9/10, Ubuntu 22.04/24.04/25.04, …
- **Android:** API 21+ minimum
- **iOS/iPadOS:** 18 (min SDK target iOS 12.2)
- **macOS:** 14 or 15

Your dev OS/editor **does not limit** where you deploy. Windows ARM64 supported since .NET 5.

---

## 20. WSL (Windows Subsystem for Linux)

Runs a real Linux kernel inside Windows — no VM, no dual boot.

Why it matters: Linux differs in **case sensitivity, file permissions, path slashes, symlinks**. Most .NET apps are hosted on Linux in production, so test there. Gives you `curl`, `grep`, `awk`, `sed`, `bash`, `apt`.

---

## 21. Legacy vs modern comparison

| Technology | Feature set | Host OS |
|---|---|---|
| **.NET** (modern) | Full C# 8–14 support; new desktop/mobile/web apps | Windows, macOS, Linux, Android, iOS, tvOS, Tizen |
| **.NET Framework** | Legacy; limited C# 8, **no C# 9+**; maintenance only | **Windows only** |

---

## 22. Good practices to remember

- Clone/download code to a **short, simple path** (`C:\cs14net10\`) — avoid `#` and special characters, or generated files blow past max path length.
- Always apply the latest **patch release** to stay supported.
- Read the **errata / common mistakes** pages before doing coding tasks.
- Read the **C# Dev Kit license** — it's more restrictive than the plain C# extension.

---

## 23. Key links

- Book repo: https://github.com/markjprice/cs14net10
- ZIP download: `https://github.com/markjprice/cs14net10/archive/refs/heads/main.zip`
- Clone: `git clone https://github.com/markjprice/cs14net10.git`
- Supported versions / EOL: https://github.com/dotnet/core/blob/main/releases.md
- Current versions: https://versionsof.net
- Appendix C (Looking for help): https://github.com/markjprice/markjprice/blob/main/articles/getting-help.md
- Practice in browser: https://sharplab.io/ · https://dotnetfiddle.net/

---

## 24. What I actually built in this chapter

**`ConsoleApp1/ConsoleApp1/`** — `HelloCS.csproj`, top-level program style:

```csharp
string name = typeof(Program).Namespace ?? "<null>";
Console.WriteLine($"Namespace {name}");
//throw new Exception();
```
→ prints `Namespace <null>` (proves the generated `Program` has no namespace). Uncomment the `throw` to reveal `Program.<Main>$(String[] args)` in the stack trace.

**`ConsoleApp1/AboutMyEnvironment/`** — old style, *Do not use top-level statements* ticked:

```csharp
namespace AboutMyEnvironment
{
    internal class Program
    {
        static void Main(string[] args) { ... }
    }
}
```
→ prints `Namespace: AboutMyEnvironment`. **This is the contrast that matters:** same code, explicit `Program` ⇒ real namespace; generated `Program` ⇒ `null`.

**`dotnetCLI/my_app/`** — project created from the CLI (`dotnet new console`).

**`noProject/hello.cs`** — the C# 14 file-based app, run with `dotnet run hello.cs` or `./hello.cs`:

```csharp
#!/usr/bin/dotnet run
#:package Humanizer@*

Console.WriteLine(TimeSpan.FromDays(1).Humanize());   // "1 day"
```

**`noProject/hello/`** — the same file after `dotnet project convert hello.cs`. Compare the two to see what the directives became:

| In `hello.cs` | Becomes in `hello.csproj` |
|---|---|
| `#:package Humanizer@*` | `<PackageReference Include="Humanizer" Version="3.0.1" />` |
| (file-based default) | `<PublishAot>true</PublishAot>` |
| shebang line | removed |

Note both `.csproj` files have `<ImplicitUsings>enable</ImplicitUsings>` — that's the switch that generates `GlobalUsings.g.cs` (section 12), which is why your `using System;` lines are redundant.

---

## 25. Self-check questions

1. What's the only real difference between LTS and STS releases?
2. What does the compiler name the entry-point method in a top-level program?
3. What namespace is `Program` in with a top-level program?
4. Why can F# and C# both run on .NET?
5. What are the two steps of .NET compilation?
6. What do `obj` and `bin` contain?
7. How do you add a NuGet package to a file-based app?
8. Which SDK version pairs with Runtime 10.0.1 after an SDK new-feature release?
