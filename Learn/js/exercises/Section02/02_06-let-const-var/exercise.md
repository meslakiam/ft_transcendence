# 02.06 — let, const, var: Marina parking lot

> **Main topic:** `let` vs `const` vs `var`, block vs function scope, no keyword = global — [JS_S02.md §6](../../../md/JS_S02.md#6-let-const-var)
> **Also uses:** functions (S03 §2), strict mode (S03 §1), `++` / `--` (S02 §7)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → console

## Goal

You write the counter of a parking lot: cars come in, the lot gets full, a car leaves. You choose `const` or `let` for every variable, you break the rules on purpose to see the errors, and you see how `let` and `var` behave inside a block. At the end, you rewrite an old `var` script in modern JS.

## Revise first (10 min)

- [S02 §6 let, const, var](../../../md/JS_S02.md#6-let-const-var): the table, the best practice, and the 3 `logger` functions (scope test).
- [S03 §1 Strict Mode](../../../md/JS_S03.md#1-strict-mode): what it changes when you forget a keyword.
- [S02 §11 if / else](../../../md/JS_S02.md#11-if--else): "declare outside, assign inside".

## Starting point

- `index.html`: the parking sign (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.
- `script.js`: one `// TODO Task N` marker per task. Under `// TODO Task 5` there is an **old script from 2014**, written with `var`. It already runs and prints `Pay 5 DH`.

## Tasks

### Task 1 — const or let?

Create these 4 variables. For each one, choose `const` or `let` yourself: ask "will this value ever change?"

| Name | Value | What it is |
|---|---|---|
| `lotName` | `'Marina Parking'` | the name on the sign |
| `capacity` | `50` | number of places |
| `carsInside` | `47` | cars parked right now |
| `lastPlate` | `''` | plate of the last car that came in |

Log the lot, then 3 cars come in: `A-123-45`, `B-777-01`, `C-900-12`. For each car, add 1 to `carsInside` with `++` and store its plate in `lastPlate`. Log again:

```
Marina Parking — 47/50 cars
Marina Parking — 50/50 cars · last in: C-900-12
```

### Task 2 — Break the rules on purpose

Right after your Task 1 code, add each line below **alone**, reload, write down the error, then comment the line out:

1. `capacity = 60;`
2. `const closingHour;`

For each one, write in a comment: the **error type**, the **message**, and **how many lines** the console printed before the error. Why is the number of lines different for 1 and 2?

### Task 3 — Where does a variable live?

Write a function `tryEnter(plate)`. It returns a string:
- if there is a free place (`carsInside < capacity`): it adds 1 to `carsInside`, stores the plate in `lastPlate`, and returns `'<plate>: welcome'`
- else: it returns `'<plate>: lot full'`

Build it in 3 steps:

1. Declare the result **inside** each branch: `let result = …` in the `if` block, and `let result = …` in the `else` block. After the `if/else`, write `return result;`. Call `tryEnter('D-111-22')` and log the result. Write the error in a comment.
2. Change both `let` to `var`. It works. Write in a comment why.
3. Final version: no `var`. Declare `let result;` **once, before** the `if`, and only assign it inside the blocks.

Then test it. The lot is full, so the first call is refused. Make one car leave (`--`), and try again:

```
D-111-22: lot full
D-111-22: welcome
Marina Parking — 50/50 cars · last in: D-111-22
```

### Task 4 — No keyword = global

1. Write a function `openGate()` with only one line inside: `gateStatus = 'open';` (no keyword at all). Call it.
2. **Outside** the function, log `` `Gate: ${gateStatus}` ``. It works! Also type `window.gateStatus` in the console. Write in a comment what you see and why it's dangerous.
3. Add `'use strict';` as the **first line** of the file. Reload and write the error in a comment.
4. Fix it the right way: declare `gateStatus` at the top level with `let`, before the function, with the value `'closed'`. Keep `'use strict';`.

```
Gate: open
```

### Task 5 — Rewrite the 2014 script

Rewrite the old `var` script with `const` and `let`:
- `const` for every value that never changes after it is set
- `let` only where the value really changes
- same names, same result

Before you rewrite, answer in a comment: the old script writes `var loyaltyDiscount` **twice**. Why does `var` accept that? What does `let` say if you do the same? (Try it once.)

```
Pay 5 DH
```

## Rules

- `'use strict';` is the first line of the final file.
- No `var` left in the final file (except inside your comments).
- `const` by default. `let` only for values that change. Count them in the final file: there should be exactly 6 (`carsInside`, `lastPlate`, `result`, `gateStatus`, and 2 in Task 5).
- No variable without a keyword.

## Expected result

```
Marina Parking — 47/50 cars
Marina Parking — 50/50 cars · last in: C-900-12
D-111-22: lot full
D-111-22: welcome
Marina Parking — 50/50 cars · last in: D-111-22
Gate: open
Pay 5 DH
```

## Done when

- [ ] Task 1: the right keyword for each variable, and the 2 lines
- [ ] Task 2: both errors written down, with the number of lines and the "why"
- [ ] Task 3: the `let`-inside error, the `var` "why", and the final `tryEnter` gives the 3 lines
- [ ] Task 4: the global comment, the strict mode error, and the fix
- [ ] Task 5: the rewrite prints `Pay 5 DH`, and the "declared twice" question is answered
- [ ] Rules: strict mode, no `var`, `let` only where values change

## Bonus (optional)

Write a function `leave()` that removes 1 car, but never goes below `0`. Call it 51 times in a `for` loop (S03 §15), then log the lot. Which keyword does the loop counter need, and why can't it be `const`?

## Hints

<details><summary>Task 1</summary>

The name of the lot and the number of places are fixed. The number of cars and the last plate change every time a car comes in.

</details>

<details><summary>Task 2</summary>

One of the two errors is a `TypeError`, found **while** the code runs. The other is a `SyntaxError`, found **before** any line runs.

</details>

<details><summary>Task 3</summary>

Compare with `logger` and `logger2` in [§6](../../../md/JS_S02.md#6-let-const-var): `let` lives only in its `{ }` block; `var` lives in the whole function.
The final shape is the `century` example in [§11](../../../md/JS_S02.md#11-if--else).

</details>

<details><summary>Task 4</summary>

It's the `logger3` example in [§6](../../../md/JS_S02.md#6-let-const-var). In the browser, the global object is `window`. For the strict mode error, see [S03 §1](../../../md/JS_S03.md#1-strict-mode).

</details>

<details><summary>Task 5</summary>

Look at each variable: is there a line **after** its declaration that gives it a new value (`=`)? If yes, `let`. If no, `const`.

</details>
