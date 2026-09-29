# 02.08 — Operator Precedence: Student grade report

> **Main topic:** operator precedence, left-to-right vs right-to-left, grouping with `( )` — [JS_S02.md §8](../../../md/JS_S02.md#8-operator-precedence)
> **Also uses:** operators (S02 §7), `&&` (S02 §17), template literals (S02 §10)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console

## Goal

A teacher's grade script gives wrong results. First you predict 10 expressions by hand, then you find and fix the formulas that need `( )`, and leave alone the ones that are already right. You train how to read an expression the way JavaScript does: which operator runs first, and in which direction.

## Revise first (10 min)

- [S02 §8 Operator Precedence](../../../md/JS_S02.md#8-operator-precedence): the simplified order, left-to-right, and assignment right-to-left.
- [S02 §7 Basic Operators](../../../md/JS_S02.md#7-basic-operators): `+` also joins strings.

## Starting point

- `script.js`:
  - Task 1: a list of 10 expressions to predict.
  - Task 2: the grades of one student (`const`), and **5 formulas**. Some are wrong, some are right.
  - Task 3 and Task 4: one `// TODO` marker each.
- `index.html`: a report card (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

Grades are out of 20. `10` is the pass mark.

## Tasks

### Task 1 — Predict, then check

In `script.js`, write your prediction after each expression, **before** you run anything. Then log the 10 expressions (one `console.log` per expression) and compare. For every wrong prediction, write in a comment the rule you forgot.

| # | Expression |
|---|---|
| 1 | `10 + 20 / 5` |
| 2 | `(10 + 20) / 5` |
| 3 | `100 - 20 - 10` |
| 4 | `2 * 3 ** 2` |
| 5 | `(2 * 3) ** 2` |
| 6 | `12 + 8 > 18` |
| 7 | `20 - 4 * 2 >= 12` |
| 8 | `18 / 3 / 2` |
| 9 | `'Grade: ' + 12 + 4` |
| 10 | `'Grade: ' + (12 + 4)` |

### Task 2 — Fix the formulas

The student has `math` = 14, `physics` = 11, `english` = 17, `exam` = 12 and `project` = 17. There are 5 formulas in `script.js`. Here is what each one **must** give:

| Formula | Must give | Meaning |
|---|---|---|
| `average` | `14` | the average of the 3 subjects |
| `weighted` | `13.5` | math counts ×3, physics ×2, english ×1, then ÷ by the sum of the weights |
| `finalGrade` | `14` | exam counts 60%, project 40% |
| `percent` | `70` | the average as a percentage of 20 |
| `isPassing` | `true` | is the average at least 10? |

1. Log the 5 values as they are now. Write which ones are wrong.
2. Fix **only** the wrong ones, with `( )`. Don't touch the right ones, and don't add `( )` that change nothing.
3. For each formula you **didn't** fix, write in a comment why it was already right.

### Task 3 — Chained assignment

The report also counts `absences`, `lateArrivals` and `warnings`.

1. Declare the 3 with **one** `let` line, no values. Then set all 3 to `0` in **one** line, using `=` only. Log them: `0 0 0`.
2. In one line, set `absences` and `lateArrivals` to `2 + 1`. Log: `3 3 0`.
3. Write in a comment in which order JavaScript runs the `=` operators, and what `2 + 1` is computed before.

### Task 4 — The report

Create `const passed`: the student passes if the average of the 3 subjects is **at least** `10` **and** `english` is at least `10`. Write it in **one** expression, with the fewest `( )` possible: compute the average inside the expression, don't reuse `average`.

Then print the report (use the fixed values from Task 2):

```
Average: 14
Weighted average: 13.5
Final project grade: 14
Percent: 70
Passed: true
```

Answer in a comment: in your `passed` expression, list the operators in the order they run.

## Rules

- Task 1: predictions written **before** you run the code.
- Task 2: fix with `( )` only. Don't change the numbers, don't split a formula into several lines.
- Task 3: one `let` line and one assignment line for the reset.
- Task 4: only the `( )` that are really needed.

## Expected result

```
14
6
70
18
36
true
true
3
Grade: 124
Grade: 16
0 0 0
3 3 0
Average: 14
Weighted average: 13.5
Final project grade: 14
Percent: 70
Passed: true
```

(The 5 "before the fix" values from Task 2 step 1 are not in the final output: comment them out when you're done.)

## Done when

- [ ] Task 1: 10 predictions written first, and the rule for each wrong one
- [ ] Task 2: only the wrong formulas are fixed, and the "why it was right" comments
- [ ] Task 3: `0 0 0` and `3 3 0` with chained `=`, and the order comment
- [ ] Task 4: `passed` in one expression, the 5 report lines, and the order comment
- [ ] Rules: no useless `( )`

## Bonus (optional)

Predict, then check: `2 ** 3 ** 2`. Is it `64` or `512`? `**` is one of the few operators that is **not** left-to-right. Which other operator in the §8 list works the same way?

## Hints

<details><summary>Task 1</summary>

`**` runs before `*`. Comparison (`>`, `>=`) runs after all the math. `+` with a string on the left joins, and it runs left to right.

</details>

<details><summary>Task 2</summary>

For `weighted`, there are two groups to compute first: the top (the weighted sum) and the bottom (the sum of the weights).
`exam * 0.6 + project * 0.4`: which runs first, `*` or `+`?
Careful with `percent` and `isPassing`: they **use** `average`. A formula can be right and still print a wrong number, because the value it reads is wrong. Fix `average` first, then look again.

</details>

<details><summary>Task 3</summary>

Look at `x = y = 25 - 10 - 5` in [§8](../../../md/JS_S02.md#8-operator-precedence).

</details>

<details><summary>Task 4</summary>

In the §8 list, `>=` is above `&&`. So `a >= 10 && b >= 10` needs no `( )` around the comparisons. The average itself does need them.

</details>
