# 12.08 — Operations with dates: Library & activity feed

> **Main topic:** a date converted to a number is its timestamp (`+date`), so dates can be **subtracted**; ms → days with `/ (1000 * 60 * 60 * 24)`; `Math.abs` for any order, `Math.round` when hours are involved; adding days with `new Date(date.getTime() + ms)`; relative labels ("Today", "Yesterday", "3 days ago") — [JS_S12.md §8](../../../md/JS_S12.md#8-operations-with-dates)
> **Also uses:** `Math.abs` / `Math.round` / `Math.trunc` (S12 §2), `%` (S12 §3), default parameters (S10 §1), `forEach` (S11 §3)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A library app needs date maths: days between 2 dates, due dates, a trial end date, and an activity feed that says "Today", "Yesterday", "3 days ago" or a full date. Then a countdown and a trip duration.

## Revise first (10 min)

- [S12 §8 Operations with Dates](../../../md/JS_S12.md#8-operations-with-dates): `calcDaysPassed`, the helper idea (`dayToMs`), and the Bankist `formatMovementDate`.

## Starting point

- `script.js`: a **fixed** `now` (28 Sept 2026, 18:00) so everyone gets the same results, `activity` (5 dates), the helpers `pad` and `formatDate`, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — A date is a number

Log the type of `+now`, and whether `+now` equals `now.getTime()`:

```
As a number: number · true
```

### Task 2 — `calcDaysPassed`

Write `calcDaysPassed(date1, date2)`: the days between 2 dates, whatever their order. Test it with 4 and 14 April 2026, both ways. Then use it between `activity[2]` and `now` (the dates have hours):

```
Days: 10 · other order: 10
With hours: 3.25 · rounded: 3
```

### Task 3 — Add days

Write `dayToMs(days)` and `addDays(date, days)` (it returns a **new** date). A book borrowed on 20 Sept 2026 at 12:00 is due 14 days later; a free trial that starts on 28 Sept 2026 at 12:00 lasts 30 days:

```
Borrowed 20/09/2026 → due 04/10/2026
Trial ends 28/10/2026
```

### Task 4 — Relative dates

Write `formatRelative(date, today = new Date())`. It rounds the days passed, then returns:

- `0` → `'Today'`
- `1` → `'Yesterday'`
- up to `7` → `'N days ago'`
- more → the date with `formatDate`

Log each item of `activity` with its time, comparing with the fixed `now`:

```
28/09/2026 09:15 → Today
27/09/2026 20:00 → Yesterday
25/09/2026 12:00 → 3 days ago
21/09/2026 12:00 → 7 days ago
10/09/2026 12:00 → 10/09/2026
```

Why does `formatRelative` take `today` as a parameter (with a default), instead of always using `new Date()` inside?

### Task 5 — Countdown and duration

1. Days from 28 Sept 2026 (12:00) to New Year 2027 (12:00):

   ```
   Days to New Year: 95
   ```

2. A night train leaves on 28 Sept at 22:40 and arrives on 29 Sept at 06:15. Log the trip length in hours and minutes:

   ```
   Night train: 7h 35min
   ```

## Rules

- All maths on timestamps (subtract dates, add ms): no `setDate` in this exercise.
- Task 4 compares with the fixed `now`, so the output is the same any day you run it.

## Expected result

```
As a number: number · true
Days: 10 · other order: 10
With hours: 3.25 · rounded: 3
Borrowed 20/09/2026 → due 04/10/2026
Trial ends 28/10/2026
28/09/2026 09:15 → Today
27/09/2026 20:00 → Yesterday
25/09/2026 12:00 → 3 days ago
21/09/2026 12:00 → 7 days ago
10/09/2026 12:00 → 10/09/2026
Days to New Year: 95
Night train: 7h 35min
```

## Done when

- [ ] Task 1: dates as timestamps
- [ ] Task 2: `calcDaysPassed` with `Math.abs`, and rounding explained
- [ ] Task 3: `dayToMs` and `addDays`
- [ ] Task 4: `formatRelative` with a default parameter, 5 cases right
- [ ] Task 5: a countdown and a duration in `Xh YYmin`

## Bonus (optional)

1. `formatRelative(new Date(2026, 8, 28, 1, 0), now)` says `Yesterday`, but 01:00 is on the **same** calendar day as `now`. Why? Can you fix it by comparing dates set to midnight?
2. The lesson says: for time zones and daylight saving, use a library like **date-fns**. Look at its `formatDistance` function on the docs site.

## Hints

<details><summary>Task 2</summary>

Subtracting 2 dates gives milliseconds (the dates are turned into numbers). `Math.abs` removes the minus sign.

</details>

<details><summary>Task 4</summary>

The `if`s go from the smallest number up, each one with a `return`. The last `return` is the full date.

</details>

<details><summary>Task 5</summary>

Get the minutes between the 2 dates first. Then hours = minutes / 60 without decimals, and the rest with `%`.

</details>
