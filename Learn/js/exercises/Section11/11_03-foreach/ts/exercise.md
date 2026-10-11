# 11.03 TS — The Types of a Callback's Parameters: Weekly step counter, typed

> **TS part of:** [11.03 — `forEach`](../exercise.md) (the same week of steps; do the JS part first)
> **Main topic:** `forEach` declares its callback as `(value: number, index: number, array: number[]) => void`, so the parameters you write get their types without annotations; `forEach` returns `void`, so using its result is an error; `break` inside the callback doesn't compile; and `arr[i - 1]` is typed `number` even when it's out of range — [TS_S02.md §10](../../../../../ts/md/TS_S02.md#function-types), [TS_S05.md §3](../../../../../ts/md/TS_S05.md#where-it-saves-a-lot-callbacks)
> **Also uses:** the `void` type (TS_S02 §10), a `const` number's literal type (TS_S10 §2), `at` (11.02 TS)
> **Time:** ~30 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You loop over the week of steps again, and let the callbacks get their types from `forEach`. Hovering shows where the types come from, and a wrong parameter type is refused. The 2 limits of `forEach` from the JS part, its `undefined` result and the impossible `break`, are visible before you run anything: the first in its return type, the second as a compile error. You also find a case the types miss: the day before Monday. You train relying on contextual types in callbacks.

## Revise first (10 min)

- [TS_S02 §10 Function types](../../../../../ts/md/TS_S02.md#function-types) and [The `void` type](../../../../../ts/md/TS_S02.md#the-void-type).
- [TS_S05 §3 Where it saves a lot: callbacks](../../../../../ts/md/TS_S05.md#where-it-saves-a-lot-callbacks).
- [JS S11 §3 forEach](../../../../md/JS_S11.md#3-foreach).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `steps`, `days` and `GOAL` of the JS part, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the step counter page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section11/11_03-foreach/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `for-of` first

Like the JS part, with `.entries()`. Hover over `i` and `count`.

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

Log `---`, then the same with `forEach` and `function (count, i) { … }`, no types written. Hover over `count` and `i`: where do their types come from? Type `count` as `string` once: write the error (all 3 lines). Same output as Task 1.

### Task 3 — The 3rd parameter

Log `---`, then show the change from the day before, with the 3rd parameter, like the JS part:

```
Mon: 8200
Tue: 4300 (-3900)
Wed: 12050 (+7750)
Thu: 9800 (-2250)
Fri: 3100 (-6700)
Sat: 15000 (+11900)
Sun: 7600 (-7400)
```

Hover over `arr`, then over `arr[i - 1]`. Answer in comments: for Monday (`i` is `0`), what is `arr[i - 1]` when the code runs, and does its type say so? Why would `arr.at(i - 1)` be even worse here?

### Task 4 — A total

With `forEach` and an arrow callback, like the JS part:

```
Week total: 60050
```

### Task 5 — What `forEach` returns, and `break`

1. Store the result of a `forEach` call in a `const`, and hover over it. Write `result + 1` once: write the error. Log it:

```
forEach returns: undefined
```

2. Write `break` inside a `forEach` callback once: write the error. In the JS part, when did you find it? Then the `for-of` version:

```
First lazy day: Tue
```

## Rules

- No `any`, no `as`.
- Tasks 2–4: `forEach` only, with untyped callback parameters (the types come from `forEach`). No `steps[i]` inside a callback.

## Expected result

`tsc` prints nothing. **Console:**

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

## Done when

- [ ] Task 1: `for-of`, and the types of `i` and `count`
- [ ] Task 2: `forEach` with inferred parameters, the `string` error
- [ ] Task 3: the array parameter, and what `arr[i - 1]` hides for Monday
- [ ] Task 4: a total with `forEach`
- [ ] Task 5: the `void` result and its error, the `break` error, the `for-of` version
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, find the best day with `forEach`: keep it in `let best: [string, number] | undefined;` and log `Best day: Sat (15000 steps)` after a check. Why does `best` need `| undefined`?

## Hints

<details><summary>Task 2</summary>

`forEach` is declared with a callback type `(value: number, index: number, array: number[]) => void`. Your function is written where that type is expected, so its parameters take those types in order ([TS_S05 §3](../../../../../ts/md/TS_S05.md#where-it-saves-a-lot-callbacks)).

</details>

<details><summary>Task 3</summary>

`arr[-1]` is `undefined` (no element there), but an index read is typed `number`. `arr.at(-1)` is the **last** element: Sunday's count, a valid number, so the bug would be silent.

</details>

<details><summary>Task 5</summary>

`break` must be inside a loop **of the same function**. The callback is its own function: the loop is inside `forEach`, where you can't reach it.

</details>
