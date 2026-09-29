# 17.12 — Let's fix some bad code: part 1

> **Main topic:** refactoring working code into readable code, following the lesson's table: `var` → `const` / `let` + `'use strict'`; names that say what things are; one helper instead of a copied `if` / `else` (with `?.` and `??`); a default parameter instead of `if (!x) x = ...`; enhanced object literals; template literals and ternaries instead of `+` string building — [JS_S17.md §12](../../../md/JS_S17.md#12-lets-fix-some-bad-code-part-1)
> **Also uses:** optional chaining and `??` (S09 §11, §6), default parameters (S10 §1), enhanced object literals (S09 §10), `for...of` (S09 §9)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console

## Goal

A café's order code: each waiter may only take orders up to a limit; orders above it are refused, older ones above it get a "needs manager" flag, and big orders are listed. It works, but nobody wants to read it. Clean it up **without** changing what it does.

## Revise first (10 min)

- [S17 §12 Let's Fix Some Bad Code: Part 1](../../../md/JS_S17.md#12-lets-fix-some-bad-code-part-1): the table of problems and fixes, and the code after part 1.

## Starting point

- `script.js`: the bad code (it works). Run it first and **save its output** (copy it into a comment): it's your reference.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Strict mode and `const`

Add `'use strict'` and replace every `var` (`const` when it never changes, `let` when it must).

### Task 2 — Names that say what they are

Rename: `orders` stays, `lims` → `orderLimits`, `add` → `addOrder` (parameters: `amount`, `item`, `waiter`), `check` → `checkOrders`, `bigOnes` → `logBigOrders` (parameter `bigLimit`), `el` → `order`, `l` → `limit`, `out` → `output`.

### Task 3 — One helper for the limit

The 6-line `if` / `else` that finds a waiter's limit is written twice. Replace both with one arrow function `getLimit(waiter)` (one line, with `?.` and `??`).

### Task 4 — Modern syntax

- `if (!w) w = 'karim'` → a default parameter;
- `{ amount: a, item: i, waiter: w }` → an enhanced object literal;
- the `+ ' / '` line → a template literal (and a ternary if it helps);
- a `for...of` with a one-line body can lose its `{ }`.

### Task 5 — Same output

Run it and compare with your saved reference:

```
🎂 / 🎉 / 🎈
```

and the logged array: 8 orders, with `flag: 'needs manager'` on the wedding cake (450 > salma's 400) and the party menu (250 > karim's 100). The juice for Youssef was refused (no limit = 0).

Which of the lesson's clean-code rules does this code **still** break? (Look at who changes `orders`.) That's part 2.

## Rules

- The behaviour doesn't change: same logs, same final `orders`.
- No new features: only readability.

## Expected result

```
🎂 / 🎉 / 🎈
(8) [{…}, {…}, {…}, {…}, {…}, {…}, {…}, {…}]
```

(the 3rd and 6th orders have `flag: 'needs manager'`; the last 2 are the harira and the birthday menu)

## Done when

- [ ] Task 1: `'use strict'`, no `var`
- [ ] Task 2: every name says what it holds or does
- [ ] Task 3: one `getLimit` helper with `?.` and `??`
- [ ] Task 4: default parameter, enhanced literal, template literal
- [ ] Task 5: exactly the same output, and the remaining problem named

## Bonus (optional)

`logBigOrders` still builds a string and cuts off the last `' / '` with `slice(0, -2)` (look closely: the output even ends with a space). Is there an array method that puts a separator only **between** items? (Part 2 uses it.)

## Hints

<details><summary>Task 3</summary>

`orderLimits?.[waiter]` reads the limit (or `undefined`); `?? 0` gives 0 when there's none.

</details>
