# JS Section 08 — Deep Dive: AST → Machine Code (with a real C++ JIT)

> Companion to `JS_S08.md` §2 "The JavaScript Engine & Runtime". The course says
> *"Compilation → AST → machine code"* in one line. This file shows what that line
> actually means, by building a tiny interpreter **and** a tiny JIT compiler in C++,
> then benchmarking them against each other.

---

## Table of Contents

1. [The Three Representations of a Program](#1-the-three-representations-of-a-program)
2. [Interpreter vs Compiler = The Same Tree Walk](#2-interpreter-vs-compiler--the-same-tree-walk)
3. [The C++ Example: AST → x86-64 → Run](#3-the-c-example-ast--x86-64--run)
4. [Where Do the Bytes Come From?](#4-where-do-the-bytes-come-from)
5. [Executing Bytes: mmap + mprotect](#5-executing-bytes-mmap--mprotect)
6. [Proof: Disassembling Our Own Output](#6-proof-disassembling-our-own-output)
7. [Benchmark: Interpretation vs JIT](#7-benchmark-interpretation-vs-jit)
8. [Reading the Numbers](#8-reading-the-numbers)
9. [How V8 Really Does It](#9-how-v8-really-does-it)
10. [What Real Compilers Add On Top](#10-what-real-compilers-add-on-top)
11. [Try It Yourself](#11-try-it-yourself)
12. [Cheat Sheet](#12-cheat-sheet)

---

## 1. The Three Representations of a Program

The same program `2 + 3 * 4` exists in three forms during its life:

| Form | What it is | Who understands it |
|---|---|---|
| **Source** | the string `"2 + 3 * 4"` | humans, the parser |
| **AST** | a tree of structs in memory | the engine (C++ code) |
| **Machine code** | a sequence of bytes: `B8 02 00 00 00 50 …` | the CPU, directly |

**Source → AST** is *parsing*. The parser reads characters, checks the grammar
(this is where `SyntaxError` comes from) and builds nodes:

```
        Add
       /   \
     Num 2   Mul
            /   \
          Num 3  Num 4
```

Note that operator precedence is already encoded in the *shape* of the tree:
`Mul` is a child of `Add`, so `3 * 4` happens first. Nothing later in the
pipeline needs to know about precedence anymore.

**AST → machine code** is *compilation*. It is the subject of this file.

**Machine code → result** is *execution*: the CPU jumps to the first byte and
keeps going.

An AST is nothing exotic. In C++ it is literally this:

```cpp
struct Node {
    enum Kind { Num, Add, Mul } kind;
    int   value = 0;                          // used when kind == Num
    Node *left = nullptr, *right = nullptr;   // used when kind == Add/Mul
};
```

Machine code is nothing exotic either: it is an array of `unsigned char`. The
only "magic" is that the CPU has a fixed table saying which byte means which
instruction (§4).

---

## 2. Interpreter vs Compiler = The Same Tree Walk

This is the single most important idea in this file.

Both an interpreter and a compiler **walk the tree recursively**. The only
difference is what they do *at each node*:

| Node | Interpreter does | Compiler does |
|---|---|---|
| `Num 2` | `return 2;` | append the bytes for `mov eax, 2` |
| `Add(l, r)` | `return eval(l) + eval(r);` | emit code for `l`, emit code for `r`, append bytes for `add eax, ecx` |
| `Mul(l, r)` | `return eval(l) * eval(r);` | emit code for `l`, emit code for `r`, append bytes for `imul eax, ecx` |

- The **interpreter** computes the answer *while walking*. The CPU never sees
  `2 + 3 * 4`; it runs the *interpreter's* own machine code, which looks at the
  tree over and over. Every node costs a `switch`, a function call and some
  pointer chasing.
- The **compiler** does not compute anything. It produces a *new program*
  (bytes) that, when run later, computes the answer. Once produced, the tree is
  no longer needed; the CPU runs the bytes directly.

Everything else in compiler design — optimization passes, register allocation,
intermediate representations — is refinement layered on top of this tree walk.

---

## 3. The C++ Example: AST → x86-64 → Run

Full program. Save as `ast_to_machine_code.cpp`, build with
`g++ -O0 ast_to_machine_code.cpp -o jit && ./jit`. Requires Linux x86-64.

```cpp
// AST -> machine code, the smallest real example.
// Expression:  2 + 3 * 4

#include <cstdio>
#include <cstring>
#include <vector>
#include <sys/mman.h>   // mmap / mprotect

// ---------- 1. The AST (this is what the PARSER produced) ----------
struct Node {
    enum Kind { Num, Add, Mul } kind;
    int   value = 0;                          // used when kind == Num
    Node *left = nullptr, *right = nullptr;   // used when kind == Add/Mul
};

//        Add
//       /   \
//     Num2   Mul
//           /   \
//         Num3  Num4
Node n2{Node::Num, 2}, n3{Node::Num, 3}, n4{Node::Num, 4};
Node mul{Node::Mul, 0, &n3, &n4};
Node add{Node::Add, 0, &n2, &mul};

// ---------- 2a. INTERPRETATION: walk the tree and compute ----------
int interpret(Node* n) {
    switch (n->kind) {
        case Node::Num: return n->value;
        case Node::Add: return interpret(n->left) + interpret(n->right);
        case Node::Mul: return interpret(n->left) * interpret(n->right);
    }
    return 0;
}

// ---------- 2b. COMPILATION: walk the tree and EMIT BYTES ----------
// Same tree walk, but instead of computing, we append x86-64 instruction
// bytes to a buffer. The result is a real function the CPU can run directly.
struct CodeGen {
    std::vector<unsigned char> code;

    void emit(std::initializer_list<unsigned char> bytes) {
        code.insert(code.end(), bytes);
    }
    void emit_imm32(int v) {          // little-endian 4-byte immediate
        for (int i = 0; i < 4; i++) code.push_back((v >> (8 * i)) & 0xFF);
    }

    // Convention: the value of a sub-tree always ends up in register EAX.
    void gen(Node* n) {
        switch (n->kind) {
            case Node::Num:
                emit({0xB8});          // mov eax, imm32
                emit_imm32(n->value);
                break;

            case Node::Add:
            case Node::Mul:
                gen(n->left);          // left  -> eax
                emit({0x50});          // push rax        (save left on the stack)
                gen(n->right);         // right -> eax
                emit({0x89, 0xC1});    // mov ecx, eax    (right -> ecx)
                emit({0x58});          // pop rax         (left  -> eax again)
                if (n->kind == Node::Add)
                    emit({0x01, 0xC8});        // add eax, ecx
                else
                    emit({0x0F, 0xAF, 0xC1});  // imul eax, ecx
                break;
        }
    }
};

// ---------- 3. EXECUTION: put the bytes in executable memory and CALL them ----------
typedef int (*CompiledFn)();

CompiledFn make_executable(const std::vector<unsigned char>& code) {
    void* mem = mmap(nullptr, 4096, PROT_READ | PROT_WRITE,
                     MAP_PRIVATE | MAP_ANONYMOUS, -1, 0);
    memcpy(mem, code.data(), code.size());
    mprotect(mem, 4096, PROT_READ | PROT_EXEC);   // now the CPU is allowed to run it
    return (CompiledFn)mem;
}

int main() {
    // --- interpretation ---
    printf("interpret(): %d\n\n", interpret(&add));

    // --- compilation ---
    CodeGen cg;
    cg.gen(&add);
    cg.emit({0xC3});                              // ret

    printf("machine code (%zu bytes):\n", cg.code.size());
    for (unsigned char b : cg.code) printf("%02X ", b);
    printf("\n\n");

    // --- execution ---
    CompiledFn fn = make_executable(cg.code);
    printf("fn() from JIT'd code: %d\n", fn());   // the CPU runs our bytes directly
}
```

Output:

```
interpret(): 14

machine code (29 bytes):
B8 02 00 00 00 50 B8 03 00 00 00 50 B8 04 00 00 00 89 C1 58 0F AF C1 89 C1 58 01 C8 C3

fn() from JIT'd code: 14
```

### The code-generation strategy, step by step

`gen()` uses one rule: **after generating a sub-tree, its value is in `eax`.**
With that invariant, a binary node is easy:

1. `gen(left)` → left value is in `eax`.
2. `push rax` → save it on the CPU stack, because `gen(right)` will overwrite `eax`.
3. `gen(right)` → right value is in `eax`.
4. `mov ecx, eax` → move right value to `ecx`.
5. `pop rax` → restore left value into `eax`.
6. `add eax, ecx` (or `imul`) → `eax = left op right`. Invariant holds again.

Because the rule is the same at every level, it works for any depth of tree.
Nested `Mul` inside `Add` just means the `push`/`pop` pairs nest, exactly like
the recursion nests.

This is the same trick the interpreter uses (recursion), just with "compute"
replaced by "emit".

---

## 4. Where Do the Bytes Come From?

The hex numbers in `emit({...})` are not invented. Every CPU family publishes a
manual (Intel® 64 and IA-32 Architectures Software Developer's Manual, Vol. 2)
that maps instruction → byte encoding. The ones used here:

| Instruction | Bytes | How it's encoded |
|---|---|---|
| `mov eax, imm32` | `B8 xx xx xx xx` | opcode `B8` + register `eax` (0) folded in, then 4 bytes of the number, little-endian |
| `push rax` | `50` | opcode `50` + register 0 |
| `pop rax` | `58` | opcode `58` + register 0 |
| `mov ecx, eax` | `89 C1` | opcode `89` (mov r/m32, r32), ModRM `C1` = `11 000 001` (mod=reg-direct, src=eax, dst=ecx) |
| `add eax, ecx` | `01 C8` | opcode `01` (add r/m32, r32), ModRM `C8` = `11 001 000` (src=ecx, dst=eax) |
| `imul eax, ecx` | `0F AF C1` | 2-byte opcode `0F AF`, ModRM `C1` |
| `ret` | `C3` | single-byte opcode |

**Little-endian:** the number `2` is stored as `02 00 00 00`, lowest byte first.
That's what `emit_imm32` does with its shift-and-mask loop.

**ModRM byte:** for two-register instructions, one extra byte says *which*
registers. Its three fields are `mod` (2 bits), `reg` (3 bits), `rm` (3 bits).
`mod = 11` means "both operands are registers". `eax = 000`, `ecx = 001`.

A real compiler has thousands of these encodings in tables; an "assembler" is
just a program that turns text like `add eax, ecx` into `01 C8` using them.

---

## 5. Executing Bytes: mmap + mprotect

A `std::vector<unsigned char>` full of the right bytes is still just data. Two
things are needed before the CPU may run it:

1. **The memory must be marked executable.** Modern OSes enforce **W^X**
   ("write XOR execute"): a page is either writable or executable, never both,
   as a security measure. So we:
   - `mmap(... PROT_READ | PROT_WRITE ...)` → get a fresh 4 KB page we can write to
   - `memcpy` the bytes in
   - `mprotect(... PROT_READ | PROT_EXEC)` → flip it to executable
   Trying to run code from a normal heap buffer would segfault.

2. **We need to jump to it.** Casting the pointer to a function pointer
   `(CompiledFn)mem` and calling `fn()` makes the C++ compiler emit a normal
   `call` instruction targeting our page. The CPU executes our bytes until it
   hits `C3` (`ret`), which returns to `main` with the result in `eax` — the
   standard x86-64 return register, which is why our convention "result in
   `eax`" was chosen.

This is *exactly* what V8 does after compiling a function: allocate executable
memory, write the bytes, jump to them. V8 keeps thousands of such pages in its
"code space".

---

## 6. Proof: Disassembling Our Own Output

Feeding the 29 bytes to `objdump` (which reads bytes and prints instructions,
i.e. the reverse of an assembler) gives:

```
printf '\xB8\x02\x00\x00\x00\x50...' > code.bin
objdump -D -b binary -m i386:x86-64 -M intel code.bin
```

```
   0:  b8 02 00 00 00      mov    eax,0x2
   5:  50                  push   rax
   6:  b8 03 00 00 00      mov    eax,0x3
   b:  50                  push   rax
   c:  b8 04 00 00 00      mov    eax,0x4
  11:  89 c1               mov    ecx,eax
  13:  58                  pop    rax
  14:  0f af c1            imul   eax,ecx        ; 3 * 4 = 12  in eax
  17:  89 c1               mov    ecx,eax
  19:  58                  pop    rax
  1a:  01 c8               add    eax,ecx        ; 2 + 12 = 14 in eax
  1c:  c3                  ret
```

You can read the tree walk directly in the instruction order: `2` is pushed,
then `3` is pushed, then `4` is loaded, `imul` computes the inner `Mul`, then
`add` computes the outer `Add`. Post-order traversal of the AST = execution
order of the machine code.

---

## 7. Benchmark: Interpretation vs JIT

Same AST, same two implementations, timed over N runs. Compiled with `-O2` so
the interpreter is optimized C++ (as a real engine's interpreter would be).
Save as `bench.cpp`, build with `g++ -O2 bench.cpp -o bench && ./bench`.

```cpp
// Benchmark: interpretation vs JIT for the same AST (2 + 3 * 4).

#include <cstdio>
#include <cstring>
#include <vector>
#include <chrono>
#include <sys/mman.h>

// ---------- AST ----------
struct Node {
    enum Kind { Num, Add, Mul } kind;
    int   value = 0;
    Node *left = nullptr, *right = nullptr;
};
Node n2{Node::Num, 2}, n3{Node::Num, 3}, n4{Node::Num, 4};
Node mul{Node::Mul, 0, &n3, &n4};
Node add{Node::Add, 0, &n2, &mul};

// ---------- interpreter ----------
int interpret(Node* n) {
    switch (n->kind) {
        case Node::Num: return n->value;
        case Node::Add: return interpret(n->left) + interpret(n->right);
        case Node::Mul: return interpret(n->left) * interpret(n->right);
    }
    return 0;
}

// ---------- JIT ----------
typedef int (*CompiledFn)();

struct CodeGen {
    std::vector<unsigned char> code;
    void emit(std::initializer_list<unsigned char> b) { code.insert(code.end(), b); }
    void emit_imm32(int v) { for (int i = 0; i < 4; i++) code.push_back((v >> (8*i)) & 0xFF); }
    void gen(Node* n) {
        switch (n->kind) {
            case Node::Num: emit({0xB8}); emit_imm32(n->value); break;
            case Node::Add:
            case Node::Mul:
                gen(n->left);  emit({0x50});
                gen(n->right); emit({0x89, 0xC1}); emit({0x58});
                if (n->kind == Node::Add) emit({0x01, 0xC8});
                else                      emit({0x0F, 0xAF, 0xC1});
                break;
        }
    }
};

CompiledFn jit_compile(Node* root) {
    CodeGen cg;
    cg.gen(root);
    cg.emit({0xC3});
    void* mem = mmap(nullptr, 4096, PROT_READ | PROT_WRITE, MAP_PRIVATE | MAP_ANONYMOUS, -1, 0);
    memcpy(mem, cg.code.data(), cg.code.size());
    mprotect(mem, 4096, PROT_READ | PROT_EXEC);
    return (CompiledFn)mem;
}

// ---------- timing helpers ----------
using Clock = std::chrono::steady_clock;
static double ns_since(Clock::time_point t0) {
    return std::chrono::duration<double, std::nano>(Clock::now() - t0).count();
}

// `volatile` so the optimizer can't see which tree we use and precompute the answer
Node* volatile g_root = &add;

static double bench_interpret(long N, long long& sink) {
    auto t0 = Clock::now();
    long long sum = 0;
    for (long i = 0; i < N; i++) sum += interpret(g_root);
    sink += sum;
    return ns_since(t0);
}

static double bench_jit(long N, CompiledFn fn, long long& sink) {
    auto t0 = Clock::now();
    long long sum = 0;
    for (long i = 0; i < N; i++) sum += fn();
    sink += sum;
    return ns_since(t0);
}

static void fmt(double ns, char* out) {
    if      (ns < 1e3) sprintf(out, "%8.0f ns", ns);
    else if (ns < 1e6) sprintf(out, "%8.1f us", ns / 1e3);
    else if (ns < 1e9) sprintf(out, "%8.2f ms", ns / 1e6);
    else               sprintf(out, "%8.3f s ", ns / 1e9);
}

int main() {
    long long sink = 0;

    // --- one-time cost of the JIT: codegen + mmap + mprotect ---
    auto t0 = Clock::now();
    CompiledFn fn = jit_compile(&add);
    double compile_ns = ns_since(t0);

    printf("expression: 2 + 3 * 4    (interpret=%d, jit=%d)\n", interpret(&add), fn());
    printf("one-time JIT compile cost: %.0f ns\n\n", compile_ns);

    // warm-up so both paths are in cache
    bench_interpret(100000, sink);
    bench_jit(100000, fn, sink);

    printf("%12s | %12s | %12s | %12s | %s\n",
           "N runs", "interpret", "jit (run)", "jit+compile", "winner");
    printf("-------------+--------------+--------------+--------------+--------\n");

    long Ns[] = {1, 10, 100, 1000, 10000, 100000, 1000000, 10000000, 100000000};
    double interp_per_call = 0, jit_per_call = 0;
    for (long N : Ns) {
        double ti = bench_interpret(N, sink);
        double tj = bench_jit(N, fn, sink);
        double tj_total = tj + compile_ns;
        char a[32], b[32], c[32];
        fmt(ti, a); fmt(tj, b); fmt(tj_total, c);
        printf("%12ld | %s | %s | %s | %s\n", N, a, b, c,
               tj_total < ti ? "JIT" : "interp");
        if (N == 100000000) { interp_per_call = ti / N; jit_per_call = tj / N; }
    }

    printf("\nper call:  interpret = %.2f ns,  jit = %.2f ns  -> jit is %.1fx faster per call\n",
           interp_per_call, jit_per_call, interp_per_call / jit_per_call);
    if (interp_per_call > jit_per_call)
        printf("break-even: JIT pays for its compile cost after ~%.0f runs\n",
               compile_ns / (interp_per_call - jit_per_call));

    printf("\n(sink=%lld, ignore)\n", sink);
}
```

### Why the `volatile` and the `sink`?

With `-O2`, GCC is clever enough to notice that `interpret(&add)` always returns
14 and replace the whole loop with a constant. `Node* volatile g_root` forces a
real memory load every iteration, so the compiler cannot know which tree it is
looking at. `sink` makes sure the results are used, so the loop can't be
deleted as dead code. Without these, the benchmark would measure nothing.

### Results (Linux x86-64, GCC 11, `-O2`)

```
expression: 2 + 3 * 4    (interpret=14, jit=14)
one-time JIT compile cost: 5033 ns

      N runs |    interpret |    jit (run) |  jit+compile | winner
-------------+--------------+--------------+--------------+--------
           1 |       37 ns |       35 ns |      5.1 us | interp
          10 |      134 ns |       69 ns |      5.1 us | interp
         100 |      352 ns |      142 ns |      5.2 us | interp
        1000 |      3.1 us |      1.3 us |      6.4 us | interp
       10000 |     30.5 us |     13.1 us |     18.1 us | JIT
      100000 |    305.1 us |    130.7 us |    135.8 us | JIT
     1000000 |     3.07 ms |     1.35 ms |     1.36 ms | JIT
    10000000 |    30.25 ms |    12.39 ms |    12.39 ms | JIT
   100000000 |   296.77 ms |   124.62 ms |   124.62 ms | JIT

per call:  interpret = 2.97 ns,  jit = 1.25 ns  -> jit is 2.4x faster per call
break-even: JIT pays for its compile cost after ~2923 runs
```

---

## 8. Reading the Numbers

**1. The JIT has an upfront cost.** Compiling took ~5 µs. Most of that is the
two syscalls (`mmap`, `mprotect`), not the tree walk. Running the expression
*once* interpreted costs 37 ns. So for a single run, compiling first is ~140×
slower than just interpreting. **This is why an engine must not compile
everything up front.**

**2. Break-even ≈ 3,000 runs.** Below that, interpreting is cheaper in total.
Above that, JIT wins and the gap only grows: at 100,000 runs it's 305 µs vs
136 µs; at 100M runs it's 297 ms vs 125 ms.

**3. Per call, JIT is 2.4× faster** here (2.97 ns vs 1.25 ns). The ratio is
small only because the expression is tiny (5 nodes). The interpreter's cost is
*per node*: a `switch`, a recursive call, pointer dereferences for `left`/`right`,
and the CPU's branch predictor has to guess each `switch` target. The JIT'd
code is 12 straight-line instructions with zero branches. As the tree grows,
interpreter cost grows linearly while the JIT'd code stays branch-free, so the
ratio widens — real-world JS functions see 10–100×.

**4. Rows for N ≤ 100 are noise.** Reading the clock costs ~20 ns, comparable
to the work itself. Trust the rows from 10,000 upward.

**5. Our JIT is deliberately dumb.** An optimizing compiler would notice the
whole tree is constant and emit `mov eax, 14; ret` — 6 bytes, one instruction
of work. That's the "Optimization" step in the course notes: not just
*translating* the tree, but *simplifying* it first.

### The lesson for JS

This break-even math is exactly V8's design. Cold code is cheap to interpret and
expensive to compile, so it is interpreted. Hot code is run so many times that
compile cost is negligible, so it is compiled. The engine measures which is
which *at runtime* — it cannot know in advance.

---

## 9. How V8 Really Does It

The course line "Compilation → AST → machine code" is a simplification. The
real pipeline in V8 (Chrome, Node.js) has more stages, and each one exists
because of the trade-off measured in §8.

```
source
  │  parse (lazy: function bodies are only parsed when first called)
  ▼
AST
  │  Ignition bytecode generator
  ▼
bytecode  ──────────────────────────────────►  Ignition (interpreter)
  │                                                   │
  │  function gets "warm"                             │ collects type feedback
  ▼                                                   │ (inline caches)
Sparkplug (baseline compiler: bytecode → machine code, no optimization)
  │
  │  function gets "hot"
  ▼
Maglev (mid-tier optimizing compiler, fast to compile)
  │
  │  function gets "very hot"
  ▼
TurboFan (top-tier optimizing compiler, slow to compile, fastest code)
  │
  │  a type assumption turns out wrong
  ▼
deoptimize → back to bytecode in Ignition, throw away the optimized code
```

### Bytecode instead of walking the AST

V8 does **not** interpret the AST directly like our `interpret()` does. It
first flattens the AST into **bytecode** — a compact, linear instruction format
for a *virtual* machine — and Ignition interprets that. Bytecode is much cheaper
to interpret than a tree (no pointer chasing, no recursion, fits in cache) and
it's also the input for all the later compilers. Real output from
`node --print-bytecode --print-bytecode-filter=calc` (Node 12) for
`function calc(a, b, c) { return a + b * c; }`:

```
[generated bytecode for function: calc]
Parameter count 4
Register count 0
Frame size 0
   @ 0 : a7            StackCheck
   @ 1 : 25 02         Ldar a2          ; load c into the accumulator
   @ 3 : 36 03 01      Mul a1, [1]      ; acc = b * acc   (feedback slot 1)
   @ 6 : 34 04 00      Add a0, [0]      ; acc = a + acc   (feedback slot 0)
   @ 9 : ab            Return
```

Notice the left column: `a7`, `25 02`, `36 03 01` … — bytecode is *also* just
bytes, exactly like our x86 output, only for V8's virtual machine instead of a
real CPU. The `[1]` and `[0]` are **feedback vector slots**: every `Add`/`Mul`
has a slot where Ignition records which types it has seen (next section).

Same post-order traversal as our x86 output, but targeting V8's own virtual
"accumulator machine" rather than a real CPU. It's a middle ground: portable
like an AST, fast to run like machine code.

### Type feedback and inline caches — why JS is harder than our C++ example

Our C++ `Add` node knows both operands are `int`, so `add eax, ecx` is always
correct. In JS, `a + b` could be number + number, string + string, number +
string, object + anything (calls `valueOf`/`toString`)… The optimizing
compiler can't emit a single `add` instruction unless it *knows* the types.

So while Ignition interprets, it records what types it actually saw at each
operation site ("this `+` has only ever seen two small integers"). These
records are **inline caches**. TurboFan reads them and **speculates**: it emits
the fast integer `add`, guarded by a cheap type check.

### Deoptimization

If the guard fails — the function that was always called with numbers suddenly
gets a string — the optimized code cannot continue. V8 **deoptimizes**: it
reconstructs the interpreter's state from the optimized frame and jumps back
into Ignition mid-function. The optimized code is discarded and the function
may be re-optimized later with the new feedback. This is why the course says
optimization "happens during execution" and why code with unstable types is
slow: it keeps bouncing between tiers.

### Hidden classes (shapes)

Same idea applied to objects. Our C++ `Node` has fixed field offsets, so
`n->left` is one instruction. JS objects are dynamic, so V8 gives every object a
**hidden class** describing its layout. Objects created the same way share a
hidden class, and optimized code can then access `obj.x` at a fixed offset,
guarded by a hidden-class check — just like a C++ struct. Adding properties in
different orders, or deleting them, creates new hidden classes and defeats this.

### Where the tiers run

Ignition and Sparkplug run on the main thread (they're fast). Maglev and
TurboFan compile on **background threads** and the result is swapped in when
ready — "special threads we can't touch" in the course notes. Deoptimization
must happen on the main thread because it interrupts the running function.

---

## 10. What Real Compilers Add On Top

Our `CodeGen` is ~30 lines. A production compiler backend is millions, but every
addition is a refinement of the same tree walk:

| Concept | What our example does | What a real compiler does |
|---|---|---|
| **Intermediate representation (IR)** | AST → x86 directly | AST → IR (e.g. LLVM IR, V8's "Sea of Nodes"/Turboshaft) → x86. Optimizations work on IR; only the last step is CPU-specific, so adding ARM support means rewriting one stage, not everything. |
| **Register allocation** | uses only `eax`/`ecx`, `push`/`pop` for everything else | keeps as many values as possible in the 16 general registers; spills to the stack only when they run out. Removing our `push`/`pop` pairs alone would ~halve the instruction count. |
| **Constant folding** | none | `2 + 3 * 4` → `14` at compile time |
| **Control flow** | none | `if`/loops need `cmp`/`jmp` instructions and **label fixups**: when emitting a forward jump, the target address isn't known yet, so a placeholder is written and patched later. |
| **Variables** | none | locals live in registers or at `[rbp - offset]` on the stack; the compiler tracks a symbol table mapping names → locations. |
| **Function calls** | none | must follow the platform **calling convention** (System V on Linux: args in `rdi, rsi, rdx, rcx, r8, r9`, return in `rax`, some registers must be preserved by the callee). |
| **Inlining** | none | replace a call to a small function with its body, then optimize across the boundary. The single most valuable optimization in JS engines. |
| **Garbage collector integration** | none | the compiler must record, for every instruction, which registers/stack slots hold pointers so the GC can find and move objects. |

---

## 11. Try It Yourself

Build and run the two programs from this file:

```bash
g++ -O0 ast_to_machine_code.cpp -o jit && ./jit
g++ -O2 bench.cpp -o bench && ./bench
```

See what a real compiler emits for your own C++ (compare `-O0` vs `-O2`):

```bash
g++ -S -O0 -masm=intel file.cpp -o - | less
g++ -S -O2 -masm=intel file.cpp -o - | less
```

See V8's bytecode for a JS function (Node.js):

```bash
node --print-bytecode --print-bytecode-filter=myFn script.js
```

Watch V8 optimize and deoptimize at runtime. `deopt.js`:

```js
function add(a, b) { return a + b; }
for (let i = 0; i < 100000; i++) add(i, 1);   // hot, always numbers
add("x", "y");                                // now a string → guard fails
```

```bash
node --trace-opt --trace-deopt deopt.js 2>&1 | grep -E "^\[(marking|compiling|optimizing|deoptimizing)|deoptimize at"
```

Real output (Node 12, addresses stripped):

```
[marking <JSFunction> for optimized recompilation, reason: small function]
[compiling method <JSFunction> using TurboFan OSR]
[optimizing <JSFunction> - took 0.269, 0.380, 0.010 ms]
[deoptimizing (DEOPT soft): begin <JSFunction> (opt #0) @4 ...]
    ;;; deoptimize at <deopt.js:3:1>, Insufficient type feedback for call
[deoptimizing (soft): end <JSFunction> @4 ... took 0.106 ms]
```

Reading it: the hot loop got TurboFan-compiled **while running** ("OSR" =
on-stack replacement, swapping the running interpreter frame for optimized
code). `add` doesn't appear by name because TurboFan **inlined** it into the
loop. Then line 3 calls `add` with strings, a case the type feedback never
saw, so the optimized code bails out ("deopt soft") back to Ignition.
Compile took ~0.7 ms; deopt took 0.1 ms. Same break-even trade-off as §8,
measured by the real engine.

To force optimization of a specific function for experiments, run node with
`--allow-natives-syntax` and call `%OptimizeFunctionOnNextCall(fn)` before
the next call to `fn`.

---

## 12. Cheat Sheet

- **AST** = tree of structs. **Machine code** = array of bytes. **Compilation** = tree walk that appends bytes.
- Interpreter and compiler do the *same recursive walk*; the interpreter computes at each node, the compiler emits at each node.
- Post-order traversal of the AST = execution order of the generated code.
- Emitted bytes come from the CPU manual's encoding tables (`B8` = `mov eax, imm32`, `C3` = `ret`, …).
- To run generated bytes: `mmap` a page, copy bytes in, `mprotect` to executable (W^X), cast to a function pointer, call.
- **JIT has an upfront cost** (~5 µs here, mostly syscalls). Break-even was ~3,000 runs for a 5-node tree.
- Per call, compiled code wins because interpreter cost is *per node* (switch + call + pointer chasing) while compiled code is straight-line.
- **V8 tiers:** Ignition (bytecode interpreter) → Sparkplug (baseline) → Maglev → TurboFan (optimizing). Hotter code climbs; wrong type guesses **deoptimize** back down.
- V8 doesn't interpret the AST; it compiles AST → **bytecode** first. Bytecode is the input to every later tier.
- Optimizing compilers **speculate on types** using inline-cache feedback; stable types = fast JS, unstable types = repeated deopts.
- **Hidden classes** give JS objects C-struct-like fixed layouts; create objects consistently to keep them.
