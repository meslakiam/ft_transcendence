# 12.07 — Bankist step: dates in a fuel log

> **Main topic:** the Bankist "adding dates" step on a new app: a dates array parallel to the values array, combined with `map` into `{ value, date }` objects so **sorting keeps the pairs**; ISO strings turned into `Date` objects; manual formatting with getters + `padStart`; pushing `new Date().toISOString()` with every new value — [JS_S12.md §7](../../../md/JS_S12.md#7-bankist-adding-dates)
> **Also uses:** `insertAdjacentHTML('afterbegin')` (S11 §5), `toSorted` (S11 §25), `reduce` (S11 §11), default parameters (S10 §1), form `submit` + `preventDefault` (S11 §18)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome

## Goal

Nadia logs every time she fills up her car. The app lists each fill-up with its **date**, shows today's date at the top, sorts by amount without mixing up the dates, and stamps new fill-ups with the current date.

## Revise first (10 min)

- [S12 §7 Bankist: Adding Dates](../../../md/JS_S12.md#7-bankist-adding-dates): `combinedMovsDates`, the manual `dd/mm/yyyy, hh:mm` format, pushing the date on transfer / loan.

## Starting point

- `index.html` / `style.css`: finished. `.today` (the date label), `.spent__value`, an empty `.fills` list, a `.btn-sort` button, and a `.add` form with `.add__amount`.
- A row looks like this (all classes are in the CSS):

  ```html
  <div class="fill">
    <span class="fill__num">1</span>
    <span class="fill__date">02/08/2026</span>
    <span class="fill__amount">320 DH</span>
  </div>
  ```

- `script.js`: `car` with 2 **parallel** arrays (`fillUps[i]` was paid on `fillUpDates[i]`), the elements selected, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — `formatDate`

Write `formatDate(date)` that returns `'dd/mm/yyyy'` (always 2 digits for day and month). Test it in the console with `new Date(2026, 8, 5)`: `05/09/2026`.

### Task 2 — Today's label

On load, show the current date and time in `.today` as `dd/mm/yyyy, hh:mm` (reuse `formatDate`, then add hours and minutes on 2 digits). Example: `28/09/2026, 09:05`.

### Task 3 — Keep amounts and dates together

Write `combine(car)`: it returns an array of objects `{ amount, date }`, one per fill-up, where `date` is the ISO string at the **same index** (`at(i)`).

### Task 4 — Render the list

Write `render(car, sort = false)`:

1. empty `.fills`;
2. combine the data;
3. (Task 5 fills in the sorting);
4. for each item: turn the ISO string into a `Date`, and add a row with **`afterbegin`**: number `i + 1`, the formatted date, the amount + `' DH'`.

Also show the total in `.spent__value`. On load you see (top to bottom):

| # | Date | Amount |
|---|---|---|
| 5 | 01/09/2026 | 390 DH |
| 4 | 24/08/2026 | 510 DH |
| 3 | 15/08/2026 | 280 DH |
| 2 | 09/08/2026 | 450 DH |
| 1 | 02/08/2026 | 320 DH |

and **Spent: 1950 DH**.

### Task 5 — Sort without breaking the pairs

When `sort` is `true`, sort the combined array by amount (smallest first, `toSorted`). Because of `afterbegin`, the **biggest** ends up on top. The sort button switches between sorted and not sorted (a `let sorted` state). Sorted, you see:

| # | Date | Amount |
|---|---|---|
| 5 | 24/08/2026 | 510 DH |
| 4 | 09/08/2026 | 450 DH |
| 3 | 01/09/2026 | 390 DH |
| 2 | 02/08/2026 | 320 DH |
| 1 | 15/08/2026 | 280 DH |

Check: 510 DH still shows **24/08/2026**. What would go wrong if you sorted `car.fillUps` alone?

### Task 6 — Add a fill-up with today's date

On submit of the form (no page reload): read the amount; if it is more than 0, push it to `fillUps` **and** push `new Date().toISOString()` to `fillUpDates`. Re-render (keep the current sort state), and empty the input.

Add `300`: a new row `6 · <today> · 300 DH` appears on top (in the unsorted view), and **Spent** becomes **2250 DH**.

## Rules

- The 2 arrays of `car` always have the same length.
- Only Task 6 changes `car`; sorting never does.
- One `render` function used for load, sort and add.

## Expected result

- On load: 5 rows as in Task 4, today's date and time at the top, **Spent: 1950 DH**.
- Sort: rows as in Task 5, each amount with its own date. Sort again: back to Task 4.
- Add `300`: a 6th row with today's date on top, **Spent: 2250 DH**. Add `0` or nothing: nothing changes.

## Done when

- [ ] Task 1: `formatDate` with `padStart`
- [ ] Task 2: today's date and time in the label
- [ ] Task 3: `combine` with `map` and `at(i)`
- [ ] Task 4: rows with formatted dates, total shown
- [ ] Task 5: sorted with the pairs kept, toggle works
- [ ] Task 6: new fill-up with today's ISO date

## Bonus (optional)

1. Show `dd/mm/yyyy` in the rows, but `hh:mm` as a tooltip (`title` attribute) on each date.
2. A developer trick from the lesson: while you work on the list, you don't want to type a fill-up on every reload. Add 2 fake fill-ups at the start of the script, and remove them when you're done.

## Hints

<details><summary>Task 1</summary>

Getters return numbers: turn them into strings (a template literal) before `padStart(2, 0)`. The month needs `+ 1`.

</details>

<details><summary>Task 3</summary>

`map` on `car.fillUps` gives each amount and its index `i`: the date is `car.fillUpDates.at(i)`.

</details>

<details><summary>Task 5</summary>

A ternary picks what to loop over: a sorted copy, or the combined array as it is. The compare function reads the `amount` of both objects.

</details>
