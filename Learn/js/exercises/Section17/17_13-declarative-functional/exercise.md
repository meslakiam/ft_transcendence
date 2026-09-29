# 17.13 — Declarative and functional JavaScript principles

> **Main topic:** **imperative** code says HOW (every step), **declarative** code says WHAT (the steps are abstracted away: `map`, `filter`, `reduce`); **functional programming**: combine **pure functions** (no side effects, same inputs → same output), avoid **mutating** data (**immutability**: copy, change the copy, return it); declarative syntax: destructuring, spread, ternary, template literals; you don't have to be 100 % functional — [JS_S17.md §13](../../../md/JS_S17.md#13-declarative-and-functional-javascript-principles)
> **Also uses:** `map` / `filter` / `reduce` (S11), spread (S09 §3), destructuring with defaults (S09 §2), `Object.freeze` (S17 §14, a first look)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Rewrite loops as descriptions, sort functions into pure and impure, and change a café menu **without ever changing it**: every change returns a new menu.

## Revise first (10 min)

- [S17 §13 Declarative and Functional JavaScript Principles](../../../md/JS_S17.md#13-declarative-and-functional-javascript-principles): the table, the key words, the techniques.

## Starting point

- `script.js`: a `menu`, some **imperative** code (3 loops), 6 small functions to judge, and `// TODO` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Imperative → declarative

Rewrite the 3 loops with `map`, `filter` (+ `map`) and `reduce`, each in one expression. Same log:

```
For 2: 24, 16, 40, 30 · cheap: Mint tea, Msemen · total: 55
```

What did you **not** have to write any more (think: counters, lengths, empty arrays)?

### Task 2 — Pure or impure? (in comments)

For each of the 6 functions: pure or impure, and why (which side effect, or which outside value it depends on)? Then write a **pure** version of `countOrder` (it takes the count and returns the new one) and of `raiseAll` (it returns a new list).

### Task 3 — Change data without changing it

Write 3 pure functions that return a **new** list:

- `addItem(list, item)` (spread);
- `setPrice(list, name, price)` (`map` + spread for the changed item only);
- `removeItem(list, name)` (`filter`).

Chain them: add a coffee at 10, set harira to 22, remove the msemen:

```
New menu: Mint tea 12, Harira 22, Orange juice 15, Coffee 10
menu is unchanged: 4 items · Harira still 20
```

### Task 4 — Declarative syntax

Write `describe(item, options)` with destructuring in both parameters (`{ name, price }` and `{ currency = 'DH' } = {}`), a template literal, and a ternary that adds ` ⭐` when the price is above 15:

```
Harira: 20 DH ⭐ | Msemen: 8 MAD
```

### Task 5 — `Object.freeze` (last: it changes a shared object)

1. Make `frozen = Object.freeze([...menu])`. Try to `push` into it (in a `try...catch`): what error?
2. Now change `frozen[0].price = 99` and log `frozen[0].price` and `menu[0].price`:

```
push: TypeError
frozen[0].price: 99 · menu[0].price: 99
```

Why could you change the price of a frozen array's item, and why did `menu` change too?

## Rules

- Tasks 1, 3, 4: no loops, no mutation of `menu`.
- Task 5 goes last.

## Expected result

```
For 2: 24, 16, 40, 30 · cheap: Mint tea, Msemen · total: 55
For 2: 24, 16, 40, 30 · cheap: Mint tea, Msemen · total: 55
New menu: Mint tea 12, Harira 22, Orange juice 15, Coffee 10
menu is unchanged: 4 items · Harira still 20
Harira: 20 DH ⭐ | Msemen: 8 MAD
push: TypeError
frozen[0].price: 99 · menu[0].price: 99
```

## Done when

- [ ] Task 1: 3 loops rewritten declaratively
- [ ] Task 2: 6 functions judged, 2 made pure
- [ ] Task 3: add / change / remove without mutation
- [ ] Task 4: destructuring, defaults, template, ternary
- [ ] Task 5: `Object.freeze` is shallow, and shared objects explained

## Bonus (optional)

A side effect can't always be avoided (logging, the DOM). In your code, which lines are side effects? Move them to the end, so all the logic above them is pure.

## Hints

<details><summary>Task 3</summary>

In `setPrice`, `map` returns the item unchanged when the name doesn't match, and a **new** object `{ ...item, price }` when it does.

</details>

<details><summary>Task 5</summary>

`Object.freeze` locks the array itself (its slots), not the objects inside it. And `[...menu]` copied the slots, not the objects: both arrays point to the same 4 objects.

</details>
