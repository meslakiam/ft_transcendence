# 09.01 — Destructuring Arrays: Ifrane weather station

> **Main topic:** array destructuring: unpack by position, skip elements, swap variables, receive several return values, nested arrays, and default values — [JS_S09.md §1](../../../md/JS_S09.md#1-destructuring-arrays)
> **Also uses:** `for-of` (S09 §9), functions (S03 §2), template literals (S02 §10)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A mountain weather station sends its data as arrays: `[max, min, sky]`, `[lat, lng, altitude]`, one `[max, min]` pair per day. Reading `today[0]`, `today[1]` everywhere is unreadable. You unpack every array into well-named variables with destructuring, in all the forms of the lesson.

## Revise first (10 min)

- [S09 §1 Destructuring Arrays](../../../md/JS_S09.md#1-destructuring-arrays): all 6 examples.

## Starting point

- `script.js`: the `station` object (`today`, `location`, `week`) and `sensor2`, a broken sensor that sent only 1 value. One `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Unpack by position

In **one** line, unpack `station.today` into `max`, `min` and `sky`:

```
Today in Ifrane: max 6°, min -2°, snow
```

### Task 2 — Skip an element

In one line, take only the latitude and the altitude from `station.location` (skip the longitude with an empty slot):

```
Altitude: 1665 m (lat 33.53)
```

### Task 3 — Swap

The ranking was wrong: `let coldest = 'Fès', second = 'Ifrane';`. Swap the 2 values in **one** line, with no temporary variable:

```
Coldest: Ifrane · second: Fès
```

### Task 4 — Several return values

Write `extremes(days)`: it loops over an array of `[max, min]` pairs and **returns an array** `[highestMax, lowestMin]`. In the loop, destructure each pair (`for (const [dMax, dMin] of days)`). Receive the result with destructuring:

```
Week: highest 11°, lowest -2°
```

### Task 5 — Nested arrays

In **one** line, from `station.week`, take Monday's max, skip Tuesday, and take Wednesday's max and min:

```
Monday max 6° · Wednesday 11°/3°
```

### Task 6 — Defaults

Unpack `sensor2` into 3 variables with defaults: `0` for the max and the min, `'unknown'` for the sky. Then do the same with an empty array `[]` (a sensor that sent nothing):

```
Sensor 2: max 12°, min 0°, sky unknown
Sensor 3: max 0°, min 0°, sky unknown
```

Last, log `station.today` joined, and write in a comment whether destructuring changed it:

```
today still: 6, -2, snow
```

## Rules

- No `[0]`, `[1]`, `[2]` index reads to get the values: destructuring only (except inside `extremes` for the first pair, if you need a starting value).
- Tasks 1, 2, 3, 5 and 6: one line each.
- `extremes` returns an array; it doesn't log.

## Expected result

```
Today in Ifrane: max 6°, min -2°, snow
Altitude: 1665 m (lat 33.53)
Coldest: Ifrane · second: Fès
Week: highest 11°, lowest -2°
Monday max 6° · Wednesday 11°/3°
Sensor 2: max 12°, min 0°, sky unknown
Sensor 3: max 0°, min 0°, sky unknown
today still: 6, -2, snow
```

## Done when

- [ ] Task 1: one line, 3 variables
- [ ] Task 2: an empty slot to skip
- [ ] Task 3: swap with no temporary variable
- [ ] Task 4: `extremes` returns an array, received with destructuring
- [ ] Task 5: nested destructuring in one line
- [ ] Task 6: defaults, and the original is unchanged

## Bonus (optional)

Write `dayReport([max, min], dayName)`: a function that destructures its **first parameter** directly in the parameter list, and returns `'Friday: 7° / -1° (range 8°)'`. Call it with the last pair of `week`.

## Hints

<details><summary>Task 3</summary>

`[coldest, second] = [second, coldest];`: the right side builds a new array first, then the left side unpacks it. No `let` there: the variables already exist.

</details>

<details><summary>Task 4</summary>

Start with the first day's values (`let [hi, lo] = days[0];` is destructuring too), then compare with each pair. `return [hi, lo];`.

</details>

<details><summary>Task 5</summary>

`const [[monMax], , [wedMax, wedMin]] = station.week;`: each inner `[ ]` unpacks one inner array.

</details>

<details><summary>Task 6</summary>

A default is used only when the value at that position is `undefined` (missing).

</details>
