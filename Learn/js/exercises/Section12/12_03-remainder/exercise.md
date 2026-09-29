# 12.03 — The remainder operator (`%`): Bus station

> **Main topic:** `a % b` gives what is **left** after dividing `a` by `b`; `n % 2 === 0` means even; the "every Nth" pattern with an index (`i % 2`, `i % 3`); `%` to split minutes into hours + minutes, and to go round in a circle — [JS_S12.md §3](../../../md/JS_S12.md#3-remainder-operator-)
> **Also uses:** `Math.trunc` (S12 §2), `padStart` (S09 §22), `filter` / `Array.from` (S11 §10, §24), `forEach` with the index (S11 §3), `classList` (S07)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → page + console

## Goal

A bus station uses `%` everywhere: even and odd seats, a free coffee for every 5th passenger, trip times in hours and minutes, a screen that loops over 4 slides, and a timetable with striped rows.

## Revise first (10 min)

- [S12 §3 Remainder Operator (%)](../../../md/JS_S12.md#3-remainder-operator-): `isEven`, and the "every Nth" pattern on the Bankist rows.

## Starting point

- `index.html` / `style.css`: finished. A timetable of 10 `.row` elements and a `.btn-stripe` button. The CSS has `row--even` (blue) and `row--third` (orange); `row--third` wins when a row has both.
- `script.js`: the button selected, `seats` (1 to 12), `tripMinutes` (4 trip lengths), `slides` (4 names), and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — Remainders by hand

First write the answers **in a comment** as `a = b × q + r` (for example `5 = 2 × 2 + 1`), then log them to check:

```
5 % 2 = 1 · 8 % 3 = 2 · 17 % 5 = 2 · 12 % 4 = 0
```

### Task 2 — `isEven`

Write `isEven(n)` (one line). Use it with `filter` on `seats`: even seats are by the window, odd ones on the aisle:

```
Window (even): 2, 4, 6, 8, 10, 12 · aisle (odd): 1, 3, 5, 7, 9, 11
```

### Task 3 — Every 5th passenger

Today 23 passengers boarded, numbered 1 to 23 (build the numbers with `Array.from`). Every 5th one gets a free coffee:

```
Free coffee: 5, 10, 15, 20
```

### Task 4 — Minutes to hours

For each item of `tripMinutes`, log hours and minutes, with minutes always on 2 digits:

```
125 min → 2h 05min
45 min → 0h 45min
300 min → 5h 00min
61 min → 1h 01min
```

### Task 5 — Going round in a circle

The station screen starts on slide `0` (`Welcome`). Every 10 seconds it shows the **next** slide, and after the last one it goes back to the first. Simulate 6 changes and log the names:

```
Next slides: Timetable → Prices → Contact → Welcome → Timetable → Prices
```

The next index is one line with `%`, and no `if`.

### Task 6 — Stripe the rows

When the user clicks **Stripe rows**: loop over all `.row` elements with their index. If `i % 2 === 0`, add `row--even`. If `i % 3 === 0`, add `row--third`.

On the page, from the top: orange, white, blue, orange, blue, white, orange, white, blue, orange.

Which rows get **both** classes? (Rows 0 and 6: `row--third` wins because it comes later in the CSS.)

## Rules

- Task 5: no `if` to go back to the start: `%` does it.
- Task 6: classes only, no inline styles.

## Expected result

Console:

```
5 % 2 = 1 · 8 % 3 = 2 · 17 % 5 = 2 · 12 % 4 = 0
Window (even): 2, 4, 6, 8, 10, 12 · aisle (odd): 1, 3, 5, 7, 9, 11
Free coffee: 5, 10, 15, 20
125 min → 2h 05min
45 min → 0h 45min
300 min → 5h 00min
61 min → 1h 01min
Next slides: Timetable → Prices → Contact → Welcome → Timetable → Prices
```

Page, after a click on **Stripe rows**: orange, white, blue, orange, blue, white, orange, white, blue, orange.

## Done when

- [ ] Task 1: 4 remainders worked out by hand, then checked
- [ ] Task 2: `isEven` used with `filter` (both ways)
- [ ] Task 3: every 5th with `%`
- [ ] Task 4: `Math.trunc` for hours, `%` for minutes, `padStart`
- [ ] Task 5: the next index with `%`, no `if`
- [ ] Task 6: rows striped with 2 classes

## Bonus (optional)

1. `-7 % 2` gives `-1`, not `1`. Does your `isEven` still work for `-7` and `-8`? What about an `isOdd` written as `n % 2 === 1`?
2. Make the slide changes real: a `.slide` text on the page that changes every 2 seconds (you will see `setInterval` in S12 §11).

## Hints

<details><summary>Task 2</summary>

For the odd seats, you can reuse `isEven` inside a small arrow function with `!`.

</details>

<details><summary>Task 4</summary>

Hours: divide by 60 and cut the decimals. Minutes: what is **left** after dividing by 60. Turn the minutes into a string before `padStart(2, 0)`.

</details>

<details><summary>Task 5</summary>

Keep the current index in a `let`. When it reaches `slides.length`, `% slides.length` turns it back into `0`.

</details>

<details><summary>Task 6</summary>

`querySelectorAll` gives a NodeList: it has `forEach`, and the callback gets `(row, i)`.

</details>
