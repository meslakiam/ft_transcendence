# 03.19 TS — Challenge #4 (loops + functions), typed: A year of water bills

> **TS part of:** [03.19 — Challenge #4 (loops + functions)](../exercise.md) (the same 12 months and prices; do the JS part first)
> **Main topic:** functions that take an **array**: a typed array parameter accepts any array of the right type, and `Readonly<number[]>` promises the caller that the function only **reads** it — [TS_S02.md §6](../../../../../ts/md/TS_S02.md#arrays-explicit), [TS_S10.md §15](../../../../../ts/md/TS_S10.md#the-most-common-ones) (`Readonly`)
> **Also uses:** typed arrow functions (TS_S05 §3), typed empty arrays (TS_S04 §5), return types (TS_S02 §10), function types (TS_S02 §10), `continue` (JS S03 §16), `toFixed` (JS S02 §12)
> **Time:** ~55 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You compute the family's water bills again: a price function, a loop that builds the bills, and reusable functions that work on **any** array of numbers. With types, "any array of numbers" is something TypeScript checks: an array of month names is refused. And because `calcSum`, `calcAverage` and `indexOfMax` must never change the data they get, you type their parameter as **readonly**, so a `push` or an assignment inside them is a compile error. You train writing small array utilities with types that tell the caller exactly what they do.

## Revise first (10 min)

- [TS_S02 §6 Arrays](../../../../../ts/md/TS_S02.md#arrays-explicit): array types in parameters.
- [TS_S10 §15 Built-in utility types](../../../../../ts/md/TS_S10.md#the-most-common-ones): `Readonly<T>`.
- [TS_S07 §10 `as const`](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const): what a readonly array refuses.
- [JS S03 §19 Challenge #4](../../../../md/JS_S03.md#19-challenge-4--tips-with-loops).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `months` and `usage` (same index = same month), the 3 price constants, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the water bill of the JS part (`../style.css`). It loads `dist/app.js`.

**The price** (the same as the JS part): up to `SOCIAL_LIMIT` m³ (included), every m³ costs `SOCIAL_PRICE`; above, the first `SOCIAL_LIMIT` m³ still cost `SOCIAL_PRICE`, and only the m³ **above** the limit cost `NORMAL_PRICE`.

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_19-loops-with-functions/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The price function

Write `calcBill(m3)` as a one-line arrow with a ternary and a typed parameter. Log the 4 tests of the JS part:

`calcBill(5)` → `15` · `calcBill(6)` → `18` · `calcBill(7)` → `23` · `calcBill(18)` → `78`

### Task 2 — 12 months in one loop

Create `const bills: number[] = [];`. With **one** `for` loop over `usage`, `push` the bill of each month and log the month's line:

```
Jan: 5 m³ → 15 DH
Feb: 7 m³ → 23 DH
…
Dec: 4 m³ → 12 DH
```

### Task 3 — Functions that take an array

1. Write `calcSum(arr)`: it loops over `arr` and returns the sum. Type the parameter as `Readonly<number[]>`, and write the return type.
2. Inside `calcSum`, add `arr.push(0);`, then `arr[0] = 0;`, one at a time. Run `tsc`, write each error, then delete the line. Hover over `arr` in the error message: how does TypeScript write `Readonly<number[]>` for short?
3. Write `calcAverage(arr: Readonly<number[]>)`. It **uses** `calcSum` (no loop inside). Hover over it and write its type.
4. Call `calcSum(months)` once on purpose: write the error, then delete it.
5. Test `calcAverage([2, 3, 7])`, then use them on your data:

```
4
Total: 452 DH
Average: 37.67 DH / month
Average use: 9.8 m³ / month
```

6. Answer in a comment: `bills` is a normal `number[]`, and the parameter is `Readonly<number[]>`. Why can you pass it? Could you do it the other way around?

### Task 4 — The worst month

1. Write `indexOfMax(arr: Readonly<number[]>): number`: it loops over the array and returns the **index** of the biggest value. Use the index to get the month name:

```
Highest bill: Jul (78 DH)
```

2. Call `indexOfMax([])` once and log the result. What does it return? Does `tsc` warn you? Write why, and what a caller should do about it.

### Task 5 — Above average

Compute the average bill **once**, before the loop. Create `const aboveAverage: string[] = [];`, loop over `bills`, `continue` for every month at or below the average, and `push` the name of the others:

```
Above average: May, Jun, Jul, Aug, Sep (5 months)
```

## Rules

- `calcBill` is a one-line arrow. The numbers `6`, `3` and `5` are never typed: use the constants.
- `calcSum`, `calcAverage` and `indexOfMax` take a `Readonly<number[]>` and work on their parameter only, never on `bills` or `usage` directly.
- `calcSum` and `indexOfMax` contain a loop. `calcAverage` doesn't: it calls `calcSum`.
- `bills` and `aboveAverage` are typed empty arrays. No `any`.
- Every loop goes to `length`. No array methods except `push` and `join`.

## Expected result

`tsc` prints nothing. **Console:**

```
15
18
23
78
Jan: 5 m³ → 15 DH
Feb: 7 m³ → 23 DH
Mar: 6 m³ → 18 DH
Apr: 9 m³ → 33 DH
May: 12 m³ → 48 DH
Jun: 15 m³ → 63 DH
Jul: 18 m³ → 78 DH
Aug: 17 m³ → 73 DH
Sep: 11 m³ → 43 DH
Oct: 8 m³ → 28 DH
Nov: 6 m³ → 18 DH
Dec: 4 m³ → 12 DH
4
Total: 452 DH
Average: 37.67 DH / month
Average use: 9.8 m³ / month
Highest bill: Jul (78 DH)
Above average: May, Jun, Jul, Aug, Sep (5 months)
```

(The `indexOfMax([])` test of Task 4 is not in the final output.)

## Done when

- [ ] Task 1: the typed `calcBill` passes the 4 tests
- [ ] Task 2: one loop builds `bills` and logs 12 lines
- [ ] Task 3: `calcSum` and `calcAverage` with readonly parameters, the 2 "only reading" errors, the `months` error, the 4 lines, and the answer
- [ ] Task 4: `indexOfMax`, and the empty-array answer
- [ ] Task 5: the months above average with `continue`
- [ ] Rules: readonly parameters, no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, write **one** function `indexOfBest(arr: Readonly<number[]>, isBetter: IsBetter): number`, where `type IsBetter = (a: number, b: number) => boolean;` ([TS_S02 §10](../../../../../ts/md/TS_S02.md#function-types)). Use it twice: with `(a, b) => a > b` for the highest bill, and `(a, b) => a < b` for the lowest (`Dec (12 DH)`). Hover over `a` inside your arrow: where did its type come from? Then pass `(a, b) => a - b` once: write the error.

## Hints

<details><summary>Task 1</summary>

`const calcBill = (m3: number) => (m3 <= SOCIAL_LIMIT ? … : …);`. For 7 m³: 6 × 3 + 1 × 5 = 23.

</details>

<details><summary>Task 3</summary>

`Readonly<T>` makes everything in `T` readonly ([TS_S10 §15](../../../../../ts/md/TS_S10.md#the-most-common-ones)). On an array, that removes the methods that change it, like with `as const` ([TS_S07 §10](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const)), and forbids writing by index. A function that only **reads** can safely take a normal array; the other way around, a readonly array could be changed by a function that expects a normal one.

</details>

<details><summary>Task 4</summary>

With an empty array, the loop never runs, and the function returns its starting index. The type `Readonly<number[]>` says "an array of numbers", not "a non-empty array": TypeScript can't tell them apart. A caller must check the array first, or the function must return something that means "no result" (03.06 TS).

</details>
