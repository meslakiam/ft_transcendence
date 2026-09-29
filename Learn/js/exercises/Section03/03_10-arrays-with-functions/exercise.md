# 03.10 — Challenge #2 (arrays + functions): Hotel city tax

> **Main topic:** the idea behind Challenge #2: one function with a range rule, applied to each element of an array by index, to build "parallel" arrays (prices, taxes, totals) — [JS_S03.md §10](../../../md/JS_S03.md#10-challenge-2--tips-with-arrays)
> **Also uses:** arrow functions and ternary (S03 §4, S02 §21), `push` / `shift` and `length` (S03 §8–9), `join` (S11 §1)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console

## Goal

A hotel adds a city tax to each booking: 5% for rooms between 300 and 1500 DH, 8% for the others. Like the tips challenge, you write the tax function, then build 3 arrays that stay "in step": `prices[i]`, `taxes[i]` and `totals[i]` always talk about the same booking. You add bookings, print one booking by its index, and cancel one without breaking the link between the arrays.

## Revise first (10 min)

- [S03 §10 Challenge #2](../../../md/JS_S03.md#10-challenge-2--tips-with-arrays): `calcTip`, and the 3 arrays built by index.
- [S03 §9](../../../md/JS_S03.md#9-basic-array-methods): `push` and `shift`.

## Starting point

- `script.js`: one `// TODO Task N` marker per task.
- `index.html`: a hotel card (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

**The rule:** the tax is 5% of the price when the price is between 300 and 1500 DH (both included), else 8%.

## Tasks

### Task 1 — The tax function

Write `calcCityTax(price)` as a one-line arrow function with a ternary.

`calcCityTax(450)` → `22.5` · `calcCityTax(2000)` → `160` · `calcCityTax(1500)` → `75` · `calcCityTax(300)` → `15` · `calcCityTax(299)` → `23.92`

### Task 2 — 3 parallel arrays

1. `prices`: `[450, 2000, 250]`
2. `taxes`: built **directly** from 3 calls of `calcCityTax`, one per price, by index
3. `totals`: price + tax, by index

Log them joined with `', '`:

```
Prices: 450, 2000, 250
Taxes: 22.5, 160, 20
Totals: 472.5, 2160, 270
```

### Task 3 — New bookings

2 new bookings arrive: `1500` and `299`. For each one:
1. `push` the price into `prices`
2. `push` its tax into `taxes`, and its total into `totals`, using the **last** price of `prices` (with `length`), not the typed number

Log the 3 arrays again:

```
Prices: 450, 2000, 250, 1500, 299
Taxes: 22.5, 160, 20, 75, 23.92
Totals: 472.5, 2160, 270, 1575, 322.92
```

Write in a comment: you wrote almost the same 3 lines twice. What would help with 50 new bookings? (§15.)

### Task 4 — One booking by its index

Write `bookingLine(i)`. It returns the line of the booking at index `i`. The booking **number** starts at 1. If there is no booking at that index, it returns `No booking <number>`.

```
Booking 1: 450 DH + 22.5 DH tax = 472.5 DH
Booking 5: 299 DH + 23.92 DH tax = 322.92 DH
No booking 6
```

The calls are `bookingLine(0)`, `bookingLine(4)` and `bookingLine(5)`. Use `length` for the "no booking" check, never the number `5`.

### Task 5 — A cancellation

The first booking is cancelled. Remove it from **the 3 arrays**, with the method that removes the first element. Then log `bookingLine(0)`:

```
Booking 1: 2000 DH + 160 DH tax = 2160 DH
```

Now comment out the line that removes it from `taxes` only, and reload. Write in a comment what `bookingLine(0)` shows, and why parallel arrays are fragile. Put the line back. (Objects in §11 give a better way.)

## Rules

- `calcCityTax` is a one-line arrow with a ternary. No `if`.
- No loops yet: build the arrays by index, like the challenge.
- In Task 3, the tax and the total are computed from `prices[prices.length - 1]`, not from a typed number.
- `bookingLine` returns a string. It never logs.

## Expected result

```
Prices: 450, 2000, 250
Taxes: 22.5, 160, 20
Totals: 472.5, 2160, 270
Prices: 450, 2000, 250, 1500, 299
Taxes: 22.5, 160, 20, 75, 23.92
Totals: 472.5, 2160, 270, 1575, 322.92
Booking 1: 450 DH + 22.5 DH tax = 472.5 DH
Booking 5: 299 DH + 23.92 DH tax = 322.92 DH
No booking 6
Booking 1: 2000 DH + 160 DH tax = 2160 DH
```

## Done when

- [ ] Task 1: the tax function passes the 5 tests (edges `300`, `1500`, `299` included)
- [ ] Task 2: 3 arrays built by index
- [ ] Task 3: 2 bookings added with `push` and `length`, and the "50 bookings" answer
- [ ] Task 4: `bookingLine` with the "no booking" case
- [ ] Task 5: the cancellation on the 3 arrays, and why parallel arrays are fragile
- [ ] Rules: no loops, no typed prices in Task 3

## Bonus (optional)

Replace the 3 arrays with **one** array of objects: `const bookings = [{ price: 450, tax: …, total: … }, …]`. Rewrite `bookingLine(i)` with it. How many `shift` calls does a cancellation need now?

## Hints

<details><summary>Task 1</summary>

The same shape as `calcTip` in [§10](../../../md/JS_S03.md#10-challenge-2--tips-with-arrays): `price >= 300 && price <= 1500 ? … : …`.

</details>

<details><summary>Task 3</summary>

`const lastPrice = prices[prices.length - 1];` right after the `push`.

</details>

<details><summary>Task 4</summary>

The last valid index is `length - 1`. So `i >= prices.length` means "no booking here".

</details>

<details><summary>Task 5</summary>

After a `shift` on `prices` and `totals` only, index `0` of `taxes` still talks about the cancelled booking. The 3 arrays don't describe the same booking anymore.

</details>
