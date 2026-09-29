# 14.21 — Chaining methods: the café order

> **Main topic:** to chain calls like `arr.filter().map()`, every "action" method must **return the object itself** (`return this`); methods that return data (a total, a string, an array) end the chain, so they go **last** — [JS_S14.md §21](../../../md/JS_S14.md#21-chaining-methods)
> **Also uses:** private fields (S14 §20), default parameters (S10 §1), `filter` / `reduce` / `map` (S11)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A waiter's app builds an order in one readable line: add, add, add, remove, apply a coupon, print the receipt.

## Revise first (5 min)

- [S14 §21 Chaining Methods](../../../md/JS_S14.md#21-chaining-methods): `return this`, and which call goes last.

## Starting point

- `script.js`: only `// TODO Task N` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The `Order` class

- Private fields `#items` (empty array) and `#discount` (`0`); the constructor sets `table`.
- `add(name, price, qty = 1)` adds an item.
- `remove(name)` removes the items with that name.
- `applyCoupon(code)`: `'RAMADAN10'` sets the discount to 10 %; any other code does nothing.
- `subtotal()`, `total()` (with the discount), and `receipt()` that returns:

```
Table 7 — Mint tea ×2, Msemen ×3 · 48 DH · total 43.2 DH
```

### Task 2 — `return this`

Make every action method (`add`, `remove`, `applyCoupon`) chainable. Check it:

```
add returns the same order: true
```

### Task 3 — One long chain

In **one** expression: a new order for Table 7, add 2 mint teas (12 DH), 3 msemen (8 DH), 1 orange juice (15 DH), remove the orange juice, apply `RAMADAN10`, and get the receipt. Then a second one for Table 2 (a coffee at 10, a harira at 20, the coupon `WRONG`):

```
Table 7 — Mint tea ×2, Msemen ×3 · 48 DH · total 43.2 DH
Table 2 — Coffee ×1, Harira ×1 · 30 DH · total 30 DH
```

### Task 4 — What ends a chain

In the console, try `new Order('T').total().add('Tea', 12)`. Read the error: why can't you keep chaining after `total()`? In a comment: which of your methods get `return this`, and which never do?

## Rules

- Task 3 is **one** expression per order (you can break it over several lines).
- The data-returning method is always the last call.

## Expected result

```
add returns the same order: true
Table 7 — Mint tea ×2, Msemen ×3 · 48 DH · total 43.2 DH
Table 2 — Coffee ×1, Harira ×1 · 30 DH · total 30 DH
```

## Done when

- [ ] Task 1: the class with private fields and 6 methods
- [ ] Task 2: 3 chainable action methods
- [ ] Task 3: 2 orders built in one chain each
- [ ] Task 4: why a data method ends the chain

## Bonus (optional)

Add chaining to the wallet of 14.20: `deposit`, `withdraw` and `requestCredit` return `this`, so `salma.deposit(300).withdraw(100).requestCredit(1000).getMovements()` works.

## Hints

<details><summary>Task 1</summary>

`remove` can replace `#items` with a filtered copy. `total` is the subtotal times `(1 - discount)`.

</details>
