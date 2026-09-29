# 12.06 — Creating dates: Festival planner

> **Main topic:** the 4 ways to create a date (`new Date()`, a string, `year, month, day, h, m, s` with a **0-based month**, a timestamp in ms); autocorrect; the getters (`getFullYear`, `getMonth`, `getDate` = day of the month, `getDay` = day of the week, `getHours`...); `toISOString`, `getTime`, `Date.now()`; setters — [JS_S12.md §6](../../../md/JS_S12.md#6-creating-dates)
> **Also uses:** destructuring (S09 §1), `map` (S11 §8), object references (S08)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A music festival opens on **Friday 19 June 2026 at 20:30** and lasts 15 days. Create its dates, read them back, move them, and read ticket-sale times sent by a server.

## Revise first (10 min)

- [S12 §6 Creating Dates](../../../md/JS_S12.md#6-creating-dates): the 4 ways, and the warning about the month and `getDate` / `getDay`.

## Starting point

- `script.js`: `days` (weekday names, Sunday first), `ticketSales` (2 ISO strings), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Right now

Log `new Date()` and `Date.now()`. (Your values are different from everyone's: that's normal.) What is the number from `Date.now()`?

### Task 2 — The opening night

Create `opening` from its parts: 19 June 2026, 20:30. Write a small helper `show(date)` that returns `'Friday 19/6/2026'` (weekday name, day, month as humans count, year). Log:

```
Opening: Friday 19/6/2026 at 20:30
```

### Task 3 — Getters that surprise

```
getMonth: 5 · getDate: 19 · getDay: 5
```

In a comment: why is June `5`? What is the difference between `getDate` and `getDay`? Why is `days[date.getDay()]` a good way to get the weekday name?

### Task 4 — Autocorrect

Create "30 February 2026" and "month 12 of 2026, day 1", and show them with `show`:

```
Feb 30 → Monday 2/3/2026 · month 12 → Friday 1/1/2027
```

### Task 5 — Timestamps

```
Epoch: 1970-01-01T00:00:00.000Z · 3 days later: 1970-01-04T00:00:00.000Z
```

Both come from `new Date(ms)` + `toISOString()`. Write the 3 days in ms as a calculation (`3 * 24 * ...`), not as a typed number.

### Task 6 — Dates from an API

Turn both `ticketSales` strings into dates (`map`, then destructure into `first` and `second`). Log the first one back as ISO, and the seconds between the 2 sales:

```
First sale: 2026-03-01T09:00:00.000Z · 2730 seconds between sales
```

### Task 7 — Setters

1. Next year's festival: make a **copy** of `opening` (`new Date(opening.getTime())`), then `setFullYear(2027)` on the copy:

   ```
   Next year: Saturday 19/6/2027 · this year still: Friday 19/6/2026
   ```

2. The closing night is 15 days after the opening. Use a new copy, `setDate` and `getDate`:

   ```
   Closing: Saturday 4/7/2026
   ```

   June has 30 days: who took care of moving to July?

3. Is the copy the same **time** as `opening`? The same **object**?

   ```
   Same time: true · same object: false
   ```

## Rules

- Months in code are 0-based; months shown to humans are 1-based.
- Task 7: `opening` never changes (setters work on copies).
- No string parsing like `new Date('June 19 2026')`: the lesson says it's unreliable.

## Expected result

```
Opening: Friday 19/6/2026 at 20:30
getMonth: 5 · getDate: 19 · getDay: 5
Feb 30 → Monday 2/3/2026 · month 12 → Friday 1/1/2027
Epoch: 1970-01-01T00:00:00.000Z · 3 days later: 1970-01-04T00:00:00.000Z
First sale: 2026-03-01T09:00:00.000Z · 2730 seconds between sales
Next year: Saturday 19/6/2027 · this year still: Friday 19/6/2026
Closing: Saturday 4/7/2026
Same time: true · same object: false
```

(plus your own "now" values from Task 1 first)

## Done when

- [ ] Task 1: `new Date()` and `Date.now()` logged and explained
- [ ] Task 2: a date from its parts, and a `show` helper
- [ ] Task 3: the 0-based month and `getDate` vs `getDay` explained
- [ ] Task 4: 2 autocorrected dates
- [ ] Task 5: 2 dates from timestamps
- [ ] Task 6: ISO strings in, ISO string out, a time difference
- [ ] Task 7: 2 setters on copies, and time vs object compared

## Bonus (optional)

1. Log `opening.toISOString()`. In Morocco you see `2026-06-19T19:30:00.000Z`: why not `20:30`? (Hint: the `Z`.)
2. On which weekday were you born? Create your birthday and use `days[...]`.

## Hints

<details><summary>Task 2</summary>

`new Date(2026, 5, 19, 20, 30)`: the month is the 2nd argument. In `show`, add 1 to `getMonth()`.

</details>

<details><summary>Task 6</summary>

Subtracting 2 `getTime()` values gives milliseconds; divide by 1000 for seconds.

</details>

<details><summary>Task 7</summary>

`setDate(closing.getDate() + 15)` asks for "day 34 of June": the date autocorrects, like in Task 4.

</details>
