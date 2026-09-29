# 17.03 — Exporting and importing in ES6 modules

> **Main topic:** **named exports** (`export` before a declaration, or `export { a, b as c }`: many per module, same name on import or renamed with `as`) and **one default export** (`export default value`: the importer picks any name); 3 ways to import: named `{ }`, everything `import * as X` (an object, default in `X.default`), default + named; imports are **hoisted** and are **live connections** (not copies) and **read-only**; `export` only at the top level — [JS_S17.md §3](../../../md/JS_S17.md#3-exporting-and-importing-in-es6-modules)
> **Also uses:** modules (S17 §2), `try...catch` (S16 §18), template literals (S02 §10)
> **Time:** ~35 min · **Run:** open `index.html` with **Live Server** → console

## Goal

A café order module (`menu.js`) with private data, named exports and a default export, used from `script.js` in all 3 import styles. Then prove the imports are live and read-only.

## Revise first (10 min)

- [S17 §3 Exporting and Importing in ES6 Modules](../../../md/JS_S17.md#3-exporting-and-importing-in-es6-modules): the exports table and the 3 ways to import.

## Starting point

- `index.html`: loads `script.js` as a module.
- `menu.js`, `script.js`: `// TODO` markers.
- `style.css`: finished.

## Tasks

### Task 1 — The exporting module (`menu.js`)

1. First line: log `Exporting module: menu.js`.
2. `export let serviceFee = 5;`
3. A **private** `order` array (not exported), and an **exported** `kitchenTickets` array.
4. `export function addToOrder(item, qty)`: push `{ item, qty }` to `order`, push `'2 × mint tea'` to `kitchenTickets`, add `qty` to `serviceFee`, and log `2 mint tea added to the order`.
5. 2 private constants `taxRate = 0.2` and `openingHour = 8`, exported **together at the end**, with `openingHour` renamed to `opens`.
6. `addToOrder` is also the **default** export.

### Task 2 — Way 1: named imports

First line of `script.js`: log `Importing module: script.js`. Then import `addToOrder`, `taxRate` (renamed `tax`) and `opens`. Add 2 mint teas, and log the tax and the opening hour.

Why does `Exporting module: menu.js` come before `Importing module: script.js`?

### Task 3 — Way 2: import everything

Import everything as `Menu`. Add 3 msemen with it, then check that `Menu.default` is the same function as `Menu.addToOrder`, and log `Menu.taxRate`.

### Task 4 — Way 3: default + named, and the live connection

Import the default export as `add`, plus `serviceFee` and `kitchenTickets`. Log the fee, add 1 harira and 4 orange juices with `add`, and log the fee and the tickets again:

```
Service fee now: 10
Service fee now: 15 · tickets: 2 × mint tea, 3 × msemen, 1 × harira, 4 × orange juice
```

`serviceFee` changed **inside** `menu.js`. Why does `script.js` see the new value?

### Task 5 — Read-only and private

1. In a `try...catch`, do `serviceFee = 0` and log the error.
2. Log `typeof order`.
3. In `menu.js`, put an `export` inside an `if (true) { }` block for a moment: what error? Undo it.

How many times did `Exporting module: menu.js` appear, even though you imported it 3 times?

## Rules

- `order` stays private; only `menu.js` changes `serviceFee`.
- One default export only.

## Expected result

```
Exporting module: menu.js
Importing module: script.js
2 mint tea added to the order
Tax: 0.2 · opens at 8
3 msemen added to the order
Menu.default is Menu.addToOrder: true · Menu.taxRate: 0.2
Service fee now: 10
1 harira added to the order
4 orange juice added to the order
Service fee now: 15 · tickets: 2 × mint tea, 3 × msemen, 1 × harira, 4 × orange juice
TypeError: Assignment to constant variable.
undefined
```

## Done when

- [ ] Task 1: named (inline and grouped, with a rename) and default exports
- [ ] Task 2: named imports, and hoisting explained
- [ ] Task 3: a namespace import, `default` found in it
- [ ] Task 4: default import, and the live connection proved
- [ ] Task 5: read-only imports, private data, top-level `export` only

## Bonus (optional)

The lesson says: don't mix default and named imports in real code. Rewrite `script.js` with **one** import style only, and say which one you'd choose for a module like `menu.js`.

## Hints

<details><summary>Task 1</summary>

The grouped export is one `export { ... }` statement, with `as` for the rename. The default export gives the function itself (its value), not a new name.

</details>

<details><summary>Task 4</summary>

An import is a link to the exported variable itself, not a copy of its value at import time.

</details>
