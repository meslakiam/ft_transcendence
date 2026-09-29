# 11.08 — `map`: Restaurant menu in euros

> **Main topic:** `map(callback)`: a **new** array of the same length, each element replaced by what the callback **returns**; the callback also gets `(element, index, array)`; `map` vs a loop vs `forEach` — [JS_S11.md §8](../../../md/JS_S11.md#8-map)
> **Also uses:** arrow functions (S03 §4), `Math.round` (S12 §2), enhanced object literals (S09 §10)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A restaurant in Marrakech shows its menu to tourists in euros. You convert the prices with `map`, compare it with the loop you'd write without it, build menu lines and menu objects with the index parameter, and meet the most common `map` bug: a callback that forgets to return.

## Revise first (10 min)

- [S11 §8 map](../../../md/JS_S11.md#8-map): `movementsUSD`, the loop version, `movementsDescriptions`, and "map vs forEach".

## Starting point

- `script.js`: `dishes`, `pricesMAD` (same order), `MAD_TO_EUR`, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Convert the prices

Write a small arrow `toEur(price)` that converts and rounds to 2 decimals as a **number** (`Math.round(x * 100) / 100`). Create `pricesEUR` with `map(toEur)`:

```
EUR: 3.22, 11.04, 1.66, 23, 5.52
```

### Task 2 — The same with a loop

Build the same array with `for-of` and `push`:

```
Loop: 3.22, 11.04, 1.66, 23, 5.52
```

Write in a comment which one is **declarative** and why `map` needs no empty array or `push`.

### Task 3 — `map` with the index

Map over `dishes` and use the index to read the prices. Log the lines joined with `'\n'`:

```
1. Harira — 35 DH (3.22 €)
2. Couscous — 120 DH (11.04 €)
3. Mint tea — 18 DH (1.66 €)
4. Mechoui — 250 DH (23 €)
5. Tajine — 60 DH (5.52 €)
```

### Task 4 — `map` to objects

Create `menu`: an array of objects `{ dish, price }` (price in MAD), one per dish:

```
Objects: 5 · second: Couscous 120
```

An arrow that returns an object literal needs `( )` around it: why?

### Task 5 — The missing return

Write `const broken = pricesMAD.map(p => { p * 2; });` and log it joined, with its length, then log the array itself:

```
Broken: , , , ,  (5)
```

Write in a comment what's inside and why. Fix it 2 ways (in a comment): with `return`, and without `{ }`.

### Task 6 — `map` on strings

All the dish names in upper case, joined with ` · `:

```
HARIRA · COUSCOUS · MINT TEA · MECHOUI · TAJINE
```

Last, log `pricesMAD` to prove nothing was changed:

```
original: 35, 120, 18, 250, 60
```

## Rules

- Tasks 1, 3, 4, 6: `map` only, no loops, no `forEach`.
- Every callback **returns** the new element.

## Expected result

```
EUR: 3.22, 11.04, 1.66, 23, 5.52
Loop: 3.22, 11.04, 1.66, 23, 5.52
1. Harira — 35 DH (3.22 €)
2. Couscous — 120 DH (11.04 €)
3. Mint tea — 18 DH (1.66 €)
4. Mechoui — 250 DH (23 €)
5. Tajine — 60 DH (5.52 €)
Objects: 5 · second: Couscous 120
Broken: , , , ,  (5)
HARIRA · COUSCOUS · MINT TEA · MECHOUI · TAJINE
original: 35, 120, 18, 250, 60
```

(Plus the `broken` array logged on its own: 5 × `undefined`.)

## Done when

- [ ] Task 1: `map` with a named callback
- [ ] Task 2: the loop version, and why `map` is declarative
- [ ] Task 3: `map` with the index
- [ ] Task 4: `map` to objects, and the `( )`
- [ ] Task 5: the missing return, explained and fixed
- [ ] Task 6: `map` on strings, originals unchanged

## Bonus (optional)

Add a service charge of 10% to every price **and** convert to euros in one `map`, then compare with 2 chained `map`s. Which reads better? (Chaining is §14.)

## Hints

<details><summary>Task 1</summary>

`pricesMAD.map(toEur)`: pass the function, don't call it.

</details>

<details><summary>Task 4</summary>

`(dish, i) => ({ dish, price: pricesMAD[i] })`. Without `( )`, the `{` starts a function **body**, not an object.

</details>

<details><summary>Task 5</summary>

With `{ }`, an arrow returns nothing unless you write `return`, so every new element is `undefined`.

</details>
