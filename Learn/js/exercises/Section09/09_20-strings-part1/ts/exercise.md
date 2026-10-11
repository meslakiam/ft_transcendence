# 09.20 TS — Typed Codes and Characters: Bus ticket reader, typed

> **TS part of:** [09.20 — Strings — Part 1](../exercise.md) (the same bus line, ticket and seats; do the JS part first)
> **Main topic:** string methods are typed (`indexOf` → `number`, `slice` → `string`), but TypeScript doesn't know what's **inside** a string: `-1` is just a number, and a character past the end is still a `string`; a template literal type describes a valid seat code, a type predicate checks a character, and `String` (the wrapper object) is not `string` — [TS_S10.md §11](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types), [TS_S07.md §6](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates)
> **Also uses:** literal types (TS_S02 §8), `Record` (TS_S07 §9), return types (TS_S02 §10), built-in types are lowercase (TS_S02 §2)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You read the bus ticket again and hover over what each string method gives you. The reading tasks are the same as the JS part: TypeScript checks the method names and the types, not the positions. Then the seats get real types: a seat code must be "a number, then A to F", the seat types live in a `Record` that must have all 6 letters, and the last character of a code is checked by a type predicate before it's used as a key. Last, boxing: `new String('CTM')` has a different type than `'CTM'`. You train describing the **format** of a string with a type, and checking strings you cut out of it.

## Revise first (10 min)

- [TS_S10 §11 Template literal types](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types).
- [TS_S07 §6 Type predicates](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates) and [§9 `Record`](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type).
- [TS_S02 §2 Built-in types](../../../../../ts/md/TS_S02.md#built-in-types): `string`, not `String`.
- [JS S09 §20 Strings — Part 1](../../../../md/JS_S09.md#20-strings--part-1).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `busLine`, `ticket` and `seats` of the JS part, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the ticket page (`../style.css`). It loads `dist/app.js`.

The bus has 6 seats per row: **A** and **F** are windows, **C** and **D** are aisles, **B** and **E** are middle seats.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_20-strings-part1/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Indexes and length

Like the JS part. Hover over `ticket[0]`: TypeScript has no "character" type. Then hover over `ticket[ticket.length]` (one past the end): what does TypeScript say, and what is it when the code runs?

```
First: C · length: 21 · last: C
```

### Task 2 — `indexOf` and `lastIndexOf`

Like the JS part. Hover over `indexOf`: what does it return? Answer in a comment: can the type tell you that `-1` means "not found"?

```
First dash: 3 · last dash: 13 · 'Rabat': -1 · 'casablanca': -1
```

### Task 3 — Slice the ticket

Like the JS part (hover over one `slice`):

```
Company: CTM · year: 2026 · seat: 14C
Date code: 0917 · last 3: 14C · without company: 2026-0917-SEAT14C
```

### Task 4 — Words of the bus line

Like the JS part, without `split`:

```
First word: CTM · last word: Marrakech
Middle: Casablanca
```

### Task 5 — Seat types, typed

1. Create `type SeatLetter` (`'A'` to `'F'`) and a template literal type `SeatCode`: a number, then a `SeatLetter`. Give `seats` the type `SeatCode[]`. Add `'14G'` once, then `'C14'`: write each error, then remove them.
2. Create `type SeatType` (the 3 texts of the JS part) and `const SEAT_TYPES: Record<SeatLetter, SeatType>`. Leave out `F` once: write the error.
3. Write `isSeatLetter(letter: string): letter is SeatLetter` (one character, and one of `'ABCDEF'`).
4. Write `seatType(code: SeatCode): SeatType`. Take the last character with `slice(-1)` and hover over it: did TypeScript keep the `SeatLetter` from `SeatCode`? Use it as a key of `SEAT_TYPES` once before checking it: write the error. Then check it with `isSeatLetter` (`throw` an error if it isn't one):

```
14C: aisle 🚶
3A: window 🪟
22B: middle 😬
9D: aisle 🚶
11F: window 🪟
6E: middle 😬
```

5. Answer in a comment: `code[2]` for `'3A'` compiles. Why? What is it when the code runs?

### Task 6 — Why do strings have methods?

Like the JS part:

```
string · object · string
```

Hover over `new String('CTM')`. Then write `const label: string = new String('CTM');` once: write the error, and read its last sentence.

## Rules

- No `any`, no `as`.
- No typed positions except in `slice(4, 8)` and the date code: `indexOf` / `lastIndexOf` / `length`. No `split`.
- `seatType` returns a `SeatType`; it doesn't log.

## Expected result

`tsc` prints nothing. **Console:**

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

- [ ] Task 1: no character type, and the index past the end
- [ ] Task 2: `-1` is just a `number`
- [ ] Task 3–4: the slices and words, like the JS part
- [ ] Task 5: `SeatCode` and its 2 errors, the complete `Record`, `isSeatLetter`, `seatType`, the `code[2]` answer
- [ ] Task 6: `String` vs `string`
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, find the front-most seat: the row is `code.slice(0, -1)`, a `string`. Hover over it, convert it, and log `Front-most seat: 3A (row 3)`. Which type does the row have before and after `Number(…)`?

## Hints

<details><summary>Task 1</summary>

A string index read gives a `string`, whatever the position: TypeScript doesn't know the length of a string. Past the end, JavaScript gives `undefined`.

</details>

<details><summary>Task 5</summary>

`` type SeatCode = `${number}${SeatLetter}`; ``: like the score of 09.08, with a union at the end. `slice` returns a plain `string`: TypeScript doesn't compute what a slice of a `SeatCode` looks like. A type predicate tells it, after a real check ([TS_S07 §6](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates)).

</details>

<details><summary>Task 6</summary>

`String` with a capital S is the wrapper object that boxing creates. The types for values are always lowercase ([TS_S02 §2](../../../../../ts/md/TS_S02.md#built-in-types)).

</details>
