# 03.16 TS — Typed Loops: Grocery checkout, typed

> **TS part of:** [03.16 — Looping Arrays, break & continue](../exercise.md) (the same cart and budget; do the JS part first)
> **Main topic:** loops over typed arrays: `typeof` as a **type guard** inside a loop over mixed values (and the `null` it reveals), parallel arrays turned into one `Product[]`, and a "best so far" value typed `Product | undefined` — [TS_S02.md §11](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing), [TS_S07.md §12](../../../../../ts/md/TS_S07.md#12-cheat-sheet) (the type guards table)
> **Also uses:** union arrays (TS_S02 §6), object type aliases (TS_S02 §9), typed empty arrays (TS_S04 §5), `TS2367` (TS_S07 §4), `continue` & `break` (JS S03 §16)
> **Time:** ~55 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You check out the grocery cart of the JS part again. The scan log has 5 kinds of values in one array, and `typeof` inside the loop becomes a **type guard**: TypeScript narrows each value, refuses a misspelled type name, and shows you that `'object'` also means `null`. Then you turn the 3 parallel arrays into one array of products, so every loop works with one typed object, and you keep the most expensive product in a variable that may be **empty**. You train letting the types follow your loop, step by step.

## Revise first (10 min)

- [TS_S02 §11 `null`, `undefined` & Type Narrowing](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing).
- [TS_S02 §13 The `unknown` Type](../../../../../ts/md/TS_S02.md#13-the-unknown-type): `typeof null` is also `'object'`.
- [TS_S07 §12 Cheat Sheet](../../../../../ts/md/TS_S07.md#12-cheat-sheet): the table of type guards, first line.
- [JS S03 §16 Looping Arrays, break & continue](../../../../md/JS_S03.md#16-looping-arrays-break--continue).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the arrays of the JS part (`cart`, `prices`, `inStock`, `scanLog`) and `BUDGET`, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the shopping basket of the JS part (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_16-looping-arrays/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `typeof` inside a loop

1. Hover over `scanLog` and write its type.
2. Create `const types: string[] = [];`. Loop over `scanLog` and `push` the `typeof` of each element. Log it joined:

```
Types: string, number, boolean, string, number, object, object
```

3. Inside the loop, add `if (typeof scan === 'strng') {}` (with your element's name) on purpose: write the error. How does TypeScript know all the possible results of `typeof`? Delete it.
4. Inside the loop, add `if (typeof scan === 'object') { console.log(scan.length); }`. Hover over `scan` inside the `if` and write its type, then write the error. This is the JS part's question: why are the last 2 both `object`? Delete it.

### Task 2 — One array of products

1. Create `type Product`: `name` (string), `price` (number), `inStock` (boolean).
2. Create `const products: Product[] = [];` and fill it with **one** loop over `cart`, by index: one object per item, from the 3 arrays.
3. Push one product with `price: '8'` on purpose: write the error, delete it.
4. Create `const pricesWithVat: number[] = [];`. Loop over `products` and **assign by index** the price plus 20% VAT (`price + price * 20 / 100`):

```
With VAT: 9.6, 3.6, 102, 48, 144, 72
```

From now on, every loop goes over `products`, never over the 3 old arrays.

### Task 3 — Skip with `continue`

Loop over `products`. When a product is **not** in stock, `continue`. Else log it and count it:

```
✔ Milk: 8 DH
✔ Bread: 3 DH
✔ Cheese: 40 DH
✔ Honey: 120 DH
4 of 6 items in stock
```

### Task 4 — Stop with `break`

Like the JS part, with `BUDGET`: skip what is not in stock (`continue`); if the next product would make the total go **over** the budget, log `Budget reached before <item>` and `break`; else add its price to `paid` and `push` its name into `const bought: string[] = []`.

```
Budget reached before Honey
Bought: Milk, Bread, Cheese · paid 51 DH
```

### Task 5 — Find the biggest

1. Declare `let best: Product | undefined;` (no value yet). With one loop (skip out-of-stock products with `continue`), keep the most expensive product in `best`. The first product in stock always becomes `best`.
2. After the loop, log `best.name` once, with no check: write the error. Why is TypeScript right, even though this cart has products in stock?
3. Check `best` first, then log:

```
Most expensive in stock: Honey (120 DH)
```

## Rules

- Every loop is a `for` loop from `0` while `i < length`. Never type `6` or `7`.
- `types`, `products`, `pricesWithVat` and `bought` are typed empty arrays. No `any`.
- After Task 2, the loops go over `products` only.
- Tasks 3, 4 and 5 use `continue` for the out-of-stock products.
- No array methods except `push` and `join`. No `!`.

## Expected result

`tsc` prints nothing. **Console:**

```
Types: string, number, boolean, string, number, object, object
With VAT: 9.6, 3.6, 102, 48, 144, 72
✔ Milk: 8 DH
✔ Bread: 3 DH
✔ Cheese: 40 DH
✔ Honey: 120 DH
4 of 6 items in stock
Budget reached before Honey
Bought: Milk, Bread, Cheese · paid 51 DH
Most expensive in stock: Honey (120 DH)
```

## Done when

- [ ] Task 1: the type of `scanLog`, the `Types` line, the `'strng'` error, and the `null` found by narrowing
- [ ] Task 2: `Product`, `products` built in one loop, the `'8'` error, and the VAT prices by index
- [ ] Task 3: `continue` skips the out-of-stock products, and the count
- [ ] Task 4: `break` stops at the budget
- [ ] Task 5: `best` typed `Product | undefined`, the "possibly undefined" error explained, and the last line
- [ ] Rules: limits from `length`, loops over `products`, no `!`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, change `BUDGET` to `200`: which line changes, and why is there no "Budget reached" line? Then empty the cart for a moment (`const cart: string[] = [];` and the 2 other arrays empty too): which lines does your file print? Does Task 5 still work, thanks to your check? Put the data back.

## Hints

<details><summary>Task 1</summary>

In a comparison, TypeScript knows that JavaScript's `typeof` can only give 8 strings, so `'strng'` can never match (`TS2367`). `typeof x === 'object'` is a type guard ([TS_S07 §12](../../../../../ts/md/TS_S07.md#12-cheat-sheet)): inside it, TypeScript keeps only the types for which `typeof` gives `'object'`: the array **and** `null` ([TS_S02 §13](../../../../../ts/md/TS_S02.md#13-the-unknown-type), the `!!val` line).

</details>

<details><summary>Task 2</summary>

`products.push({ name: cart[i], price: prices[i], inStock: inStock[i] });`. Every `push` into a `Product[]` is checked ([TS_S04 §5](../../../../../ts/md/TS_S04.md#step-3-set-up-local-variables)).

</details>

<details><summary>Task 5</summary>

In the loop: `if (best === undefined || product.price > best.price) { best = product; }`. TypeScript doesn't run the loop: for it, the loop may skip every product (an empty cart, or nothing in stock), so `best` may still be `undefined` after it.

</details>
