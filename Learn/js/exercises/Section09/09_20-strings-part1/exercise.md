# 09.20 — Strings — Part 1: Bus ticket reader

> **Main topic:** reading strings: characters by index, `length`, `indexOf` / `lastIndexOf`, `slice(start, end)` with positive and negative positions, and why a primitive string has methods (boxing) — [JS_S09.md §20](../../../md/JS_S09.md#20-strings--part-1)
> **Also uses:** functions and `if` (S03 §2, S02 §11), `for-of` (S09 §9)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A bus company prints tickets with a code like `CTM-2026-0917-SEAT14C`. You read every part of it (company, year, date, seat) with `indexOf` and `slice`, pull words out of the line name, and write a function that tells a passenger whether they got a window, an aisle or a middle seat.

## Revise first (10 min)

- [S09 §20 Strings — Part 1](../../../md/JS_S09.md#20-strings--part-1): every example, `checkMiddleSeat`, and the boxing explanation.

## Starting point

- `script.js`: `busLine`, `ticket`, a `seats` array, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

The bus has 6 seats per row: **A** and **F** are windows, **C** and **D** are aisles, **B** and **E** are middle seats.

## Tasks

### Task 1 — Indexes and length

```
First: C · length: 21 · last: C
```

The last character comes from `length`, not from a typed index.

### Task 2 — `indexOf` and `lastIndexOf`

```
First dash: 3 · last dash: 13 · 'Rabat': -1 · 'casablanca': -1
```

The last 2 search `busLine`. Why is `'casablanca'` not found?

### Task 3 — Slice the ticket

Extract 3 parts:
- the company: everything **before** the first `-` (use `indexOf`)
- the year: the 4 characters from index 4 (`slice(4, 8)`)
- the seat: everything **after** `'SEAT'` (use `indexOf('SEAT')` + the length of `'SEAT'`)

```
Company: CTM · year: 2026 · seat: 14C
```

Then 3 more slices: the date code (`0917`), the last 3 characters with a **negative** start, and everything after the company:

```
Date code: 0917 · last 3: 14C · without company: 2026-0917-SEAT14C
```

### Task 4 — Words of the bus line

The first word, the last word, and the word in the middle, with `indexOf(' ')` and `lastIndexOf(' ')` (no `split`: that's Part 3):

```
First word: CTM · last word: Marrakech
Middle: Casablanca
```

### Task 5 — Seat type

Write `seatType(seat)`: it reads the **last** character (negative `slice`) and returns `'window 🪟'`, `'aisle 🚶'` or `'middle 😬'`. Loop over `seats`:

```
14C: aisle 🚶
3A: window 🪟
22B: middle 😬
9D: aisle 🚶
11F: window 🪟
6E: middle 😬
```

Why is `slice(-1)` better than `seat[2]` here? (Look at `'3A'`.)

### Task 6 — Why do strings have methods?

Log the type of `'CTM'`, of `new String('CTM')`, and of `new String('CTM').slice(1)`:

```
string · object · string
```

Explain in a comment what JavaScript does behind the scenes when you call `'CTM'.slice(1)`.

## Rules

- No typed positions except in `slice(4, 8)` and the date code: find them with `indexOf` / `lastIndexOf` / `length`.
- No `split` in this exercise.
- `seatType` returns a string; it doesn't log.

## Expected result

```
First: C · length: 21 · last: C
First dash: 3 · last dash: 13 · 'Rabat': -1 · 'casablanca': -1
Company: CTM · year: 2026 · seat: 14C
Date code: 0917 · last 3: 14C · without company: 2026-0917-SEAT14C
First word: CTM · last word: Marrakech
Middle: Casablanca
14C: aisle 🚶
3A: window 🪟
22B: middle 😬
9D: aisle 🚶
11F: window 🪟
6E: middle 😬
string · object · string
```

## Done when

- [ ] Task 1: index, `length`, last character
- [ ] Task 2: `indexOf` / `lastIndexOf`, and case sensitivity
- [ ] Task 3: 6 slices, positions found with `indexOf`
- [ ] Task 4: 3 words without `split`
- [ ] Task 5: `seatType` with a negative slice
- [ ] Task 6: boxing explained

## Bonus (optional)

Read the row number of each seat (everything **except** the last character: `slice(0, -1)`), and log which row is closest to the front: `Front-most seat: 3A (row 3)`. Careful: the row is a string until you convert it.

## Hints

<details><summary>Task 3</summary>

`slice(start, end)`: `end` is **not** included. `ticket.slice(ticket.indexOf('SEAT') + 4)` starts right after `SEAT`.

</details>

<details><summary>Task 4</summary>

The middle word starts after the first space and ends before the last space: `slice(indexOf(' ') + 1, lastIndexOf(' '))`.

</details>

<details><summary>Task 5</summary>

`'3A'` has only 2 characters, so `seat[2]` is `undefined`. `slice(-1)` always takes the last one, whatever the length.

</details>

<details><summary>Task 6</summary>

JavaScript wraps the primitive in a `String` object for the call (boxing), runs the method, and gives back a primitive string ([§20](../../../md/JS_S09.md#20-strings--part-1)).

</details>
