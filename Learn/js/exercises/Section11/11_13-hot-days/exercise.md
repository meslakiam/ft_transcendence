# 11.13 — Challenge #2 (`map` / `filter` / `reduce`): Summer heat report

> **Main topic:** the idea behind Challenge #2: transform every element (`map`), keep some (`filter`), boil the rest down to an average (`reduce` with the "divide inside" trick) — [JS_S11.md §13](../../../md/JS_S11.md#13-challenge-2--dog-ages)
> **Also uses:** `toFixed` (S02 §12), functions (S03 §2)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A weather service writes a summer heat report: it converts each day's maximum from °C to °F, keeps only the hot days (86 °F or more), and computes their average. It's the dog-ages challenge with new data: one function, 3 steps, 3 methods.

## Revise first (10 min)

- [S11 §13 Challenge #2](../../../md/JS_S11.md#13-challenge-2--dog-ages): `calcAverageHumanAge`, and the average trick in `reduce`.

## Starting point

- `script.js`: `HOT` (86 °F), 3 weeks of maximum temperatures in °C, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

**Formula:** °F = °C × 9 ÷ 5 + 32

## Tasks

### Task 1 — °C → °F with `map`

Write `calcAverageHot(celsius)`. First step: convert every day with `map`. Log the result.

### Task 2 — Keep the hot days with `filter`

Second step: keep the days at `HOT` or more. Log them.

### Task 3 — The average with `reduce`

Third step: the average of the hot days, with `reduce`, dividing each value by the array's length **inside** the callback. `calcAverageHot` **returns** it.

### Task 4 — Run the 3 weeks

For each week, log the average with 2 decimals:

```
°F: 82.4, 91.4, 77, 95, 87.8, 71.6, 86
Hot: 91.4, 95, 87.8, 86
Average of hot days: 90.05°F
°F: 64.4, 75.2, 87.8, 96.8, 84.2, 91.4
Hot: 87.8, 96.8, 91.4
Average of hot days: 92.00°F
°F: 59, 64.4, 68
Hot: 
Average of hot days: 0.00°F
```

The cold week has no hot day and gives `0.00`. Is that a good answer for "the average of no days"? Write in a comment what you'd return instead, and change your function (in the bonus).

Try `toFixed(1)` on the first average: it shows `90.0`, not `90.1`. Why? (S12 §1.)

## Rules

- One method per step: `map`, then `filter`, then `reduce`. No loops.
- The function returns a number; it rounds nothing.

## Expected result

(See Task 4.)

## Done when

- [ ] Task 1: `map` for the conversion
- [ ] Task 2: `filter` for the hot days
- [ ] Task 3: `reduce` for the average, dividing inside
- [ ] Task 4: 3 weeks, and the 2 questions

## Bonus (optional)

Return `null` when there is no hot day, and log `No hot day this week 🌥️` in that case. Which operator from S09 lets you give a default in one expression?

## Hints

<details><summary>Task 3</summary>

`(acc, f, i, arr) => acc + f / arr.length`: `(a + b) / 2` is the same as `a / 2 + b / 2`.

</details>

<details><summary>Task 4</summary>

`90.05` can't be stored exactly in binary: the real number is a tiny bit below it, so rounding to 1 decimal goes down.

</details>
