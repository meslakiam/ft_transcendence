# 09.24 TS — Parse Once, Then Use Types: Train departures board, typed

> **TS part of:** [09.24 — String Methods Practice](../exercise.md) (the same departures string and stations; do the JS part first)
> **Main topic:** the raw departures string is cut into typed `Train` objects **once**, by a parse function with a return type, so the board and the passenger version work with named, typed fields; looking up a city with a code cut out of a string needs a `StationCode` type predicate, because a slice is just a `string`; and TypeScript can't check that the raw text really has 4 fields — [TS_S04.md §4](../../../../../ts/md/TS_S04.md#4-the-output-types-investmentresult--calculationresult), [TS_S07.md §6](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates)
> **Also uses:** `Record` with literal keys (TS_S07 §9), the `in` operator (TS_S07 §3), destructuring (TS_S05 §7), `Set<T>` (TS_S08 §9), a typed empty array (TS_S04 §5)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

The JS part cut the departures string again in each loop. In a TypeScript project you cut it **once**: a `parseTrain` function turns each raw part into a `Train` object with a known shape, and the rest of the code reads `train.time` or `train.delayed` instead of positions. The city lookup is the other lesson: `getCode` returns a plain `string`, and TypeScript won't use it as a key of the stations object until a type predicate proves it's a real station code. You train turning raw text into typed data at the edge of your program.

## Revise first (10 min)

- [TS_S04 §4 The output types](../../../../../ts/md/TS_S04.md#4-the-output-types-investmentresult--calculationresult): an object type for one result, an array of them.
- [TS_S07 §6 Type predicates](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates) and [§3 the `in` operator](../../../../../ts/md/TS_S07.md#3-more-on-type-guards-the-in-operator).
- [TS_S07 §9 `Record`](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type).
- [JS S09 §24 String Methods Practice](../../../../md/JS_S09.md#24-string-methods-practice).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `departures` and `stations` of the JS part (`stations` **without** a type), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the departures page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_24-string-practice/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Station codes, typed

1. Write `getCode(str: string): string` like the JS part. Write `stations[getCode('rab4412')]` once: write the error. Why can't TypeScript use the result of `getCode` as a key?
2. Create `type StationCode` (the 5 codes) and give `stations` the type `Record<StationCode, string>`.
3. Write `isStationCode(code: string): code is StationCode` (the `in` operator on `stations` is enough), and `cityOf(raw: string): string`: it returns the city, or `'Unknown station'` for a code that isn't a station. `cityOf('rab4412')` → `'Rabat'`, `cityOf('xyz1')` → `'Unknown station'`.

### Task 2 — Parse each train once

1. Create `type Train`: `type`, `from`, `to`, `time` (strings) and `delayed` (a boolean).
2. Write `parseTrain(raw: string): Train`: split on `;`, destructure the 4 fields in one line, and return the object, with `delayed` computed from the type (`startsWith`). Leave out `delayed` once: write the error.
3. Build `const trains: Train[]` from `departures.split('+')`, with a `for-of` loop. Log the 4 types once to check, then remove the log.
4. Answer in a comment: if a train had only 3 fields, what would `time` be when the code runs? Does the `Train` type know?

### Task 3 — The board

Write `boardLine(train: Train): string`: the same line as the JS part (the dot from `train.delayed`), padded with `padStart(36)`. Print the 4 trains:

```
🔴 Delayed Departure RAB CAS (07h40)
           Departure CAS MAR (09h15)
  🔴 Delayed Arrival TNG RAB (11h05)
             Arrival FES CAS (13h30)
```

### Task 4 — Count and collect

In the same loop, count the delayed trains and collect the station codes into a `Set` (typed at `new`):

```
Delayed: 2 of 4
Stations: RAB, CAS, MAR, TNG, FES
```

### Task 5 — The passenger version

Loop again with `{ from, to, time }` destructured from each `Train` (no empty slot needed: you pick fields by name), and use `cityOf`:

```
07:40 Rabat → Casablanca
09:15 Casablanca → Marrakech
11:05 Tangier → Rabat
13:30 Fès → Casablanca
```

## Rules

- No `any`, no `as`.
- The departures string is split in **one** place: `parseTrain` and the loop that fills `trains`. After that, only `Train` objects.
- No typed positions except the `3` of `getCode`. The board line is built in one template literal.

## Expected result

`tsc` prints nothing. **Console:**

```
🔴 Delayed Departure RAB CAS (07h40)
           Departure CAS MAR (09h15)
  🔴 Delayed Arrival TNG RAB (11h05)
             Arrival FES CAS (13h30)
Delayed: 2 of 4
Stations: RAB, CAS, MAR, TNG, FES
07:40 Rabat → Casablanca
09:15 Casablanca → Marrakech
11:05 Tangier → Rabat
13:30 Fès → Casablanca
```

## Done when

- [ ] Task 1: the `string` key error, `StationCode`, `isStationCode`, `cityOf`
- [ ] Task 2: `Train`, `parseTrain` and its error, `trains`, the 3-field question
- [ ] Task 3: `boardLine` from a `Train`
- [ ] Task 4: the count and a typed Set
- [ ] Task 5: destructuring by name, and `cityOf`
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, sort the trains by time before printing the board. Copy `trains` first with spread so the original order stays, and sort with a compare function on `time`. What is the type of its 2 parameters?

## Hints

<details><summary>Task 1</summary>

`getCode` returns `string`: any text. The stations object only has 5 keys, so TypeScript refuses a key that could be anything. After `isStationCode(code)` is `true`, `code` is a `StationCode`, and `stations[code]` is a `string`.

</details>

<details><summary>Task 2</summary>

`return { type, from, to, time, delayed: type.startsWith('_Delayed') };`. The return type `Train` checks the shape of the object. It can't check the raw text: `split` gives a `string[]`, and destructuring gives a `string` for each position, even a missing one.

</details>

<details><summary>Task 5</summary>

`for (const { from, to, time } of trains)`: object destructuring takes properties by name, so you skip `type` and `delayed` by simply not naming them.

</details>
