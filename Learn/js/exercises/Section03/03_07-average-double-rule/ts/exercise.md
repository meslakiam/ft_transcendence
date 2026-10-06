# 03.07 TS — Challenge #1 (functions), typed: Streamer of the month

> **TS part of:** [03.07 — Challenge #1 (functions)](../exercise.md) (the same 2 streamers and 3 months; do the JS part first)
> **Main topic:** a **literal union** as a return type (`StreamerName | 'none'`): the caller can only compare the result with values that exist; and a `let` declared with a type and no value — [TS_S02.md §8](../../../../../ts/md/TS_S02.md#literal-types), [TS_S02.md §2](../../../../../ts/md/TS_S02.md#type-assignment-type-annotation)
> **Also uses:** type aliases (TS_S02 §9), return types (TS_S02 §10), argument count (TS_S05 §4), `TS2367` (TS_S07 §4), `else if` (JS S02 §15)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You solve the "streamer of the month" challenge again, with types. The averages are declared once with a type and no value, so using them too early is an error. The general `checkWinner` takes only real streamer names and returns a **literal union**, so a typo when you count the badges is caught before the page runs. You also meet the classic mistake that types can't see: 2 numbers in the wrong order. You train choosing return types that make the caller's code safer.

## Revise first (10 min)

- [TS_S02 §2 Type assignment](../../../../../ts/md/TS_S02.md#type-assignment-type-annotation) and [§3 "No initial value → set the type"](../../../../../ts/md/TS_S02.md#3-type-inference).
- [TS_S02 §8 Literal types](../../../../../ts/md/TS_S02.md#literal-types) and [§9 Type aliases](../../../../../ts/md/TS_S02.md#the-type-keyword).
- [TS_S07 §4 Discriminated Unions](../../../../../ts/md/TS_S07.md#4-discriminated-unions): the note about `TS2367`.
- [JS S03 §7 Challenge #1](../../../../md/JS_S03.md#7-challenge-1--gymnastics-functions).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the viewers of each month in a comment, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the 2 streamers of the JS part (`../style.css`). It loads `dist/app.js`.

**Viewers of the 3 streams of each month** (the same as the JS part):

| Month | Nora | Sami |
|---|---|---|
| July | 120, 90, 150 | 50, 70, 60 |
| August | 80, 100, 90 | 150, 140, 160 |
| September | 30, 45, 30 | 200, 180, 190 |

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_07-average-double-rule/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The average, typed

Write `calcAverage(a, b, c)` as a **one-line arrow** with 3 typed parameters.

`calcAverage(120, 90, 150)` → `120` · `calcAverage(50, 70, 60)` → `60`

A streamer skipped one stream: add `calcAverage(30, 45)` on purpose. Run `tsc`, write the error, then delete it. What would the JS version have returned?

### Task 2 — Who gets the badge?

Write `checkBadge(avgNora, avgSami)` as a function **expression** with typed parameters. It logs one line, like the JS part:
- Nora's average is at least double Sami's → `Nora wins the badge 🏆 (120 vs. 60)`
- Sami's average is at least double Nora's → `Sami wins the badge 🏆 (190 vs. 35)`
- else → `No badge this month...`

Hover over `checkBadge` and check its return type.

### Task 3 — 3 months, the same variables

1. Declare `let avgNora` and `let avgSami` **once**, with the type `number` and **no** value.
2. Call `checkBadge(avgNora, avgSami)` right after the declarations, on purpose. Run `tsc` and write the errors. Delete the call.
3. For each month, give them the new averages (with `calcAverage`), then call `checkBadge`:

```
Nora wins the badge 🏆 (120 vs. 60)
No badge this month...
Sami wins the badge 🏆 (190 vs. 35)
```

4. Add `avgNora = '120';` on purpose: write the error, delete it.

### Task 4 — General, with real names only

1. Create `type StreamerName = 'Nora' | 'Sami' | 'Lina' | 'Omar';`.
2. Write `checkWinner(name1, avg1, name2, avg2, factor)` as a function expression. The names are `StreamerName`s, the rest are numbers, and the **return type** is `StreamerName | 'none'` (write it). It logs and returns like the JS part.
3. Log the return value of the 3 calls of the JS part:

```
Sami wins (150 vs. 90, ×1.5 rule)
Sami
No winner (×2 rule)
none
Lina wins (40 vs. 40, ×1 rule)
Lina
```

4. Break the first call **one change at a time**. Run `tsc`, write what it says, then undo:
   - swap `'Nora'` and `90`
   - write `'Noura'`
   - swap `90` and `150` (the 2 averages)

The last one compiles. Reload: who "wins" now? Write why TypeScript can't see it.

### Task 5 — Count the badges

1. Start with `let noraBadges = 0;` and `let samiBadges = 0;`. For the 3 months, call `checkWinner` with factor `2` (compute the averages inside the calls), store each result in a `const` (`july`, `august`, `september`), and add 1 to the right counter:

```
Nora wins (120 vs. 60, ×2 rule)
No winner (×2 rule)
Sami wins (190 vs. 35, ×2 rule)
Badges this quarter: Nora 1 · Sami 1
```

2. In one of your checks, write `'nora'` instead of `'Nora'`, on purpose. Run `tsc` and write the error. Then answer in a comment: with a return type of plain `string`, what would `tsc` say? What would the count be?

## Rules

- `calcAverage` is a one-line arrow. `checkBadge` and `checkWinner` are function expressions.
- Every parameter has a type. No `any`.
- `avgNora` and `avgSami` are declared once, with `: number` and no value, then only reassigned.
- `checkWinner` has a written return type, and one `return` per branch.
- Task 5: the counters change only from the return value of `checkWinner`.

## Expected result

`tsc` prints nothing. **Console:**

```
Nora wins the badge 🏆 (120 vs. 60)
No badge this month...
Sami wins the badge 🏆 (190 vs. 35)
Sami wins (150 vs. 90, ×1.5 rule)
Sami
No winner (×2 rule)
none
Lina wins (40 vs. 40, ×1 rule)
Lina
Nora wins (120 vs. 60, ×2 rule)
No winner (×2 rule)
Sami wins (190 vs. 35, ×2 rule)
Badges this quarter: Nora 1 · Sami 1
```

## Done when

- [ ] Task 1: a typed one-line arrow, and the missing-argument error
- [ ] Task 2: `checkBadge` with 3 branches
- [ ] Task 3: `let … : number` with no value, the "used before being assigned" errors, and the 3 months
- [ ] Task 4: `StreamerName`, `checkWinner` with its return type, the 6 lines, the 2 errors, and the swap TypeScript can't see
- [ ] Task 5: badges counted from the return values, and the `'nora'` error
- [ ] Rules: the right kind for each function, `tsc` gives 0 errors

## Bonus (optional)

Two improvements:

1. Like the JS bonus, handle the draw: add `'draw'` to the return type, log `Draw (×1 rule)` and return `'draw'` when both averages are equal. Where must this check go in the chain?
2. Stop the swapped-averages bug: create `type Streamer = { name: StreamerName; avg: number };` and change `checkWinner` to take `(s1: Streamer, s2: Streamer, factor: number)` ([TS_S04 §3](../../../../../ts/md/TS_S04.md#3-the-input-type-investmentdata)). Can you still mix up a name and its average?

## Hints

<details><summary>Task 1</summary>

TypeScript counts the arguments ([TS_S05 §4](../../../../../ts/md/TS_S05.md#defaults-must-be-last), the same error). In JavaScript, the missing `c` is `undefined`, and `30 + 45 + undefined` is `NaN`.

</details>

<details><summary>Task 3</summary>

`let avgNora: number;` is a type annotation with no initial value ([TS_S02 §2](../../../../../ts/md/TS_S02.md#type-assignment-type-annotation)). TypeScript follows your code: it knows the variable has no value yet at that line.

</details>

<details><summary>Task 4</summary>

`const checkWinner = function (name1: StreamerName, …): StreamerName | 'none' { … }`: the return type goes after the `)` ([TS_S02 §10](../../../../../ts/md/TS_S02.md#return-value-types)). `90` and `150` are both `number`: for TypeScript, any order of 2 numbers is fine.

</details>

<details><summary>Task 5</summary>

`winner` can only be `'Nora'`, `'Sami'`, `'Lina'`, `'Omar'` or `'none'`, so a comparison with `'nora'` can never be `true`: that's `TS2367` ([TS_S07 §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions), the note). With `string`, any text could be the winner.

</details>
