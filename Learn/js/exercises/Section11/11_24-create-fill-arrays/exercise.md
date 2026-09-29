# 11.24 — Creating & filling arrays: Cinema night

> **Main topic:** `new Array(...)` and its one-number trap (empty slots), `fill(value, start, end)` (mutates), `Array.from({ length: n }, (_, i) => ...)` to build arrays from nothing, and `Array.from(nodeList, mapFn)` to turn page elements into a real array — [JS_S11.md §24](../../../md/JS_S11.md#24-creating--filling-arrays)
> **Also uses:** `forEach` with the index (S11 §3), `insertAdjacentHTML` (S11 §5), `reduce` (S11 §11), `replace` (S09 §21), click events (S07)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → page + console

## Goal

Build the seat map of a cinema row from arrays you create yourself (a row of 8 seats, some taken, 2 VIP), draw it on the page, then add up the snack bar prices by reading them from the page with `Array.from`.

## Revise first (10 min)

- [S11 §24 Creating & Filling Arrays](../../../md/JS_S11.md#24-creating--filling-arrays): the `new Array(7)` trap, `fill`, `Array.from` with a length and with a NodeList.

## Starting point

- `index.html` / `style.css`: finished. An empty `.seats` box, 4 snacks (`.snack__price` holds text like `35 DH`), and a clickable `.total` with `.total__value`.
- `style.css` has the seat classes: `seat` plus one of `seat--free`, `seat--taken`, `seat--vip`.
- `script.js`: the 3 elements already selected, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — `new Array`: 2 behaviours

Log these 3 arrays in the console (log the arrays themselves, not a `join`):

- `new Array(3, 6, 9)`
- `new Array(5)`
- `new Array(5).map(() => 0)`

Chrome shows:

```
(3) [3, 6, 9]
(5) [empty × 5]
(5) [empty × 5]
```

In a comment: why does one number give an empty array of that **length**? Why does `map` do nothing on it?

### Task 2 — Fill the row

Create `row` with `new Array(8)`, then use `fill` 3 times:

1. every seat `'free'`;
2. seats at index 2, 3 and 4 `'taken'` (one `fill` with a start and an end);
3. from index 6 to the end `'vip'` (a start, no end).

```
Row A: free, free, taken, taken, taken, free, vip, vip
```

Which index does the `end` argument stop **before**?

### Task 3 — `Array.from` with a length

Build 2 arrays from nothing, each in one line:

```
Labels: A1, A2, A3, A4, A5, A6, A7, A8
Countdown: 5, 4, 3, 2, 1
```

`labels` must have the same length as `row` (use `row.length`, not `8`).

### Task 4 — Draw the row

Loop over `row` and add one seat per item into `.seats`: its text is the label from Task 3, its classes are `seat` and `seat--` + the status (`seat--free`, `seat--taken`, `seat--vip`).

On the page: A1 A2 green, A3 A4 A5 grey and crossed out, A6 green, A7 A8 gold, on 2 lines of 4.

### Task 5 — `Array.from` on the page

When the user clicks `.total`:

1. read all the `.snack__price` elements and turn them into an array of **numbers** in **one** `Array.from` call (the 2nd argument is a map function);
2. log it: `(4) [35, 18, 40, 8]`;
3. add them up and show `101 DH` in `.total__value`.

### Task 6 — Why not `map` directly?

Inside the same click handler, try `document.querySelectorAll('.snack__price').map(...)` (then comment it out). What error do you get? Then write the other way from the lesson (spread into `[]`, then `map`) and check it gives the same numbers.

## Rules

- Tasks 2–3: no loops and no array literals with the values typed out: `fill` and `Array.from` only.
- Task 4: build the HTML from `row` and the labels; do not type 8 seats in the HTML.
- Task 5: the prices come from the page, not from an array you type.

## Expected result

Console on load:

```
(3) [3, 6, 9]
(5) [empty × 5]
(5) [empty × 5]
Row A: free, free, taken, taken, taken, free, vip, vip
Labels: A1, A2, A3, A4, A5, A6, A7, A8
Countdown: 5, 4, 3, 2, 1
```

Page: 8 seats in 2 lines (green, green, grey ×3, green, gold ×2).

Click on the total: the console shows `(4) [35, 18, 40, 8]` (twice after Task 6), and the page shows `Total: 101 DH`.

## Done when

- [ ] Task 1: the one-number trap seen and explained
- [ ] Task 2: `fill` with a value, with start + end, with start only
- [ ] Task 3: 2 arrays from `Array.from({ length })`
- [ ] Task 4: the row drawn from the arrays
- [ ] Task 5: prices read with `Array.from` + a map function, total shown
- [ ] Task 6: the NodeList `map` error, and the spread way

## Bonus (optional)

1. `Array.from('POPCORN')`: what do you get? (A string is iterable.)
2. 10 dice rolls in one line: `Array.from` with a length, and a callback that returns a random whole number from 1 to 6.
3. Make seats clickable: a click on a `seat--free` seat turns it `seat--taken` (change the class, and also the matching item in `row`).

## Hints

<details><summary>Task 2</summary>

`fill(value, start, end)` stops **before** `end`, like `slice`. Without `end`, it goes to the last item.

</details>

<details><summary>Task 3</summary>

The callback gets `(value, index)`. The value is `undefined` here, so the lesson names it `_`. Only the index is useful: `i + 1` for the labels, `5 - i` for the countdown.

</details>

<details><summary>Task 4</summary>

`forEach` on `row` gives each status and its index: the index picks the matching label. A template literal builds the seat's HTML, and `insertAdjacentHTML('beforeend', ...)` adds it.

</details>

<details><summary>Task 5</summary>

In the map function, each item is an element: take its `textContent`, remove `' DH'` with `replace`, then turn it into a number.

</details>
