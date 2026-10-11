# 09.19 TS — Challenge #3, Typed: Delivery timeline, typed

> **TS part of:** [09.19 — Challenge #3 (Map)](../exercise.md) (the same trip; do the JS part first)
> **Main topic:** the trip becomes a `Map<number, TripEvent>` where the events are a literal union, so a misspelled event doesn't compile; the "last key" from `pop()` may be `undefined` (an empty trip), so TypeScript makes you handle it before dividing; and the count Map needs its types at `new` — [TS_S08.md §6](../../../../../ts/md/TS_S08.md#6-working-with-multiple-generic-parameters), [TS_S02.md §8](../../../../../ts/md/TS_S02.md#literal-types)
> **Also uses:** type aliases (TS_S02 §9), possibly `undefined` & narrowing (TS_S02 §11), `??` (TS_S02 §15), `Set<T>` (TS_S08 §9)
> **Time:** ~35 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You answer the 4 questions about the delivery trip again, with a typed Map. TypeScript infers `Map<number, string>` from the pairs: any text is an event. You narrow the events to the 5 that exist, and a typo in the log becomes a compile error. Then the challenge's tricky line, the trip length from the last key, doesn't compile: TypeScript knows that `pop()` can come back empty. You train typing a Map's values with a union, and handling the "empty" case the compiler finds for you.

## Revise first (10 min)

- [TS_S08 §6 Multiple generic parameters](../../../../../ts/md/TS_S08.md#6-working-with-multiple-generic-parameters).
- [TS_S02 §8 Literal types](../../../../../ts/md/TS_S02.md#literal-types) and [§11 Type narrowing with `if`](../../../../../ts/md/TS_S02.md#type-narrowing-with-if).
- [JS S09 §19 Challenge #3](../../../../md/JS_S09.md#19-challenge-3--football-map).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `trip` Map of the JS part, **without** types at `new`, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the delivery page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_19-delivery-map/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Typed events, and the kinds of events

1. Hover over `trip`: which types did TypeScript infer?
2. Create `type TripEvent`: a union of the 5 event texts. Set the Map's types at `new`. Misspell one event in the pairs once: write the error (read the end of the message).
3. Like the JS part, the array of different events in one expression. Hover over it:

```
Event types: 📦 Picked up, 🚚 On the way, ⛽ Fuel stop, 🚦 Traffic jam, ✅ Delivered
```

### Task 2 — Fix a wrong event

Write `trip.delete('58')` once: write the error. Then delete the right key:

```
After the fix: 9 events
```

### Task 3 — How often?

1. Like the JS part, take the last key with `[...trip.keys()].pop()`. Hover over it.
2. Write the average `last / trip.size` once without a check: write the error. When could `pop()` give `undefined` for real?
3. Narrow it: if there's no last key, `throw` an error with a clear message. Then:

```
Trip: 88 min · an event every 9.8 min
```

### Task 4 — First or second half

Loop with `[minute, event]` in the loop head, like the JS part. Hover over `event`:

```
[FIRST HALF] 0: 📦 Picked up
[FIRST HALF] 12: 🚚 On the way
[FIRST HALF] 25: ⛽ Fuel stop
[FIRST HALF] 31: 🚚 On the way
[FIRST HALF] 44: 🚦 Traffic jam
[SECOND HALF] 52: 🚚 On the way
[SECOND HALF] 67: 🚦 Traffic jam
[SECOND HALF] 75: 🚚 On the way
[SECOND HALF] 88: ✅ Delivered
```

### Task 5 — Count each event

Write `const counts = new Map();` first and hover over it: why is it risky? Set its types at `new` (the keys are events), then count in one loop over `trip.values()` with `??`:

```
📦 Picked up × 1
🚚 On the way × 4
⛽ Fuel stop × 1
🚦 Traffic jam × 2
✅ Delivered × 1
```

## Rules

- No `any`, no `as`, no `!`.
- Task 1: one expression (Set + spread). Task 3: the last minute comes from the keys, never typed.
- Every Map has its types: inferred from typed pairs, or set at `new`.

## Expected result

`tsc` prints nothing. **Console:**

```
Event types: 📦 Picked up, 🚚 On the way, ⛽ Fuel stop, 🚦 Traffic jam, ✅ Delivered
After the fix: 9 events
Trip: 88 min · an event every 9.8 min
[FIRST HALF] 0: 📦 Picked up
[FIRST HALF] 12: 🚚 On the way
[FIRST HALF] 25: ⛽ Fuel stop
[FIRST HALF] 31: 🚚 On the way
[FIRST HALF] 44: 🚦 Traffic jam
[SECOND HALF] 52: 🚚 On the way
[SECOND HALF] 67: 🚦 Traffic jam
[SECOND HALF] 75: 🚚 On the way
[SECOND HALF] 88: ✅ Delivered
📦 Picked up × 1
🚚 On the way × 4
⛽ Fuel stop × 1
🚦 Traffic jam × 2
✅ Delivered × 1
```

## Done when

- [ ] Task 1: the inferred types, `TripEvent` and its error, the unique events
- [ ] Task 2: the `'58'` error, `delete`
- [ ] Task 3: the last key may be `undefined`, narrowed with a `throw`
- [ ] Task 4: the halves
- [ ] Task 5: `Map<any, any>`, then a typed count Map
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, log how long each traffic jam lasted (`44 → 52: 8 min`, `67 → 75: 8 min`) with the keys in an array and a classic `for` loop with an index. For the last key, `keys[i + 1]` is `undefined` when the code runs: does TypeScript warn you? Turn on `noUncheckedIndexedAccess` for a moment and run `tsc` again.

## Hints

<details><summary>Task 1</summary>

From the pairs, TypeScript sees numbers and strings: `Map<number, string>`. With `new Map<number, TripEvent>(…)`, every value must be one of the 5 texts, and the message even suggests the closest one.

</details>

<details><summary>Task 3</summary>

`pop()` returns `undefined` when the array is empty, so its type is `number | undefined`. A trip with no events is possible for TypeScript, even if this one isn't. After `if (last === undefined) throw new Error(…);`, `last` is a `number`.

</details>

<details><summary>Task 5</summary>

`new Map()` without pairs and without `<…>` is a `Map<any, any>`: `counts.get(event) + 1` would compile, and so would a typo. `new Map<TripEvent, number>()` gives `get` the type `number | undefined`.

</details>
