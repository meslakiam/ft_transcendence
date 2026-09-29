# 08.06 — Hoisting & the TDZ: Boarding gate

> **Main topic:** what hoisting does to each kind of declaration, the Temporal Dead Zone, and the 2 different `ReferenceError`s — [JS_S08.md §6](../../../md/JS_S08.md#6-hoisting--the-tdz)
> **Also uses:** arrow functions (S03 §4), `typeof` (S02 §5), `try...catch` inside the given `probe` helper (S16 §18)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

You test hoisting with small **probes**: tiny arrow functions that each try one thing, run through a given helper that logs the result **or** the error, so one error doesn't stop the file. At the end you can explain, for any line, whether a name exists yet, with which value, and why `let` is hoisted even though it acts as if it wasn't.

## Revise first (10 min)

- [S08 §6 Hoisting & the TDZ](../../../md/JS_S08.md#6-hoisting--the-tdz): the table, the TDZ, the 2 errors, "why hoisting?", "why TDZ?".

## Starting point

- `script.js`: `'use strict';` and the `probe(label, fn)` helper: it calls `fn` and logs `label` + the result, or `label` + the error. Each probe runs in its **own** function scope, so the names inside it don't clash.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The table, from memory

In a comment, fill this table **without** looking at the notes, then check and fix it:

| Declaration | Hoisted? | Value before its line | Scope |
|---|---|---|---|
| function declaration | | | |
| `var` | | | |
| `let` / `const` | | | |
| `const f = function…` | | | |
| `var f = () => …` | | | |

### Task 2 — 4 probes

Write 4 probes. In each, **use** the name first, **then** declare it:

| Label | Inside the probe |
|---|---|
| `var before:` | return `seat`, then `var seat = '14C';` |
| `function before:` | return `boardingPass('Nora')`, then declare `function boardingPass(name)` returning `'Pass for <name>'` |
| `let before:` | return `gate`, then `let gate = 'B12';` |
| `never declared:` | return `ghost` (declared nowhere) |

```
var before: undefined
function before: Pass for Nora
let before: ReferenceError: Cannot access 'gate' before initialization
never declared: ReferenceError: ghost is not defined
```

Write in a comment the difference between the 2 `ReferenceError` messages.

### Task 3 — The `typeof` trap

`typeof` is known as "safe": it never throws for a name that doesn't exist. Test it:

| Label | Inside the probe |
|---|---|
| `typeof never declared:` | return `typeof ghost` |
| `typeof in TDZ:` | return `typeof gate`, then `let gate = 'B12';` |

```
typeof never declared: undefined
typeof in TDZ: ReferenceError: Cannot access 'gate' before initialization
```

What does this prove about the TDZ?

### Task 4 — Proof that `let` is hoisted

At the global level, declare `const terminal = 'T1 (global)';`. Then a probe `shadow test:` that **logs** `terminal`, then declares its own `const terminal = 'T2 (local)';`.

Before you run it, predict: will it log `T1 (global)`? Then run:

```
shadow test: ReferenceError: Cannot access 'terminal' before initialization
```

Explain in a comment why this proves the inner `terminal` is hoisted (the engine already knows about it on the first line of the scope), and why the lesson says "technically yes, but in practice no".

### Task 5 — The TDZ is about **time**

Write a probe `gate read too early:` that contains, in this order:
1. `const status = checkGate();`
2. `let gate = 'B12';`
3. a function declaration `checkGate()` that returns `'open'` if `gate` is truthy, else `'closed'`
4. `return status;`

```
gate read too early: ReferenceError: Cannot access 'gate' before initialization
```

`checkGate` is written **after** `let gate`, but it still fails. Then write a second probe `gate read in time:` with lines 1 and 2 swapped:

```
gate read in time: open
```

Why is it called the **temporal** dead zone?

### Task 6 — Why?

Answer in comments, in your own words:
1. Why does JavaScript hoist function declarations?
2. Why is `var` hoisting called a "by-product"?
3. Give 2 reasons why the TDZ exists.

## Rules

- Every test is a probe: the file never stops on an error.
- Tasks 2–5: predict in a comment **before** you run.

## Expected result

```
var before: undefined
function before: Pass for Nora
let before: ReferenceError: Cannot access 'gate' before initialization
never declared: ReferenceError: ghost is not defined
typeof never declared: undefined
typeof in TDZ: ReferenceError: Cannot access 'gate' before initialization
shadow test: ReferenceError: Cannot access 'terminal' before initialization
gate read too early: ReferenceError: Cannot access 'gate' before initialization
gate read in time: open
```

## Done when

- [ ] Task 1: the table from memory, then fixed
- [ ] Task 2: 4 probes, and the 2 error messages compared
- [ ] Task 3: `typeof` throws in the TDZ
- [ ] Task 4: the shadow test, and why it proves hoisting
- [ ] Task 5: the TDZ is about the moment the line runs
- [ ] Task 6: 3 "why" answers

## Bonus (optional)

Write a probe where a **function expression** stored in `const` is called before its line, and one where it's stored in `var`. Predict both errors first. Which one says "is not a function", and why?

## Hints

<details><summary>Task 2</summary>

`probe('var before:', () => { const r = seat; var seat = '14C'; return r; });` Returning directly works too: `() => { return seat; var seat = '14C'; }`: `var` is hoisted even if its line never runs.

</details>

<details><summary>Task 4</summary>

If the inner `terminal` didn't exist yet on that line, the lookup would go **up** the scope chain and find the global one. The error shows the engine already found an inner `terminal`, in its TDZ.

</details>

<details><summary>Task 5</summary>

When `checkGate()` runs (line 1), line 2 hasn't run yet: `gate` is still uninitialized. Where a line is **written** doesn't matter; what matters is whether the `let` line has **run** before the read.

</details>
