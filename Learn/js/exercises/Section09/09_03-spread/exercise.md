# 09.03 — Spread Operator: Carts, prices & settings

> **Main topic:** the spread operator `...`: build new arrays, copy arrays, pass array elements as arguments, split strings into letters, and merge objects (order matters) — [JS_S09.md §3](../../../md/JS_S09.md#3-spread-operator-)
> **Also uses:** `Math.max` / `Math.min` (S12 §2), arrow functions (S03 §4), shallow copies (S08 §12)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A shopping app builds carts, finds the most expensive product, prints labels, and merges the user's settings with the default ones. Every job uses `...` to **unpack** an array, a string or an object into its elements, and every result is a **new** array or object: you check each time that the original didn't change.

## Revise first (10 min)

- [S09 §3 Spread Operator](../../../md/JS_S09.md#3-spread-operator-): every example, the "works on all iterables" line, and spread on objects.

## Starting point

- `script.js`: 2 carts, a `prices` array, `defaultSettings` and `userSettings`, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — New arrays

Build 3 **new** arrays with `...`, and log them joined with `', '`:
1. `withTea`: today's cart + `'Tea'` at the end
2. `both`: yesterday's cart, then today's cart
3. `waterFirst`: `'Water'` then today's cart

```
With tea: Milk, Bread, Tea · today still: Milk, Bread
Both carts: Eggs, Milk, Honey, Milk, Bread
Water first: Water, Milk, Bread
```

### Task 2 — A copy

`cartCopy` = a copy of today's cart. `push` `'Olives'` into the copy only. Log both and whether they are the same array:

```
Copy: Milk, Bread, Olives · original: Milk, Bread · same array: false
```

### Task 3 — Function arguments

1. `Math.max` and `Math.min` take **separate** numbers, not an array. Use spread:

```
Most expensive: 45 DH · cheapest: 3 DH
```

2. Log `Math.max(prices)` **without** spread, and write in a comment why it gives `NaN`.

```
Without spread: NaN
```

3. Write the arrow `printLabel(name, price, qty)` that returns `'<qty> × <name> @ <price> DH = <total> DH'`. Call it with `const honeyLine = ['Honey', 45, 2];` spread into the 3 arguments:

```
2 × Honey @ 45 DH = 90 DH
```

### Task 4 — Strings

Spread the product code `'TEA-42'` into an array of letters, and log it joined with spaces, with its length:

```
Letters: T E A - 4 2 (6)
```

Then try `` `${...letters}` `` in a template literal: write the error in a comment, and why spread isn't allowed there. Comment it out.

### Task 5 — Merge objects

Build `settings` from `defaultSettings` and `userSettings` so the **user** wins when both have the same key. Log it like this:

```
Settings: theme dark · font 18 · language en · notifications true
```

Then build `wrong` with the 2 spreads in the **other** order:

```
Wrong order: theme light · font 16 · language en · notifications true
```

Write in a comment the rule: which spread wins when 2 objects have the same key?

### Task 6 — Add a property without changing the original

Build `arabic`: a copy of `settings` with `language: 'ar'`, in **one** object literal. Check the original:

```
Arabic: ar · settings still: en
```

## Rules

- Every result is a **new** array or object built with `...`: never `push` into the originals, never change `defaultSettings` or `userSettings`.
- Task 3: no `prices[0]`, `prices[1]`… and no loop: spread.

## Expected result

```
With tea: Milk, Bread, Tea · today still: Milk, Bread
Both carts: Eggs, Milk, Honey, Milk, Bread
Water first: Water, Milk, Bread
Copy: Milk, Bread, Olives · original: Milk, Bread · same array: false
Most expensive: 45 DH · cheapest: 3 DH
Without spread: NaN
2 × Honey @ 45 DH = 90 DH
Letters: T E A - 4 2 (6)
Settings: theme dark · font 18 · language en · notifications true
Wrong order: theme light · font 16 · language en · notifications true
Arabic: ar · settings still: en
```

The Task 4 error: `SyntaxError: Unexpected token '...'`.

## Done when

- [ ] Task 1: 3 new arrays, originals unchanged
- [ ] Task 2: a real copy
- [ ] Task 3: `Math.max` / `Math.min` with spread, the `NaN` explained, and `printLabel(...honeyLine)`
- [ ] Task 4: letters from a string, and the template literal error
- [ ] Task 5: the merge, and the "who wins" rule
- [ ] Task 6: a copy with one changed property

## Bonus (optional)

`Both carts` has `Milk` twice. Remove the duplicates in one expression with a `Set` and spread (S09 §14): `Unique items: Eggs, Milk, Honey, Bread`.

## Hints

<details><summary>Task 3</summary>

`Math.max(prices)` receives **one** argument, an array. It tries to turn the array into a number, and `Number([8, 3, …])` is `NaN`. `Math.max(...prices)` receives 5 numbers.

</details>

<details><summary>Task 4</summary>

Spread needs a place where **several values separated by commas** are allowed: an array literal, a function call, an object literal. `${ }` takes exactly one expression.

</details>

<details><summary>Task 5</summary>

`{ ...defaultSettings, ...userSettings }`: properties are copied from left to right, and a later key overwrites an earlier one with the same name.

</details>
