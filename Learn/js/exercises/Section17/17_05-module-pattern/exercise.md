# 17.05 — The module pattern: the kitchen queue

> **Main topic:** before ES6 modules: an **IIFE** that runs once and **returns an object** (the public API), while everything else stays private inside the function; **closures** keep the private data alive after the IIFE has finished; the traps: returning an internal array gives outside code a way in, and a shallow copy still shares the objects (`structuredClone` makes a deep copy); the pattern's problems: script order, global scope, no bundling — [JS_S17.md §5](../../../md/JS_S17.md#5-the-module-pattern)
> **Also uses:** IIFE (S10 §9), closures (S10 §10), spread (S09 §3), shallow vs deep copies (S08)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

The café kitchen keeps a queue of orders. Build it as an old-school module: nobody can touch the queue directly, only through `add`, `serveNext`, `getWaiting` and `stats`. Then find the 2 ways private data can still leak.

## Revise first (10 min)

- [S17 §5 The Module Pattern](../../../md/JS_S17.md#5-the-module-pattern): both versions, the 2 ⚠️ notes, and the 3 problems.

## Starting point

- `script.js`: only `// TODO Task N` markers (a normal script, not a module).
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The `OrderQueue` module

An IIFE stored in `OrderQueue`, with:

- private: `_queue` (an array of `{ table, item }`) and `_served` (a counter);
- `add(table, item)`: queue it and log `Table 4: Mint tea queued (1 waiting)`;
- `serveNext()`: take the **first** order out, count it, log `Served Mint tea to table 4` (or `Nothing to serve`);
- `getWaiting()`: the waiting orders (Task 5 decides how);
- `stats()`: returns `{ waiting, served }`.

It returns only the 4 functions.

### Task 2 — Use the public API

Add table 4's mint tea, table 7's harira, table 2's msemen; serve 2 orders; log the stats:

```
Table 4: Mint tea queued (1 waiting)
Table 7: Harira queued (2 waiting)
Table 2: Msemen queued (3 waiting)
Served Mint tea to table 4
Served Harira to table 7
{waiting: 1, served: 2}
```

### Task 3 — Private for real

```
OrderQueue._queue: undefined
```

### Task 4 — Why it still works (in comments)

The IIFE finished running long ago. How can `add` still push into `_queue`? Use the word **closure**.

### Task 5 — The leak

Try 3 versions of `getWaiting`, one after the other, and test each one:

1. `return _queue;` → then from outside, push a free cake into what `getWaiting()` returns. Log the stats: `waiting` went up. Why?
2. `return [..._queue];` → pushing doesn't change the queue any more. But change `getWaiting()[0].item = 'Water'`, then log `getWaiting()[0].item`: it says `Water`. Why?
3. `return structuredClone(_queue);` → the same test: the real item is safe.

Keep version 3.

### Task 6 — The problems of the pattern (in comments)

The lesson lists 3 problems of this pattern. Explain each one with the kitchen app: what if `OrderQueue` lived in its own file, and 5 other files used it?

## Rules

- Only the 4 public functions are reachable from outside.
- `getWaiting` never gives out the real array or the real objects (final version).

## Expected result

```
Table 4: Mint tea queued (1 waiting)
Table 7: Harira queued (2 waiting)
Table 2: Msemen queued (3 waiting)
Served Mint tea to table 4
Served Harira to table 7
{waiting: 1, served: 2}
OrderQueue._queue: undefined
```

Then, for Task 5: version 1 → `waiting` goes from 1 to 2; version 2 → the item becomes `Water`; version 3 → the item stays `Msemen`.

## Done when

- [ ] Task 1: an IIFE module with private data and 4 public functions
- [ ] Task 2: used through its API
- [ ] Task 3: private data unreachable
- [ ] Task 4: closures explained
- [ ] Task 5: 2 leaks found, deep copy used
- [ ] Task 6: the 3 problems explained

## Bonus (optional)

The lesson's "my version" has a bug in `remove` (it lowers the total but never deletes the product). Add `cancel(table)` to your module: it removes that table's order from the queue. Test it on a table that isn't in the queue too.

## Hints

<details><summary>Task 1</summary>

The object the IIFE returns is what `OrderQueue` holds: put only the 4 functions in it (enhanced object literal).

</details>

<details><summary>Task 5</summary>

Spreading into `[...]` makes a new array, but its items are the **same objects** as in `_queue` (a shallow copy).

</details>
