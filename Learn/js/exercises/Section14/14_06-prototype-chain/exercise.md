# 14.06 — Prototypal inheritance and the prototype chain

> **Main topic:** when a property isn't on the object, JS looks on its prototype, then on that prototype's prototype, until `null`: the **prototype chain** (like the scope chain, for objects); every chain ends with `Object.prototype` → `null`; `hasOwnProperty` lives on `Object.prototype`; `Plant.prototype.constructor` points back to `Plant`; `Object.getPrototypeOf(obj)` is the standard way to read the link — [JS_S14.md §6](../../../md/JS_S14.md#6-prototypal-inheritance-and-the-prototype-chain)
> **Also uses:** `while` loops (S03 §18), `forEach` / `join` (S11)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Climb the chain from a plant to `null`, write a function that says **where** a property is found, and another that prints the whole chain of any object.

## Revise first (10 min)

- [S14 §6 Prototypal Inheritance and the Prototype Chain](../../../md/JS_S14.md#6-prototypal-inheritance-and-the-prototype-chain): the diagram and the `__proto__` note.

## Starting point

- `script.js`: `Plant` with `age()` on its prototype, and `rose`. One `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Climb by hand

```
1 up: true · 2 up: true · 3 up: null
```

(1 up: `rose.__proto__` is `Plant.prototype`; 2 up: the next one is `Object.prototype`; 3 up: log the value itself.)

### Task 2 — `whereIs(obj, key)`

Write `whereIs(obj, key)`: start at `obj` and move up with `Object.getPrototypeOf` until `null`. At each step, if that object **owns** `key`, return `'the object itself'` (first step) or `'Plant.prototype'`, `'Object.prototype'`... (the step's `constructor.name` + `.prototype`). If never found, return `'nowhere'`.

```
name → the object itself
age → Plant.prototype
hasOwnProperty → Object.prototype
fly → nowhere
```

`rose.hasOwnProperty(...)` works, but `rose` doesn't have it and `Plant.prototype` doesn't either: explain how the call finds it.

### Task 3 — The way back: `constructor`

```
Plant.prototype.constructor is Plant: true · rose.constructor: Plant
```

`rose` has no own `constructor` property: where did `rose.constructor` come from? Then try `console.dir(Plant.prototype.constructor)` in the console.

### Task 4 — `chainOf(obj)`

Write `chainOf(obj)` that returns the names of all the prototypes above `obj`, then `null`:

```
rose: Plant → Object → null
{}: Object → null
[1, 2]: Array → Object → null
new Date(): Date → Object → null
new Map(): Map → Object → null
a function: Function → Object → null
```

What do all the chains have in common? Which object is at the top of every chain, just before `null`?

## Rules

- Tasks 2 and 4 use `Object.getPrototypeOf` in a loop (no `__proto__` there).
- `whereIs` and `chainOf` work for **any** object, not just plants.

## Expected result

```
1 up: true · 2 up: true · 3 up: null
name → the object itself
age → Plant.prototype
hasOwnProperty → Object.prototype
fly → nowhere
Plant.prototype.constructor is Plant: true · rose.constructor: Plant
rose: Plant → Object → null
{}: Object → null
[1, 2]: Array → Object → null
new Date(): Date → Object → null
new Map(): Map → Object → null
a function: Function → Object → null
```

## Done when

- [ ] Task 1: 3 steps up, to `null`
- [ ] Task 2: `whereIs` finds own, inherited and missing properties
- [ ] Task 3: `constructor` found through the chain
- [ ] Task 4: `chainOf` for 6 kinds of objects

## Bonus (optional)

`whereIs([1, 2], 'map')` and `whereIs([1, 2], 'length')`: what do you get? And `whereIs('mint', 'toUpperCase')`? (A string is boxed into an object when you use a method on it.)

## Hints

<details><summary>Task 2</summary>

Keep "where I am now" in a `let`, starting at `obj`. Loop while it isn't `null`: check if it owns `key`, and if not, replace it with its own prototype.

</details>

<details><summary>Task 4</summary>

Start from the **prototype** of `obj` (not `obj` itself). Each prototype has a `constructor` whose `name` is the label. Push the names into an array, add `'null'`, then `join(' → ')`.

</details>
