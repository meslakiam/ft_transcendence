# 03.16 — Looping Arrays, break & continue: Grocery checkout

> **Main topic:** looping over an array from index `0` to `length - 1`, filling a new array, transforming one array into another, and skipping (`continue`) or stopping (`break`) — [JS_S03.md §16](../../../md/JS_S03.md#16-looping-arrays-break--continue)
> **Also uses:** `push` (S03 §9), `typeof` (S02 §5), `if` (S02 §11), `join` (S11 §1)
> **Time:** ~55 min · **Run:** open `index.html` in Chrome → console

## Goal

A grocery app checks out a cart. The data is in parallel arrays: names, prices, and whether each item is in stock. You loop over the arrays to check the types of a scan log, compute prices with VAT, list only what's in stock with `continue`, and buy items in order until the budget runs out with `break`. Every loop reads its limit from `length`.

## Revise first (10 min)

- [S03 §16 Looping Arrays, break & continue](../../../md/JS_S03.md#16-looping-arrays-break--continue): the `types` array, the `ages` transform, `continue` and `break`.

## Starting point

- `script.js`: the arrays `cart`, `prices`, `inStock` (same index = same item), the array `scanLog`, the constant `BUDGET`, and one `// TODO Task N` marker per task.
- `index.html`: a shopping basket (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

## Tasks

### Task 1 — Fill a new array with `push`

The cash register logs raw scans of mixed types in `scanLog`. Loop over it and `push` the `typeof` of each element into a new array `types`. Log it joined:

```
Types: string, number, boolean, string, number, object, object
```

Write in a comment why the last 2 are both `object`, when one is an array and the other is `null`.

### Task 2 — Transform with an index

Create an empty array `pricesWithVat`. Loop over `prices` and **assign by index** (`pricesWithVat[i] = …`, not `push`) the price plus 20% VAT. Compute it as `price + price * 20 / 100`.

```
With VAT: 9.6, 3.6, 102, 48, 144, 72
```

### Task 3 — Skip with `continue`

Loop over `cart`. When the item at `i` is **not** in stock, `continue`. Else log it and count it:

```
✔ Milk: 8 DH
✔ Bread: 3 DH
✔ Cheese: 40 DH
✔ Honey: 120 DH
4 of 6 items in stock
```

### Task 4 — Stop with `break`

The customer has `BUDGET` DH. Go through the cart **in order**:
- skip what is not in stock (`continue`)
- if the next item would make the total go **over** the budget, log `Budget reached before <item>` and **stop** the whole loop (`break`)
- else add its price to `paid` and `push` its name into `bought`

```
Budget reached before Honey
Bought: Milk, Bread, Cheese · paid 51 DH
```

Answer in a comment: Coffee comes after Honey. Was it ever checked? What would change if you used `continue` instead of `break` for the budget?

### Task 5 — Find the biggest

With one loop, find the **index** of the most expensive item that is in stock (skip the others with `continue`). Log:

```
Most expensive in stock: Honey (120 DH)
```

## Rules

- Every loop is a `for` loop from `0` while `i < length`. Never type `6` or `7`.
- Task 2 assigns by index, Task 1 and Task 4 use `push`.
- Task 3, 4 and 5 use `continue` for the out-of-stock items: no `if` / `else` wrapping the whole body.
- No array methods except `push` and `join` (no `filter`, `forEach`…).

## Expected result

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

- [ ] Task 1: `types` filled with `push`, and the `object` comment
- [ ] Task 2: `pricesWithVat` filled by index
- [ ] Task 3: `continue` skips the out-of-stock items, and the count
- [ ] Task 4: `break` stops at the budget, and the 2 answers
- [ ] Task 5: the index of the most expensive item in stock
- [ ] Rules: limits from `length`, no array methods besides `push` / `join`

## Bonus (optional)

Change `BUDGET` to `200` and reload. Which line of Task 4 changes, and why is there no "Budget reached" line anymore? Then put `BUDGET` back to `100`.

## Hints

<details><summary>Task 1</summary>

`typeof null` is `'object'`: a very old bug in JavaScript ([S02 §5](../../../md/JS_S02.md#5-data-types)). And arrays are objects.

</details>

<details><summary>Task 2</summary>

`pricesWithVat[i] = prices[i] + prices[i] * 20 / 100;`. Writing to an index that doesn't exist yet adds the element there.

</details>

<details><summary>Task 4</summary>

`if (paid + prices[i] > BUDGET) { …; break; }`. `break` leaves the loop at once: nothing after that item is looked at. `continue` would only skip that one item and go on.

</details>

<details><summary>Task 5</summary>

Start with `let maxIndex = -1;` ("none found yet"). For each item in stock: if `maxIndex` is still `-1`, or its price is bigger than `prices[maxIndex]`, keep `i`.

</details>
