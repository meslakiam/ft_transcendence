# 11.07 — Data Transformations: `map`, `filter`, `reduce`: Class grades

> **Main topic:** the 3 big transformations: `map` (new array, same length, each element transformed), `filter` (new array with the elements that pass a test), `reduce` (one single value); none of them mutates — [JS_S11.md §7](../../../md/JS_S11.md#7-data-transformations-map-filter-reduce)
> **Also uses:** arrow functions (S03 §4), `join` (S11 §1)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Before writing any `map`, `filter` or `reduce` in detail (next lessons), you learn to **see** them: what goes in, what comes out, and how long the result is. You draw the 3 transformations on a class's grades, check your drawing with code, and pick the right method for 8 real goals.

## Revise first (10 min)

- [S11 §7 Data Transformations](../../../md/JS_S11.md#7-data-transformations-map-filter-reduce): the diagram.

## Starting point

- `script.js`: `grades` (out of 20), `names` (same order), an empty drawing (Task 1), 8 goals to classify (Task 3), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Draw it

Complete the drawing in `script.js` **without running anything**: the result of each transformation on `grades`.

### Task 2 — Check your drawing

Write the 3 in code and log them, then check that `grades` didn't change:

```
map +1: 13, 18, 9, 16, 11
filter ≥ 10: 12, 17, 15, 10
reduce sum: 62
grades still: 12, 17, 8, 15, 10
```

For each, write in a comment what the **callback returns** (a new element? a boolean? the new accumulator?).

### Task 3 — Which method?

For each of the 8 goals in `script.js`, write `map`, `filter`, `reduce` (or something else you know, like `join` or `forEach`), and why.

### Task 4 — 4 of them in code

```
Out of 100: 60, 85, 40, 75, 50
Failed: 1
Average: 12.4
Lengths: 4, 4, 4, 5, 4
```

(Goals a, b, c and d. For b, log how many.)

## Rules

- `map`, `filter` and `reduce` with arrow callbacks; no loops.
- `grades` and `names` are never changed.

## Expected result

```
map +1: 13, 18, 9, 16, 11
filter ≥ 10: 12, 17, 15, 10
reduce sum: 62
grades still: 12, 17, 8, 15, 10
Out of 100: 60, 85, 40, 75, 50
Failed: 1
Average: 12.4
Lengths: 4, 4, 4, 5, 4
```

## Done when

- [ ] Task 1: the drawing, done before running
- [ ] Task 2: the 3 transformations, and what each callback returns
- [ ] Task 3: 8 goals classified
- [ ] Task 4: 4 goals in code

## Bonus (optional)

Goal e (the best grade) with `reduce`: what should the **starting** value be, and why is `0` a bad idea if the grades could be negative (like bank movements)? Read the last example of [§11](../../../md/JS_S11.md#11-reduce).

## Hints

<details><summary>Task 2</summary>

`map`'s callback returns the **new element**. `filter`'s returns `true` (keep) or `false`. `reduce`'s returns the **accumulator** for the next step, and `reduce` needs a starting value as its 2nd argument.

</details>

<details><summary>Task 3</summary>

Ask: do I want an array of the same length (`map`), a shorter array (`filter`), or one value (`reduce`)?

</details>
