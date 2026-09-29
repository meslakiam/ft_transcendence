# 02.09 — Challenge #1 (formula + compare): Which pizza is the better deal?

> **Main topic:** the idea behind Challenge #1: store data in variables, turn a formula into code with the right operators, compare the results into a boolean — [JS_S02.md §9](../../../md/JS_S02.md#9-challenge-1--bmi)
> **Also uses:** `**` and precedence (S02 §7–8), `toFixed` (S02 §12), template literals (S02 §10)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console

## Goal

A pizzeria sells two sizes. Is the big one really cheaper for the amount of pizza you get? Like the BMI challenge, you store the data, turn a formula into JavaScript two ways, and store the answer in a boolean. Then you run it again with a second set of data.

## Revise first (10 min)

- [S02 §9 Challenge #1](../../../md/JS_S02.md#9-challenge-1--bmi): the two versions of the formula (`**` and `*`), and the boolean.
- [S02 §8 Operator Precedence](../../../md/JS_S02.md#8-operator-precedence): `**` runs before `*` and `/`.
- [S02 §12 Challenge #2](../../../md/JS_S02.md#12-challenge-2--bmi-message): the note about `.toFixed(n)`.

## Starting point

- `script.js`: the constant `PI`, and one `// TODO Task N` marker per task.
- `index.html`: the 2 pizzas (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

**The formulas** (diameter `d` in cm, price in DH):
- radius = d ÷ 2
- area of a circle = π × radius² (in cm²)
- price per 100 cm² = price ÷ area × 100 (smaller = better deal)

## Tasks

### Task 1 — The data

Create 4 `const` for **test data 1**:

| Name | Value |
|---|---|
| `diameterA` | `30` |
| `priceA` | `60` |
| `diameterB` | `40` |
| `priceB` | `100` |

### Task 2 — The areas, two ways

1. Compute `radiusA` and `radiusB`.
2. Compute `areaA` with `**` (version 1), and `areaB` with `*` (radius times radius, version 2). Both use `PI`.
3. Log the areas **rounded to 1 decimal**:

```
Area A: 706.8 cm²
Area B: 1256.6 cm²
```

Also log `areaA` once **without** rounding. Write in a comment what you see, and why we round before we show a number to a user.

### Task 3 — Price per 100 cm²

Compute `pricePer100A` and `pricePer100B`. Log them rounded to 2 decimals:

```
A: 8.49 DH per 100 cm²
B: 7.96 DH per 100 cm²
```

### Task 4 — The answer

1. Create the boolean `bIsBetterDeal`: `true` when B costs **less** per cm² than A. Log it.
2. Compute `fairPriceB`: the price B **should** have to cost exactly the same per cm² as A. Log it rounded to 2 decimals.

```
Fair price for B: 106.67 DH
B is the better deal: true
```

3. Answer in a comment: B's diameter is only 1.33 times A's (40 ÷ 30). How many times bigger is its **area**? Why?

### Task 5 — Test data 2

Change **only** the 4 values of Task 1 to test data 2, and reload:

| Name | Value |
|---|---|
| `diameterA` | `26` |
| `priceA` | `45` |
| `diameterB` | `36` |
| `priceB` | `95` |

The console must show the **Expected result 2** below. Don't change any other line.

## Rules

- `const` for everything: no value changes while the code runs.
- Use `PI` from `script.js`, not `Math.PI` (so your numbers match the expected ones).
- `areaA` uses `**`, `areaB` uses `*`, like the two BMI versions.
- The boolean comes from a comparison, never typed.
- Round only when you **show** a number (`toFixed` in the template literal). Compute with the full numbers.

## Expected result

**Test data 1** (without the unrounded line from Task 2):

```
Area A: 706.8 cm²
Area B: 1256.6 cm²
A: 8.49 DH per 100 cm²
B: 7.96 DH per 100 cm²
Fair price for B: 106.67 DH
B is the better deal: true
```

**Test data 2:**

```
Area A: 530.9 cm²
Area B: 1017.8 cm²
A: 8.48 DH per 100 cm²
B: 9.33 DH per 100 cm²
Fair price for B: 86.27 DH
B is the better deal: false
```

## Done when

- [ ] Task 1: 4 `const` for the data
- [ ] Task 2: both areas, one with `**`, one with `*`, and the comment about the unrounded number
- [ ] Task 3: price per 100 cm² for both pizzas
- [ ] Task 4: the boolean, the fair price, and the "how many times bigger" answer
- [ ] Task 5: test data 2 gives the expected result by changing only the 4 values
- [ ] Rules: round only for display

## Bonus (optional)

The pizzeria adds a **square** pizza C: side `28` cm, price `62` DH (area = side²). Add it and log `C: … DH per 100 cm²` and `Best deal: C` (or A, or B). You'll need `if / else` (§11) to pick the name, or keep 3 booleans for now.

## Hints

<details><summary>Task 2</summary>

`PI * radiusA ** 2`: `**` runs first, so no `( )` is needed. `.toFixed(1)` rounds to 1 decimal and gives back a string.
Numbers in JS are stored in binary, so some decimals can't be stored exactly. That's why you may see a long tail of digits ([S12 §1](../../../md/JS_S12.md#1-converting--checking-numbers)).

</details>

<details><summary>Task 4</summary>

"Same price per cm² as A" means: (A's price per cm²) × (B's area).
For the question: the area uses radius **squared**. What is `(40 / 30) ** 2`?

</details>

<details><summary>Task 5</summary>

If you have to change more than the 4 values, some line still has a number typed in it. Find it and use a variable.

</details>
