# 09.12 — Looping Objects: `keys`, `values`, `entries`: Monthly budget

> **Main topic:** objects are not iterable, so turn them into arrays first: `Object.keys` (names), `Object.values` (values), `Object.entries` (`[key, value]` pairs), then loop with `for-of` and destructuring — [JS_S09.md §12](../../../md/JS_S09.md#12-looping-objects-keys-values-entries)
> **Also uses:** `for-of` (S09 §9), destructuring (S09 §1–2), spread with `Math.max` (S09 §3), `toFixed` (S02 §12)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A family tracks its monthly budget as one object: category → amount. You list the categories, total the amounts, show each category's share in %, read nested account objects, and build next year's budget as a **new** object. Every loop goes over an array made from the object.

## Revise first (10 min)

- [S09 §12 Looping Objects](../../../md/JS_S09.md#12-looping-objects-keys-values-entries): the 3 methods, and the loop that destructures `[day, { open, close }]`.

## Starting point

- `script.js`: `budget` (5 categories, DH per month), `accounts` (3 accounts, each an object), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Objects are not iterable

Inside `try { … } catch (e) { … }`, write `for (const x of budget)` and log the error:

```
TypeError: budget is not iterable
```

### Task 2 — `Object.keys`

```
5 categories: rent, food, transport, internet, gym
```

### Task 3 — `Object.values`

Total all the amounts with a `for-of` over the values, and find the biggest one with `Math.max` and spread:

```
Total: 6300 DH · biggest: 3500 DH
```

### Task 4 — `Object.entries`

Loop over the entries with `[category, amount]` destructured in the loop head. Log each share of the total, with 1 decimal:

```
rent: 3500 DH (55.6%)
food: 1800 DH (28.6%)
transport: 450 DH (7.1%)
internet: 300 DH (4.8%)
gym: 250 DH (4.0%)
```

### Task 5 — Entries with nested destructuring

Loop over `accounts`, and destructure the name **and** the inner `{ balance, currency }` in the loop head:

```
cash: 800 DH
bank: 12400 DH
savings: 3000 EUR
```

### Task 6 — Build a new object in a loop

Next year, `food` and `transport` go up 10% (rounded with `Math.round`); the rest stays the same. Build a **new** object `raised` in a loop over the entries of `budget` (bracket notation to add each key). Then log it on one line (build the parts with `push`, then `join`), and its total:

```
Next year: rent 3500 · food 1980 · transport 495 · internet 300 · gym 250
Next year total: 6525 DH
```

Check that `budget.food` is still `1800`.

## Rules

- Every loop is a `for-of` over `Object.keys`, `Object.values` or `Object.entries`.
- No `budget.rent`-style reads: the loops find the keys.
- `budget` is never changed.

## Expected result

```
TypeError: budget is not iterable
5 categories: rent, food, transport, internet, gym
Total: 6300 DH · biggest: 3500 DH
rent: 3500 DH (55.6%)
food: 1800 DH (28.6%)
transport: 450 DH (7.1%)
internet: 300 DH (4.8%)
gym: 250 DH (4.0%)
cash: 800 DH
bank: 12400 DH
savings: 3000 EUR
Next year: rent 3500 · food 1980 · transport 495 · internet 300 · gym 250
Next year total: 6525 DH
```

## Done when

- [ ] Task 1: "not iterable" caught
- [ ] Task 2: `Object.keys`
- [ ] Task 3: `Object.values`, total and max
- [ ] Task 4: `Object.entries` with destructuring, and the shares
- [ ] Task 5: nested destructuring in the loop head
- [ ] Task 6: a new object built in a loop, the original unchanged

## Bonus (optional)

Find the categories that take more than 10% of the budget, and log them from the biggest to the smallest: `Big spenders: rent, food` (you'll need `sort`, S11 §22, on the entries).

## Hints

<details><summary>Task 4</summary>

`for (const [category, amount] of Object.entries(budget))`. The share is `amount / total * 100`, then `.toFixed(1)`.

</details>

<details><summary>Task 5</summary>

`for (const [name, { balance, currency }] of Object.entries(accounts))`: each entry is `['cash', { balance: 800, currency: 'DH' }]`.

</details>

<details><summary>Task 6</summary>

`const raised = {};` then in the loop `raised[category] = …`. `Math.round(1800 * 1.1)` removes the tiny decimal error of `1980.0000000000002`.

</details>
