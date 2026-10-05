# 02.09 TS — Object Types & a Discriminated Union: Which pizza is the better deal?

> **TS part of:** [02.09 — Challenge #1 (formula + compare)](../exercise.md) (the same pizzas)
> **Main topic:** formulas as typed functions over an object type, then a second shape with a **discriminated union** — [TS_S02.md §9](../../../../../ts/md/TS_S02.md#9-type-aliases-custom-types), [TS_S07.md §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions)
> **Also uses:** literal types (TS_S02 §8), return types (TS_S02 §10), arrays of a custom type (TS_S04), `toFixed` (JS S02 §12), `forEach` / `for-of` (JS S11 §3, S09 §9)
> **Time:** ~55 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

The pizzeria's price check, as real TypeScript code: a `Pizza` type, small typed functions for the formulas, and return types that stop the `toFixed` trap (a string where a number should be). Then the pizzeria adds a **square** pizza. One union type and one check on a `shape` property let the same functions handle both shapes, and the compiler shows you every place that needs it. You train modelling data with types, and narrowing a union.

## Revise first (10 min)

- [TS_S02 §9 Object type aliases](../../../../../ts/md/TS_S02.md#object-type-aliases) and [§10 Return types](../../../../../ts/md/TS_S02.md#return-value-types).
- [TS_S07 §4 Discriminated Unions](../../../../../ts/md/TS_S07.md#4-discriminated-unions): a shared property with a different literal type in each type.
- [JS S02 §9](../../../../md/JS_S02.md#9-challenge-1--bmi) and [§12](../../../../md/JS_S02.md#12-challenge-2--bmi-message): the formula idea, and `toFixed` returns a string.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the constant `PI`, and one `// TODO Task N` marker per task.
- `index.html`: the pizza menu of the JS part (`../style.css`). It loads `dist/app.js`.

**The formulas** (in cm and DH): radius = diameter ÷ 2 · round area = π × radius² · square area = side² · price per 100 cm² = price ÷ area × 100 (smaller = better deal).

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_09-formula-compare/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Round pizzas, typed

1. Create the type alias `RoundPizza`: `shape` (only the literal `'round'`), `label`, `diameterCm`, `priceDh`.
2. Create `pizzaA` (`'A'`, 30 cm, 60 DH) and `pizzaB` (`'B'`, 40 cm, 100 DH), both typed `RoundPizza`.
3. Write `areaOf(p: RoundPizza): number` and `pricePer100(p: RoundPizza): number`. They return **full** numbers (no rounding).
4. Log one line per pizza. Round only here, in the template literal (area: 1 decimal, price: 2 decimals):

```
A (round, 30 cm): 706.8 cm² · 8.49 DH per 100 cm²
B (round, 40 cm): 1256.6 cm² · 7.96 DH per 100 cm²
```

### Task 2 — The `toFixed` trap

1. Write `const areaA: number = areaOf(pizzaA).toFixed(1);`. Run `tsc`, write the error, then delete the line.
2. Make `pricePer100` return its result with `.toFixed(2)` on purpose. Write the error, then undo.
3. Write `isBetterDeal(a: RoundPizza, b: RoundPizza): boolean`: `true` when `a` costs less per 100 cm² than `b`. Compare the **numbers**.
4. Answer in a comment: `pricePer100(pizzaB).toFixed(2) < pricePer100(pizzaA).toFixed(2)` compiles with no error. Why can't TypeScript help you here, and why is it still wrong? (JS S02 §13: `'9.50' < '10.00'`.)

### Task 3 — A square pizza

The pizzeria adds pizza **C**: square, side 28 cm, 62 DH.

1. Create the type alias `SquarePizza`: `shape` (only `'square'`), `label`, `sideCm`, `priceDh`. Then `type Pizza = RoundPizza | SquarePizza;`.
2. Change `areaOf`, `pricePer100` and `isBetterDeal` to take a `Pizza`.
3. In `areaOf`, first try `return PI * (p.diameterCm / 2) ** 2;` with no check. Write the error.
4. Fix `areaOf` with a check on `p.shape`: a round pizza uses the diameter, a square one uses the side.
5. Write `describe(p: Pizza): string`, which gives `A (round, 30 cm)` or `C (square, 28 cm)`. Create `pizzaC` typed `Pizza`.

### Task 4 — The menu and the best deal

1. Create `const menu: Pizza[]` with A, B and C. Replace the Task 1 logs with **one** `forEach` over `menu` that logs one line per pizza (use `describe`).
2. Write `bestDeal(list: Pizza[]): Pizza`: the pizza with the smallest price per 100 cm².
3. Write `fairPrice(p: Pizza, reference: Pizza): number`: the price `p` should have to cost exactly as much per cm² as `reference`.
4. Log:

```
Best deal: C
Fair price for B: 106.67 DH
B is a better deal than A: true
```

## Rules

- No `any`, no `as`.
- `areaOf`, `pricePer100` and `fairPrice` return numbers. Round only inside the template literals.
- `PI` from `app.ts`, not `Math.PI` (so the numbers match).
- Only `areaOf` and `describe` look at `shape`. The other functions work for every pizza without a check.
- The booleans come from comparisons, never typed.

## Expected result

`tsc` prints nothing. **Console:**

```
A (round, 30 cm): 706.8 cm² · 8.49 DH per 100 cm²
B (round, 40 cm): 1256.6 cm² · 7.96 DH per 100 cm²
C (square, 28 cm): 784.0 cm² · 7.91 DH per 100 cm²
Best deal: C
Fair price for B: 106.67 DH
B is a better deal than A: true
```

## Done when

- [ ] Task 1: `RoundPizza`, 2 typed functions, and the 2 lines
- [ ] Task 2: the 2 `toFixed` errors, `isBetterDeal`, and the "2 strings" answer
- [ ] Task 3: `SquarePizza`, the `Pizza` union, the `diameterCm` error, and `areaOf` with the check
- [ ] Task 4: the menu with one `forEach`, `bestDeal`, `fairPrice`, and the 3 lines
- [ ] Rules: no `any` / `as`, round only for display, `shape` checked only where needed

## Bonus (optional)

Add a third type, `RectPizza`: `shape` `'rect'`, `widthCm`, `lengthCm`, and add it to `Pizza`. Before you change anything else, run `tsc`: which lines does it point to? Fix them, add pizza D (`'D'`, 20 × 35 cm, 58 DH) to the menu, and check the new best deal. The compiler found every place that needs the new shape.

## Hints

<details><summary>Task 1</summary>

`shape: 'round'` in the type is a literal type: the only allowed value is the string `'round'` ([TS_S02 §8](../../../../../ts/md/TS_S02.md#literal-types)). `PI * (p.diameterCm / 2) ** 2`: `**` runs before `*`.

</details>

<details><summary>Task 2</summary>

`toFixed` returns a **string** ([TS_S04 §6](../../../../../ts/md/TS_S04.md#the-output)). Two strings are compared character by character. Both sides are strings, so for TypeScript the comparison is valid.

</details>

<details><summary>Task 3</summary>

A `Pizza` might be square, and a square pizza has no `diameterCm`. Inside `if (p.shape === 'round') { … }`, TypeScript knows `p` is a `RoundPizza`. After that `if` (with its `return`), it's a `SquarePizza` ([TS_S07 §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions)). A ternary on `p.shape` works in `describe` too.

</details>

<details><summary>Task 4</summary>

Start with `let best = list[0];` and compare it with every pizza in a `for…of` loop. "Same price per cm² as the reference" = (the reference's price ÷ its area) × the area of `p`.

</details>
