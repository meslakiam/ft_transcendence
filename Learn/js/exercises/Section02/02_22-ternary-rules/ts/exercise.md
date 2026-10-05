# 02.22 TS — Typed Rules & a Config: Taxi fare calculator, typed

> **TS part of:** [02.22 — Challenge #4 (rules with ternaries)](../exercise.md) (the same taxi and rules)
> **Main topic:** the tariff as an `as const` config, the rules as typed arrow functions that share one function type, and the receipt as a typed object — [TS_S07.md §10](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const), [TS_S02.md §10](../../../../../ts/md/TS_S02.md#function-types), [TS_S05.md §3](../../../../../ts/md/TS_S05.md#3-arrow-functions)
> **Also uses:** object type aliases (TS_S02 §9), tuples & destructuring (TS_S02 §6, TS_S05 §7), typed `querySelector` (TS_S15 §5), ternaries with `&&` / `||` (JS S02 §21–22), `classList.toggle` (JS S07 §8)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

The taxi fare again, with the shape real TypeScript code often has: one **config object** with all the numbers of the tariff (`as const`, so nobody changes it by mistake), small **rule functions** that share one function type, and a **receipt object** that is built once, then turned into text by another function. The form and the night look reuse the receipt. You train typing arrow functions and data, while the rules stay pure ternaries.

## Revise first (10 min)

- [TS_S07 §10 `as const`](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const): readonly, literal types, on objects too (the note).
- [TS_S02 §10 Function types](../../../../../ts/md/TS_S02.md#function-types) and [TS_S05 §3](../../../../../ts/md/TS_S05.md#variation-2-one-parameter--no-parentheses): a function type gives the parameters their types.
- [TS_S02 §6 Tuples](../../../../../ts/md/TS_S02.md#tuples).
- [JS S02 §22 Challenge #4](../../../../md/JS_S02.md#22-challenge-4--tip-calculator): a range with `&&` in a ternary.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the fare form of the JS part (`../style.css`): `#km` and `#hour` (number inputs), `.btn-calc`, and the empty `.receipt`. It loads `dist/app.js`.
- `../style.css` has `.receipt--night`: the night look.

**The rules** (the same as the JS part):
1. **Base fare** = start fee (`7`) + km × price per km (`4`)
2. **Night extra** = `fare / 2` when the hour is **22 or later, or before 6**, else `0`
3. **Distance discount** = `fare / 10` when the distance is **between 10 and 30 km** (both included), else `0`
4. **Total** = base + night extra − discount

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_22-ternary-rules/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The tariff config

1. Create `const TARIFF` with 6 properties: `startFee` (7), `pricePerKm` (4), `nightStart` (22), `nightEnd` (6), `discountMinKm` (10), `discountMaxKm` (30). Hover over it and write its type.
2. Add `as const` after the object, hover again, and write the new type.
3. Write `TARIFF.startFee = 8;` on purpose. Write the error, then delete the line.

### Task 2 — The rules, typed

1. Write `calcBaseFare` as an arrow function: `(km: number): number`.
2. Create the function type `Extra`: takes a `fare` and a `value` (both numbers), returns a number.
3. Write `calcNightExtra` and `calcDiscount` as constants of type `Extra`, with **no** types on their parameters, and **one** ternary each. The `value` is the hour for the night extra, and the km for the discount.
4. Log these 3 lines to check them:

```
19 55
27.5 21.5 0 0
5.5 12.7 0 0
```

(`calcBaseFare(3)`, `(12)` · `calcNightExtra(55, 23)`, `(43, 5)`, `(55, 14)`, `(167, 6)` · `calcDiscount(55, 12)`, `(127, 30)`, `(43, 9)`, `(167, 40)`)

5. Call `calcNightExtra(55)`, then `calcNightExtra('55', 23)`, one at a time. Write both errors, then delete the calls.

### Task 3 — The receipt as data

1. Create the type alias `Receipt`: `km`, `hour`, `base`, `night`, `discount`, `total` (all numbers).
2. Write `buildReceipt(km: number, hour: number): Receipt`: it computes the 4 amounts once, with the rule functions.
3. Write `formatReceipt(r: Receipt): string` with **one** template literal:
   - it always starts with `<km> km at <hour>h → base <base> DH`
   - ` + night <night> DH` only when the night extra is more than 0
   - ` − discount <discount> DH` only when the discount is more than 0
   - it ends with ` = <total> DH`
4. Create `const rides: [number, number][]` (each ride is `[km, hour]`): `[3, 14]`, `[12, 23]`, `[30, 5]`, `[10, 22]`, `[40, 6]`, `[9, 5]`. Loop over it, destructuring each tuple, and log the formatted receipt:

```
3 km at 14h → base 19 DH = 19 DH
12 km at 23h → base 55 DH + night 27.5 DH − discount 5.5 DH = 77 DH
30 km at 5h → base 127 DH + night 63.5 DH − discount 12.7 DH = 177.8 DH
10 km at 22h → base 47 DH + night 23.5 DH − discount 4.7 DH = 65.8 DH
40 km at 6h → base 167 DH = 167 DH
9 km at 5h → base 43 DH + night 21.5 DH = 64.5 DH
```

### Task 4 — The form

On a click on `.btn-calc`: read `#km` and `#hour` as numbers, build the receipt, show its text in `.receipt`, and give `.receipt` the class `.receipt--night` only for a night ride, with `classList.toggle(…, …)`. To know if it's a night ride, use the receipt: don't write the night rule again.

| km | hour | Page shows |
|---|---|---|
| `12` | `23` | the 77 DH receipt, night look |
| `40` | `6` | the 167 DH receipt, day look |

## Rules

- No `any`.
- **No `if / else` and no `switch` anywhere.** Only ternaries, `&&`, `||`.
- No number of the tariff (`7`, `4`, `22`, `6`, `10`, `30`) outside `TARIFF`.
- Each rule is written once. `buildReceipt` and the click handler reuse them.
- `formatReceipt` doesn't compute any amount: it only reads the receipt.

## Expected result

`tsc` prints nothing. **Console:** the 3 check lines, then the 6 receipts. **Page:** the 2 rows of the Task 4 table.

## Done when

- [ ] Task 1: the 2 hover types, and the `as const` error
- [ ] Task 2: 3 typed rules (2 of type `Extra`), the 3 check lines, and the 2 errors
- [ ] Task 3: `Receipt`, `buildReceipt`, `formatReceipt`, the `rides` tuples, and the 6 receipts
- [ ] Task 4: the form, with the night look from the receipt
- [ ] Rules: no `if` / `switch`, tariff numbers only in `TARIFF`, rules written once

## Bonus (optional)

Add a minimum fare to `TARIFF`: `minFare` (20). The total is never less than it, and the receipt ends with ` (minimum fare)` when it applies: `3 km at 14h → base 19 DH = 20 DH (minimum fare)`. Which type must change first? Add a `isMinimum` boolean to `Receipt`, and run `tsc` before you touch `buildReceipt`: what does it tell you?

## Hints

<details><summary>Task 1</summary>

Without `as const`, every property is a `number`. With it, every property is `readonly` with its literal type ([TS_S07 §10](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const), "It works on objects too").

</details>

<details><summary>Task 2</summary>

`type Extra = (fare: number, value: number) => number;` then `const calcNightExtra: Extra = (fare, hour) => …`: the names don't have to match the type's names ([TS_S02 §10](../../../../../ts/md/TS_S02.md#function-types)). The night goes over midnight: late **or** early.

</details>

<details><summary>Task 3</summary>

Compute `base`, `night` and `discount` in 3 constants, then return the object (`{ km, hour, base, night, discount, total: … }`). The optional parts: a ternary that gives a small template literal or `''`. `rides.forEach(([km, hour]) => …)`.

</details>

<details><summary>Task 4</summary>

The 2nd argument of `toggle` is a boolean, and the receipt already knows the night extra.

</details>
