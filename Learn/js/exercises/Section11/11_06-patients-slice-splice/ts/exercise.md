# 11.06 TS — Challenge #1, Typed: Night shift temperatures, typed

> **TS part of:** [11.06 — Challenge #1 (`slice` / `splice` / `forEach`)](../exercise.md) (the same nurses and test data; do the JS part first)
> **Main topic:** `Readonly<…>` parameters turn the challenge's rule "never mutate the parameters" into a compile error: `splice` doesn't exist on the parameter, so the copy is required; a tuple type checks that each nurse sent exactly 5 measurements; and `slice` / `concat` give back plain `number[]` arrays — [TS_S10.md §15](../../../../../ts/md/TS_S10.md#the-most-common-ones), [TS_S02.md §6](../../../../../ts/md/TS_S02.md#tuples)
> **Also uses:** a `const` number's literal type (TS_S10 §2), `forEach` callback types (11.03 TS), return types (TS_S02 §10)
> **Time:** ~35 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You solve the night shift challenge again, and let the types enforce its rule. In the JS part, "work on a copy" was a promise you kept by hand; here the function receives readonly lists, and the only way to remove measurements is to copy first. The nurses' data gets a tuple type for "5 measurements per night", so a missing value in the test data is caught. You train using types to enforce "don't change what you were given".

## Revise first (10 min)

- [TS_S10 §15 `Readonly<T>`](../../../../../ts/md/TS_S10.md#the-most-common-ones).
- [TS_S02 §6 Tuples](../../../../../ts/md/TS_S02.md#tuples).
- [JS S11 §6 Challenge #1](../../../../md/JS_S11.md#6-challenge-1--dogs-slicespliceforeach).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `FEVER` and the 2 test data sets of the JS part, **without** types, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the temperatures page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section11/11_06-patients-slice-splice/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `checkPatients`: fix nurse A's list

1. Create `type NightTemps`: a tuple of 5 numbers. Give the 4 data arrays that type. Remove one measurement from a list once: write the error.
2. Write `checkPatients(tempsA: Readonly<NightTemps>, tempsB: Readonly<NightTemps>): void`. Write `tempsA.splice(0, 1);` once: write the error (read its end).
3. Copy `tempsA` with `slice` and hover over the copy: is it readonly? Is it still a tuple? Remove the first and the last 2 from the copy with `splice`.

### Task 2 — Join the 2 lists

Join the copy and `tempsB` with `concat`, and hover over the result.

### Task 3 — Fever or normal

Like the JS part, with `forEach` and its index:

```
Patient 1: 38.4°C 🔥 fever
Patient 2: 37.1°C ✅ normal
```

### Task 4 — Run both test data sets

Like the JS part:

```
Patient 1: 38.4°C 🔥 fever
Patient 2: 37.1°C ✅ normal
Patient 3: 37.9°C ✅ normal
Patient 4: 38.1°C 🔥 fever
Patient 5: 36.6°C ✅ normal
Patient 6: 40°C 🔥 fever
Patient 7: 37.2°C ✅ normal
nurse A still: 36.8, 38.4, 37.1, 39.2, 36.5
---
Patient 1: 37.3°C ✅ normal
Patient 2: 36.9°C ✅ normal
Patient 3: 39.1°C 🔥 fever
Patient 4: 36.8°C ✅ normal
Patient 5: 37.5°C ✅ normal
Patient 6: 38.2°C 🔥 fever
Patient 7: 36.7°C ✅ normal
```

Write `const forty = 40.0;` and hover over it: what does TypeScript show? It's the same answer as the JS part's "why `40`?".

### Task 5 — One `slice` instead of 2 `splice`

Write the single `slice` call of the challenge on the readonly parameter directly. Does it compile without a copy? Why? Hover over its result.

## Rules

- No `any`, no `as`.
- `checkPatients` takes `Readonly<NightTemps>` parameters, so it can't mutate them.
- `forEach` for the lines, with its index parameter for the numbers.

## Expected result

`tsc` prints nothing. **Console:**

```
Patient 1: 38.4°C 🔥 fever
Patient 2: 37.1°C ✅ normal
Patient 3: 37.9°C ✅ normal
Patient 4: 38.1°C 🔥 fever
Patient 5: 36.6°C ✅ normal
Patient 6: 40°C 🔥 fever
Patient 7: 37.2°C ✅ normal
nurse A still: 36.8, 38.4, 37.1, 39.2, 36.5
---
Patient 1: 37.3°C ✅ normal
Patient 2: 36.9°C ✅ normal
Patient 3: 39.1°C 🔥 fever
Patient 4: 36.8°C ✅ normal
Patient 5: 37.5°C ✅ normal
Patient 6: 38.2°C 🔥 fever
Patient 7: 36.7°C ✅ normal
```

## Done when

- [ ] Task 1: `NightTemps` and its error, the readonly `splice` error, the type of the copy
- [ ] Task 2: `concat` and its type
- [ ] Task 3: fever / normal with `forEach`
- [ ] Task 4: both data sets, the original unchanged, the literal type of `40.0`
- [ ] Task 5: the single `slice` on the readonly parameter
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, log `2 of 7 patients have a fever`, counted inside the same `forEach`. Then make `checkPatients` **return** the joined list instead of logging (`number[]`), and log from the caller: which is easier to test?

## Hints

<details><summary>Task 1</summary>

A readonly tuple has no method that changes it, so `splice` isn't there (TypeScript even suggests `slice`). `slice()` returns a new, normal `number[]`: the copy is yours to change. It's no longer a tuple: after `slice`, TypeScript doesn't know the length anymore.

</details>

<details><summary>Task 4</summary>

For a `const`, TypeScript shows the literal value as the type: `40`, without the `.0`. A number has no "decimals written" part: `40.0` and `40` are the same value.

</details>

<details><summary>Task 5</summary>

`tempsA.slice(1, -2)` reads the parameter and builds a new array, so `slice` exists on a readonly list.

</details>
