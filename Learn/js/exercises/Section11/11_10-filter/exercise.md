# 11.10 — `filter`: Catalog filters

> **Main topic:** `filter(callback)`: a new array with only the elements for which the callback returns `true`; filtering objects by one or several properties; reusable test functions — [JS_S11.md §10](../../../md/JS_S11.md#10-filter)
> **Also uses:** `map` (S11 §8), `&&` (S02 §17), `includes` / `toLowerCase` (S09 §21)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

An online shop has filters: under 100 DH, in stock, category, rating, and a search box. Each one is a `filter` with a small test. You filter numbers and objects, combine conditions, reuse test functions, and see what `filter` returns when nothing matches.

## Revise first (10 min)

- [S11 §10 filter](../../../md/JS_S11.md#10-filter): `deposits`, `withdrawals`, the loop version.

## Starting point

- `script.js`: `products` (6 objects) and a helper `names(list)` that joins the names of a list, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Filter numbers

`map` the products to their prices, then `filter` the prices under 100. Then build the same with a `for-of` loop:

```
Under 100 DH: 35, 90, 45
Loop: 35, 90, 45
```

What must the `filter` callback return?

### Task 2 — Filter objects

The products in stock (use `names` to log them):

```
In stock: Argan oil, Mint tea, Tajine pot, Rose water
```

### Task 3 — Reusable test callbacks

Write 2 small arrows: `inStock(product)` and `isCheap(product)` (under 100 DH). Use them together in one `filter`:

```
Cheap and in stock: Mint tea, Rose water
```

### Task 4 — Several conditions

Food, in stock, rated at least 4.5:

```
Top food in stock: Mint tea
```

### Task 5 — A search

Write `search(query)`: it returns the products whose name contains the query, whatever the capitals and the spaces around it:

```
"OIL": Argan oil · "ta": Tajine pot
```

Why doesn't `Mint tea` match `'ta'`?

### Task 6 — No result

Filter the products over 1000 DH. Log how many, and whether the result is still an array (`Array.isArray`):

```
Over 1000 DH: 0 (true)
```

Why is it good that `filter` returns `[]` and not `undefined`? (Think of a chain after it.)

## Rules

- `filter` for every task (plus `map` where needed); no `if` + `push` except in Task 1's loop.
- The callbacks **return** a boolean.
- `products` is never changed.

## Expected result

```
Under 100 DH: 35, 90, 45
Loop: 35, 90, 45
In stock: Argan oil, Mint tea, Tajine pot, Rose water
Cheap and in stock: Mint tea, Rose water
Top food in stock: Mint tea
"OIL": Argan oil · "ta": Tajine pot
Over 1000 DH: 0 (true)
```

## Done when

- [ ] Task 1: numbers, with `filter` and with a loop
- [ ] Task 2: objects by one property
- [ ] Task 3: reusable tests combined
- [ ] Task 4: 3 conditions
- [ ] Task 5: a case-insensitive search
- [ ] Task 6: an empty result is still an array

## Bonus (optional)

Write `filterBy(criteria)`: it receives an object like `{ category: 'beauty', inStock: true }` and returns the products matching **every** key of it (`Object.entries` + `every`, S11 §19). `filterBy({ category: 'beauty', inStock: true })` → `Argan oil, Rose water`.

## Hints

<details><summary>Task 3</summary>

`products.filter(p => isCheap(p) && inStock(p))`: the callback returns the combination of 2 booleans.

</details>

<details><summary>Task 5</summary>

Normalize both sides with `toLowerCase`, and `trim` the query. `'mint tea'` has `t` + `e` + `a`, not `t` + `a` next to each other.

</details>
