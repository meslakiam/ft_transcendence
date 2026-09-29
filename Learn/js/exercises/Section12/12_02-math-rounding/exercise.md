# 12.02 — Math & rounding: Pizzeria maths

> **Main topic:** `Math.sqrt` and `** (1 / n)` for roots; `Math.max` / `Math.min` (they coerce strings but do not parse); `Math.PI`; a `randomInt(min, max)` function with `Math.random` + `Math.floor`; `Math.round` / `ceil` / `floor` / `trunc` (and `trunc` ≠ `floor` for negatives); `toFixed` returns a **string** — [JS_S12.md §2](../../../md/JS_S12.md#2-math--rounding)
> **Also uses:** `Number.parseFloat` (S12 §1), spread (S09 §3), `Array.from` (S11 §24), `every` (S11 §19)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A pizzeria needs some maths: box sizes, the cheapest and dearest pizza, which size is the best deal per cm², a dice game for customers, and prices rounded the right way.

## Revise first (10 min)

- [S12 §2 Math & Rounding](../../../md/JS_S12.md#2-math--rounding): every line, especially the `randomInt` explanation and "trunc vs floor with negatives".

## Starting point

- `script.js`: `pizzas` (3 objects: `name`, `size` like `'26cm'` = the diameter, `price` in DH), `prices` (4 numbers), `temps` (4 numbers), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Roots

A square box holds 900 cm² of pizza: what is its side? Use `Math.sqrt`, then the same with `**`. A cube box holds 27 cm³ of sauce: its side is the **cube** root.

```
Box side: 30 cm · with **: 30 cm · cube side: 3 cm
```

### Task 2 — Max and min

Log `Math.max(45, 65, '90', 30)` and `Math.max(45, 65, '90DH', 30)`, then the cheapest price of `pizzas` (spread a `map` into `Math.min`):

```
Most expensive: 90 · with '90DH': NaN · cheapest: 45
```

Why does `'90'` work but `'90DH'` does not?

### Task 3 — The best deal (`Math.PI`)

For each pizza: the radius is half the diameter (read the number from `size`), the area is `π × r²`. Log the area with 0 decimals and the price for 100 cm² with 2 decimals:

```
Small: 531 cm² · 8.48 DH per 100 cm²
Medium: 855 cm² · 7.60 DH per 100 cm²
Large: 1257 cm² · 7.16 DH per 100 cm²
```

### Task 4 — `randomInt`

Write `randomInt(min, max)` that returns a whole number from `min` to `max`, **both included**. Test it: build 10,000 dice rolls (`randomInt(1, 6)`) with `Array.from`, then log the lowest, the highest, and whether all are whole numbers:

```
Lowest: 1 · highest: 6 · all whole: true
```

Explain each step of your formula in a comment (what range do you have after `Math.random()`, after `* (max - min + 1)`, after `Math.floor`, after `+ min`?).

### Task 5 — 4 ways to round

For each item of `prices`:

```
23.3 → round 23 · ceil 24 · floor 23 · trunc 23
23.9 → round 24 · ceil 24 · floor 23 · trunc 23
19.5 → round 20 · ceil 20 · floor 19 · trunc 19
44.01 → round 44 · ceil 45 · floor 44 · trunc 44
```

A delivery driver gets paid per started kilometre (44.01 km = 45 km): which one fits?

### Task 6 — `trunc` vs `floor` with negatives

```
-3.7 → trunc -3 · floor -4
2.4 → trunc 2 · floor 2
-1.2 → trunc -1 · floor -2
7.5 → trunc 7 · floor 7
```

In a comment: why does the lesson use `floor` (not `trunc`) in `randomInt`?

### Task 7 — Decimals with `toFixed`

3 drinks at 19.99 DH. Log the total with 2 decimals, then add 1 DH of tip to it **as a number**:

```
Total: 59.97 DH · as a number: 60.97
```

What would you get with the tip added straight to the `toFixed` result? Try it, and log `typeof` of the `toFixed` result.

## Rules

- `Number.parseFloat` for the sizes (no `slice`, no `replace`).
- Task 4: `randomInt` works for **any** `min` and `max`, not just 1 and 6.
- No loops: `forEach`, `map`, `Array.from`, `every`.

## Expected result

```
Box side: 30 cm · with **: 30 cm · cube side: 3 cm
Most expensive: 90 · with '90DH': NaN · cheapest: 45
Small: 531 cm² · 8.48 DH per 100 cm²
Medium: 855 cm² · 7.60 DH per 100 cm²
Large: 1257 cm² · 7.16 DH per 100 cm²
Lowest: 1 · highest: 6 · all whole: true
23.3 → round 23 · ceil 24 · floor 23 · trunc 23
23.9 → round 24 · ceil 24 · floor 23 · trunc 23
19.5 → round 20 · ceil 20 · floor 19 · trunc 19
44.01 → round 44 · ceil 45 · floor 44 · trunc 44
-3.7 → trunc -3 · floor -4
2.4 → trunc 2 · floor 2
-1.2 → trunc -1 · floor -2
7.5 → trunc 7 · floor 7
Total: 59.97 DH · as a number: 60.97
```

## Done when

- [ ] Task 1: square root 2 ways, cube root
- [ ] Task 2: coercion in `Math.max`, and `Math.min` with spread
- [ ] Task 3: areas with `Math.PI` and `**`
- [ ] Task 4: `randomInt` tested 10,000 times, formula explained
- [ ] Task 5: 4 rounding functions, the delivery question answered
- [ ] Task 6: `trunc` vs `floor` on negatives
- [ ] Task 7: `toFixed` string turned back into a number

## Bonus (optional)

1. A 4-digit table code for each order: `randomInt(1000, 9999)`. Build 10,000 codes and check none is below 1000 or above 9999.
2. Count how many times each dice face came out in Task 4 (each should be near 1,667).

## Hints

<details><summary>Task 3</summary>

`Number.parseFloat('26cm')` gives the diameter; divide by 2. The price per 100 cm² is the price divided by the area, times 100.

</details>

<details><summary>Task 4</summary>

The formula is in §2. For the test, `Array.from({ length: 10000 }, ...)` with a callback that calls `randomInt(1, 6)`, then spread the array into `Math.min` / `Math.max`.

</details>

<details><summary>Task 7</summary>

A `+` in front of the `toFixed(...)` result converts the string back to a number. Without it, `+ 1` joins strings.

</details>
