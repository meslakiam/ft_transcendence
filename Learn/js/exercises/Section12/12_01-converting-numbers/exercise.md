# 12.01 — Converting & checking numbers: Checkout inputs

> **Main topic:** all JS numbers are floating point (`0.1 + 0.2 !== 0.3`); converting with `Number()` or unary `+`; `Number.parseInt(str, 10)` / `Number.parseFloat(str)` read the number at the start of a string; `Number.isNaN`, `Number.isFinite` (the best check), `Number.isInteger` — [JS_S12.md §1](../../../md/JS_S12.md#1-converting--checking-numbers)
> **Also uses:** `forEach` (S11 §3), `filter` (S11 §10), type coercion (S02 §13), arrow functions (S03 §4)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A checkout page gets every value as a **string**: CSS sizes, what the customer typed, quantities. Convert them to numbers, find out which ones are real numbers, and finish with a small `readAmount` function the form can trust.

## Revise first (10 min)

- [S12 §1 Converting & Checking Numbers](../../../md/JS_S12.md#1-converting--checking-numbers): the 0.1 + 0.2 problem, `parseInt` / `parseFloat`, and why `Number.isFinite` is the best check.

## Starting point

- `script.js`: `cssSizes` (5 strings), `inputs` (6 strings typed by customers), `quantities` (5 numbers), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Floating point

A tea costs 0.1 DH of tax and a cake 0.2 DH. Log their sum and whether it equals `0.3`. Then do the same in **centimes** (10 + 20, divided by 100 at the end):

```
0.1 + 0.2 = 0.30000000000000004 · equals 0.3: false
In centimes: 0.3 · equals 0.3: true
```

In a comment: why is `0.1 + 0.2` not exactly `0.3` in JS?

### Task 2 — Convert a string

Add `1` to the string `'23'` three ways: after `Number()`, after unary `+`, and with no conversion:

```
Number: 24 · unary +: 24 · no conversion: 231
```

### Task 3 — Parse CSS values

For each item of `cssSizes`, log `Number.parseInt` (always pass the radix `10`) and `Number.parseFloat`:

```
"30px" → parseInt: 30 · parseFloat: 30
"2.5rem" → parseInt: 2 · parseFloat: 2.5
"  18.75em  " → parseInt: 18 · parseFloat: 18.75
"e23" → parseInt: NaN · parseFloat: NaN
"auto" → parseInt: NaN · parseFloat: NaN
```

Why do `Number('30px')` and `+'30px'` not work here?

### Task 4 — `isNaN` vs `isFinite`

Convert each item of `inputs` with unary `+`, then log the number and the 2 checks:

```
"250" → 250 · isNaN: false · isFinite: true
"12.5" → 12.5 · isNaN: false · isFinite: true
"20X" → NaN · isNaN: true · isFinite: false
"" → 0 · isNaN: false · isFinite: true
"  7 " → 7 · isNaN: false · isFinite: true
"Infinity" → Infinity · isNaN: false · isFinite: false
```

Then log this line, and explain in a comment why the first one is `false`:

```
Number.isNaN('20X'): false · Number.isNaN(+'20X'): true
```

Which check caught `"Infinity"`? Which input is a trap for **both** checks?

### Task 5 — Whole quantities only

Keep only the whole numbers of `quantities`. Pass `Number.isInteger` to `filter` **by name**:

```
Whole quantities: 3, 4, 12
```

Why is `4.0` kept?

### Task 6 — `readAmount`

Write `readAmount(input)`: it converts the string, and returns the number only if it is a **real number** and **more than 0**; else it returns `null`. Test it on every item of `inputs`:

```
readAmount("250") → 250
readAmount("12.5") → 12.5
readAmount("20X") → null
readAmount("") → null
readAmount("  7 ") → 7
readAmount("Infinity") → null
```

## Rules

- `Number.parseInt`, `Number.parseFloat`, `Number.isNaN`, ... with `Number.` in front (the modern way).
- `parseInt` always gets the radix `10`.
- No loops: `forEach` / `filter`.

## Expected result

```
0.1 + 0.2 = 0.30000000000000004 · equals 0.3: false
In centimes: 0.3 · equals 0.3: true
Number: 24 · unary +: 24 · no conversion: 231
"30px" → parseInt: 30 · parseFloat: 30
"2.5rem" → parseInt: 2 · parseFloat: 2.5
"  18.75em  " → parseInt: 18 · parseFloat: 18.75
"e23" → parseInt: NaN · parseFloat: NaN
"auto" → parseInt: NaN · parseFloat: NaN
"250" → 250 · isNaN: false · isFinite: true
"12.5" → 12.5 · isNaN: false · isFinite: true
"20X" → NaN · isNaN: true · isFinite: false
"" → 0 · isNaN: false · isFinite: true
"  7 " → 7 · isNaN: false · isFinite: true
"Infinity" → Infinity · isNaN: false · isFinite: false
Number.isNaN('20X'): false · Number.isNaN(+'20X'): true
Whole quantities: 3, 4, 12
readAmount("250") → 250
readAmount("12.5") → 12.5
readAmount("20X") → null
readAmount("") → null
readAmount("  7 ") → 7
readAmount("Infinity") → null
```

## Done when

- [ ] Task 1: the floating-point problem seen, and the centimes fix
- [ ] Task 2: 3 ways, 3 results
- [ ] Task 3: `parseInt` vs `parseFloat` on 5 CSS values
- [ ] Task 4: `isNaN` vs `isFinite`, and the 2 traps found
- [ ] Task 5: `Number.isInteger` passed by name
- [ ] Task 6: `readAmount` passes the 6 tests

## Bonus (optional)

Customers in France type `12,5` with a comma. Make `readAmount('12,5')` return `12.5` (fix the string before converting).

## Hints

<details><summary>Task 4</summary>

`Number.isNaN` only says `true` for the value `NaN` itself: a string is not `NaN`, it is a string. And the empty string converts to `0`, which is a real, finite number.

</details>

<details><summary>Task 6</summary>

One `if` (or a ternary) with 2 conditions joined by `&&`: `Number.isFinite(...)` and `> 0`. The `0` from the empty string fails the second one.

</details>
