# 11.03 — `forEach`: Weekly step counter

> **Main topic:** `forEach(callback)`: the array calls your function once per element with `(element, index, array)`; it returns `undefined` and can't `break`, unlike `for-of` — [JS_S11.md §3](../../../md/JS_S11.md#3-foreach)
> **Also uses:** `for-of` with `.entries()` (S09 §9), callbacks (S10 §4), ternary (S02 §21)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A fitness app shows a week of step counts: which days reached the goal, how each day compares with the day before, and the total. You write the same loop with `for-of` and with `forEach`, use all 3 callback parameters, and find the 2 things `forEach` can't do.

## Revise first (10 min)

- [S11 §3 forEach](../../../md/JS_S11.md#3-foreach): both versions and the table.

## Starting point

- `script.js`: `steps` (Monday to Sunday), `days`, `GOAL`, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — `for-of` first

Loop with `for-of` and `.entries()`. Each day gets `✅` if it reached the goal, else `❌`:

```
Mon: 8200 ✅
Tue: 4300 ❌
Wed: 12050 ✅
Thu: 9800 ✅
Fri: 3100 ❌
Sat: 15000 ✅
Sun: 7600 ❌
```

### Task 2 — The same with `forEach`

Log `---`, then write the same with `forEach` and a function expression `function (count, i) { … }`. Same output.

Write in a comment: in `forEach`, who decides the order of the parameters, you or the array?

### Task 3 — The 3rd parameter

Log `---`, then use the **3rd** parameter of the callback (the whole array) to show the change from the day before (no change shown for Monday):

```
Mon: 8200
Tue: 4300 (-3900)
Wed: 12050 (+7750)
Thu: 9800 (-2250)
Fri: 3100 (-6700)
Sat: 15000 (+11900)
Sun: 7600 (-7400)
```

### Task 4 — A total

With `forEach` and an **arrow** callback, add up the week in an outer variable:

```
Week total: 60050
```

### Task 5 — What `forEach` returns, and `break`

1. Store the result of a `forEach` call in a `const` and log it:

```
forEach returns: undefined
```

2. Find the first day under 5000 steps and **stop** there. Try `break` inside a `forEach` callback: write the error in a comment. Then do it with `for-of`:

```
First lazy day: Tue
```

## Rules

- Tasks 2–4: `forEach` only.
- No `steps[i]` inside a `forEach` callback: use its parameters.

## Expected result

```
Mon: 8200 ✅
Tue: 4300 ❌
Wed: 12050 ✅
Thu: 9800 ✅
Fri: 3100 ❌
Sat: 15000 ✅
Sun: 7600 ❌
---
Mon: 8200 ✅
Tue: 4300 ❌
Wed: 12050 ✅
Thu: 9800 ✅
Fri: 3100 ❌
Sat: 15000 ✅
Sun: 7600 ❌
---
Mon: 8200
Tue: 4300 (-3900)
Wed: 12050 (+7750)
Thu: 9800 (-2250)
Fri: 3100 (-6700)
Sat: 15000 (+11900)
Sun: 7600 (-7400)
Week total: 60050
forEach returns: undefined
First lazy day: Tue
```

The Task 5 error: `SyntaxError: Illegal break statement`.

## Done when

- [ ] Task 1: `for-of` with `.entries()`
- [ ] Task 2: `forEach`, and who decides the parameters
- [ ] Task 3: the array parameter used
- [ ] Task 4: a total with `forEach`
- [ ] Task 5: `undefined`, and why `break` fails

## Bonus (optional)

Log the best day with `forEach`: `Best day: Sat (15000 steps)`. Then write the same with `reduce` after §11, and compare.

## Hints

<details><summary>Task 2</summary>

The array calls your function with `(element, index, array)`, always in this order. You choose the **names** only.

</details>

<details><summary>Task 3</summary>

`arr[i - 1]` is the day before. Show a `+` sign yourself for positive changes.

</details>

<details><summary>Task 5</summary>

`break` only works inside a loop statement. Inside a callback, you're inside a **function**, not a loop: `forEach` keeps calling it for every element.

</details>
