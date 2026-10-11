# 11.02 TS — `at` Is Honest About Missing Elements: Latest readings, typed

> **TS part of:** [11.02 — The `at` Method](../exercise.md) (the same readings, city and orders; do the JS part first)
> **Main topic:** `readings[i]` is typed `number` even when the index is out of range, but `readings.at(i)` is `number | undefined`: TypeScript makes you handle the missing element, so the "last change" doesn't compile until both readings are checked, and `at` at the end of a chain needs `?.`; `at` itself only exists for TypeScript with an ES2022 `lib` — [TS_S02.md §11](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing), [TS_S03.md §3](../../../../../ts/md/TS_S03.md#lib-which-built-in-type-libraries-typescript-knows)
> **Also uses:** `?.` (TS_S02 §11), literal types (TS_S02 §8), object type aliases (TS_S02 §9), `noUncheckedIndexedAccess` (TS_S03 §8, bonus)
> **Time:** ~30 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You read the weather screen's latest values again, and compare what TypeScript knows about each way of reading. The old `[length - 1]` looks safe for the compiler, even on an empty array; `at(-1)` admits it may find nothing. That honesty costs a check: the last change and the last order don't compile until you handle `undefined`. You train reading the return type of a method before trusting its result.

## Revise first (10 min)

- [TS_S02 §11 `null`, `undefined` & Type Narrowing](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing), and [the `?.` operator](../../../../../ts/md/TS_S02.md#the--operator-optional-chaining).
- [TS_S03 §3 `lib`](../../../../../ts/md/TS_S03.md#lib-which-built-in-type-libraries-typescript-knows).
- [JS S11 §2 The at Method](../../../../md/JS_S11.md#2-the-at-method).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`, `"lib": ["es2022", "dom"]`).
- `src/app.ts`: `readings`, `city` and `orders` of the JS part (`orders` **without** a type), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the readings page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section11/11_02-at/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — 3 ways to get the last element

Like the JS part. Hover over each of the 3 expressions and write their types. Which one tells the truth for an empty array?

```
22.9 · 22.9 · 22.9
```

### Task 2 — Positive and negative indexes

```
First: 21.5 · before last: 24.2
```

### Task 3 — `at` on a string

Hover over `city.at(0)`:

```
C…a (10 letters)
```

### Task 4 — The last change

1. Write `readings.at(-1) - readings.at(-2)` once: write the errors.
2. Store both readings in constants, and `throw` an error if one is missing (hover over them after the check). Then:

```
-1.3000000000000007
Last change: -1.3° 📉
```

### Task 5 — `at` at the end of a chain

1. Create `type OrderStatus = 'shipped' | 'pending' | 'delivered';` and `type Order`, and give `orders` the type `Order[]`.
2. Write `orders.at(-1).id` once: write the error. Read the last order safely:

```
Last order: #104 (pending)
```

3. Filter the delivered ones and take `at(-1)` in the same chain, with `?.` for the id. Misspell `'delivered'` in the filter once: write the error.

```
Last delivered order: #103
```

### Task 6 — Out of range

Hover over `readings[10]`, then over `readings.at(10)`. Which type is wrong about what happens when the code runs?

```
at(10): undefined · at(-10): undefined
```

## Rules

- No `any`, no `as`, no `!`.
- Tasks 2–6: `at` only, no `[length - 1]`.
- Every `undefined` from `at` is handled with a check or `?.` before you use the value (template literals may show it as it is).

## Expected result

`tsc` prints nothing. **Console:**

```
22.9 · 22.9 · 22.9
First: 21.5 · before last: 24.2
C…a (10 letters)
-1.3000000000000007
Last change: -1.3° 📉
Last order: #104 (pending)
Last delivered order: #103
at(10): undefined · at(-10): undefined
```

## Done when

- [ ] Task 1: the 3 types, and the honest one
- [ ] Task 2–3: `at` on arrays and strings
- [ ] Task 4: the 2 errors, then 2 checked readings
- [ ] Task 5: `Order`, the `at(-1).id` error, `?.`, the misspelled status
- [ ] Task 6: `[10]` vs `at(10)`
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Turn on `"noUncheckedIndexedAccess": true` in `tsconfig.json` ([TS_S03 §8](../../../../../ts/md/TS_S03.md#8-an-example-tsconfigjson)) and hover over `readings[readings.length - 1]` again: what changed? Then set `"lib": ["es2021", "dom"]` for a moment and run `tsc`: what happens to every `at`? Put both options back.

## Hints

<details><summary>Task 1</summary>

An index read `[i]` gives the element type: TypeScript doesn't know the length of the array, and by default it trusts you. `at` is declared to return the element type **or** `undefined`.

</details>

<details><summary>Task 4</summary>

`const latest = readings.at(-1);` and `const before = readings.at(-2);`, then `if (latest === undefined || before === undefined) throw new Error(…);`. After that line, both are `number`s.

</details>

<details><summary>Task 5</summary>

`orders.at(-1)` is `Order | undefined`: check it with an `if` before reading `.id`. At the end of a chain, `?.id` gives `undefined` instead of crashing when nothing was delivered.

</details>
