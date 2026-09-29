# 09.24 — String Methods Practice: Train departures board

> **Main topic:** combining string methods on real data: `split` twice, destructuring the fields, `slice` + `toUpperCase`, `startsWith`, `replaceAll`, `replace`, and `padStart` to align — [JS_S09.md §24](../../../md/JS_S09.md#24-string-methods-practice)
> **Also uses:** `for-of` (S09 §9), Sets (S09 §14), bracket notation (S03 §12)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A train station system sends its departures as **one** long string. You turn it into a readable departures board: a red dot for delayed trains, clean words, 3-letter station codes, `07h40` times, and right-aligned lines. Then a count of delays, the list of stations, and a friendlier version for passengers with the full city names.

## Revise first (10 min)

- [S09 §24 String Methods Practice](../../../md/JS_S09.md#24-string-methods-practice): the flights example, line by line.

## Starting point

- `script.js`: the `departures` string (trains separated by `+`, fields by `;`: `type;from;to;time`), a `stations` object (code → city), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Station code helper

Write the arrow `getCode(str)`: the first 3 characters, in upper case. `getCode('rab4412')` → `RAB`.

### Task 2 — Split the trains and the fields

Split `departures` on `+` to get one string per train. For each train, split it on `;` and destructure `[type, from, to, time]` in one line. Log the 4 types first, to check:

```
_Delayed_Departure
_Departure
_Delayed_Arrival
_Arrival
```

(Remove this log after.)

### Task 3 — The board

Build each line as: a `🔴` only for delayed trains (`startsWith`), the type with every `_` replaced by a space, the 2 station codes, and the time with `:` replaced by `h` in `( )`. Then `padStart(36)` the whole line:

```
🔴 Delayed Departure RAB CAS (07h40)
           Departure CAS MAR (09h15)
  🔴 Delayed Arrival TNG RAB (11h05)
             Arrival FES CAS (13h30)
```

### Task 4 — Count and collect

In the same loop, count the delayed trains, and collect every station code (from **and** to) into a Set:

```
Delayed: 2 of 4
Stations: RAB, CAS, MAR, TNG, FES
```

### Task 5 — The passenger version

Loop again, and print each train with the full city names from `stations` (skip the type with an empty slot in the destructuring):

```
07:40 Rabat → Casablanca
09:15 Casablanca → Marrakech
11:05 Tangier → Rabat
13:30 Fès → Casablanca
```

## Rules

- No typed positions except the `3` of `getCode`.
- Each train is destructured in one line.
- The board line is built in one template literal.

## Expected result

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

- [ ] Task 1: `getCode`
- [ ] Task 2: 2 splits and one destructuring line
- [ ] Task 3: the aligned board
- [ ] Task 4: delay count and a Set of stations
- [ ] Task 5: full city names with a skipped field

## Bonus (optional)

Sort the board by time (the times are `'HH:MM'` strings, so they sort correctly as text): build an array of the trains first, then `sort` it (S11 §22) before printing.

## Hints

<details><summary>Task 2</summary>

`for (const train of departures.split('+')) { const [type, from, to, time] = train.split(';'); … }`

</details>

<details><summary>Task 3</summary>

It's the `output` line of the flights example in [§24](../../../md/JS_S09.md#24-string-methods-practice): a ternary for the dot, then `replaceAll`, `getCode` twice, `replace` for the time, and `padStart` on the whole template literal. The type starts with `_`, so after `replaceAll` it starts with a space: that's the space after the 🔴.

</details>

<details><summary>Task 5</summary>

`const [, from, to, time] = train.split(';');` then `stations[getCode(from)]`.

</details>
