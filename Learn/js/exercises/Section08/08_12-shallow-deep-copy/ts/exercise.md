# 08.12 TS — Copies the Types Can't See: Trip template cloner, typed

> **TS part of:** [08.12 — Shallow vs Deep Copies](../exercise.md) (the same trip template and customers; do the JS part first)
> **Main topic:** a shallow copy, a deep copy and the original all have the **same type**, so TypeScript can't tell them apart; `Readonly<Trip>` is **shallow** too (like the spread); and `structuredClone` accepts what it can't clone — [TS_S10.md §15](../../../../../ts/md/TS_S10.md#the-most-common-ones), [TS_S05.md §5](../../../../../ts/md/TS_S05.md#spreading-an-object)
> **Also uses:** object types with nested objects (TS_S02 §7), optional properties (TS_S02 §14), return types (TS_S02 §10), `unknown` & `instanceof` in `catch` (TS_S02 §13, TS_S07 §5)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You protect the travel agency's trip template again, with a `Trip` type. You find that the types don't help with copies at all: the template, a spread copy and a `structuredClone` copy are all just `Trip`s. Then you meet `Readonly<Trip>`, and test it like the JS part tested the spread: it blocks the first level, and the nested activities and price can still change. You use what TypeScript **can** check (a `Readonly` parameter, a typed `catch`) and keep `structuredClone` for the deep copy. You train knowing that types describe shapes, not copies.

## Revise first (10 min)

- [JS S08 §12 Shallow vs Deep Copies](../../../../md/JS_S08.md#12-object-references-shallow-vs-deep-copies).
- [TS_S05 §5 Spreading an object](../../../../../ts/md/TS_S05.md#spreading-an-object): the warning about shallow copies.
- [TS_S10 §15 `Readonly<T>`](../../../../../ts/md/TS_S10.md#the-most-common-ones).
- [TS_S06 §5 `readonly`](../../../../../ts/md/TS_S06.md#5-readonly): why `push` still works.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `makeTemplate()` of the JS part (no type yet), `let tripTemplate = makeTemplate();`, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: a simple page (`../style.css`). It loads `dist/app.js`.

Start Tasks 2, 3, 5 and 6 with `tripTemplate = makeTemplate();`, like the JS part.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_12-shallow-deep-copy/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — No copy at all

1. Create `type Trip`: `city`, `nights`, `activities` (strings), `price` (an object with `perNight` and `currency`), and an **optional** `customer`. Give `makeTemplate` the return type `Trip`.
2. Write `personalize(trip: Trip, customer: string): Trip` like the JS part and log:

```
Template customer: Sara · same object: true
```

3. Change the parameter to `Readonly<Trip>` once: write the error. That's how a function type says "I won't change your object". Put `Trip` back (this task shows the bug).

### Task 2 — A shallow copy, and a shallow `Readonly`

1. Like the JS part: `const omarTrip = { ...tripTemplate };`, Omar's 3 changes, then the 3 template lines:

```
Template nights: 3 · Omar nights: 5
Template activities: Jemaa el-Fna, Majorelle Garden, Atlas day trip
Template price: 650 DH
```

2. Hover over `omarTrip` and `tripTemplate`. Could TypeScript warn you that the copy shares its nested parts?
3. Create `const locked: Readonly<Trip> = makeTemplate();` and try 3 changes, one at a time: `locked.nights = 5;`, `locked.activities.push('Atlas day trip');`, `locked.price.perNight = 650;`. Which ones does `tsc` refuse? Write it, then delete the 3 lines. Compare with the spread copy: what do the 2 have in common?

### Task 3 — A deep copy

Like the JS part: `const linaTrip = structuredClone(tripTemplate);`, Lina's 2 changes, and the checks. Hover over `linaTrip`.

```
Template activities: Jemaa el-Fna, Majorelle Garden
Lina activities: Jemaa el-Fna, Majorelle Garden, Hammam
Template price: 800 DH · Lina price: 950 DH
```

### Task 4 — The table

Fill the table of the JS part in a comment, with one more row: **`Readonly<Trip>`** (what it blocks at the top level, and in the nested parts).

### Task 5 — What can't be cloned

1. Create `withMethod` like the JS part (a spread of a fresh template plus `total()`). Call `structuredClone(withMethod)` inside `try { … } catch (e) { … }`. Run `tsc`: what does it say about the clone?
2. In the `catch`, log `` `${e.name}: ${e.message}` ``: write the errors. Narrow `e` with `instanceof Error`, and reload:

```
DataCloneError: total() { return this.nights * this.price.perNight; } could not be cloned.
```

3. Keep the data plain: write `calcTotal(trip: Trip): number` outside it.

### Task 6 — A safe factory

Write `createTrip(customer: string, extraActivity: string): Trip`: it deep-copies `tripTemplate`, sets the customer, adds the activity, and returns the new trip. Like the JS part:

```
Nora: Jemaa el-Fna, Majorelle Garden, Cooking class
Adam: Jemaa el-Fna, Majorelle Garden, Quad ride
Template: Jemaa el-Fna, Majorelle Garden · customer: undefined
Nora pays 2400 DH
```

## Rules

- After Tasks 3 and 6, the template is exactly like `makeTemplate()` gives it.
- Every function has typed parameters and a return type. No `any`.
- The `catch` narrows its error, no `as`.

## Expected result

`tsc` prints nothing. **Console:**

```
Template customer: Sara · same object: true
Template nights: 3 · Omar nights: 5
Template activities: Jemaa el-Fna, Majorelle Garden, Atlas day trip
Template price: 650 DH
Template activities: Jemaa el-Fna, Majorelle Garden
Lina activities: Jemaa el-Fna, Majorelle Garden, Hammam
Template price: 800 DH · Lina price: 950 DH
DataCloneError: total() { return this.nights * this.price.perNight; } could not be cloned.
Nora: Jemaa el-Fna, Majorelle Garden, Cooking class
Adam: Jemaa el-Fna, Majorelle Garden, Quad ride
Template: Jemaa el-Fna, Majorelle Garden · customer: undefined
Nora pays 2400 DH
```

## Done when

- [ ] Task 1: `Trip`, the bug, and the `Readonly` parameter error
- [ ] Task 2: the shallow copy, the same type for both, and the 3 `Readonly` tests
- [ ] Task 3: the deep copy, and its type
- [ ] Task 4: the table with the `Readonly<Trip>` row
- [ ] Task 5: the clone TypeScript accepts, the `unknown` error, the narrowed message, and `calcTotal`
- [ ] Task 6: the factory, template untouched
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

`Readonly` is shallow, but `as const` isn't: write `const FROZEN = { activities: ['Jemaa el-Fna'], price: { perNight: 800 } } as const;` and try `FROZEN.activities.push('x')` and `FROZEN.price.perNight = 1`. What does `tsc` say now ([TS_S07 §10](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const), the note)? Is the object frozen in JavaScript too?

## Hints

<details><summary>Task 2</summary>

A type describes a shape: an object and its copy have the same shape. `Readonly<Trip>` makes the **properties** of `Trip` readonly: you can't give `activities` a new array, but the array itself is not readonly, so `push` works ([TS_S06 §5](../../../../../ts/md/TS_S06.md#5-readonly), "Why does `push` work?").

</details>

<details><summary>Task 5</summary>

`structuredClone` accepts **any** value for TypeScript: whether it can be cloned is only known at runtime. The error arrives in `catch` as `unknown`; `instanceof Error` narrows it (a `DataCloneError` is an `Error`).

</details>

<details><summary>Task 6</summary>

`const trip = structuredClone(tripTemplate);` then change `trip` only. `calcTotal(trip)` is `trip.nights * trip.price.perNight`.

</details>
