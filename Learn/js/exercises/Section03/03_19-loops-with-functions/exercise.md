# 03.19 — Challenge #4 (loops + functions): A year of water bills

> **Main topic:** the idea behind Challenge #4: loop over a big data array, call a function for each element, fill new arrays, and write functions that take an **array** and loop over it (sum, average, maximum) — [JS_S03.md §19](../../../md/JS_S03.md#19-challenge-4--tips-with-loops)
> **Also uses:** arrow functions and ternary (S03 §4, S02 §21), `push` (S03 §9), `continue` (S03 §16), `toFixed` (S02 §12)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → console

## Goal

A family wants to understand its water bills for one year. The price has 2 levels: the first cubic meters are cheap, the rest cost more. You write the price function, loop over 12 months to build the bills, then write the reusable functions of the challenge's bonus (`calcSum`, `calcAverage`) plus one more (`indexOfMax`), and use them to find the worst month and the months above average.

## Revise first (10 min)

- [S03 §19 Challenge #4](../../../md/JS_S03.md#19-challenge-4--tips-with-loops): the `for` loop that fills `tips` and `totals`, and `calcAverage(arr)`.
- [S03 §16](../../../md/JS_S03.md#16-looping-arrays-break--continue): `continue`.

## Starting point

- `script.js`: the arrays `months` and `usage` (m³ per month, same index = same month), the 3 price constants, and one `// TODO Task N` marker per task.
- `index.html`: a water bill (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

**The price:**
- up to `SOCIAL_LIMIT` m³ (included): every m³ costs `SOCIAL_PRICE`
- above: the first `SOCIAL_LIMIT` m³ still cost `SOCIAL_PRICE`, and only the m³ **above** the limit cost `NORMAL_PRICE`

## Tasks

### Task 1 — The price function

Write `calcBill(m3)` as a one-line arrow with a ternary.

`calcBill(5)` → `15` · `calcBill(6)` → `18` · `calcBill(7)` → `23` · `calcBill(18)` → `78`

Answer in a comment: why is `calcBill(7)` = `23` and not `7 × 5` = `35`?

### Task 2 — 12 months in one loop

Create an empty array `bills`. With **one** `for` loop over `usage`: `push` the bill of each month, and log the month's line:

```
Jan: 5 m³ → 15 DH
Feb: 7 m³ → 23 DH
Mar: 6 m³ → 18 DH
Apr: 9 m³ → 33 DH
May: 12 m³ → 48 DH
Jun: 15 m³ → 63 DH
Jul: 18 m³ → 78 DH
Aug: 17 m³ → 73 DH
Sep: 11 m³ → 43 DH
Oct: 8 m³ → 28 DH
Nov: 6 m³ → 18 DH
Dec: 4 m³ → 12 DH
```

### Task 3 — Functions that take an array

Write 2 functions that work on **any** array of numbers:
- `calcSum(arr)`: loops over `arr` and returns the sum
- `calcAverage(arr)`: returns the average. It **uses** `calcSum`: no loop inside it.

Test `calcAverage([2, 3, 7])` → `4`, then use them on your data:

```
4
Total: 452 DH
Average: 37.67 DH / month
Average use: 9.8 m³ / month
```

The same `calcAverage` works on `bills` **and** on `usage`: that's why it takes the array as a parameter.

### Task 4 — The worst month

Write `indexOfMax(arr)`: it loops over the array and returns the **index** of the biggest value. Use the index to get the month name from `months`:

```
Highest bill: Jul (78 DH)
```

Write in a comment why the function returns an index and not the value.

### Task 5 — Above average

Compute the average bill **once**, before the loop. Then loop over `bills`: `continue` for every month at or below the average, and `push` the name of the others into `aboveAverage`:

```
Above average: May, Jun, Jul, Aug, Sep (5 months)
```

## Rules

- `calcBill` is a one-line arrow. The numbers `6`, `3` and `5` are never typed: use the constants.
- `calcSum` and `indexOfMax` contain a loop. `calcAverage` doesn't: it calls `calcSum`.
- The 3 array functions work on their parameter only, never on `bills` or `usage` directly.
- Every loop goes to `length`. No array methods except `push` and `join`.

## Expected result

```
15
18
23
78
Jan: 5 m³ → 15 DH
Feb: 7 m³ → 23 DH
Mar: 6 m³ → 18 DH
Apr: 9 m³ → 33 DH
May: 12 m³ → 48 DH
Jun: 15 m³ → 63 DH
Jul: 18 m³ → 78 DH
Aug: 17 m³ → 73 DH
Sep: 11 m³ → 43 DH
Oct: 8 m³ → 28 DH
Nov: 6 m³ → 18 DH
Dec: 4 m³ → 12 DH
4
Total: 452 DH
Average: 37.67 DH / month
Average use: 9.8 m³ / month
Highest bill: Jul (78 DH)
Above average: May, Jun, Jul, Aug, Sep (5 months)
```

## Done when

- [ ] Task 1: `calcBill` passes the 4 tests, and the "why 23" answer
- [ ] Task 2: one loop builds `bills` and logs 12 lines
- [ ] Task 3: `calcSum` and `calcAverage` work on any array
- [ ] Task 4: `indexOfMax`, and why it returns an index
- [ ] Task 5: the months above average with `continue`
- [ ] Rules: array functions use their parameter only

## Bonus (optional)

Write `indexOfMin(arr)` and log the cheapest month (`Dec (12 DH)`). Then compare your 2 functions: they are almost the same. Can you write **one** function `indexOfBest(arr, isBetter)` that takes a small comparison function as its second argument? (Functions as arguments are S10: try it anyway.)

## Hints

<details><summary>Task 1</summary>

`m3 <= SOCIAL_LIMIT ? m3 * SOCIAL_PRICE : SOCIAL_LIMIT * SOCIAL_PRICE + (m3 - SOCIAL_LIMIT) * NORMAL_PRICE`. For 7 m³: 6 × 3 + 1 × 5.

</details>

<details><summary>Task 3</summary>

It's the bonus of [§19](../../../md/JS_S03.md#19-challenge-4--tips-with-loops): `let sum = 0;` before the loop, `sum += arr[i];` inside, `return` after. Then `calcAverage = arr => calcSum(arr) / arr.length`.

</details>

<details><summary>Task 4</summary>

Start with `let maxIndex = 0;` (the first element is the biggest so far), then loop from index `1`. With the index you can read **both** arrays, `bills[i]` and `months[i]`. With only the value `78`, you wouldn't know which month it was.

</details>

<details><summary>Task 5</summary>

`if (bills[i] <= average) continue;`. Computing the average inside the loop would recompute the same number 12 times.

</details>
