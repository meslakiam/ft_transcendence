# 09.01 TS — Tuples: Ifrane weather station, typed

> **TS part of:** [09.01 — Destructuring Arrays](../exercise.md) (the same station data; do the JS part first)
> **Main topic:** a **tuple** type gives each position its own type and a fixed length, so destructuring gets the right type for every variable, a function returns several values with a tuple return type, and `Partial<…>` describes a reading with missing values — [TS_S02.md §6](../../../../../ts/md/TS_S02.md#tuples), [TS_S05.md §7](../../../../../ts/md/TS_S05.md#array-destructuring)
> **Also uses:** object type aliases (TS_S02 §9), return types (TS_S02 §10), `Partial<T>` (TS_S10 §15), possibly `undefined` (TS_S02 §11)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

The weather station sends arrays where each **position** means something: `[max, min, sky]`. TypeScript infers a plain array for that, `(string | number)[]`, and loses the meaning: every variable you unpack could be a string or a number. You write tuple types for the station's data, and destructuring gives you the right types. A function returns 2 values as a tuple, and a broken sensor gets a type that says "values may be missing". You train describing arrays by position.

## Revise first (10 min)

- [TS_S02 §6 Tuples](../../../../../ts/md/TS_S02.md#tuples): fixed length, a type per position.
- [TS_S05 §7 Array destructuring](../../../../../ts/md/TS_S05.md#array-destructuring), and the warning about where a type goes.
- [TS_S10 §15 `Partial<T>`](../../../../../ts/md/TS_S10.md#the-most-common-ones).
- [JS S09 §1 Destructuring Arrays](../../../../md/JS_S09.md#1-destructuring-arrays).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `station` object and `sensor2` of the JS part, **without** types, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the station page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_01-destructuring-arrays/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — From a plain array to a tuple

1. Hover over `station.today`: write its type. Unpack it into `max`, `min` and `sky` in one line, like the JS part, and log the first line below.
2. Log the range too: `` `Range today: ${max - min}°` ``. Run `tsc`: write the 2 errors. Why can't TypeScript allow `max - min` here?
3. Create the types:
   - `Reading`: a tuple `[number, number, string]` (max, min, sky)
   - `Coords`: latitude, longitude, altitude
   - `DayTemps`: max, min
   - `Station`: `city`, `today` (a `Reading`), `location` (a `Coords`), `week` (a `DayTemps[]`)
4. Give `station` the type `Station`. Run `tsc` (0 errors) and hover over `max`, `min` and `sky`:

```
Today in Ifrane: max 6°, min -2°, snow
Range today: 8°
```

### Task 2 — Skip an element

In one line, take the latitude and the altitude (an empty slot for the longitude):

```
Altitude: 1665 m (lat 33.53)
```

Then try `const [lat2, lng2, alt2, extra] = station.location;` once: write the error. Before your types, `location` was a `number[]`: would this line have compiled then? What would `extra` be when it runs? Remove the line.

### Task 3 — Swap

Like the JS part, swap `let coldest = 'Fès', second = 'Ifrane';` in one line:

```
Coldest: Ifrane · second: Fès
```

Try to swap `coldest` with `alt` once: write the 2 errors. A swap only works between 2 variables (not constants) that can hold each other's type.

### Task 4 — A tuple return type

1. Write `extremes(days: DayTemps[])` like the JS part, **without** a return type yet. Hover over it: what does it return?
2. Receive the result with `const [highest, lowest, third] = extremes(station.week);`. Does it compile? What is `third` when it runs?
3. Add the return type `[number, number]`. Run `tsc`: write the error. Remove `third`:

```
Week: highest 11°, lowest -2°
```

### Task 5 — Nested arrays

In one line, from `station.week`: Monday's max, skip Tuesday, Wednesday's max and min. Hover over `wedMin`:

```
Monday max 6° · Wednesday 11°/3°
```

### Task 6 — A reading with missing values

1. A broken sensor sends fewer values. Give `sensor2` the type `Reading` once: write the error. A tuple type has a fixed length.
2. Give it the type `Partial<Reading>` instead: every position may be missing. Add `const sensor3: Partial<Reading> = [];`.
3. Write `const [m] = sensor2;` and log `m.toFixed(1)` once: write the error. Remove the 2 lines.
4. Unpack both sensors with defaults (`0`, `0`, `'unknown'`), like the JS part. Hover over the 3 variables: is anything still possibly `undefined`?

```
Sensor 2: max 12°, min 0°, sky unknown
Sensor 3: max 0°, min 0°, sky unknown
today still: 6, -2, snow
```

## Rules

- No `any`, and no index reads (`[0]`, `[1]`…) to get the values: destructuring only (except `days[0]` in `extremes` for the starting values).
- Every fixed-length array in the data has a tuple type.
- `extremes` has the return type `[number, number]`.
- Tasks 1, 2, 3, 5 and 6: one destructuring line each.

## Expected result

`tsc` prints nothing. **Console:**

```
Today in Ifrane: max 6°, min -2°, snow
Range today: 8°
Altitude: 1665 m (lat 33.53)
Coldest: Ifrane · second: Fès
Week: highest 11°, lowest -2°
Monday max 6° · Wednesday 11°/3°
Sensor 2: max 12°, min 0°, sky unknown
Sensor 3: max 0°, min 0°, sky unknown
today still: 6, -2, snow
```

## Done when

- [ ] Task 1: the inferred type, the 2 errors, the 4 types, and the hovers
- [ ] Task 2: the skip, and the `extra` error with and without the types
- [ ] Task 3: the swap, and the 2 errors with `alt`
- [ ] Task 4: the inferred `number[]`, `third`, and the tuple return type error
- [ ] Task 5: the nested destructuring
- [ ] Task 6: the length error, `Partial<Reading>`, the `undefined` error, the defaults
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, write `dayReport([max, min]: DayTemps, dayName: string): string`, which destructures its first parameter in the parameter list. Where does the type go: after `max`, or after the whole `[ ]`? Try the other place once and read the error. Call it with Friday (destructure it from `station.week` with empty slots):

```
Friday: 7° / -1° (range 8°)
```

## Hints

<details><summary>Task 1</summary>

From `[6, -2, 'snow']`, TypeScript infers an array that may hold strings and numbers, **anywhere**: it doesn't keep the positions. So `max` is `string | number`, and `-` only works on numbers. A tuple type keeps one type per position ([TS_S02 §6](../../../../../ts/md/TS_S02.md#tuples)).

</details>

<details><summary>Task 2</summary>

With `number[]`, TypeScript doesn't know the length: a 4th variable is fine for it, and it's `undefined` when the code runs. A tuple has a known length, so a position that doesn't exist is an error.

</details>

<details><summary>Task 4</summary>

`return [hi, lo];` gives `number[]`: TypeScript infers an array, not a tuple. The return type `[number, number]` promises exactly 2 numbers ([TS_S02 §10](../../../../../ts/md/TS_S02.md#return-value-types)).

</details>

<details><summary>Task 6</summary>

`Partial` makes every position optional, so each value is `number | undefined` (or `string | undefined`). A default replaces `undefined`, so after `= 0` the variable is a `number` again.

</details>
