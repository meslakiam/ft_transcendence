# 03.17 TS — Seat IDs as Types: Cinema seat map, typed

> **TS part of:** [03.17 — Looping Backwards & Nested Loops](../exercise.md) (the same undo list and seat map; do the JS part first)
> **Main topic:** types **derived from your data**: `as const` makes the rows readonly, `(typeof rows)[number]` turns them into a `Row` type, and a **template literal type** builds all 15 seat IDs, so a booked seat that doesn't exist is an error — [TS_S10.md §8](../../../../../ts/md/TS_S10.md#8-accessing-array-elements-with-indexed-access-types), [TS_S10.md §11](../../../../../ts/md/TS_S10.md#all-combinations-of-string-literal-types)
> **Also uses:** `as const` & readonly arrays (TS_S07 §10), `typeof` in a type (TS_S10 §2), typed empty arrays (TS_S04 §5), `includes` (JS S03 §9), `insertAdjacentHTML` (JS S13 §2)
> **Time:** ~55 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

You loop backwards over the undo list and build the seat map with a nested loop, like the JS part. This time the rows and the seat numbers are **locked** data, so "don't change the original array" is checked by TypeScript, not by a rule in the exercise. From that data you derive a `Row` type and a `SeatId` type with all 15 seats, and the list of booked seats can only contain real seats. You train writing the data once and letting TypeScript build the types from it.

## Revise first (10 min)

- [TS_S07 §10 `as const`](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const): a readonly tuple of literal types.
- [TS_S10 §8 Indexed access on arrays](../../../../../ts/md/TS_S10.md#8-accessing-array-elements-with-indexed-access-types): `Perms[number]`.
- [TS_S10 §11 Template literal types](../../../../../ts/md/TS_S10.md#all-combinations-of-string-literal-types): all the combinations.
- [JS S03 §17 Looping Backwards & Nested Loops](../../../../md/JS_S03.md#17-looping-backwards--nested-loops).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the data of the JS part: `actionLog`, `rows`, `booked`, and `seatNumbers` (`[1, 2, 3, 4, 5]`, it replaces `SEATS_PER_ROW`). One `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the cinema screen of the JS part (`../style.css`) with an empty `<div class="seats">`. It loads `dist/app.js`.
- `../style.css` styles `.seat-row`, `.seat-row__label`, `.seat` and `.seat--booked`.

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_17-backwards-nested-loops/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Undo, from the last action

Loop over `actionLog` **backwards**, from the last index down to `0`, and log each action with its number:

```
Undo 5: Apply coupon
Undo 4: Select B1
Undo 3: Remove A2
Undo 2: Select A3
Undo 1: Select A2
```

### Task 2 — A reversed copy, and a locked original

1. Hover over `rows` and write its type. Then add `as const` after the array, and hover again.
2. Add `rows.reverse();` on purpose: write the error. In the JS part, a rule said "don't use `reverse()`": what checks it now?
3. Create `type Row = (typeof rows)[number];` and hover over `Row`.
4. Create `const rowsFromBack: Row[] = [];`, fill it with a backwards loop and `push`, and log both arrays:

```
Rows from the back: C · B · A
Rows: A · B · C
```

### Task 3 — Seat IDs as types, and the seat map

1. Add `as const` to `seatNumbers`, and create `type SeatNumber` the same way as `Row`.
2. Create `type SeatId` with a template literal type: a `Row` followed by a `SeatNumber`. Hover over it: how many seat IDs?
3. Give `booked` the type `SeatId[]`. Change `'C5'` to `'C6'` once: write the error, then undo.
4. Build the seat map with a **nested** loop, like the JS part: the outer loop over `rows`, the inner loop over `seatNumbers`, one string per row (`A1`, or `XX` when it's booked). Inside the inner loop, build the seat with ``const seatId: SeatId = `${row}${seat}`;`` (your names), and check it with `booked.includes(seatId)`:

```
Row A: A1 A2 XX A4 A5
Row B: XX XX B3 B4 B5
Row C: C1 C2 C3 C4 XX
```

5. Remove `: SeatId` from the `seatId` line once: write the error. Why does the annotation matter here? Put it back.

### Task 4 — Count the work

Add `checks` and `free` to your Task 3 loops, like the JS part, and log them after the loops:

```
Seats checked: 15 · free: 11
```

Answer the 3 questions of the JS part (outer runs, inner runs, 12 rows of 20 seats).

### Task 5 — Draw it on the page

Select `.seats` (`HTMLDivElement`). With the same nested loop, build each row as a string in the inner loop and add it once per row with `insertAdjacentHTML`, like the JS part: one `.seat-row` with its `.seat-row__label`, one `<button class="seat">` per seat, and `seat--booked` for booked seats.

## Rules

- Task 1 and Task 2: backwards `for` loops, starting at `length - 1`.
- `rows` and `seatNumbers` are `as const`. `Row`, `SeatNumber` and `SeatId` are **derived** from them: never list `'A' | 'B' | 'C'` or the 15 seats by hand.
- No typed limits: use `length`. Never type a seat name: build it from the row and the seat number.
- No `any`, no `as` (except `as const`).
- The inner loop never logs: only the outer loop logs a full row.

## Expected result

`tsc` prints nothing. **Console:**

```
Undo 5: Apply coupon
Undo 4: Select B1
Undo 3: Remove A2
Undo 2: Select A3
Undo 1: Select A2
Rows from the back: C · B · A
Rows: A · B · C
Row A: A1 A2 XX A4 A5
Row B: XX XX B3 B4 B5
Row C: C1 C2 C3 C4 XX
Seats checked: 15 · free: 11
```

**Page:** 3 rows of 5 seats under the screen. `A3`, `B1`, `B2` and `C5` are shown as booked.

## Done when

- [ ] Task 1: the undo list with a backwards loop
- [ ] Task 2: the 2 hover types, the `reverse` error, `Row`, and the reversed copy
- [ ] Task 3: `SeatNumber`, `SeatId` (15 IDs), the `'C6'` error, the seat map, and the annotation error explained
- [ ] Task 4: 15 checks, 11 free, and the 3 answers
- [ ] Task 5: the seat map on the page
- [ ] Rules: types derived from the data, no `as`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, make the free seats clickable with **one** listener on `.seats` (event delegation). The event's `target` is an `EventTarget | null`, not a button: check it with `instanceof HTMLButtonElement` ([TS_S07 §5](../../../../../ts/md/TS_S07.md#5-type-guards-with-instanceof)) before you read its `classList`. Ignore booked seats, and toggle `seat--selected` on the others (the class from the JS bonus, if you added it to `../style.css`).

## Hints

<details><summary>Task 2</summary>

`as const` makes the array readonly ([TS_S07 §10](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const)): methods that change it, like `push` and `reverse`, don't exist on its type. `typeof rows` gives the type of the value ([TS_S10 §2](../../../../../ts/md/TS_S10.md#2-using-typeof)), and `[number]` the type of its elements ([TS_S10 §8](../../../../../ts/md/TS_S10.md#8-accessing-array-elements-with-indexed-access-types)).

</details>

<details><summary>Task 3</summary>

``type SeatId = `${Row}${SeatNumber}`;``: every row with every number, like `FilePermissions` ([TS_S10 §11](../../../../../ts/md/TS_S10.md#all-combinations-of-string-literal-types)). A template literal **value** is a plain `string` for TypeScript, unless a type tells it what it should be: with `: SeatId`, TypeScript checks that the value fits that type.

</details>

<details><summary>Task 5</summary>

`document.querySelector<HTMLDivElement>('.seats')!`. Build the row's HTML in a `let` before the inner loop, add the buttons with `+=`, close the row after the inner loop, then call `insertAdjacentHTML('beforeend', …)` once.

</details>
