# 11.02 — The `at` Method: Latest readings

> **Main topic:** `at(i)`: like `[i]`, but negative indexes count from the end (`at(-1)` is the last element); it works on strings too, and fits at the end of a method chain — [JS_S11.md §2](../../../md/JS_S11.md#2-the-at-method)
> **Also uses:** `slice` (S11 §1), `filter` (S11 §10), `toFixed` (S02 §12)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A weather screen always shows the **latest** reading, the change since the one before, and the last order of a shop. Reading from the end is where `at` shines: no more `length - 1`. You compare it with the old ways and use it on strings and at the end of a chain.

## Revise first (10 min)

- [S11 §2 The at Method](../../../md/JS_S11.md#2-the-at-method).

## Starting point

- `script.js`: `readings` (oldest first), a `city` string, an `orders` array of objects, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — 3 ways to get the last element

With `length - 1`, with `slice(-1)[0]`, and with `at(-1)`:

```
22.9 · 22.9 · 22.9
```

### Task 2 — Positive and negative indexes

```
First: 21.5 · before last: 24.2
```

### Task 3 — `at` on a string

The first and last letter of `city`, and its length:

```
C…a (10 letters)
```

### Task 4 — The last change

Compute the latest reading minus the one before (both with `at`). Log the raw number, then show it with 1 decimal and an arrow (`📉` if it went down, else `📈`):

```
-1.3000000000000007
Last change: -1.3° 📉
```

### Task 5 — `at` at the end of a chain

1. The last order and its status:

```
Last order: #104 (pending)
```

2. The id of the last **delivered** order: `filter` the delivered ones, then `at(-1)` in the same chain:

```
Last delivered order: #103
```

Write in a comment why `at(-1)` is nicer than `[… .length - 1]` at the end of a chain.

### Task 6 — Out of range

```
at(10): undefined · at(-10): undefined
```

## Rules

- Tasks 2–6: `at` only, no `[length - 1]`.

## Expected result

```
22.9 · 22.9 · 22.9
First: 21.5 · before last: 24.2
C…a (10 letters)
-1.3000000000000007
Last change: -1.3° 📉
Last order: #104 (pending)
Last delivered order: #103
at(10): undefined · at(-10): undefined
```

## Done when

- [ ] Task 1: 3 ways compared
- [ ] Task 2: positive and negative indexes
- [ ] Task 3: `at` on a string
- [ ] Task 4: the change, rounded for display
- [ ] Task 5: `at` after `filter`, and why it's nicer
- [ ] Task 6: out of range gives `undefined`

## Bonus (optional)

Show the trend of the last 3 readings as arrows, oldest to newest: `📈 📈 📉` (compare `at(-3)` with `at(-4)`, `at(-2)` with `at(-3)`, `at(-1)` with `at(-2)`). Can you do it with a loop from `-3` to `-1`?

## Hints

<details><summary>Task 5</summary>

In a chain, the array has no name, so `length - 1` would need a variable first. `at(-1)` reads the last element of whatever array the previous method returned.

</details>

