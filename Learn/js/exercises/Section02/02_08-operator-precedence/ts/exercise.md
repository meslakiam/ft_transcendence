# 02.08 TS — Types Don't Check Math: Student grade report, typed

> **TS part of:** [02.08 — Operator Precedence](../exercise.md) (the same student and formulas)
> **Main topic:** what the compiler sees in a wrong expression (a type that changes) and what it can't see (wrong math between numbers), and typed helpers — [TS_S02.md §10](../../../../../ts/md/TS_S02.md#10-functions-return-types-void-never--function-types), [TS_S05.md §6](../../../../../ts/md/TS_S05.md#6-rest-parameters)
> **Also uses:** tuples (TS_S02 §6), array destructuring in parameters (TS_S05 §7), definite assignment (TS_S05 §2), `reduce` (JS S11 §11), the precedence list (JS S02 §8)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

The wrong grade formulas of the JS part compile in TypeScript with **no** error: they mix only numbers, so their type is right even when the math is wrong. You write a small typed `check` function to catch them, like a test. Then you meet 3 precedence bugs the compiler **does** catch, because the wrong order turns a number into a boolean or a string. Last, you write typed helpers with rest parameters and tuples. You train the difference between a type error and a logic error.

## Revise first (10 min)

- [JS S02 §8 Operator Precedence](../../../../md/JS_S02.md#8-operator-precedence): the list, `!` before the comparisons, `+` before `>=`.
- [TS_S02 §10 Return types and `void`](../../../../../ts/md/TS_S02.md#10-functions-return-types-void-never--function-types).
- [TS_S05 §6 Rest Parameters](../../../../../ts/md/TS_S05.md#6-rest-parameters) and [TS_S02 §6 Tuples](../../../../../ts/md/TS_S02.md#tuples).
- [TS_S05 §7 Array destructuring](../../../../../ts/md/TS_S05.md#array-destructuring).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the 5 grades, the 4 formulas of the JS part (some wrong), 3 broken lines inside comments (Task 2), and one `// TODO Task N` marker per task.
- `index.html`: the report card of the JS part (`../style.css`). It loads `dist/app.js`.

Grades are out of 20. The right results: `average` = `14`, `weighted` = `13.5` (math ×3, physics ×2, english ×1), `finalGrade` = `14` (exam 60%, project 40%), `percent` = `70`.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_08-operator-precedence/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Wrong math, no error

1. Run `tsc`: 0 errors. Hover over the 4 formula constants and write their types. Answer in a comment: why can't TypeScript find the wrong formulas?
2. Write `check(label: string, actual: number, expected: number): void`. It logs `✅ <label>: <actual>` when `actual` is exactly `expected`, else `❌ <label>: <actual> (expected <expected>)`.
3. Call it for the 4 formulas with the right results above. You get 3 `❌` lines.
4. Fix the wrong formulas with `( )` only, until the 4 lines are:

```
✅ average: 14
✅ weighted: 13.5
✅ finalGrade: 14
✅ percent: 70
```

### Task 2 — Precedence bugs that TypeScript catches

The 3 commented lines under `// TODO Task 2` each have a precedence bug. One at a time:

1. Remove the `//`, run `tsc`, and write the error.
2. Write which operator ran **first** (use the §8 list), and what type it gave.
3. Fix the line with `( )` or a better operator, keeping what the line means:
   - `isFailing`: "the average is **not** at least 10"
   - `label`: `'Result: '` then `'pass'` or `'fail'`
   - `hasGrade`: "the grade is not `0`"

Then log the 3 results:

```
Failing: false
Result: pass
Has an exam grade: true
```

(`hasGrade` is called with `exam`.)

### Task 3 — Typed helpers

1. Write `averageOf(...grades: number[]): number`, with `reduce`.
2. Write `weightedAverage(...items: [number, number][]): number`. Each item is a **tuple** `[grade, weight]`. It returns the sum of grade × weight, divided by the sum of the weights.
3. Check them with `check`:

`averageOf(math, physics, english)` → `14` · `weightedAverage([math, 3], [physics, 2], [english, 1])` → `13.5`

```
✅ averageOf(): 14
✅ weightedAverage(): 13.5
```

4. Call `weightedAverage([math, 3, 1])` on purpose. Write the error, then delete the call.

### Task 4 — Chained assignment, typed

1. Declare `absences`, `lateArrivals` and `warnings` in **one** `let` line, typed `number`, with no values.
2. Log `absences` right away on purpose: write the error, then delete the log.
3. Set all 3 to `0` in one line with `=` only, and log them: `0 0 0`. Then set `absences` and `lateArrivals` to `2 + 1` in one line, and log: `3 3 0`.
4. Try `absences = lateArrivals = '0';` on purpose. How many errors, and why? Write the order the `=` operators run in, then delete the line.

Last, log the report line: `const passed: boolean` is `true` when the average of the 3 subjects (computed inside the expression) is at least 10 **and** english is at least 10, with the fewest `( )` possible:

```
Passed: true
```

## Rules

- No `any`.
- Task 1: fix the formulas with `( )` only. Don't change the numbers.
- Task 2: keep the `: boolean` / `: string` annotations of the 3 lines.
- Only the `( )` that are really needed.
- The final file compiles with 0 errors.

## Expected result

`tsc` prints nothing. **Console:**

```
✅ average: 14
✅ weighted: 13.5
✅ finalGrade: 14
✅ percent: 70
Failing: false
Result: pass
Has an exam grade: true
✅ averageOf(): 14
✅ weightedAverage(): 13.5
0 0 0
3 3 0
Passed: true
```

## Done when

- [ ] Task 1: the hover types and the answer, `check`, 3 `❌` then 4 `✅`
- [ ] Task 2: 3 errors written down with the operator that ran first, 3 fixed lines, 3 log lines
- [ ] Task 3: `averageOf` and `weightedAverage` typed, 2 `✅`, and the tuple error
- [ ] Task 4: the 2 errors, `0 0 0` and `3 3 0`, the order of `=`, and `Passed: true`
- [ ] Rules: no useless `( )`, 0 errors

## Bonus (optional)

Call `check('no grades', averageOf(), 0)`. What does it show, and does `tsc` warn you? An empty list is a valid `number[]`, so the type can't stop it: handle it in the function body. `averageOf()` returns `0` when there is no grade, and the check shows `✅ no grades: 0`.

## Hints

<details><summary>Task 1</summary>

`math + physics + english / 3` is a number, and a number is exactly what `average` should be. TypeScript checks **types**, not whether the formula is the one you meant. That's what tests are for.

</details>

<details><summary>Task 2</summary>

`!` runs before `>=` and `===`, and `+` runs before `>=` ([JS S02 §8](../../../../md/JS_S02.md#8-operator-precedence)). So `!average >= 10` is `(!average) >= 10`: a boolean compared with a number. Read each error: it names the 2 types the operator got.

</details>

<details><summary>Task 3</summary>

`items.reduce((sum, [grade, weight]) => sum + grade * weight, 0)`: each item is a tuple, so you can destructure it right in the parameter list ([TS_S05 §7](../../../../../ts/md/TS_S05.md#array-destructuring)). TypeScript infers `grade` and `weight` as numbers from `[number, number][]`.

</details>

<details><summary>Task 4</summary>

`let a: number, b: number, c: number;` One error is `TS2454` ([TS_S05 §2](../../../../../ts/md/TS_S05.md#the-difference-block-scope)). `=` runs right to left: `lateArrivals = '0'` first, and its **result** is given to `absences`.

</details>
