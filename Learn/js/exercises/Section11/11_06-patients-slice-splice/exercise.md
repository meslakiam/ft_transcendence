# 11.06 — Challenge #1 (`slice` / `splice` / `forEach`): Night shift temperatures

> **Main topic:** the idea behind Challenge #1: copy an array before changing it (never mutate a parameter), remove elements with `splice`, join arrays with `concat`, and classify each element with `forEach` — [JS_S11.md §6](../../../md/JS_S11.md#6-challenge-1--dogs-slicespliceforeach)
> **Also uses:** `slice` / `splice` / `concat` (S11 §1), `forEach` (S11 §3), ternary (S02 §21)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

2 nurses measured the patients' temperatures during the night. Nurse A's thermometer was broken for the **first** and the **last 2** measurements. You clean her list without changing the original data, join both lists, and flag each patient as fever or normal. It's the dogs challenge with new data.

## Revise first (10 min)

- [S11 §6 Challenge #1](../../../md/JS_S11.md#6-challenge-1--dogs-slicespliceforeach): `checkDogs`.

## Starting point

- `script.js`: `FEVER` (38 °C) and 2 test data sets (nurse A and nurse B each), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — `checkPatients`: fix nurse A's list

Write `checkPatients(tempsA, tempsB)`. First, make a **copy** of `tempsA` (`slice`), and remove the first measurement and the last 2 from the **copy** with `splice`.

### Task 2 — Join the 2 lists

Join the corrected list and `tempsB` into one array with `concat`.

### Task 3 — Fever or normal

With `forEach`, log one line per patient (numbered from 1). A fever is `FEVER` or more:

```
Patient 1: 38.4°C 🔥 fever
Patient 2: 37.1°C ✅ normal
```

### Task 4 — Run both test data sets

Call `checkPatients` with test data 1, log nurse A's original list to prove it wasn't changed, log `---`, then call it with test data 2:

```
Patient 1: 38.4°C 🔥 fever
Patient 2: 37.1°C ✅ normal
Patient 3: 37.9°C ✅ normal
Patient 4: 38.1°C 🔥 fever
Patient 5: 36.6°C ✅ normal
Patient 6: 40°C 🔥 fever
Patient 7: 37.2°C ✅ normal
nurse A still: 36.8, 38.4, 37.1, 39.2, 36.5
---
Patient 1: 37.3°C ✅ normal
Patient 2: 36.9°C ✅ normal
Patient 3: 39.1°C 🔥 fever
Patient 4: 36.8°C ✅ normal
Patient 5: 37.5°C ✅ normal
Patient 6: 38.2°C 🔥 fever
Patient 7: 36.7°C ✅ normal
```

Why does `40.0` print as `40`?

### Task 5 — One `slice` instead of 2 `splice`

Write in a comment the **one** `slice` call that gives the corrected list directly (the challenge's "or" line), and why the 2-splice version needs a copy but this one doesn't.

## Rules

- `checkPatients` never mutates its parameters.
- `forEach` for the lines, with its index parameter for the numbers.

## Expected result

(See Task 4.)

## Done when

- [ ] Task 1: a copy, then 2 splices
- [ ] Task 2: `concat`
- [ ] Task 3: fever / normal with `forEach`
- [ ] Task 4: both data sets, the original unchanged, and the `40` question
- [ ] Task 5: the single `slice`

## Bonus (optional)

After the list, log a summary line: `2 of 7 patients have a fever`. Count them inside the same `forEach`.

## Hints

<details><summary>Task 1</summary>

`splice(0, 1)` removes the first; `splice(-2)` removes the last 2. Both change the array they're called on: that's why you work on a copy.

</details>

<details><summary>Task 4</summary>

`40.0` and `40` are the same number in JavaScript: the `.0` is not stored.

</details>

<details><summary>Task 5</summary>

`slice` never changes the array, so there's nothing to protect.

</details>
