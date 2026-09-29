# 02.22 — Challenge #4 (rules with ternaries): Taxi fare calculator

> **Main topic:** the idea behind Challenge #4: business rules written with ternaries and `&&` / `||`, with **no** `if / else` — [JS_S02.md §22](../../../md/JS_S02.md#22-challenge-4--tip-calculator)
> **Also uses:** arrow functions (S03 §4), template literals (S02 §10), input `.value` and click events (S07 §2–3)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A taxi company prices each ride with 3 rules: a base fare, a night extra and a distance discount. Like the tip calculator, each rule is one ternary, one uses a **range** with `&&`, and one uses `||` because the night goes over midnight. You write the rules as small functions, build a receipt that shows only the parts that apply, and connect it to a form.

## Revise first (10 min)

- [S02 §22 Challenge #4](../../../md/JS_S02.md#22-challenge-4--tip-calculator): the range `bill >= 50 && bill <= 300` inside a ternary.
- [S02 §21 Ternary Operator](../../../md/JS_S02.md#21-ternary-operator): a ternary inside a template literal.
- [S03 §4 Arrow Functions](../../../md/JS_S03.md#4-arrow-functions): one-line functions with an implicit return.

## Starting point

- `script.js`: 2 constants (`START_FEE`, `PRICE_PER_KM`), and one `// TODO Task N` marker per task.
- `index.html`: a form with `#km` and `#hour` (number inputs), a `.btn-calc` button and an empty `.receipt` paragraph. It loads `script.js` with `defer`.
- `style.css`: finished. The class `.receipt--night` gives the receipt a night look.

**The rules:**
1. **Base fare** = `START_FEE` + km × `PRICE_PER_KM`
2. **Night extra** = half of the base fare (`fare / 2`) when the hour is **22 or later, or before 6**. Else `0`.
3. **Distance discount** = a tenth of the base fare (`fare / 10`) when the distance is **between 10 and 30 km** (10 and 30 included). Else `0`.
4. **Total** = base + night extra − discount

## Tasks

### Task 1 — Base fare

Write the arrow function `calcBaseFare(km)`.

`calcBaseFare(3)` → `19` · `calcBaseFare(12)` → `55`

### Task 2 — Night extra, with `||`

Write `calcNightExtra(fare, hour)` with **one** ternary.

`calcNightExtra(55, 23)` → `27.5` · `calcNightExtra(43, 5)` → `21.5` · `calcNightExtra(55, 14)` → `0` · `calcNightExtra(167, 6)` → `0`

Answer in a comment: why is it `||` here, and not `&&` like the tip range? What would `hour >= 22 && hour < 6` give?

### Task 3 — Distance discount, with `&&`

Write `calcDiscount(fare, km)` with **one** ternary.

`calcDiscount(55, 12)` → `5.5` · `calcDiscount(127, 30)` → `12.7` · `calcDiscount(43, 9)` → `0` · `calcDiscount(167, 40)` → `0`

### Task 4 — The receipt

Write `receipt(km, hour)`. It returns one string, built with **one** template literal:
- it always starts with `<km> km at <hour>h → base <base> DH`
- the part ` + night <extra> DH` is there **only** when the extra is more than 0
- the part ` − discount <discount> DH` is there **only** when the discount is more than 0
- it ends with ` = <total> DH`

Log it for 6 rides:

```
3 km at 14h → base 19 DH = 19 DH
12 km at 23h → base 55 DH + night 27.5 DH − discount 5.5 DH = 77 DH
30 km at 5h → base 127 DH + night 63.5 DH − discount 12.7 DH = 177.8 DH
10 km at 22h → base 47 DH + night 23.5 DH − discount 4.7 DH = 65.8 DH
40 km at 6h → base 167 DH = 167 DH
9 km at 5h → base 43 DH + night 21.5 DH = 64.5 DH
```

The rides are `(3, 14)`, `(12, 23)`, `(30, 5)`, `(10, 22)`, `(40, 6)`, `(9, 5)`. Look at the edges: `30` km, `10` km, `22`h and `6`h. Each one tests a `>=`, `<=` or `<`.

### Task 5 — The form

When the user clicks `.btn-calc`:
1. read `#km` and `#hour` as numbers
2. show `receipt(km, hour)` in `.receipt`
3. the receipt gets the class `.receipt--night` only for a night ride. Use `classList.toggle('receipt--night', isNight)`: with a second argument, `toggle` **adds** the class when it's `true` and **removes** it when it's `false`.

To know `isNight`, don't write the night condition again: reuse `calcNightExtra`.

| km | hour | Page shows |
|---|---|---|
| `12` | `23` | the 77 DH receipt, night look |
| `40` | `6` | the 167 DH receipt, day look |

## Rules

- **No `if / else` and no `switch` anywhere in the file.** Only ternaries, `&&`, `||`.
- Each rule is written **once**, in its own function. `receipt` and the click handler reuse them.
- The numbers `7`, `4`, `22`, `6`, `10`, `30` are not typed outside their rule: use the constants, or add your own (`NIGHT_START`, `NIGHT_END`, `MIN_DISCOUNT_KM`, `MAX_DISCOUNT_KM`).
- Ternaries are values, never statements.

## Expected result

**Console:**

```
3 km at 14h → base 19 DH = 19 DH
12 km at 23h → base 55 DH + night 27.5 DH − discount 5.5 DH = 77 DH
30 km at 5h → base 127 DH + night 63.5 DH − discount 12.7 DH = 177.8 DH
10 km at 22h → base 47 DH + night 23.5 DH − discount 4.7 DH = 65.8 DH
40 km at 6h → base 167 DH = 167 DH
9 km at 5h → base 43 DH + night 21.5 DH = 64.5 DH
```

**Page:** the 2 rows of the Task 5 table.

## Done when

- [ ] Task 1: `calcBaseFare`
- [ ] Task 2: `calcNightExtra` with `||`, and the "why not `&&`" answer
- [ ] Task 3: `calcDiscount` with the `&&` range
- [ ] Task 4: the 6 receipts, parts shown only when they apply
- [ ] Task 5: the form, with the night look from `toggle`
- [ ] Rules: no `if`, no `switch`, each rule written once

## Bonus (optional)

Add a minimum fare: a ride never costs less than `20` DH. The first ride becomes `3 km at 14h → base 19 DH = 20 DH (minimum fare)`. Still with no `if`. Can you do it with `Math.max` (S12 §2) instead of a ternary? Which one reads better?

## Hints

<details><summary>Task 2</summary>

The night goes from 22 to 6, over midnight. So it's "late in the evening" **or** "early in the morning": two separate ranges. No hour can be both `>= 22` and `< 6` at the same time.

</details>

<details><summary>Task 3</summary>

Copy the shape of the tip challenge: `km >= 10 && km <= 30 ? … : 0`.

</details>

<details><summary>Task 4</summary>

Compute `base`, `night` and `discount` once, at the top of the function. Then the optional part is `${night > 0 ? ` + night ${night} DH` : ''}`: a template literal inside a ternary inside a template literal. The empty string `''` adds nothing.

</details>

<details><summary>Task 5</summary>

`calcNightExtra(calcBaseFare(km), hour) > 0` is `true` only at night.

</details>
