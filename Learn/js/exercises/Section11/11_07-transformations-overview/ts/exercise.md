# 11.07 TS — The Types of `map`, `filter` and `reduce`: Class grades, typed

> **TS part of:** [11.07 — Data Transformations](../exercise.md) (the same grades and names; do the JS part first)
> **Main topic:** each transformation has a typical **type** shape: `map` turns a `T[]` into a `U[]` (the callback's return type decides `U`), `filter` keeps the `T[]`, `reduce` gives one value of the start value's type; TypeScript infers all of it from your callbacks, and can't see 2 things: an empty array given to `reduce` without a start value, and a `filter` callback that doesn't return a real boolean — [TS_S08.md §5](../../../../../ts/md/TS_S08.md#5-generic-functions--inference), [TS_S05.md §6](../../../../../ts/md/TS_S05.md#6-rest-parameters)
> **Also uses:** arrow functions with inferred parameters (TS_S05 §3), array types (TS_S02 §6)
> **Time:** ~35 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You draw the 3 transformations again, and this time you draw their **types** too: what goes in, what comes out. Then you check both with hovers. `map` turns out to be a generic method whose result type comes from your callback: names in, lengths out. You also classify the 8 goals by their result type, which is a quick way to pick the method. Last, 2 cases where TypeScript is happy and the code is still wrong. You train predicting the type of a chain before writing it.

## Revise first (10 min)

- [TS_S08 §5 Generic Functions & Inference](../../../../../ts/md/TS_S08.md#5-generic-functions--inference).
- [TS_S05 §6 Rest Parameters](../../../../../ts/md/TS_S05.md#6-rest-parameters): the `reduce` in `add` and its starting value.
- [JS S11 §7 Data Transformations](../../../../md/JS_S11.md#7-data-transformations-map-filter-reduce).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `grades` and `names` of the JS part, the drawing with a **type** column, the 8 goals, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the grades page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section11/11_07-transformations-overview/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Draw it: values and types

Complete the drawing in `src/app.ts` **without running anything**: the result of each transformation, and its type.

### Task 2 — Check your drawing

Like the JS part:

```
map +1: 13, 18, 9, 16, 11
filter ≥ 10: 12, 17, 15, 10
reduce sum: 62
grades still: 12, 17, 8, 15, 10
```

Hover over each result, and over `map` itself: what does it show between `<` and `>`? Write what each callback returns.

### Task 3 — Which method, and which result type?

For each of the 8 goals, write the method **and** the type of its result (`number[]`, `string[]`, `number`, `string`, `void`…). Which methods can give a result of another element type than the original array?

### Task 4 — 4 of them in code

Like the JS part (goals a, b, c and d). Hover over the lengths array: where did its type come from?

```
Out of 100: 60, 85, 40, 75, 50
Failed: 1
Average: 12.4
Lengths: 4, 4, 4, 5, 4
```

### Task 5 — What the types don't check

1. Create `const emptyClass: number[] = [];` and write `emptyClass.reduce((acc, g) => acc + g)` (no start value). Does it compile? Run it: what happens? Fix it with a start value and log:

```
Empty class sum: 0
```

2. Write `grades.filter((g) => g - 10)`: the callback returns a number, not a boolean. Does it compile? What does it keep, and why?

```
filter (g - 10): 12, 17, 8, 15
```

## Rules

- No `any`, no `as`.
- `map`, `filter` and `reduce` with arrow callbacks, no loops. `grades` and `names` are never changed.
- Every `reduce` has a start value.

## Expected result

`tsc` prints nothing. **Console:**

```
map +1: 13, 18, 9, 16, 11
filter ≥ 10: 12, 17, 15, 10
reduce sum: 62
grades still: 12, 17, 8, 15, 10
Out of 100: 60, 85, 40, 75, 50
Failed: 1
Average: 12.4
Lengths: 4, 4, 4, 5, 4
Empty class sum: 0
filter (g - 10): 12, 17, 8, 15
```

## Done when

- [ ] Task 1: the drawing with types, done before running
- [ ] Task 2: the 3 transformations, the hovers, the `<U>` of `map`
- [ ] Task 3: 8 goals with method and result type
- [ ] Task 4: 4 goals in code, and the type of the lengths
- [ ] Task 5: the empty `reduce` that compiles and crashes, the `filter` that keeps truthy values
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, goal e (the best grade) with `reduce`. Which start value is safe for any numbers? Try `grades.reduce((best, g) => (g > best ? g : best), grades[0])`, and hover over `grades[0]`: what would it be for an empty array, and what does its type say ([11.02 TS](../../11_02-at/ts/exercise.md))?

## Hints

<details><summary>Task 2</summary>

`map` is generic: `map<U>(callback: (value: number, …) => U): U[]`. TypeScript reads `U` from what your callback returns. `filter` returns the same element type it was given. `reduce` with a start value returns the type of that value.

</details>

<details><summary>Task 5</summary>

TypeScript can't know that the array is empty when the code runs: `[]` and `[12, 17]` are both `number[]`. Without a start value, `reduce` on an empty array throws a `TypeError`. `filter` accepts any return value and keeps the truthy ones: `10 - 10` is `0`, falsy.

</details>
