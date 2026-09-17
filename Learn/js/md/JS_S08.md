# JS Section 08 — How JavaScript Works Behind the Scenes (Quick Revision)

> Sources: my `Section-8` practice folders (097, 099, 101, 102, 104), instructor's `08-Behind-the-Scenes/final/script.js`, `theory-lectures-v2.3.pdf`.

---

## Table of Contents

1. [High-Level Overview of JavaScript](#1-high-level-overview-of-javascript)
2. [The JavaScript Engine & Runtime](#2-the-javascript-engine--runtime)
3. [Execution Contexts & the Call Stack](#3-execution-contexts--the-call-stack)
4. [Scope & the Scope Chain](#4-scope--the-scope-chain)
5. [Scoping in Practice](#5-scoping-in-practice)
6. [Hoisting & the TDZ](#6-hoisting--the-tdz)
7. [Hoisting in Practice](#7-hoisting-in-practice)
8. [The this Keyword](#8-the-this-keyword)
9. [this in Practice](#9-this-in-practice)
10. [Regular Functions vs Arrow Functions](#10-regular-functions-vs-arrow-functions)
11. [Memory: Primitives vs Objects](#11-memory-primitives-vs-objects)
12. [Object References: Shallow vs Deep Copies](#12-object-references-shallow-vs-deep-copies)
13. [Memory: Garbage Collection](#13-memory-garbage-collection)
14. [Cheat Sheet](#14-cheat-sheet)

---

## 1. High-Level Overview of JavaScript

**The "monster" definition:**

> JavaScript is a **high-level, prototype-based object-oriented, multi-paradigm, interpreted or just-in-time compiled, dynamic, single-threaded, garbage-collected** programming language with **first-class functions** and a **non-blocking event loop** concurrency model.

| Term | Meaning |
|---|---|
| **High-level** | We don't manage resources (memory, CPU) by hand — abstractions do it. Low-level (C) = manual. |
| **Garbage-collected** | Engine automatically removes unused objects from memory. |
| **Interpreted / JIT compiled** | Code is converted to machine code (0s and 1s) *inside the engine*. |
| **Multi-paradigm** | Paradigm = a style of structuring code. JS supports **procedural**, **OOP**, **functional**. Also imperative vs declarative. |
| **Prototype-based OOP** | Almost everything is an object. Objects inherit methods from a **prototype** (e.g. arrays get `push` from `Array.prototype`). |
| **First-class functions** | Functions are values: pass them as arguments, return them, store them in variables. |
| **Dynamic** | Dynamically typed — no type declarations, types known at runtime, can change. |
| **Single-threaded** | Only one thing at a time. |
| **Non-blocking event loop** | Long tasks run in the "background" and come back to the main thread when done, so the single thread is not blocked. |

---

## 2. The JavaScript Engine & Runtime

**JS Engine** = a program that executes JS code. Example: **V8** (Chrome, Node.js).

Every engine has:
- **Call Stack** → where code is executed (execution contexts)
- **Heap** → where objects are stored in memory

**Compilation vs Interpretation:**

| | Compilation | Interpretation | JIT (just-in-time) |
|---|---|---|---|
| How | whole code → machine code → portable binary file → run later | run source line by line, converting as it goes | whole code → machine code → run **immediately** (no portable file) |
| Speed | fast | slow | fast |
| JS uses | — | old JS | **modern JS** |

**JIT pipeline in the engine:**
1. **Parsing** → code is read and turned into an **AST** (Abstract Syntax Tree). Checks for syntax errors.
2. **Compilation** → AST → machine code.
3. **Execution** → runs right away in the call stack.
4. **Optimization** → at first a fast unoptimized version runs; in the background the engine re-compiles and swaps in optimized versions **during execution**. This happens in special threads we can't touch.

**JS Runtime (browser)** = a container with everything needed to run JS:
- **Engine** (heap + call stack)
- **Web APIs** — DOM, Timers, Fetch, ... given by the browser, accessible on `window`. **Not part of JS.**
- **Callback queue** — callback functions ready to run (e.g. click handler, timer)
- **Event loop** — takes callbacks from the queue and puts them in the call stack when it's empty → the non-blocking concurrency model

**Node.js runtime** = same, but no Web APIs → instead **C++ bindings & thread pool**.

---

## 3. Execution Contexts & the Call Stack

**Execution Context (EC)** = the environment in which a piece of JS is executed. Stores everything needed to run that code ("pizza box with pizza, fork and receipt").

**Flow:**
1. Code is compiled.
2. **Global EC** is created for top-level code (code not inside any function). Exactly **one**.
3. Top-level code is executed.
4. Functions are executed **only when called** → **one new EC per function call**. Then waits for callbacks (e.g. click events).

**What's inside an EC** (created during the "creation phase", right before execution):
1. **Variable Environment** — `let`, `const`, `var` declarations; functions; `arguments` object
2. **Scope chain** — references to variables outside the current function
3. **`this` keyword**

⚠️ **Arrow functions have no `arguments` object and no own `this`** — they use the ones of their parent (closest regular) function.

**Call Stack** = the "place" where ECs are stacked on top of each other to keep track of where we are in execution. The EC on top is the one running. When a function returns, its EC pops off; execution continues in the one below.

```js
const name = 'Jonas';
const first = () => { let a = 1; const b = second(7, 9); return a + b; };
function second(x, y) { const c = 2; return c; }
const x = first();

// call stack over time:
// [Global]  →  [Global, first()]  →  [Global, first(), second()]  →  [Global, first()]  →  [Global]
```

The global EC stays until we close the browser tab.

---

## 4. Scope & the Scope Chain

**Concepts:**
- **Scoping** — how variables are organized and accessed. *"Where do variables live? Where can I access them?"*
- **Lexical scoping** — scoping is controlled by **where** functions and blocks are **written** in the code.
- **Scope** — the space/environment where a variable is declared. For functions it's the variable environment.
- **Scope of a variable** — the region of code where a variable can be accessed.

**3 types of scope:**

| Global scope | Function scope | Block scope (ES6) |
|---|---|---|
| Outside any function or block | Inside a function only ("local scope") | Inside a `{ }` block (`if`, `for`, ...) |
| Accessible everywhere | Not accessible outside | ⚠️ Only for **`let` and `const`**. `var` ignores blocks → ends in the closest function scope |
| | | Functions are also block scoped (in strict mode) |

**Scope chain:**
- Every scope has access to all variables of **all its outer (parent) scopes** = variable lookup.
- When a variable isn't in the current scope, the engine looks **up** the chain until it finds it.
- **One-way street**: an outer scope **never** sees inner-scope variables.
- Sibling scopes can't see each other.

**Scope chain vs call stack:** the scope chain depends on the **order functions are written** (lexical), **not** the order they were **called**. E.g. `third()` called from `second()` still can't see `second()`'s variables if `third` is written at global level.

---

## 5. Scoping in Practice

```js
'use strict';

function calcAge(birthYear) {
  const age = 2037 - birthYear;

  function printAge() {
    // firstName found via scope chain → global. age, birthYear → calcAge scope
    let output = `${firstName}, you are ${age}, born in ${birthYear}`;
    console.log(output);

    if (birthYear >= 1981 && birthYear <= 1996) {
      var millenial = true;           // var → hoisted to printAge function scope
      const firstName = 'Steven';     // NEW variable, shadows the global one inside this block only
      output = 'NEW OUTPUT!';         // reassigns outer variable (found up the chain)

      const str = `Oh, and you're a millenial, ${firstName}`; // Steven
      console.log(str);

      function add(a, b) { return a + b; } // block scoped in strict mode
    }
    // console.log(str);      // ❌ ReferenceError → const is block scoped
    console.log(millenial);   // ✅ true → var is function scoped
    // console.log(add(2, 3)); // ❌ ReferenceError in strict mode (block scoped function)
    console.log(output);      // NEW OUTPUT!
  }
  printAge();
  return age;
}

const firstName = 'Jonas';   // declared AFTER the function but BEFORE the call → fine
calcAge(1991);
// console.log(age);    // ❌ not defined → outer scope can't see inner
// printAge();          // ❌ not defined → same
```

**Lessons:**
- Variable lookup: current scope → parent → ... → global.
- Same name in an inner scope creates a **new** variable (shadowing) — the outer one is untouched.
- `var` inside an `if` block leaks to the whole function.
- The engine only needs the variable to exist **when the function is called**, not when it's written.

---

## 6. Hoisting & the TDZ

**Hoisting** = some variables can be used **before** they are declared ("lifted to the top of their scope"). Behind the scenes: before execution, code is scanned for declarations and each gets a property in the variable environment object.

| | Hoisted? | Initial value | Scope |
|---|---|---|---|
| **function declarations** | ✅ yes | the actual function | block (strict) / function |
| **`var` variables** | ✅ yes | `undefined` | function |
| **`let` / `const`** | 🚫 technically yes, but in practice **no** | `<uninitialized>` → **TDZ** | block |
| **function expressions / arrows** | depends on `var` vs `let`/`const` | same as the variable | |

**TDZ (Temporal Dead Zone)** = the region from the start of the scope until the `let`/`const` line. Accessing the variable there → `ReferenceError: Cannot access 'x' before initialization`. (Different from `ReferenceError: x is not defined` = never declared at all.)

**Why hoisting?** To use functions before they're declared. `var` hoisting is just a by-product.
**Why TDZ?** Catches errors (using a variable before declaring is bad practice) and makes `const` actually work.

---

## 7. Hoisting in Practice

```js
'use strict';

// variables
console.log(me);   // undefined  (var hoisted, value not yet assigned)
// console.log(job);  // ❌ ReferenceError: Cannot access 'job' before initialization (TDZ)
// console.log(year); // ❌ same

var me = 'Jonas';
let job = 'teacher';
const year = 1991;

// functions
console.log(addDecl(2, 3));  // 5  → declaration is fully hoisted
// console.log(addExpr(2, 3)); // ❌ TDZ (const)
console.log(addArrow);        // undefined → var hoisted
// console.log(addArrow(2, 3)); // ❌ TypeError: addArrow is not a function (it's undefined now)

function addDecl(a, b) { return a + b; }
const addExpr = function (a, b) { return a + b; };
var addArrow = (a, b) => a + b;

// real-world bug caused by var hoisting
if (!numProducts) deleteShoppingCart(); // numProducts is undefined → falsy → cart deleted!
var numProducts = 10;
function deleteShoppingCart() { console.log('All products deleted!'); }

// var creates a property on the window object, let/const don't
var x = 1;
let y = 2;
const z = 3;
console.log(x === window.x); // true
console.log(y === window.y); // false
console.log(z === window.z); // false
```

**Best practices:**
- Don't use `var`. Use `const` by default, `let` when needed.
- Declare variables at the **top** of their scope.
- Declare functions first, call them after — even declarations.

---

## 8. The this Keyword

`this` = a special variable created for every execution context (every function). It points to the **"owner"** of the function in which it's used.

⚠️ **`this` is NOT static.** Its value depends on **how the function is called**, and is only assigned when the function is actually called.

| How the function is called | `this` = |
|---|---|
| **Method** (`obj.method()`) | the object calling the method (`obj`) |
| **Simple function call** (`fn()`) | `undefined` in strict mode (otherwise `window`) |
| **Arrow function** | no own `this` → **lexical `this`** = `this` of the surrounding (parent) function |
| **Event listener** | the DOM element the handler is attached to |
| `new`, `call`, `apply`, `bind` | later (Sections 10 & 14) |

`this` does **not** point to the function itself, and **not** to its variable environment.

---

## 9. this in Practice

```js
'use strict';

console.log(this); // window  (global scope → this = window object)

const calcAge = function (birthYear) {
  console.log(this); // undefined  (simple call, strict mode)
};
calcAge(1991);

const calcAgeArrow = birthYear => {
  console.log(this); // window  (arrow → lexical this → this of global scope)
};
calcAgeArrow(1980);

const jonas = {
  year: 1991,
  calcAge: function () {
    console.log(this);              // jonas object
    console.log(2037 - this.year);  // 46
  },
};
jonas.calcAge();

// method borrowing: this = whoever calls
const matilda = { year: 2017 };
matilda.calcAge = jonas.calcAge;   // copy the function
matilda.calcAge();                 // this = matilda → 20

// take the method out of the object → regular function → this undefined
const f = jonas.calcAge;
f(); // ❌ TypeError: Cannot read properties of undefined (reading 'year')
```

---

## 10. Regular Functions vs Arrow Functions

### Pitfall 1 — arrow function as a method

```js
var firstName = 'Matilda'; // var → creates window.firstName !

const jonas = {
  firstName: 'Jonas',
  year: 1991,
  greet: () => {
    console.log(this);              // window  (object literal is NOT a scope → parent = global)
    console.log(`Hey ${this.firstName}`); // "Hey Matilda" (or "Hey undefined" without the var)
  },
};
jonas.greet();
```
→ **Never use an arrow function as a method.** Use `greet() { ... }` or `greet: function () { ... }`.

### Pitfall 2 — function inside a method

```js
const jonas = {
  firstName: 'Jonas',
  year: 1991,
  calcAge: function () {
    console.log(2037 - this.year); // this = jonas ✅

    // problem: a regular inner function is a "simple call" → this = undefined
    // const isMillenial = function () {
    //   console.log(this.year >= 1981 && this.year <= 1996); // ❌ TypeError
    // };

    // Solution 1 (pre-ES6): save this in a variable
    // const self = this;
    // const isMillenial = function () { console.log(self.year >= 1981 && self.year <= 1996); };

    // Solution 2 (modern): arrow function inherits this from calcAge
    const isMillenial = () => {
      console.log(this);                                    // jonas
      console.log(this.year >= 1981 && this.year <= 1996);  // true
    };
    isMillenial();
  },
};
jonas.calcAge();
```

### The `arguments` keyword

Only regular functions have `arguments` (array-like object with **all** passed values, even extra ones). Arrow functions don't.

```js
const addExpr = function (a, b) {
  console.log(arguments); // [2, 5, 8, 12]
  return a + b;
};
addExpr(2, 5);
addExpr(2, 5, 8, 12); // extra args allowed, visible in arguments

var addArrow = (a, b) => {
  console.log(arguments); // ❌ ReferenceError: arguments is not defined
  return a + b;
};
```

My use case: loop over `arguments` to sum any number of values — `for (let i = 0; i < arguments.length; i++) sum += arguments[i];` (modern way: rest parameters `...nums`, see Section 09).

**Summary:**

| | Regular function | Arrow function |
|---|---|---|
| own `this` | ✅ (depends on call) | ❌ lexical (from parent) |
| `arguments` | ✅ | ❌ |
| use as method | ✅ | ❌ never |
| use inside a method (callback) | needs `self` trick | ✅ perfect |

---

## 11. Memory: Primitives vs Objects

**Memory lifecycle** of every value:
1. **Allocate** — `let temp = 23.7` → engine reserves memory
2. **Use** — read, write, update: `temp = temp + 5`
3. **Release** — when no longer needed, memory is freed for new values

**Where values are stored:**

| Primitives (Number, String, Boolean, Undefined, Null, Symbol, BigInt) | Objects (object literals, arrays, functions, ...) |
|---|---|
| **Call stack** | **Heap** |
| Variable holds the **value itself** | Variable holds a **reference** (memory address) to the object in the heap; the reference itself lives in the call stack |

**Consequences:**

```js
// primitives: copy of the VALUE
let age = 30;
let oldAge = age;
age = 31;
console.log(age, oldAge); // 31 30  → independent

// objects: copy of the REFERENCE → both point to the SAME object
const me = { name: 'Jonas', age: 30 };
const friend = me;
friend.age = 27;
console.log(me.age, friend.age); // 27 27  → both changed!
```

Why `const` objects can be mutated: `const` only freezes the **reference** in the stack. The object in the heap can change. Reassigning (`me = {}`) is what's forbidden.

When a function's EC pops off the stack, its primitives are gone. Objects in the heap stay while something references them.

---

## 12. Object References: Shallow vs Deep Copies

```js
const jessica1 = { firstName: 'Jessica', lastName: 'Williams', age: 27 };

// passing an object to a function passes the REFERENCE → function mutates the original
function marryPerson(originalPerson, newLastName) {
  originalPerson.lastName = newLastName;
  return originalPerson;
}
const marriedJessica = marryPerson(jessica1, 'Davis');
console.log(jessica1.lastName);       // Davis  ← original changed
console.log(marriedJessica === jessica1); // true (same object)
```

**Shallow copy** with the spread operator — copies only the **first level**. Nested objects/arrays are still **shared references**.

```js
const jessica = { firstName: 'Jessica', lastName: 'Williams', age: 27, family: ['Alice', 'Bob'] };

const jessicaCopy = { ...jessica };
jessicaCopy.lastName = 'Davis';   // ✅ only the copy changes (top level)
jessicaCopy.family.push('Mary');  // ❌ original.family ALSO gets 'Mary' (shared array)
```

**Deep copy / clone** with `structuredClone()` — copies everything, nested included.

```js
const jessicaClone = structuredClone(jessica);
jessicaClone.family.push('John');
console.log(jessica.family);      // ['Alice', 'Bob']  ← untouched
console.log(jessicaClone.family); // ['Alice', 'Bob', 'John']
```

| | `const b = a` | `{ ...a }` shallow | `structuredClone(a)` deep |
|---|---|---|---|
| top-level props | shared | copied | copied |
| nested objects/arrays | shared | **shared** | copied |

(`structuredClone` can't copy functions — fine for plain data objects.)

---

## 13. Memory: Garbage Collection

- **Call stack**: a variable environment is simply **deleted** when its EC pops off the stack.
- **Heap**: cleaned by **garbage collection** (the engine's central memory tool). We can't trigger it by hand.

**Mark-and-Sweep algorithm:**
1. **Mark** — starting from **roots** (global EC, active ECs on the stack, active event listeners/timers, closures), mark every reachable object as "alive".
2. **Sweep** — delete every un-marked (unreachable) object and free its memory.

**Memory leak** = objects that are no longer needed but are still reachable (e.g. forgotten event listener or timer, global variables) → never collected.

**Topics for later sections:** Closures (S10), Prototypal inheritance (S14 OOP), Event loop (S16 Async), How the DOM really works (S13).

---

## 14. Cheat Sheet

```
ENGINE     = Call Stack (execution) + Heap (objects)
RUNTIME    = Engine + Web APIs (DOM, timers, fetch) + Callback Queue + Event Loop
JIT        = parse → AST → compile → execute → optimize (during execution)

EXECUTION CONTEXT = { variable environment, scope chain, this }
  - 1 global EC + 1 EC per function CALL
  - stacked in the call stack; top = running
  - arrow functions: NO own this, NO arguments

SCOPE
  global / function / block (let, const only — var is function scoped)
  lexical: depends on WHERE code is written, not how it's called
  lookup goes UP only (inner sees outer, never the reverse)

HOISTING
  function declaration → hoisted with value      ✅ usable before
  var                  → hoisted as undefined    ⚠️ bug source
  let / const          → TDZ → ReferenceError    ✅ safe
  var creates window.x; let/const don't

THIS (depends on the CALL)
  obj.method()   → obj
  fn()           → undefined (strict) / window
  arrow          → this of parent (lexical)
  event handler  → the element
  → never use arrow as a method; do use arrow inside methods

MEMORY
  primitives → call stack, copied by VALUE
  objects    → heap, variables hold a REFERENCE (const object is still mutable)
  { ...obj }            → shallow copy (nested still shared)
  structuredClone(obj)  → deep copy
  GC = mark-and-sweep from roots; leak = unneeded but still reachable
```
