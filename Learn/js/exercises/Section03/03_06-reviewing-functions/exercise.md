# 03.06 — Reviewing Functions: Phone warranty checker

> **Main topic:** the 3 ways to write a function, local parameters, `return` in different branches, and `-1` as "no valid result" — [JS_S03.md §6](../../../md/JS_S03.md#6-reviewing-functions)
> **Also uses:** functions calling functions (S03 §5), ternary (S02 §21), `if / else` (S02 §11)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console

## Goal

A phone shop checks how many months of warranty each phone still has. You write the checker with all 3 kinds of functions, return a real number or `-1` when the warranty is over, and use those return values in another function. You also prove that parameters live only inside their function.

## Revise first (10 min)

- [S03 §6 Reviewing Functions](../../../md/JS_S03.md#6-reviewing-functions): the table, `yearsUntilRetirement`, and the 3 points to remember.
- [S03 §3](../../../md/JS_S03.md#3-function-declarations-vs-expressions) and [§4](../../../md/JS_S03.md#4-arrow-functions): declaration, expression, arrow.

## Starting point

- `script.js`: `'use strict';`, the "today" constants (`CURRENT_YEAR` = 2026, `CURRENT_MONTH` = 9), `WARRANTY_MONTHS` (24), and one `// TODO Task N` marker per task.
- `index.html`: a shop screen (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

**The 5 phones:**

| Phone | Bought (year, month) |
|---|---|
| `Galaxy S24` | 2025, 3 |
| `Pixel 8` | 2024, 10 |
| `iPhone 13` | 2023, 1 |
| `Redmi Note 13` | 2024, 9 |
| `Nothing Phone` | 2026, 2 |

## Tasks

### Task 1 — 3 ways, 3 functions

| Function | Kind | Returns |
|---|---|---|
| `monthsSince(year, month)` | **declaration** | the number of months from that date to today |
| `plural(n, word)` | **arrow** | `'1 month'`, `'6 months'`, `'0 months'`: the word gets an `s` except when `n` is `1` |
| `warrantyLeft(product, year, month)` | **expression** | (Task 2) |

Test the first 2:

`monthsSince(2025, 3)` → `18` · `monthsSince(2024, 10)` → `23` · `monthsSince(2026, 9)` → `0`
`plural(1, 'month')` → `1 month` · `plural(6, 'month')` → `6 months` · `plural(0, 'month')` → `0 months`

### Task 2 — 2 branches, 2 kinds of return

`warrantyLeft(product, year, month)`:
- uses `monthsSince` to know how many months are used, then computes the months left
- more than 0 left → logs `📱 <product>: <n months> of warranty left` and **returns** the months left
- else → logs `❌ <product>: warranty expired` and **returns** `-1`

The months text comes from `plural`.

### Task 3 — Use the return values

Call `warrantyLeft` for the 5 phones. Store each result in a `const` (`left1` … `left5`), and log it right after the call:

```
📱 Galaxy S24: 6 months of warranty left
6
📱 Pixel 8: 1 month of warranty left
1
❌ iPhone 13: warranty expired
-1
❌ Redmi Note 13: warranty expired
-1
📱 Nothing Phone: 17 months of warranty left
17
```

Look at the Redmi: bought exactly 24 months ago. Write in a comment why it's expired and not "0 months left".

### Task 4 — `-1` means "skip me"

Write the arrow `addIfValid(total, left)`: it returns `total` unchanged when `left` is `-1`, else `total + left`.

Start with `let total = 0;` and add the 5 results with `addIfValid`. Log:

```
Total warranty left: 24 months
```

Answer in a comment: why is `-1` a good "no result" value here, and why would `0` be a bad one?

### Task 5 — Parameters are local

1. At the top of the file, under the constants, add `const year = 1999;` and `const month = 1;`. Reload. Nothing changes. Write in a comment why the functions still use the right year.
2. Under `// TODO Task 5`, log the variable you created inside `warrantyLeft` for the months used. Write the error in a comment, then delete that line.
3. Answer in a comment: of your 3 functions, which one could you call **above** its own line? Why only that one?

Remove the `year` and `month` constants when you're done.

## Rules

- `monthsSince` is a declaration, `plural` and `addIfValid` are arrows, `warrantyLeft` is an expression.
- `warrantyLeft` has exactly 2 `return` lines, one per branch.
- `monthsSince` and `plural` return values. They never log.
- The numbers `2026`, `9` and `24` appear only in the constants.

## Expected result

```
18
23
0
1 month
6 months
0 months
📱 Galaxy S24: 6 months of warranty left
6
📱 Pixel 8: 1 month of warranty left
1
❌ iPhone 13: warranty expired
-1
❌ Redmi Note 13: warranty expired
-1
📱 Nothing Phone: 17 months of warranty left
17
Total warranty left: 24 months
```

## Done when

- [ ] Task 1: 3 kinds of function, and the 6 tests
- [ ] Task 2: `warrantyLeft` returns the months left or `-1`
- [ ] Task 3: the 5 phones, and the Redmi comment
- [ ] Task 4: `addIfValid`, the total, and the "-1 vs 0" answer
- [ ] Task 5: the 3 answers about local parameters and hoisting
- [ ] Rules: the right kind for each function, 2 returns in `warrantyLeft`

## Bonus (optional)

Show when the warranty ends: `📱 Pixel 8: 1 month of warranty left (ends 10/2026)`. Write `endDate(year, month)` that returns `'10/2026'`: add 24 months to the purchase date. Use `%` and `Math.trunc` (S12 §2–3) to turn "month 34" into the right month and year.

## Hints

<details><summary>Task 1</summary>

Months since = (years between) × 12 + (months between). `monthsSince(2024, 10)`: (2026 − 2024) × 12 + (9 − 10) = 24 − 1 = 23.
`plural`: a ternary inside a template literal adds `'s'` or `''`.

</details>

<details><summary>Task 3</summary>

The rule is "**more than** 0 left". What is `WARRANTY_MONTHS − 24`?

</details>

<details><summary>Task 4</summary>

`total = addIfValid(total, left1);` and so on for the 5 results.
If "no result" was `0`, how would you tell it apart from a phone that has `0` months left, or from a real result of `0`?

</details>

<details><summary>Task 5</summary>

A parameter is a new local variable. Inside the function, the local `year` hides the outer one. And a `const` declared inside a function doesn't exist outside it.

</details>
