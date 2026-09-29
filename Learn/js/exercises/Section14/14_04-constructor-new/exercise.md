# 14.04 — Constructor functions and the `new` operator: the garden app

> **Main topic:** a constructor function is a normal function (name with a capital letter) called with `new`; `this.x = ...` sets the instance properties; the 4 steps of `new` (empty object, `this` = that object, link to `Constructor.prototype`, return it automatically); `instanceof`; arrow functions can't be constructors; **never** create methods inside the constructor; a "static" function attached to the constructor itself is not reachable from the instances — [JS_S14.md §4](../../../md/JS_S14.md#4-constructor-functions-and-the-new-operator)
> **Also uses:** strict mode and `this` (S08), arrow functions and `this` (S08)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A garden app needs many plant objects with the same shape. Build them from one constructor function, see what `new` does for you, and what goes wrong without it.

## Revise first (10 min)

- [S14 §4 Constructor Functions and the new Operator](../../../md/JS_S14.md#4-constructor-functions-and-the-new-operator): the 4 steps, the ❌ method inside the constructor, the static method.

## Starting point

- `script.js`: `'use strict'` and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The `Plant` constructor

Write `Plant(name, plantedYear)` as a function **expression**. Create `rose` (2021) and `mint` (2024) with `new`, and log them. Then:

```
rose is a Plant: true · a plain object is a Plant: false
```

(The plain object is `{ name: 'Rose' }`: same data, but not built by `Plant`.)

### Task 2 — What `new` did (in comments)

Write the 4 steps of `new Plant('Rose', 2021)` in your own words, and point to the line of your code where each step shows up (or say "done by JS"). Then log `typeof rose`:

```
typeof rose: object
```

Which step made `Plant` return the object, even though it has no `return`?

### Task 3 — Forgetting `new`, and arrow functions (console only)

Try each in the **console** (paste `Plant` there first), read the error, and explain it in a comment:

1. `Plant('Cactus', 2020)` → `TypeError: Cannot set properties of undefined (setting 'name')`. What is `this` in a normal call, in strict mode?
2. `const Pot = size => { this.size = size; }; new Pot(3);` → `TypeError: Pot is not a constructor`. Why can't an arrow function be a constructor?

### Task 4 — Never a method inside the constructor

Make a **second** constructor `BadPlant(name)` that also creates `this.describe = function () { ... }` inside. Create 2 bad plants and compare their `describe` functions:

```
Same describe function: false
```

In a comment: with 10,000 plants, how many `describe` functions exist? (The next exercise shows where methods should go.)

### Task 5 — A "static" helper

Attach a function `help` to `Plant` itself (not to its instances): it logs a tip, then whether `this` is `Plant`. Call it on `Plant`, then check what `rose.help` is:

```
Water in the morning 🌅
this is Plant: true
rose.help: undefined
```

## Rules

- `Plant` is a function expression with a capital letter.
- Lines that throw are tried in the console only; `script.js` runs to the end.

## Expected result

```
Plant {name: 'Rose', plantedYear: 2021}
Plant {name: 'Mint', plantedYear: 2024}
rose is a Plant: true · a plain object is a Plant: false
typeof rose: object
Same describe function: false
Water in the morning 🌅
this is Plant: true
rose.help: undefined
```

## Done when

- [ ] Task 1: 2 plants from one constructor, `instanceof` checked
- [ ] Task 2: the 4 steps of `new` explained
- [ ] Task 3: 2 errors read and explained
- [ ] Task 4: why methods don't belong in the constructor
- [ ] Task 5: a static function, not reachable from instances

## Bonus (optional)

Add a 3rd parameter `waterEveryDays` with a default value of `3` (S10 §1). Create a cactus that needs water every 14 days, and a basil with the default.

## Hints

<details><summary>Task 2</summary>

The object gets its properties from your `this.name = ...` lines (step 2). The link to `Plant.prototype` and the automatic return are done by JS.

</details>

<details><summary>Task 5</summary>

`Plant.help = function () { ... }` adds a property to the function object. `rose` is linked to `Plant.prototype`, not to `Plant`, so it can't see `help`.

</details>
