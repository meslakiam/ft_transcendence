# 03.06 TS — `-1` or `null`? Phone warranty checker, typed

> **TS part of:** [03.06 — Reviewing Functions](../exercise.md) (the same 5 phones; do the JS part first)
> **Main topic:** a function that sometimes has **no result**: `-1` is just a number that TypeScript can't tell apart, `number | null` is a type the caller **must** check — [TS_S02.md §11](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing)
> **Also uses:** the 3 kinds of functions typed (TS_S02 §10, TS_S05 §3), `noImplicitReturns` (TS_S05 §1), union types (TS_S02 §5), block scope (TS_S05 §2), ternary (JS S02 §21)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You write the warranty checker of the JS part again, with the 3 kinds of functions, typed. Then you look hard at its "no result" value. With `-1`, forgetting the check gives a wrong total and **no error**. You refactor the function to return `null` instead, and let the compiler walk you through every place that must change, until forgetting the check is impossible. You train designing a return type that tells the truth: "a number, or nothing".

## Revise first (10 min)

- [TS_S02 §11 `null`, `undefined` & Type Narrowing](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing): `null` in a union type, narrowing with `if`.
- [TS_S05 §1 The starting project](../../../../../ts/md/TS_S05.md#the-starting-project): the `noImplicitReturns` option.
- [TS_S05 §2 Block scope](../../../../../ts/md/TS_S05.md#the-difference-block-scope).
- [JS S03 §6 Reviewing Functions](../../../../md/JS_S03.md#6-reviewing-functions): `-1` as "no valid result".

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`). You add one option in Task 2.
- `src/app.ts`: the "today" constants (`CURRENT_YEAR` = 2026, `CURRENT_MONTH` = 9) and `WARRANTY_MONTHS` (24), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the shop screen of the JS part (`../style.css`). It loads `dist/app.js`.

**The 5 phones** (the same as the JS part):

| Phone | Bought (year, month) |
|---|---|
| `Galaxy S24` | 2025, 3 |
| `Pixel 8` | 2024, 10 |
| `iPhone 13` | 2023, 1 |
| `Redmi Note 13` | 2024, 9 |
| `Nothing Phone` | 2026, 2 |

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_06-reviewing-functions/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — 3 ways, typed

| Function | Kind | Returns |
|---|---|---|
| `monthsSince(year, month)` | **declaration**, with a written return type | the number of months from that date to today |
| `plural(n, word)` | **arrow** | `'1 month'`, `'6 months'`, `'0 months'` |
| `warrantyLeft(product, year, month)` | **expression** | (Task 2) |

Every parameter has a type. Hover over `monthsSince` and `plural`, and write their types. Log the 6 tests of the JS part:

`monthsSince(2025, 3)` → `18` · `monthsSince(2024, 10)` → `23` · `monthsSince(2026, 9)` → `0`
`plural(1, 'month')` → `1 month` · `plural(6, 'month')` → `6 months` · `plural(0, 'month')` → `0 months`

### Task 2 — 2 branches, every path returns

1. Write `warrantyLeft` like the JS part: more than 0 months left → log `📱 <product>: <n months> of warranty left` and return the months left; else → log `❌ <product>: warranty expired` and return `-1`. Hover over it and write its type.
2. Delete the `return -1;` line on purpose. Hover again: what is the return type now? Run `tsc`: no error. Write why that is dangerous for the callers.
3. Add `"noImplicitReturns": true` to `tsconfig.json` (inside `compilerOptions`, with a comment). Run `tsc` and write the error. Put `return -1;` back: 0 errors. Keep the option.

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

### Task 4 — `-1` means "skip me"

1. Write the arrow `addIfValid(total: number, left: number)`: it returns `total` unchanged when `left` is `-1`, else `total + left`. Start with `let total = 0;`, add the 5 results, and log:

```
Total warranty left: 24 months
```

2. Remove the `-1` check on purpose (always return `total + left`). Run `tsc`: what does it say? Reload: what is the total now? Write why TypeScript can't help with `-1`. Put the check back.

### Task 5 — Refactor: `null` means "no result"

1. Change `warrantyLeft` so the expired branch returns `null` instead of `-1`. Hover over it: what is the return type now?
2. Run `tsc` **before** you change anything else. Write the errors: where are they, and why? This is TypeScript showing you every place the refactor touches.
3. Change `addIfValid` so its `left` parameter is `number | null`, and check for `null` instead of `-1`.
4. Remove that check on purpose (always return `total + left`). Run `tsc` and write the error. Put the check back.
5. Answer in a comment: with `-1`, and with `null`, what happens when someone forgets the check? Which one would you choose for a real app?

The expired phones now log `null` instead of `-1`, and the total is still `24 months`.

### Task 6 — Parameters are local, `const` is not hoisted

1. At the top of the file, under the constants, add `const year = 1999;` and `const month = 1;`. Run `tsc`, reload: nothing changes. Write why the functions still use the right year. Remove the 2 lines.
2. Under `// TODO Task 6`, log the local variable you created inside `warrantyLeft` for the months used. Run `tsc`, write the error, delete the line.
3. Call `plural(2, 'month')` on the first line of the file (above everything). Run `tsc`, write the errors, delete the call. Which of your 3 functions could you call above its own line? Why only that one?

## Rules

- `monthsSince` is a declaration, `plural` and `addIfValid` are arrows, `warrantyLeft` is an expression.
- Every parameter has a type. No `any`.
- `warrantyLeft` has exactly 2 `return` lines, one per branch.
- `noImplicitReturns` stays on in `tsconfig.json`.
- The numbers `2026`, `9` and `24` appear only in the constants.

## Expected result

`tsc` prints nothing. **Console** (after Task 5):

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
null
❌ Redmi Note 13: warranty expired
null
📱 Nothing Phone: 17 months of warranty left
17
Total warranty left: 24 months
```

## Done when

- [ ] Task 1: 3 kinds of functions, typed, the 2 hover types, and the 6 tests
- [ ] Task 2: the type with and without `return -1`, and the `noImplicitReturns` error
- [ ] Task 3: the 5 phones and their return values
- [ ] Task 4: `addIfValid` with `-1`, and the wrong total TypeScript can't see
- [ ] Task 5: `number | null`, the refactor errors, the "possibly null" error, and the `-1` vs `null` answer
- [ ] Task 6: the 3 answers about local parameters and hoisting
- [ ] Rules: the right kind for each function, `noImplicitReturns` on, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, show when the warranty ends: `📱 Pixel 8: 1 month of warranty left (ends 10/2026)`. Write `endDate(year: number, month: number): string` with `%` and `Math.trunc`. Then make the return value of `warrantyLeft` richer: instead of `number | null`, return an object `{ monthsLeft: number; ends: string }` or `null`. Write the object type as a type alias. What does `addIfValid` need now?

## Hints

<details><summary>Task 2</summary>

With no `return` in one branch, the function returns `undefined` there, and TypeScript adds it to the inferred type. A caller that does math with it gets `NaN`. `noImplicitReturns` turns the missing `return` into an error ([TS_S05 §1](../../../../../ts/md/TS_S05.md#the-starting-project), the table).

</details>

<details><summary>Task 4</summary>

For TypeScript, `-1` is a `number` like `6` or `17`: the meaning "no result" only lives in your head (and in a comment). Nothing in the type says "check me first".

</details>

<details><summary>Task 5</summary>

`number | null` is a union type ([TS_S02 §11](../../../../../ts/md/TS_S02.md#the-null-and-undefined-types)): a `number` parameter can't receive it. After `if (left === null) return total;`, TypeScript knows `left` is a `number` ([TS_S02 §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if), narrowing).

</details>

<details><summary>Task 6</summary>

A parameter is a local variable of its function: it hides any outer name ([JS S03 §6](../../../../md/JS_S03.md#6-reviewing-functions)). A `const` only exists after its line ([TS_S05 §2](../../../../../ts/md/TS_S05.md#the-difference-block-scope)), and an arrow or an expression is stored in a `const`.

</details>
