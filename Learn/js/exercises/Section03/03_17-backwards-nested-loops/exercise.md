# 03.17 — Looping Backwards & Nested Loops: Cinema seat map

> **Main topic:** a `for` loop that goes from the last index down to `0`, and a loop inside a loop (the inner loop runs fully for each outer iteration) — [JS_S03.md §17](../../../md/JS_S03.md#17-looping-backwards--nested-loops)
> **Also uses:** `push`, `includes` (S03 §9), `join` (S11 §1), `insertAdjacentHTML` (S13 §2)
> **Time:** ~55 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A cinema booking screen needs 2 things: an **undo** list that goes from the last action back to the first, and a **seat map** made of rows and seats. The first one is a backwards loop, the second is a nested loop. You print both in the console, count how many times the inner loop really runs, then draw the seat map on the page.

## Revise first (10 min)

- [S03 §17 Looping Backwards & Nested Loops](../../../md/JS_S03.md#17-looping-backwards--nested-loops): the backwards header, and the 3 × 5 exercises example.
- [S03 §9](../../../md/JS_S03.md#9-basic-array-methods): `includes`.

## Starting point

- `script.js`: the `actionLog` array (the user's actions, oldest first), the `rows` array, the constant `SEATS_PER_ROW`, the `booked` array, and one `// TODO Task N` marker per task.
- `index.html`: the screen and an empty `.seats` container. It loads `script.js` with `defer`.
- `style.css`: finished. It styles `.seat-row`, `.seat-row__label`, `.seat` and `.seat--booked`.

## Tasks

### Task 1 — Undo, from the last action

Loop over `actionLog` **backwards**, from the last index down to `0`. Log each action with its number (the number starts at 1):

```
Undo 5: Apply coupon
Undo 4: Select B1
Undo 3: Remove A2
Undo 2: Select A3
Undo 1: Select A2
```

In a comment, write the 3 parts of your loop header and why each one is different from a forward loop.

### Task 2 — A reversed copy

With a backwards loop and `push`, build `rowsFromBack`, a **new** array with the rows in reverse order. Don't use `reverse()`. Log it, and log `rows` too, to prove the original didn't change:

```
Rows from the back: C · B · A
Rows: A · B · C
```

### Task 3 — The seat map

With a **nested** loop:
- the outer loop goes over `rows`
- the inner loop goes over the seat numbers from 1 to `SEATS_PER_ROW`
- the inner loop builds one string per row: each seat is written like `A1`, or `XX` when it's in `booked`
- the outer loop logs the string after the inner loop is done

```
Row A: A1 A2 XX A4 A5
Row B: XX XX B3 B4 B5
Row C: C1 C2 C3 C4 XX
```

### Task 4 — Count the work

Add 2 counters to your Task 3 loops: `checks` (+1 **every time** the inner loop body runs) and `free` (+1 for each free seat). Log them after the loops:

```
Seats checked: 15 · free: 11
```

Answer in a comment: how many times does the **outer** loop body run? The **inner** one? What would `checks` be with 12 rows of 20 seats?

### Task 5 — Draw it on the page

With the same nested loop, build the HTML of the seat map and add it to `.seats`:

```html
<div class="seat-row">
  <span class="seat-row__label">A</span>
  <button class="seat">A1</button>
  <button class="seat">A2</button>
  <button class="seat seat--booked">A3</button>
  …
</div>
```

One `.seat-row` per row, one `<button class="seat">` per seat, and `seat--booked` for booked seats. Build the whole row as a string in the inner loop, and add it once per row.

## Rules

- Task 1 and Task 2: backwards `for` loops, starting at `length - 1`. No `reverse()`.
- Task 3–5: a real nested loop. Never type a seat name: build it from the row letter and the seat number.
- No typed limits: use `length` and `SEATS_PER_ROW`.
- The inner loop never logs: only the outer loop logs a full row.

## Expected result

**Console:**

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

- [ ] Task 1: undo list with a backwards loop, and the 3 parts explained
- [ ] Task 2: a reversed copy, the original unchanged
- [ ] Task 3: the seat map with a nested loop
- [ ] Task 4: 15 checks, 11 free, and the 3 answers
- [ ] Task 5: the seat map on the page
- [ ] Rules: no `reverse()`, no typed seat names or limits

## Bonus (optional)

Make the free seats clickable: a click toggles the class `seat--selected` (add it to `style.css` yourself, for example a green background). Use **one** listener on `.seats` (event delegation, S13 §8), and ignore clicks on booked seats.

## Hints

<details><summary>Task 1</summary>

`for (let i = actionLog.length - 1; i >= 0; i--)`. The number to show is `i + 1`.

</details>

<details><summary>Task 3</summary>

`let line = `Row ${rows[r]}:`;` **inside** the outer loop, before the inner loop: each row starts a new string. The seat name is `` `${rows[r]}${s}` ``. Then `booked.includes(seat)`.

</details>

<details><summary>Task 4</summary>

The inner loop runs completely for **each** turn of the outer loop: 3 × 5.

</details>

<details><summary>Task 5</summary>

`let html = `<div class="seat-row"><span class="seat-row__label">${rows[r]}</span>`;`, add the buttons in the inner loop, close the `</div>`, then `document.querySelector('.seats').insertAdjacentHTML('beforeend', html);` ([S13 §2](../../../md/JS_S13.md#2-selecting-creating--deleting-elements)).

</details>
