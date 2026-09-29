# 14.08 — Challenge #1 (constructor function): the café's kettles

> **Main topic:** the idea of Challenge #1 with a new object: a constructor function with 2 properties, 2 methods on its **prototype** that change a property and log it, 2 instances; plus the "my version" idea: a shared print method that both methods call — [JS_S14.md §8](../../../md/JS_S14.md#8-challenge-1--car-constructor-function)
> **Also uses:** `Math.min` (S12 §2), ternaries in template literals (S02 §21)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

The café has 2 electric kettles. Each one knows its brand and its water temperature; heating adds 15°C, cooling removes 5°C, and water can't go above 100°C.

## Revise first (5 min)

- [S14 §8 Challenge #1](../../../md/JS_S14.md#8-challenge-1--car-constructor-function): the Car code, and the "my version" note.

## Starting point

- `script.js`: only `// TODO Task N` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The constructor

A constructor function `Kettle` with `brand` and `temp` (°C).

### Task 2 — `heat`

`heat()` adds 15 to `temp` and logs `Tefal kettle at 35°C`. Put it on the **prototype**.

### Task 3 — `cool`

`cool()` removes 5 and logs the same kind of line.

### Task 4 — Never above 100

Water boils at 100°C: `heat` never goes above it. When the temperature is exactly 100, the log adds ` — boiling! 🫖`.

Move the log line into **one** shared prototype method `printTemp()`, called by both `heat` and `cool` (so the message is written once).

### Task 5 — 2 kettles

Create `tefal` (20°C) and `philips` (85°C). Heat Tefal twice and cool it once; heat Philips twice and cool it once:

```
Tefal kettle at 35°C
Tefal kettle at 50°C
Tefal kettle at 45°C
Philips kettle at 100°C — boiling! 🫖
Philips kettle at 100°C — boiling! 🫖
Philips kettle at 95°C
```

Then check that both kettles share **one** `heat` function:

```
One shared heat: true
```

## Rules

- Methods on `Kettle.prototype`, never inside the constructor.
- The log message is written in one place only.

## Expected result

```
Tefal kettle at 35°C
Tefal kettle at 50°C
Tefal kettle at 45°C
Philips kettle at 100°C — boiling! 🫖
Philips kettle at 100°C — boiling! 🫖
Philips kettle at 95°C
One shared heat: true
```

## Done when

- [ ] Task 1: the constructor
- [ ] Tasks 2–3: `heat` and `cool` on the prototype
- [ ] Task 4: the 100°C limit, and one shared `printTemp`
- [ ] Task 5: 2 kettles, 6 lines, one shared method

## Bonus (optional)

Give `temp` a default value of `20` (room temperature), so `new Kettle('Moulinex')` works.

## Hints

<details><summary>Task 4</summary>

`Math.min(a, b)` returns the smaller number: the new temperature, or 100.

</details>
