# 14.09 — ES6 classes: the library's books

> **Main topic:** `class X { constructor() {...} method() {...} }` (no commas between methods); `new` runs the constructor; methods land on `X.prototype`; a class is a special **function** (syntactic sugar over constructor functions); classes are **not hoisted**, are **first-class citizens** (pass them to functions), and their body always runs in **strict mode** — [JS_S14.md §9](../../../md/JS_S14.md#9-es6-classes)
> **Also uses:** rest and spread (S09 §3–4), `map` (S11 §8), destructuring (S09 §2)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A library app stores books. Write the `Book` class, prove it's still a constructor function with a prototype underneath, and test the 3 rules of classes.

## Revise first (10 min)

- [S14 §9 ES6 Classes](../../../md/JS_S14.md#9-es6-classes): the class, the proof, and the 3 things to remember.

## Starting point

- `script.js`: `CURRENT_YEAR = 2026` and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The `Book` class

A class **declaration** `Book`: the constructor takes `title`, `author`, `year`; methods `age()` and `describe()`. Create `dune`:

```
Dune by Frank Herbert (1965) · 61 years old
```

`describe` calls `this.age()`.

### Task 2 — It's still a constructor function

```
typeof Book: function · age on the prototype: true · dune linked: true
```

Then add a method **the old way**: `Book.prototype.shout = function () {...}` that returns the title in capitals with `!!!`:

```
DUNE!!!
```

### Task 3 — Classes are not hoisted

Move your `const dune = new Book(...)` line **above** the class, run, and read the error. Move it back. In a comment: how is this different from a function declaration?

### Task 4 — Classes are first-class citizens

Write `createMany(SomeClass, argsList)`: it receives a **class** and an array of argument arrays, and returns an array of new instances. Use it to build a shelf of 2 books:

```
Shelf: The Alchemist, Season of Migration to the North
The Alchemist by Paulo Coelho (1988) · 38 years old
Season of Migration to the North by Tayeb Salih (1966) · 60 years old
```

Then use the **same** function with a tiny `Magazine` class (one `name` property):

```
Magazines: Time, Wired · first is a Magazine: true
```

### Task 5 — The class body is strict (console)

In the console, take the method out of the object and call it alone:

```js
const { describe } = dune;
describe();
```

Read the error. `this` is `undefined`: why, even if you open a page **without** `'use strict'`? (Hint: the class body.)

## Rules

- No commas between the methods of a class.
- `createMany` works with **any** class.

## Expected result

```
Dune by Frank Herbert (1965) · 61 years old
typeof Book: function · age on the prototype: true · dune linked: true
DUNE!!!
Shelf: The Alchemist, Season of Migration to the North
The Alchemist by Paulo Coelho (1988) · 38 years old
Season of Migration to the North by Tayeb Salih (1966) · 60 years old
Magazines: Time, Wired · first is a Magazine: true
```

(and in the console: `TypeError: Cannot read properties of undefined (reading 'title')`)

## Done when

- [ ] Task 1: a class with a constructor and 2 methods
- [ ] Task 2: the class proved to be a function with a prototype
- [ ] Task 3: the "not hoisted" error seen
- [ ] Task 4: a class passed as an argument
- [ ] Task 5: strict mode in the class body explained

## Bonus (optional)

Write the same `Book` as a class **expression** (`const Book2 = class { ... }`). Does anything change when you use it?

## Hints

<details><summary>Task 4</summary>

`map` over `argsList`: each item is an array of arguments. Spread it into a `new` call on the class you received as a parameter.

</details>
