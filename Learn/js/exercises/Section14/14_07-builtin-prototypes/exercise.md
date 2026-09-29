# 14.07 — Prototypal inheritance on built-in objects

> **Main topic:** built-ins work the same way: an array literal is linked to `Array.prototype` (→ `Object.prototype` → `null`); you *can* add a method to `Array.prototype` and every array gets it, but it's a **bad idea** in real code (future JS versions, team name clashes); DOM elements have a long chain (`HTMLHeadingElement` → `HTMLElement` → `Element` → `Node` → `EventTarget` → `Object`); functions are objects linked to `Function.prototype` (where `call`, `apply`, `bind` live) — [JS_S14.md §7](../../../md/JS_S14.md#7-prototypal-inheritance-on-built-in-objects)
> **Also uses:** Sets and spread (S09 §3, §14), the DOM tree of types (S13 §1), `bind` (S10 §7)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → console

## Goal

Arrays, the page's elements and even functions are objects with prototype chains. Follow them with `chainOf` (from 14.06), add your own method to every array, and understand why you shouldn't do that in real projects.

## Revise first (10 min)

- [S14 §7 Prototypal Inheritance on Built-In Objects](../../../md/JS_S14.md#7-prototypal-inheritance-on-built-in-objects): arrays, `unique`, the warning, DOM, functions.

## Starting point

- `script.js`: `chainOf(obj)` (finished), `orders` (7 table numbers), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page with an `<h1>` and a `<main class="card">`.

## Tasks

### Task 1 — An array literal is `new Array`

```
orders.__proto__ is Array.prototype: true · next one is Object.prototype: true
orders: Array → Object → null
```

### Task 2 — Add a method to every array

Add `unique()` to `Array.prototype`: it returns a new array without duplicates (a Set inside a spread, with `this`). Use it on `orders` and on a brand new array:

```
Tables with orders: 3, 6, 5, 9
Drinks: tea, coffee, juice
```

(The drinks array: `['tea', 'coffee', 'tea', 'juice', 'coffee']`.)

### Task 3 — Why it's a bad idea (in comments)

1. JS added `Array.prototype.at` in 2022 and `toSorted` in 2023. Imagine a site that had its own `Array.prototype.at` doing something **different** since 2018. What breaks?
2. You write `Array.prototype.unique` in your part of a team project, and a teammate writes a different `unique` in theirs. Which one wins?
3. What's the safe way to get the same result? (A normal function `unique(arr)`.)

### Task 4 — DOM elements

```
h1: HTMLHeadingElement → HTMLElement → Element → Node → EventTarget → Object → null
main: HTMLElement → Element → Node → EventTarget → Object → null
document: HTMLDocument → Document → Node → EventTarget → Object → null
```

Compare the `h1` line with the diagram of S13 §1: it's the same chain, now seen from the object side. Why is there no `HTMLMainElement`?

### Task 5 — Functions are objects

```
arrow function: Function → Object → null
bind lives on Function.prototype: true
```

Then run `console.dir(x => x + 1)` and open it: find `bind`, `call` and `apply` in its `[[Prototype]]`.

## Rules

- `unique` uses `this` (the array it's called on), not a parameter.
- Tasks 1, 4, 5: every line comes from `chainOf` or a real check.

## Expected result

```
orders.__proto__ is Array.prototype: true · next one is Object.prototype: true
orders: Array → Object → null
Tables with orders: 3, 6, 5, 9
Drinks: tea, coffee, juice
h1: HTMLHeadingElement → HTMLElement → Element → Node → EventTarget → Object → null
main: HTMLElement → Element → Node → EventTarget → Object → null
document: HTMLDocument → Document → Node → EventTarget → Object → null
arrow function: Function → Object → null
bind lives on Function.prototype: true
```

## Done when

- [ ] Task 1: the array's chain
- [ ] Task 2: `unique` on every array
- [ ] Task 3: 3 reasons / answers about extending built-ins
- [ ] Task 4: 3 DOM chains
- [ ] Task 5: the function chain, and where `bind` lives

## Bonus (optional)

`chainOf(5)` works even though `5` is a primitive. What does it print, and why? (Think about what happens when you write `(5).toFixed(2)`.)

## Hints

<details><summary>Task 2</summary>

Inside a method, `this` is the array it was called on. A Set drops duplicates; spread it back into `[]`.

</details>

<details><summary>Task 5</summary>

`Function.prototype.hasOwnProperty('bind')`: does the prototype object own `bind`?

</details>
